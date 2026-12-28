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
                var name = search.Name.Trim();
                query = query.Where(x => x.NameEn.Contains(name, StringComparison.OrdinalIgnoreCase)
                                      || x.NameBs.Contains(name, StringComparison.OrdinalIgnoreCase));
            }

            return query.OrderBy(x => LocalizedText.Pick(x.NameEn, x.NameBs));
        }

        protected override async Task BeforeInsertAsync(ServiceCategoryInsertRequest request)
        {
            request.NameEn = request.NameEn.Trim();
            request.NameBs = request.NameBs.Trim();
            await EnsureNamesAreUniqueAsync(request.NameEn, request.NameBs, null);
        }

        protected override async Task BeforeUpdateAsync(ServiceCategoryUpdateRequest request, ServiceCategory entity)
        {
            request.NameEn = request.NameEn.Trim();
            request.NameBs = request.NameBs.Trim();
            await EnsureNamesAreUniqueAsync(request.NameEn, request.NameBs, entity.Id);
        }

        protected override async Task BeforeDeleteAsync(ServiceCategory entity)
        {
            if (await _dbContext.WorkshopServiceCategories.AnyAsync(ws => ws.ServiceCategoryId == entity.Id)
                || await _dbContext.Appointments.AnyAsync(a => a.ServiceCategoryId == entity.Id))
            {
                throw new ClientException(Messages.ServiceCategoryInUse(LocalizedText.Pick(entity.NameEn, entity.NameBs)));
            }
        }

        private async Task EnsureNamesAreUniqueAsync(string nameEn, string nameBs, int? currentId)
        {
            var failures = new List<ValidationFailure>();

            if (await _dbContext.ServiceCategories.AnyAsync(x => x.NameEn == nameEn && x.Id != currentId))
            {
                failures.Add(new ValidationFailure(nameof(ServiceCategoryInsertRequest.NameEn), Messages.ServiceCategoryAlreadyExists(nameEn)));
            }

            if (await _dbContext.ServiceCategories.AnyAsync(x => x.NameBs == nameBs && x.Id != currentId))
            {
                failures.Add(new ValidationFailure(nameof(ServiceCategoryInsertRequest.NameBs), Messages.ServiceCategoryAlreadyExists(nameBs)));
            }

            if (failures.Count > 0)
            {
                throw new ValidationException(failures);
            }
        }
    }
}
