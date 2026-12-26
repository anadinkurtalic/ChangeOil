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
                var name = search.Name.Trim();
                query = query.Where(x => x.NameEn.Contains(name, StringComparison.OrdinalIgnoreCase)
                                      || x.NameBs.Contains(name, StringComparison.OrdinalIgnoreCase));
            }

            return query.OrderBy(x => LocalizedText.Pick(x.NameEn, x.NameBs));
        }

        protected override async Task BeforeInsertAsync(TagInsertRequest request)
        {
            request.NameEn = request.NameEn.Trim();
            request.NameBs = request.NameBs.Trim();
            await EnsureNamesAreUniqueAsync(request.NameEn, request.NameBs, null);
        }

        protected override async Task BeforeUpdateAsync(TagUpdateRequest request, Tag entity)
        {
            request.NameEn = request.NameEn.Trim();
            request.NameBs = request.NameBs.Trim();
            await EnsureNamesAreUniqueAsync(request.NameEn, request.NameBs, entity.Id);
        }

        protected override async Task BeforeDeleteAsync(Tag entity)
        {
            if (await _dbContext.WorkshopTags.AnyAsync(wt => wt.TagId == entity.Id))
            {
                throw new ClientException(Messages.TagInUse(LocalizedText.Pick(entity.NameEn, entity.NameBs)));
            }
        }

        private async Task EnsureNamesAreUniqueAsync(string nameEn, string nameBs, int? currentId)
        {
            var failures = new List<ValidationFailure>();

            if (await _dbContext.Tags.AnyAsync(x => x.NameEn == nameEn && x.Id != currentId))
            {
                failures.Add(new ValidationFailure(nameof(TagInsertRequest.NameEn), Messages.TagAlreadyExists(nameEn)));
            }

            if (await _dbContext.Tags.AnyAsync(x => x.NameBs == nameBs && x.Id != currentId))
            {
                failures.Add(new ValidationFailure(nameof(TagInsertRequest.NameBs), Messages.TagAlreadyExists(nameBs)));
            }

            if (failures.Count > 0)
            {
                throw new ValidationException(failures);
            }
        }
    }
}
