using ChangeOil.Model.Exceptions;
using ChangeOil.Model.Requests;
using ChangeOil.Model.Responses;
using ChangeOil.Model.SearchObjects;
using ChangeOil.Services.Database;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;

namespace ChangeOil.Services
{
    public class TagService
        : BaseCRUDService<Tag, TagResponse, TagSearch, TagInsertRequest, TagUpdateRequest>, ITagService
    {
        public TagService(
            ChangeOilDbContext dbContext,
            MapsterMapper.IMapper mapper,
            IValidator<TagInsertRequest> insertValidator,
            IValidator<TagUpdateRequest> updateValidator)
            : base(dbContext, mapper, insertValidator, updateValidator)
        {
        }

        protected override IEnumerable<Tag> ApplyFilters(IEnumerable<Tag> query, TagSearch? search)
        {
            if (!string.IsNullOrWhiteSpace(search?.Name))
            {
                query = query.Where(x => x.Name.Contains(search.Name.Trim(), StringComparison.OrdinalIgnoreCase));
            }

            return query.OrderBy(x => x.Name);
        }

        protected override async Task BeforeInsertAsync(TagInsertRequest request)
        {
            request.Name = request.Name.Trim();
            await EnsureNameIsUniqueAsync(request.Name, null);
        }

        protected override async Task BeforeUpdateAsync(TagUpdateRequest request, Tag entity)
        {
            request.Name = request.Name.Trim();
            await EnsureNameIsUniqueAsync(request.Name, entity.Id);
        }

        protected override async Task BeforeDeleteAsync(Tag entity)
        {
            if (await _dbContext.WorkshopTags.AnyAsync(wt => wt.TagId == entity.Id))
            {
                throw new ClientException($"Tag '{entity.Name}' cannot be deleted because workshops use it.");
            }
        }

        private async Task EnsureNameIsUniqueAsync(string name, int? currentId)
        {
            if (await _dbContext.Tags.AnyAsync(x => x.Name == name && x.Id != currentId))
            {
                throw new ValidationException(new[]
                {
                    new ValidationFailure(nameof(TagInsertRequest.Name), $"Tag '{name}' already exists.")
                });
            }
        }
    }
}
