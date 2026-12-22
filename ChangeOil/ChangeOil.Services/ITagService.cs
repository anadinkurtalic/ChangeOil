using ChangeOil.Model.Requests;
using ChangeOil.Model.Responses;
using ChangeOil.Model.SearchObjects;

namespace ChangeOil.Services
{
    public interface ITagService : IBaseCRUDService<TagResponse, TagSearch, TagInsertRequest, TagUpdateRequest>
    {
    }
}
