using ChangeOil.Model.Enums;
using ChangeOil.Model.Requests;
using ChangeOil.Model.Responses;
using ChangeOil.Model.SearchObjects;

namespace ChangeOil.Services
{
    public interface IAppointmentService : IBaseCRUDService<AppointmentResponse, AppointmentSearch, AppointmentInsertRequest, AppointmentUpdateRequest>
    {
        /// <summary>Moves the appointment to Approved or Cancelled, if that step is allowed (Completed is set by opening a repair).</summary>
        Task<AppointmentResponse> ChangeStatusAsync(int id, AppointmentStatus status);

        /// <summary>Days of a month in the booking calendar (green or red).</summary>
        Task<List<AppointmentDayResponse>> GetAvailableDaysAsync(int workshopId, int year, int month);

        /// <summary>One-hour slots of a day within the working hours of the workshop (green or red).</summary>
        Task<List<AppointmentSlotResponse>> GetAvailableSlotsAsync(int workshopId, DateOnly date);
    }
}
