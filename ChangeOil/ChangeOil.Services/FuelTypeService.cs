using ChangeOil.Model.Exceptions;
using ChangeOil.Model.Requests;
using ChangeOil.Model.Responses;
using ChangeOil.Model.SearchObjects;
using ChangeOil.Services.Database;
using ChangeOil.Services.Localization;
using ChangeOil.Services.Resources;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;

namespace ChangeOil.Services
{
    public class FuelTypeService
        : BaseCRUDService<FuelType, FuelTypeResponse, FuelTypeSearch, FuelTypeInsertRequest, FuelTypeUpdateRequest>, IFuelTypeService
    {
        public FuelTypeService(
            ChangeOilDbContext dbContext,
            MapsterMapper.IMapper mapper,
            IValidator<FuelTypeInsertRequest> insertValidator,
            IValidator<FuelTypeUpdateRequest> updateValidator)
            : base(dbContext, mapper, insertValidator, updateValidator)
        {
        }

        protected override IEnumerable<FuelType> ApplyFilters(IEnumerable<FuelType> query, FuelTypeSearch? search)
        {
            if (!string.IsNullOrWhiteSpace(search?.Name))
            {
                var name = search.Name.Trim();
                query = query.Where(x => x.NameEn.Contains(name, StringComparison.OrdinalIgnoreCase)
                                      || x.NameBs.Contains(name, StringComparison.OrdinalIgnoreCase));
            }

            return query.OrderBy(x => LocalizedText.Pick(x.NameEn, x.NameBs));
        }

        protected override async Task BeforeInsertAsync(FuelTypeInsertRequest request)
        {
            request.NameEn = request.NameEn.Trim();
            request.NameBs = request.NameBs.Trim();
            await EnsureNamesAreUniqueAsync(request.NameEn, request.NameBs, null);
        }

        protected override async Task BeforeUpdateAsync(FuelTypeUpdateRequest request, FuelType entity)
        {
            request.NameEn = request.NameEn.Trim();
            request.NameBs = request.NameBs.Trim();
            await EnsureNamesAreUniqueAsync(request.NameEn, request.NameBs, entity.Id);
        }

        protected override async Task BeforeDeleteAsync(FuelType entity)
        {
            if (await _dbContext.Vehicles.AnyAsync(v => v.FuelTypeId == entity.Id)
                || await _dbContext.ReplacementVehicles.AnyAsync(v => v.FuelTypeId == entity.Id))
            {
                throw new ClientException(Messages.FuelTypeInUse(LocalizedText.Pick(entity.NameEn, entity.NameBs)));
            }
        }

        private async Task EnsureNamesAreUniqueAsync(string nameEn, string nameBs, int? currentId)
        {
            var failures = new List<ValidationFailure>();

            if (await _dbContext.FuelTypes.AnyAsync(x => x.NameEn == nameEn && x.Id != currentId))
            {
                failures.Add(new ValidationFailure(nameof(FuelTypeInsertRequest.NameEn), Messages.FuelTypeAlreadyExists(nameEn)));
            }

            if (await _dbContext.FuelTypes.AnyAsync(x => x.NameBs == nameBs && x.Id != currentId))
            {
                failures.Add(new ValidationFailure(nameof(FuelTypeInsertRequest.NameBs), Messages.FuelTypeAlreadyExists(nameBs)));
            }

            if (failures.Count > 0)
            {
                throw new ValidationException(failures);
            }
        }
    }
}
