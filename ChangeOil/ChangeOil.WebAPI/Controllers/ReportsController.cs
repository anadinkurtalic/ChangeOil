using ChangeOil.Model.Access;
using ChangeOil.Model.Exceptions;
using ChangeOil.Model.Requests;
using ChangeOil.Model.Responses;
using ChangeOil.Services;
using ChangeOil.Services.Resources;
using ChangeOil.WebAPI.Services.Messaging;
using ChangeOil.WebAPI.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChangeOil.WebAPI.Controllers;

/// <summary>Business reports of the employee's workshop: on screen, as PDF and by email to the accountant (desktop app).</summary>
[Authorize]
[ApiController]
[Route("[controller]")]
[Authorization(RoleNames.Workshop)]
public class ReportsController : ControllerBase
{
    private readonly IReportService _service;
    private readonly IMessagePublisher _messagePublisher;
    private readonly ILogger<ReportsController> _logger;

    public ReportsController(IReportService service, IMessagePublisher messagePublisher, ILogger<ReportsController> logger)
    {
        _service = service;
        _messagePublisher = messagePublisher;
        _logger = logger;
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

    /// <summary>
    /// Puts the email with the PDF report in the RabbitMQ queue and returns at once; the Worker sends it through SMTP.
    /// </summary>
    [HttpPost("Send")]
    public async Task<IActionResult> Send([FromBody] ReportSendRequest request)
    {
        var message = await _service.PrepareEmailAsync(request);

        try
        {
            await _messagePublisher.PublishEmailAsync(message);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "The business report for {To} was not published to RabbitMQ.", message.To);
            throw new ClientException(Messages.ReportSendFailed);
        }

        return NoContent();
    }
}
