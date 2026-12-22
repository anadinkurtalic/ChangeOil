using ChangeOil.Model.Responses;
using ChangeOil.Model.SearchObjects;
using ChangeOil.Services.Database;
using Microsoft.EntityFrameworkCore;

namespace ChangeOil.Services
{
    /// <summary>
    /// Workshops are entered through seed data; the API only lists and shows them (e.g. for the map and search in the mobile app).
    /// Inactive workshops are never returned.
    /// </summary>
    public class WorkshopService : BaseReadService<Workshop, WorkshopResponse, WorkshopSearch>, IWorkshopService
    {
        public WorkshopService(MapsterMapper.IMapper mapper, ChangeOilDbContext dbContext) : base(mapper, dbContext)
        {
        }

        protected override Task<IQueryable<Workshop>> IncludeRelatedEntitiesAsync(WorkshopSearch? search, IQueryable<Workshop> query)
        {
            return Task.FromResult<IQueryable<Workshop>>(query
                .Where(w => w.IsActive)
                .Include(w => w.City)
                .Include(w => w.WorkshopTags).ThenInclude(wt => wt.Tag));
        }

        protected override IEnumerable<Workshop> ApplyFilters(IEnumerable<Workshop> query, WorkshopSearch? search)
        {
            if (!string.IsNullOrWhiteSpace(search?.Name))
            {
                query = query.Where(w => w.Name.Contains(search.Name.Trim(), StringComparison.OrdinalIgnoreCase));
            }

            if (search?.CityId.HasValue == true)
            {
                query = query.Where(w => w.CityId == search.CityId.Value);
            }

            if (search?.TagId.HasValue == true)
            {
                query = query.Where(w => w.WorkshopTags.Any(wt => wt.TagId == search.TagId.Value));
            }

            return query.OrderBy(w => w.Name);
        }
    }
}
