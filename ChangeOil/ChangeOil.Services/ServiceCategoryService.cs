using ChangeOil.Model.Requests;
using ChangeOil.Model.Responses;
using ChangeOil.Model.SearchObjects;
using ChangeOil.Services.Database;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;

namespace ChangeOil.Services
{
    public class ServiceCategoryService
        : BaseCRUDService<ServiceCategory, ServiceCategoryResponse, ServiceCategorySearch, ServiceCategoryInsertRequest, ServiceCategoryUpdateRequest>, IServiceCategoryService
    {
        public ServiceCategoryService(
            ChangeOilDbContext dbContext,
            MapsterMapper.IMapper mapper,
            IValidator<ServiceCategoryInsertRequest> insertValidator,
            IValidator<ServiceCategoryUpdateRequest> updateValidator)
            : base(dbContext, mapper, insertValidator, updateValidator)
        {
        }

        protected override IEnumerable<ServiceCategory> ApplyFilters(IEnumerable<ServiceCategory> query, ServiceCategorySearch? search)
        {
            if (!string.IsNullOrWhiteSpace(search?.Name))
            {
                query = query.Where(x => x.Name.Contains(search.Name.Trim(), StringComparison.OrdinalIgnoreCase));
            }

            return query.OrderBy(x => x.Name);
        }

        protected override async Task BeforeInsertAsync(ServiceCategoryInsertRequest request)
        {
            request.Name = request.Name.Trim();
            await EnsureNameIsUniqueAsync(request.Name, null);
        }

        protected override async Task BeforeUpdateAsync(ServiceCategoryUpdateRequest request, ServiceCategory entity)
        {
            request.Name = request.Name.Trim();
            await EnsureNameIsUniqueAsync(request.Name, entity.Id);
        }

        private async Task EnsureNameIsUniqueAsync(string name, int? currentId)
        {
            if (await _dbContext.ServiceCategories.AnyAsync(x => x.Name == name && x.Id != currentId))
            {
                throw new ValidationException(new[]
                {
                    new ValidationFailure(nameof(ServiceCategoryInsertRequest.Name), $"Service category '{name}' already exists.")
                });
            }
        }
    }
}
