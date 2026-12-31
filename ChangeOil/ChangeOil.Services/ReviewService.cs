using ChangeOil.Model.Access;
using ChangeOil.Model.Enums;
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
    /// <summary>
    /// Reviews. A client reviews their own finished repairs and reads the reviews of active workshops;
    /// a workshop employee reads the reviews of their workshop.
    /// </summary>
    public class ReviewService
        : BaseCRUDService<Review, ReviewResponse, ReviewSearch, ReviewInsertRequest, ReviewUpdateRequest>,
          IReviewService
    {
        private readonly IAuthenticatedUserAccessor _currentUser;

        // The repair checked in BeforeInsertAsync; its workshop is copied to the review.
        private Repair? _repair;

        public ReviewService(
            ChangeOilDbContext dbContext,
            MapsterMapper.IMapper mapper,
            IValidator<ReviewInsertRequest> insertValidator,
            IValidator<ReviewUpdateRequest> updateValidator,
            IAuthenticatedUserAccessor currentUser)
            : base(dbContext, mapper, insertValidator, updateValidator)
        {
            _currentUser = currentUser;
        }

        private bool IsClient => _currentUser.IsInRole(RoleNames.Client);

        protected override async Task<IQueryable<Review>> IncludeRelatedEntitiesAsync(ReviewSearch? search, IQueryable<Review> query)
        {
            if (IsClient)
            {
                query = query.Where(r => r.Workshop.IsActive);
                if (search?.WorkshopId.HasValue == true)
                {
                    query = query.Where(r => r.WorkshopId == search.WorkshopId.Value);
                }
            }
            else
            {
                var workshopId = await _dbContext.GetCurrentWorkshopIdAsync(_currentUser);
                query = query.Where(r => r.WorkshopId == workshopId);
            }

            return query
                .Include(r => r.Workshop)
                .Include(r => r.Client)
                .Include(r => r.Repair).ThenInclude(rp => rp.Appointment).ThenInclude(a => a.ServiceCategory);
        }

        protected override IEnumerable<Review> ApplyFilters(IEnumerable<Review> query, ReviewSearch? search)
        {
            if (search?.Rating.HasValue == true)
            {
                query = query.Where(r => r.Rating == search.Rating.Value);
            }

            if (!string.IsNullOrWhiteSpace(search?.Text))
            {
                var text = search.Text.Trim();
                query = query.Where(r => (r.Comment != null && r.Comment.Contains(text, StringComparison.OrdinalIgnoreCase))
                                      || $"{r.Client.FirstName} {r.Client.LastName}".Contains(text, StringComparison.OrdinalIgnoreCase));
            }

            return query.OrderByDescending(r => r.CreatedAt);
        }

        protected override async Task BeforeInsertAsync(ReviewInsertRequest request)
        {
            request.Comment = TrimToNull(request.Comment);

            var userId = _currentUser.GetUserId();
            _repair = await _dbContext.Repairs
                .Include(r => r.Appointment)
                .FirstOrDefaultAsync(r => r.Id == request.RepairId && r.Appointment.ClientId == userId)
                ?? throw Failure(nameof(request.RepairId), Messages.SelectedRepairNotFound);

            if (_repair.Status != RepairStatus.Finished)
            {
                throw Failure(nameof(request.RepairId), Messages.ReviewOnlyForFinishedRepair);
            }

            if (await _dbContext.Reviews.AnyAsync(r => r.RepairId == request.RepairId))
            {
                throw Failure(nameof(request.RepairId), Messages.RepairAlreadyReviewed);
            }
        }

        protected override Review MapInsertRequestToEntity(ReviewInsertRequest request)
        {
            var review = base.MapInsertRequestToEntity(request);
            review.WorkshopId = _repair!.Appointment.WorkshopId;
            review.ClientId = _repair.Appointment.ClientId!.Value;

            var client = _dbContext.Users.Where(u => u.Id == review.ClientId).Select(u => new { u.FirstName, u.LastName }).First();
            _dbContext.Activities.Add(new Activity
            {
                WorkshopId = review.WorkshopId,
                Type = ActivityType.ReviewAdded,
                ClientName = client.FirstName + " " + (client.LastName.Length > 0 ? client.LastName[..1] + "." : string.Empty),
                Rating = request.Rating
            });
            return review;
        }

        protected override Task BeforeUpdateAsync(ReviewUpdateRequest request, Review entity)
        {
            EnsureOwnedByCurrentUser(entity);
            request.Comment = TrimToNull(request.Comment);
            return Task.CompletedTask;
        }

        protected override Task BeforeDeleteAsync(Review entity)
        {
            EnsureOwnedByCurrentUser(entity);
            return Task.CompletedTask;
        }

        /// <summary>A review of another client is reported as not found.</summary>
        private void EnsureOwnedByCurrentUser(Review entity)
        {
            if (entity.ClientId != _currentUser.GetUserId())
            {
                throw new KeyNotFoundException(Messages.RecordNotFound(entity.Id));
            }
        }

        private static ValidationException Failure(string field, string message)
        {
            return new ValidationException(new[] { new ValidationFailure(field, message) });
        }

        private static string? TrimToNull(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }
    }
}
