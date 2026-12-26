using ChangeOil.Model.Exceptions;
using ChangeOil.Model.Requests;
using ChangeOil.Model.Responses;
using ChangeOil.Model.SearchObjects;
using ChangeOil.Services.Database;
using ChangeOil.Services.Localization;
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
                var name = search.Name.Trim();
                query = query.Where(c => c.NameEn.Contains(name, StringComparison.OrdinalIgnoreCase)
                                      || c.NameBs.Contains(name, StringComparison.OrdinalIgnoreCase));
            }

            return query.OrderBy(c => LocalizedText.Pick(c.NameEn, c.NameBs));
        }

        protected override async Task BeforeInsertAsync(CountryInsertRequest request)
        {
            request.NameEn = request.NameEn.Trim();
            request.NameBs = request.NameBs.Trim();
            await EnsureNamesAreUniqueAsync(request.NameEn, request.NameBs, null);
        }

        protected override async Task BeforeUpdateAsync(CountryUpdateRequest request, Country entity)
        {
            request.NameEn = request.NameEn.Trim();
            request.NameBs = request.NameBs.Trim();
            await EnsureNamesAreUniqueAsync(request.NameEn, request.NameBs, entity.Id);
        }

        protected override async Task BeforeDeleteAsync(Country entity)
        {
            if (await _dbContext.Cities.AnyAsync(c => c.CountryId == entity.Id))
            {
                throw new ClientException(
                    $"Country '{LocalizedText.Pick(entity.NameEn, entity.NameBs)}' cannot be deleted because it still has cities. Delete or move those cities first.");
            }
        }

        private async Task EnsureNamesAreUniqueAsync(string nameEn, string nameBs, int? currentId)
        {
            var failures = new List<ValidationFailure>();

            if (await _dbContext.Countries.AnyAsync(c => c.NameEn == nameEn && c.Id != currentId))
            {
                failures.Add(new ValidationFailure(nameof(CountryInsertRequest.NameEn), $"Country '{nameEn}' already exists."));
            }

            if (await _dbContext.Countries.AnyAsync(c => c.NameBs == nameBs && c.Id != currentId))
            {
                failures.Add(new ValidationFailure(nameof(CountryInsertRequest.NameBs), $"Country '{nameBs}' already exists."));
            }

            if (failures.Count > 0)
            {
                throw new ValidationException(failures);
            }
        }
    }
}
