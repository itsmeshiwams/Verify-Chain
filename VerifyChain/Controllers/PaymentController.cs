using Microsoft.AspNetCore.Mvc;
using VerifyChain.DTOs;
using VerifyChain.Services;

namespace VerifyChain.Controllers;
[ApiController]
[Route("[controller]/[action]")]
public class PaymentController : ControllerBase
{
    private readonly KhaltiPaymentService _paymentService;

    public PaymentController(KhaltiPaymentService paymentService)
    {
        _paymentService = paymentService;
    }


    [HttpPost("initiate")]
    public async Task<IActionResult> InitiatePayment([FromBody] InitiatePaymentRequest request)
    {
        if (request.Amount <= 0)
            return BadRequest(new { message = "Invalid amount" });

        var result = await _paymentService.InitiatePaymentAsync(request.UserId, request.Amount);

        if (result == null)
            return BadRequest(new { message = "Failed to initiate payment" });

        return Ok(result);
    }
    
    


    [HttpPost("verify")]
    public async Task<IActionResult> VerifyPayment([FromBody] VerifyPaymentRequest request)
    {
        if (string.IsNullOrEmpty(request.Pidx))
            return BadRequest(new { message = "Invalid payment reference" });

        var ticket = await _paymentService.VerifyPaymentAsync(request.Pidx);

        if (ticket == null)
            return BadRequest(new { message = "Payment verification failed" });

        return Ok(ticket);
    }


    [HttpPost("consume")]
    public async Task<IActionResult> ConsumeTicket([FromBody] ConsumeTicketRequest request)
    {

        var ticket = await _paymentService.ConsumeTicketAsync(request.UserId);

        if (ticket == null)
            return BadRequest(new { message = "No valid ticket found" });

        return Ok(ticket);
    }
}

