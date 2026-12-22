using ChangeOil.Model.Exceptions;
using ChangeOil.Model.Requests;
using ChangeOil.Model.Responses;
using ChangeOil.Model.SearchObjects;
using ChangeOil.Services.Database;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;

namespace ChangeOil.Services
{
    public class CityService
        : BaseCRUDService<City, CityResponse, CitySearch, CityInsertRequest, CityUpdateRequest>, ICityService
    {
        public CityService(
            ChangeOilDbContext dbContext,
            MapsterMapper.IMapper mapper,
            IValidator<CityInsertRequest> insertValidator,
            IValidator<CityUpdateRequest> updateValidator)
            : base(dbContext, mapper, insertValidator, updateValidator)
        {
        }

        protected override Task<IQueryable<City>> IncludeRelatedEntitiesAsync(CitySearch? search, IQueryable<City> query)
        {
            return Task.FromResult<IQueryable<City>>(query.Include(c => c.Country));
        }

        protected override IEnumerable<City> ApplyFilters(IEnumerable<City> query, CitySearch? search)
        {
            if (!string.IsNullOrWhiteSpace(search?.Name))
            {
                query = query.Where(c => c.Name.Contains(search.Name.Trim(), StringComparison.OrdinalIgnoreCase));
            }

            if (search?.CountryId.HasValue == true)
            {
                query = query.Where(c => c.CountryId == search.CountryId.Value);
            }

            return query.OrderBy(c => c.Name);
        }

        protected override async Task BeforeInsertAsync(CityInsertRequest request)
        {
            request.Name = request.Name.Trim();
            await EnsureCountryExistsAsync(request.CountryId);
            await EnsureNameIsUniqueAsync(request.Name, request.CountryId, null);
        }

        protected override async Task BeforeUpdateAsync(CityUpdateRequest request, City entity)
        {
            request.Name = request.Name.Trim();
            await EnsureCountryExistsAsync(request.CountryId);
            await EnsureNameIsUniqueAsync(request.Name, request.CountryId, entity.Id);
        }

        protected override async Task BeforeDeleteAsync(City entity)
        {
            if (await _dbContext.Workshops.AnyAsync(w => w.CityId == entity.Id))
            {
                throw new ClientException($"City '{entity.Name}' cannot be deleted because workshops are located in it.");
            }
        }

        private async Task EnsureCountryExistsAsync(int countryId)
        {
            if (!await _dbContext.Countries.AnyAsync(c => c.Id == countryId))
            {
                throw new ValidationException(new[]
                {
                    new ValidationFailure(nameof(CityInsertRequest.CountryId), "The selected country does not exist.")
                });
            }
        }

        private async Task EnsureNameIsUniqueAsync(string name, int countryId, int? currentId)
        {
            if (await _dbContext.Cities.AnyAsync(c => c.CountryId == countryId && c.Name == name && c.Id != currentId))
            {
                throw new ValidationException(new[]
                {
                    new ValidationFailure(nameof(CityInsertRequest.Name), $"City '{name}' already exists in the selected country.")
                });
            }
        }
    }
}
