using BusinessLayer.DTOs.Payment;
using BusinessLayer.DTOs.Wallet;
using BusinessLayer.Service.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TPEdu_API.Common.Extensions;

namespace TPEdu_API.Controllers;

[ApiController]
[Route("tpedu/v1/payments/momo")]
public class PaymentsController : ControllerBase
{
    private readonly IMomoPaymentService _momoPaymentService;

    public PaymentsController(IMomoPaymentService momoPaymentService)
    {
        _momoPaymentService = momoPaymentService;
    }

    /// <summary>
    /// Tạo đơn thanh toán MoMo cho Escrow/WalletDeposit.
    /// </summary>
    [HttpPost("create")]
    [Authorize]
    public async Task<IActionResult> CreatePayment([FromBody] CreateMomoPaymentRequestDto request, CancellationToken ct)
    {
        var userId = User.RequireUserId();
        var response = await _momoPaymentService.CreatePaymentAsync(request, userId, ct);
        return Ok(response);
    }

    /// <summary>
    /// MoMo IPN callback. Không yêu cầu xác thực.
    /// </summary>
    [HttpPost("ipn")]
    [AllowAnonymous]
    public async Task<IActionResult> HandleIpn([FromBody] MomoIpnRequestDto request, CancellationToken ct)
    {
        var response = await _momoPaymentService.HandleIpnAsync(request, ct);
        return Ok(response);
    }

    /// <summary>
    /// Query trạng thái thanh toán từ MoMo (Admin only).
    /// </summary>
    [HttpGet("{paymentId}/query")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> QueryPayment(string paymentId, CancellationToken ct)
    {
        try
        {
            var response = await _momoPaymentService.QueryPaymentAsync(paymentId, ct);
            return Ok(response);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { Status = "Fail", Message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { Status = "Fail", Message = $"Lỗi hệ thống: {ex.Message}" });
        }
    }

    /// <summary>
    /// Retry payment processing cho payment của user hiện tại (nếu payment đã Paid nhưng chưa có transaction).
    /// Cho phép retry WalletDeposit payment ngay cả khi ContextId khác UserId (có thể là admin retry).
    /// </summary>
    [HttpPost("{paymentId}/retry")]
    [Authorize]
    public async Task<IActionResult> RetryPayment(string paymentId, CancellationToken ct)
    {
        try
        {
            var userId = User.RequireUserId();
            var response = await _momoPaymentService.RetryPaymentAsync(paymentId, userId, ct);
            if (response.Status == "Fail")
                return BadRequest(response);
            return Ok(response);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { Status = "Fail", Message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { Status = "Fail", Message = $"Lỗi hệ thống: {ex.Message}" });
        }
    }

    /// <summary>
    /// Refund giao dịch trên MoMo.
    /// </summary>
    [HttpPost("{paymentId}/refund")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> RefundPayment(string paymentId, [FromBody] RefundPaymentRequestDto request, CancellationToken ct)
    {
        var response = await _momoPaymentService.RefundPaymentAsync(paymentId, request.Amount, request.Description ?? string.Empty, ct);
        return Ok(response);
    }
}

