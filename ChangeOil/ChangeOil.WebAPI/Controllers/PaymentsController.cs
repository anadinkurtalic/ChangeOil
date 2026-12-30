using ChangeOil.Model.Access;
using ChangeOil.Model.Requests;
using ChangeOil.Model.Responses;
using ChangeOil.Model.SearchObjects;
using ChangeOil.Services;
using ChangeOil.WebAPI.Filters;
using Microsoft.AspNetCore.Mvc;

namespace ChangeOil.WebAPI.Controllers;

/// <summary>
/// Payments of finished repairs: clients pay with PayPal (mobile app), employees record cash payments (desktop app).
/// PayPal flow: "PayPal/Order" -> the client approves the order on the returned PayPal page -> "PayPal/Capture".
/// </summary>
[ApiController]
[Route("[controller]")]
[Authorization(RoleNames.Client, RoleNames.Workshop)]
public class PaymentsController : BaseReadController<PaymentResponse, PaymentSearch, IPaymentService>
{
    public PaymentsController(IPaymentService service) : base(service)
    {
    }

    [HttpPost("Cash")]
    [Authorization(RoleNames.Workshop)]
    public async Task<ActionResult<PaymentResponse>> PayInCash([FromBody] PaymentRepairRequest request)
    {
        return Ok(await _service.PayInCashAsync(request));
    }

    [HttpPost("PayPal/Order")]
    [Authorization(RoleNames.Client)]
    public async Task<ActionResult<PayPalOrderResponse>> CreatePayPalOrder([FromBody] PaymentRepairRequest request)
    {
        return Ok(await _service.CreatePayPalOrderAsync(request));
    }

    [HttpPost("PayPal/Capture")]
    [Authorization(RoleNames.Client)]
    public async Task<ActionResult<PaymentResponse>> CapturePayPalOrder([FromBody] PayPalCaptureRequest request)
    {
        return Ok(await _service.CapturePayPalOrderAsync(request));
    }
}
