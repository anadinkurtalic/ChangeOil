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
    public class CountryService
        : BaseCRUDService<Country, CountryResponse, CountrySearch, CountryInsertRequest, CountryUpdateRequest>, ICountryService
    {
        public CountryService(
            ChangeOilDbContext dbContext,
            MapsterMapper.IMapper mapper,
            IValidator<CountryInsertRequest> insertValidator,
            IValidator<CountryUpdateRequest> updateValidator)
            : base(dbContext, mapper, insertValidator, updateValidator)
        {
        }

        protected override IEnumerable<Country> ApplyFilters(IEnumerable<Country> query, CountrySearch? search)
        {
            if (!string.IsNullOrWhiteSpace(search?.Name))
            {
                query = query.Where(c => c.Name.Contains(search.Name.Trim(), StringComparison.OrdinalIgnoreCase));
            }

            return query.OrderBy(c => c.Name);
        }

        protected override async Task BeforeInsertAsync(CountryInsertRequest request)
        {
            request.Name = request.Name.Trim();
            await EnsureNameIsUniqueAsync(request.Name, null);
        }

        protected override async Task BeforeUpdateAsync(CountryUpdateRequest request, Country entity)
        {
            request.Name = request.Name.Trim();
            await EnsureNameIsUniqueAsync(request.Name, entity.Id);
        }

        protected override async Task BeforeDeleteAsync(Country entity)
        {
            if (await _dbContext.Cities.AnyAsync(c => c.CountryId == entity.Id))
            {
                throw new ClientException(
                    $"Country '{entity.Name}' cannot be deleted because it still has cities. Delete or move those cities first.");
            }
        }

        private async Task EnsureNameIsUniqueAsync(string name, int? currentId)
        {
            if (await _dbContext.Countries.AnyAsync(c => c.Name == name && c.Id != currentId))
            {
                throw new ValidationException(new[]
                {
                    new ValidationFailure(nameof(CountryInsertRequest.Name), $"Country '{name}' already exists.")
                });
            }
        }
    }
}
