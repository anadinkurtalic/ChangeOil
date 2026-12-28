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
    /// <summary>The price list of parts of the signed-in employee's workshop.</summary>
    public class PartService
        : BaseCRUDService<Part, PartResponse, PartSearch, PartInsertRequest, PartUpdateRequest>,
          IPartService
    {
        private readonly IAuthenticatedUserAccessor _currentUser;

        // Workshop of the employee, read in BeforeInsertAsync and given to the new part.
        private int? _workshopId;

        public PartService(
            ChangeOilDbContext dbContext,
            MapsterMapper.IMapper mapper,
            IValidator<PartInsertRequest> insertValidator,
            IValidator<PartUpdateRequest> updateValidator,
            IAuthenticatedUserAccessor currentUser)
            : base(dbContext, mapper, insertValidator, updateValidator)
        {
            _currentUser = currentUser;
        }

        protected override async Task<IQueryable<Part>> IncludeRelatedEntitiesAsync(PartSearch? search, IQueryable<Part> query)
        {
            var workshopId = await _dbContext.GetCurrentWorkshopIdAsync(_currentUser);
            return query.Where(p => p.WorkshopId == workshopId);
        }

        protected override IEnumerable<Part> ApplyFilters(IEnumerable<Part> query, PartSearch? search)
        {
            if (!string.IsNullOrWhiteSpace(search?.Text))
            {
                var text = search.Text.Trim();
                query = query.Where(p => p.Name.Contains(text, StringComparison.OrdinalIgnoreCase)
                                      || (p.PartNumber != null && p.PartNumber.Contains(text, StringComparison.OrdinalIgnoreCase)));
            }

            return query.OrderBy(p => p.Name);
        }

        protected override async Task BeforeInsertAsync(PartInsertRequest request)
        {
            request.Name = request.Name.Trim();
            request.PartNumber = string.IsNullOrWhiteSpace(request.PartNumber) ? null : request.PartNumber.Trim();
            await EnsureNameIsUniqueAsync(request.Name, null);
            _workshopId = await _dbContext.GetCurrentWorkshopIdAsync(_currentUser);
        }

        protected override Part MapInsertRequestToEntity(PartInsertRequest request)
        {
            var part = base.MapInsertRequestToEntity(request);
            part.WorkshopId = _workshopId ?? throw new UnauthorizedAccessException();
            return part;
        }

        protected override async Task BeforeUpdateAsync(PartUpdateRequest request, Part entity)
        {
            await EnsureCurrentWorkshopOwnsAsync(entity);
            request.Name = request.Name.Trim();
            request.PartNumber = string.IsNullOrWhiteSpace(request.PartNumber) ? null : request.PartNumber.Trim();
            await EnsureNameIsUniqueAsync(request.Name, entity.Id);
        }

        protected override async Task BeforeDeleteAsync(Part entity)
        {
            await EnsureCurrentWorkshopOwnsAsync(entity);
            if (await _dbContext.RepairParts.AnyAsync(rp => rp.PartId == entity.Id))
            {
                throw new ClientException(Messages.PartInUse(entity.Name));
            }
        }

        /// <summary>A part of another workshop is reported as not found.</summary>
        private async Task EnsureCurrentWorkshopOwnsAsync(Part entity)
        {
            if (entity.WorkshopId != await _dbContext.GetCurrentWorkshopIdAsync(_currentUser))
            {
                throw new KeyNotFoundException(Messages.RecordNotFound(entity.Id));
            }
        }

        private async Task EnsureNameIsUniqueAsync(string name, int? currentId)
        {
            var workshopId = await _dbContext.GetCurrentWorkshopIdAsync(_currentUser);
            if (await _dbContext.Parts.AnyAsync(p => p.WorkshopId == workshopId && p.Name == name && p.Id != currentId))
            {
                throw new ValidationException(new[]
                {
                    new ValidationFailure(nameof(PartInsertRequest.Name), Messages.PartAlreadyExists(name))
                });
            }
        }
    }
}
