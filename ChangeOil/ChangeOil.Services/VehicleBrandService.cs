using ChangeOil.Model.Exceptions;
using ChangeOil.Model.Requests;
using ChangeOil.Model.Responses;
using ChangeOil.Model.SearchObjects;
using ChangeOil.Services.Database;
using ChangeOil.Services.Resources;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;

namespace ChangeOil.Services
{
    public class VehicleBrandService
        : BaseCRUDService<VehicleBrand, VehicleBrandResponse, VehicleBrandSearch, VehicleBrandInsertRequest, VehicleBrandUpdateRequest>, IVehicleBrandService
    {
        public VehicleBrandService(
            ChangeOilDbContext dbContext,
            MapsterMapper.IMapper mapper,
            IValidator<VehicleBrandInsertRequest> insertValidator,
            IValidator<VehicleBrandUpdateRequest> updateValidator)
            : base(dbContext, mapper, insertValidator, updateValidator)
        {
        }

        protected override IEnumerable<VehicleBrand> ApplyFilters(IEnumerable<VehicleBrand> query, VehicleBrandSearch? search)
        {
            if (!string.IsNullOrWhiteSpace(search?.Name))
            {
                query = query.Where(x => x.Name.Contains(search.Name.Trim(), StringComparison.OrdinalIgnoreCase));
            }

            return query.OrderBy(x => x.Name);
        }

        protected override async Task BeforeInsertAsync(VehicleBrandInsertRequest request)
        {
            request.Name = request.Name.Trim();
            await EnsureNameIsUniqueAsync(request.Name, null);
        }

        protected override async Task BeforeUpdateAsync(VehicleBrandUpdateRequest request, VehicleBrand entity)
        {
            request.Name = request.Name.Trim();
            await EnsureNameIsUniqueAsync(request.Name, entity.Id);
        }

        protected override async Task BeforeDeleteAsync(VehicleBrand entity)
        {
            if (await _dbContext.Vehicles.AnyAsync(v => v.VehicleBrandId == entity.Id)
                || await _dbContext.ReplacementVehicles.AnyAsync(v => v.VehicleBrandId == entity.Id))
            {
                throw new ClientException(Messages.VehicleBrandInUse(entity.Name));
            }
        }

        private async Task EnsureNameIsUniqueAsync(string name, int? currentId)
        {
            if (await _dbContext.VehicleBrands.AnyAsync(x => x.Name == name && x.Id != currentId))
            {
                throw new ValidationException(new[]
                {
                    new ValidationFailure(nameof(VehicleBrandInsertRequest.Name), Messages.VehicleBrandAlreadyExists(name))
                });
            }
        }
    }
}
