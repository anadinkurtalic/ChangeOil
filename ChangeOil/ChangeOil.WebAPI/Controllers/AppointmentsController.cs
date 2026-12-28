using ChangeOil.Model.Access;
using ChangeOil.Model.Enums;
using ChangeOil.Model.Requests;
using ChangeOil.Model.Responses;
using ChangeOil.Model.SearchObjects;
using ChangeOil.Services;
using ChangeOil.WebAPI.Filters;
using Microsoft.AspNetCore.Mvc;

namespace ChangeOil.WebAPI.Controllers;

/// <summary>
/// Clients book and cancel their appointments (mobile app); workshop employees manage the appointments of their
/// workshop (desktop app). Appointments are never deleted, only cancelled.
/// </summary>
[ApiController]
[Route("[controller]")]
[Authorization(RoleNames.Client, RoleNames.Workshop)]
public class AppointmentsController
    : BaseCRUDController<AppointmentResponse, AppointmentSearch, AppointmentInsertRequest, AppointmentUpdateRequest, IAppointmentService>
{
    public AppointmentsController(IAppointmentService service) : base(service)
    {
    }

    [Authorization(RoleNames.Workshop)]
    public override Task<ActionResult<AppointmentResponse>> Update(int id, [FromBody] AppointmentUpdateRequest request)
    {
        return base.Update(id, request);
    }

    [HttpPut("{id}/Approve")]
    [Authorization(RoleNames.Workshop)]
    public async Task<ActionResult<AppointmentResponse>> Approve(int id)
    {
        return Ok(await _service.ChangeStatusAsync(id, AppointmentStatus.Approved));
    }

    [HttpPut("{id}/Complete")]
    [Authorization(RoleNames.Workshop)]
    public async Task<ActionResult<AppointmentResponse>> Complete(int id)
    {
        return Ok(await _service.ChangeStatusAsync(id, AppointmentStatus.Completed));
    }

    [HttpPut("{id}/Cancel")]
    public async Task<ActionResult<AppointmentResponse>> Cancel(int id)
    {
        return Ok(await _service.ChangeStatusAsync(id, AppointmentStatus.Cancelled));
    }

    /// <summary>Days of a month for the booking calendar of a workshop.</summary>
    [HttpGet("AvailableDays")]
    public async Task<ActionResult<List<AppointmentDayResponse>>> GetAvailableDays([FromQuery] int workshopId, [FromQuery] int year, [FromQuery] int month)
    {
        return Ok(await _service.GetAvailableDaysAsync(workshopId, year, month));
    }

    /// <summary>One-hour slots of a day, e.g. <c>?workshopId=1&amp;date=2027-01-11</c>.</summary>
    [HttpGet("AvailableSlots")]
    public async Task<ActionResult<List<AppointmentSlotResponse>>> GetAvailableSlots([FromQuery] int workshopId, [FromQuery] DateOnly date)
    {
        return Ok(await _service.GetAvailableSlotsAsync(workshopId, date));
    }
}
