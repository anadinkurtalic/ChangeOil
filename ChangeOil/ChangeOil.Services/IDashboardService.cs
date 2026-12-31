using ChangeOil.Model.Responses;

namespace ChangeOil.Services
{
    public interface IDashboardService
    {
        /// <summary>The numbers of the signed-in employee's workshop.</summary>
        Task<DashboardResponse> GetAsync();
    }
}
