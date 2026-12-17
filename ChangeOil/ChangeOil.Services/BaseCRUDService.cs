using ChangeOil.Model.SearchObjects;
using ChangeOil.Services.Database;
using FluentValidation;

namespace ChangeOil.Services
{
    /// <summary>
    /// Shared logic for insert, update and delete. Validation runs before every data change.
    /// </summary>
    public abstract class BaseCRUDService<TEntity, TResponse, TSearch, TInsertRequest, TUpdateRequest>
        : BaseReadService<TEntity, TResponse, TSearch>
        where TEntity : class
        where TSearch : BaseSearchObject
    {
        protected readonly IValidator<TInsertRequest> _insertValidator;
        protected readonly IValidator<TUpdateRequest> _updateValidator;

        protected BaseCRUDService(
            ChangeOilDbContext dbContext,
            MapsterMapper.IMapper mapper,
            IValidator<TInsertRequest> insertValidator,
            IValidator<TUpdateRequest> updateValidator) : base(mapper, dbContext)
        {
            _insertValidator = insertValidator;
            _updateValidator = updateValidator;
        }

        /// <summary>
        /// Maps an insert request to an entity. Override when extra logic is needed (e.g. password hashing).
        /// </summary>
        protected virtual TEntity MapInsertRequestToEntity(TInsertRequest request)
        {
            return _mapper.Map<TEntity>(request ?? throw new ArgumentNullException(nameof(request)));
        }

        /// <summary>
        /// Maps an update request onto an existing entity.
        /// </summary>
        protected virtual void MapUpdateRequestToEntity(TUpdateRequest request, TEntity entity)
        {
            _mapper.Map(request, entity);
        }

        /// <summary>
        /// Runs after validation and before the entity is inserted. Override for business rules (e.g. unique names).
        /// </summary>
        protected virtual Task BeforeInsertAsync(TInsertRequest request)
        {
            return Task.CompletedTask;
        }

        /// <summary>
        /// Runs after validation and before the request is mapped onto the existing entity.
        /// </summary>
        protected virtual Task BeforeUpdateAsync(TUpdateRequest request, TEntity entity)
        {
            return Task.CompletedTask;
        }

        /// <summary>
        /// Runs before the entity is deleted. Override to block deleting records that are still in use.
        /// </summary>
        protected virtual Task BeforeDeleteAsync(TEntity entity)
        {
            return Task.CompletedTask;
        }

        public virtual async Task<TResponse> InsertAsync(TInsertRequest request)
        {
            await _insertValidator.ValidateAndThrowAsync(request);
            await BeforeInsertAsync(request);

            var entity = MapInsertRequestToEntity(request);

            var createdAtProperty = entity.GetType().GetProperty("CreatedAt");
            if (createdAtProperty?.CanWrite == true)
            {
                createdAtProperty.SetValue(entity, DateTime.UtcNow);
            }

            _dbContext.Set<TEntity>().Add(entity);
            await _dbContext.SaveChangesAsync();

            // Reload through GetByIdAsync so related data (e.g. the country of a city) is part of the response.
            return await GetByIdAsync((int)_dbContext.Entry(entity).Property("Id").CurrentValue!);
        }

        public virtual async Task<TResponse> UpdateAsync(int id, TUpdateRequest request)
        {
            await _updateValidator.ValidateAndThrowAsync(request);

            var entity = await _dbContext.Set<TEntity>().FindAsync(id);
            if (entity == null)
            {
                throw new KeyNotFoundException($"{typeof(TEntity).Name} with Id {id} was not found.");
            }

            await BeforeUpdateAsync(request, entity);
            MapUpdateRequestToEntity(request, entity);

            var updatedAtProperty = entity.GetType().GetProperty("UpdatedAt");
            if (updatedAtProperty?.CanWrite == true)
            {
                updatedAtProperty.SetValue(entity, DateTime.UtcNow);
            }

            await _dbContext.SaveChangesAsync();

            return await GetByIdAsync(id);
        }

        public virtual async Task DeleteAsync(int id)
        {
            var entity = await _dbContext.Set<TEntity>().FindAsync(id);
            if (entity == null)
            {
                throw new KeyNotFoundException($"{typeof(TEntity).Name} with Id {id} was not found.");
            }

            await BeforeDeleteAsync(entity);
            _dbContext.Set<TEntity>().Remove(entity);
            await _dbContext.SaveChangesAsync();
        }
    }
}
