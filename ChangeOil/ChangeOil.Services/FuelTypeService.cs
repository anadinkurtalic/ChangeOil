using ChangeOil.Model.Requests;
using ChangeOil.Model.Responses;
using ChangeOil.Model.SearchObjects;
using ChangeOil.Services.Database;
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
                query = query.Where(x => x.Name.Contains(search.Name.Trim(), StringComparison.OrdinalIgnoreCase));
            }

            return query.OrderBy(x => x.Name);
        }

        protected override async Task BeforeInsertAsync(FuelTypeInsertRequest request)
        {
            request.Name = request.Name.Trim();
            await EnsureNameIsUniqueAsync(request.Name, null);
        }

        protected override async Task BeforeUpdateAsync(FuelTypeUpdateRequest request, FuelType entity)
        {
            request.Name = request.Name.Trim();
            await EnsureNameIsUniqueAsync(request.Name, entity.Id);
        }

        private async Task EnsureNameIsUniqueAsync(string name, int? currentId)
        {
            if (await _dbContext.FuelTypes.AnyAsync(x => x.Name == name && x.Id != currentId))
            {
                throw new ValidationException(new[]
                {
                    new ValidationFailure(nameof(FuelTypeInsertRequest.Name), $"Fuel type '{name}' already exists.")
                });
            }
        }
    }
}
