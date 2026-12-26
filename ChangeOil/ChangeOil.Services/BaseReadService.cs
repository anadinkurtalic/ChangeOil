using ChangeOil.Model.Responses;
using ChangeOil.Model.SearchObjects;
using ChangeOil.Services.Database;
using ChangeOil.Services.Resources;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace ChangeOil.Services
{
    /// <summary>
    /// Shared read logic (list with search, paging and sorting, and get by Id).
    /// Concrete services only implement filtering (<see cref="ApplyFilters"/>).
    /// </summary>
    public abstract class BaseReadService<TEntity, TResponse, TSearch> : IBaseReadService<TResponse, TSearch>
        where TEntity : class
        where TSearch : BaseSearchObject
    {
        protected readonly MapsterMapper.IMapper _mapper;
        protected readonly ChangeOilDbContext _dbContext;

        protected BaseReadService(MapsterMapper.IMapper mapper, ChangeOilDbContext dbContext)
        {
            _mapper = mapper;
            _dbContext = dbContext;
        }

        /// <summary>
        /// Applies the search parameters to the query. Each concrete service defines its own filters.
        /// </summary>
        protected abstract IEnumerable<TEntity> ApplyFilters(IEnumerable<TEntity> query, TSearch? search);

        public virtual async Task<PageResult<TResponse>> GetAllAsync(TSearch? search = null)
        {
            IEnumerable<TEntity> query = _dbContext.Set<TEntity>();

            query = await IncludeRelatedEntitiesAsync(search, query.AsQueryable());
            query = ApplyFilters(query, search);

            int? totalCount = null;

            if (search?.IncludeTotalCount ?? false)
            {
                totalCount = query.Count();
            }

            if (!string.IsNullOrWhiteSpace(search?.SortBy))
            {
                query = query.AsQueryable().OrderBy(search.SortBy);
            }

            if (search?.Page.HasValue == true && search.PageSize.HasValue)
            {
                query = query.Skip((search.Page.Value - 1) * search.PageSize.Value);
            }

            if (search?.PageSize.HasValue == true)
            {
                query = query.Take(search.PageSize.Value);
            }

            var items = query.Select(item => _mapper.Map<TResponse>(item)).ToList();

            return new PageResult<TResponse>
            {
                Items = items,
                TotalCount = totalCount
            };
        }

        /// <summary>
        /// Override in derived services when related entities need to be loaded (Include).
        /// </summary>
        protected virtual Task<IQueryable<TEntity>> IncludeRelatedEntitiesAsync(TSearch? search, IQueryable<TEntity> query)
        {
            return Task.FromResult(query);
        }

        public virtual async Task<TResponse> GetByIdAsync(int id)
        {
            var query = await IncludeRelatedEntitiesAsync(null, _dbContext.Set<TEntity>());
            var entity = await query.FirstOrDefaultAsync(e => EF.Property<int>(e, "Id") == id);
            if (entity == null)
            {
                throw new KeyNotFoundException(Messages.RecordNotFound(id));
            }

            return _mapper.Map<TResponse>(entity);
        }
    }
}
