using ChangeOil.Model.Responses;
using ChangeOil.Model.SearchObjects;
using ChangeOil.Services.Database;

namespace ChangeOil.Services
{
    /// <summary>Recent activities of the signed-in employee's workshop, newest first. Activities are added by the other services.</summary>
    public class ActivityService : BaseReadService<Activity, ActivityResponse, ActivitySearch>, IActivityService
    {
        private readonly IAuthenticatedUserAccessor _currentUser;

        public ActivityService(ChangeOilDbContext dbContext, MapsterMapper.IMapper mapper, IAuthenticatedUserAccessor currentUser)
            : base(mapper, dbContext)
        {
            _currentUser = currentUser;
        }

        protected override async Task<IQueryable<Activity>> IncludeRelatedEntitiesAsync(ActivitySearch? search, IQueryable<Activity> query)
        {
            var workshopId = await _dbContext.GetCurrentWorkshopIdAsync(_currentUser);
            return query.Where(a => a.WorkshopId == workshopId);
        }

        protected override IEnumerable<Activity> ApplyFilters(IEnumerable<Activity> query, ActivitySearch? search)
        {
            if (search?.Type.HasValue == true)
            {
                query = query.Where(a => a.Type == search.Type.Value);
            }

            return query.OrderByDescending(a => a.CreatedAt);
        }
    }
}
