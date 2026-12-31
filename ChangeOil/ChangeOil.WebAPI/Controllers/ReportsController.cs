using ChangeOil.Model.Access;
using ChangeOil.Model.Responses;
using ChangeOil.Services;
using ChangeOil.WebAPI.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChangeOil.WebAPI.Controllers;

/// <summary>Business reports of the employee's workshop, on screen and as PDF (desktop app).</summary>
[Authorize]
[ApiController]
[Route("[controller]")]
[Authorization(RoleNames.Workshop)]
public class ReportsController : ControllerBase
{
    private readonly IReportService _service;

    public ReportsController(IReportService service)
    {
        _service = service;
    }

    /// <summary>E.g. <c>?dateFrom=2026-12-01&amp;dateTo=2026-12-31</c> (both days included).</summary>
    [HttpGet]
    public async Task<ActionResult<ReportResponse>> Get([FromQuery] DateOnly dateFrom, [FromQuery] DateOnly dateTo)
    {
        return Ok(await _service.GetAsync(dateFrom, dateTo));
    }

    [HttpGet("Pdf")]
    public async Task<IActionResult> GetPdf([FromQuery] DateOnly dateFrom, [FromQuery] DateOnly dateTo)
    {
        var pdf = await _service.GeneratePdfAsync(dateFrom, dateTo);
        return File(pdf, "application/pdf", $"ChangeOil-report-{dateFrom:yyyy-MM-dd}-{dateTo:yyyy-MM-dd}.pdf");
    }
}
