using ChangeOil.Model.Requests;
using ChangeOil.Model.Responses;
using ChangeOil.Model.SearchObjects;

namespace ChangeOil.Services
{
    public interface IVehicleBrandService : IBaseCRUDService<VehicleBrandResponse, VehicleBrandSearch, VehicleBrandInsertRequest, VehicleBrandUpdateRequest>
    {
    }
}
