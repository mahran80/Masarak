using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Masarak.Application.DTOs;
using Masarak.Application.Interfaces;
using Masarak.API.Policies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Masarak.API.Controllers
{
    [ApiController]
    [Route("api/subscriptions")]
    [Produces("application/json")]
    public class SubscriptionController : ControllerBase
    {
        private readonly ISubscriptionService _subscriptionService;

        public SubscriptionController(ISubscriptionService subscriptionService)
        {
            _subscriptionService = subscriptionService;
        }

        // GET /api/subscriptions/checkout/options?planId=&childStudentId=&subjectIds=&weekStart=
        [HttpGet("checkout/options")]
        [Authorize(Policy = AppPolicies.AnyAuthenticated)]
        [ProducesResponseType(typeof(CheckoutOptionsDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetCheckoutOptions(
            [FromQuery] int planId,
            [FromQuery] int? childStudentId,
            [FromQuery] List<int>? subjectIds,
            [FromQuery] DateTime? weekStart,
            CancellationToken ct)
        {
            var userId = GetCurrentUserId();
            if (userId == null) return Unauthorized();

            try
            {
                var options = await _subscriptionService.GetCheckoutOptionsAsync(
                    userId.Value, planId, childStudentId, subjectIds, weekStart, ct);
                return Ok(options);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // POST /api/subscriptions/checkout
        [HttpPost("checkout")]
        [Authorize(Policy = AppPolicies.AnyAuthenticated)]
        [ProducesResponseType(typeof(CheckoutResult), 200)]
        [ProducesResponseType(typeof(AdminReviewResult), 202)]
        [ProducesResponseType(400)]
        [ProducesResponseType(409)]
        public async Task<IActionResult> InitiateCheckout([FromBody] InitiateCheckoutRequest request)
        {
            var userId = GetCurrentUserId();
            if (userId == null) return Unauthorized();

            try
            {
                var result = await _subscriptionService.InitiateCheckoutAsync(userId.Value, request);
                if (string.IsNullOrEmpty(result.CheckoutUrl) && result.RequestId.HasValue)
                {
                    return Accepted(new AdminReviewResult(result.RequestId.Value, "AdminReview"));
                }
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                if (ex.Message.Contains("409 CHECKOUT_IN_PROGRESS"))
                {
                    return Conflict(new { code = "CHECKOUT_IN_PROGRESS", message = ex.Message });
                }
                return BadRequest(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpPost("verify")]
        [HttpPost("checkout/verify")]
        [Authorize(Policy = AppPolicies.AnyAuthenticated)]
        [ProducesResponseType(200)]
        [ProducesResponseType(202)]
        [ProducesResponseType(400)]
        [ProducesResponseType(409)]
        public async Task<IActionResult> VerifyCheckoutSession(
            [FromBody(EmptyBodyBehavior = Microsoft.AspNetCore.Mvc.ModelBinding.EmptyBodyBehavior.Allow)] VerifySessionRequest? request,
            [FromQuery] string? sessionId,
            CancellationToken ct)
        {
            var userId = GetCurrentUserId();
            if (userId == null) return Unauthorized();

            var sid = request?.SessionId ?? sessionId;
            if (string.IsNullOrWhiteSpace(sid))
            {
                return BadRequest(new { message = "Session ID is required." });
            }

            try
            {
                var result = await _subscriptionService.VerifyHybridCheckoutAsync(userId.Value, sid, ct);
                if (result.Status == "Confirmed")
                {
                    return Ok(new { message = result.Message, status = result.Status, requestId = result.RequestId, classId = result.ClassId, isHybrid = true });
                }
                if (result.Status == "AwaitingPayment" || result.Status == "PaidReview")
                {
                    return Accepted(new { message = result.Message, status = result.Status, requestId = result.RequestId, isHybrid = true });
                }
                if (result.Status == "Expired")
                {
                    return Conflict(new { message = result.Message, status = "CHECKOUT_EXPIRED", isHybrid = true });
                }
                if (result.Status == "NotFound")
                {
                    // Fallback to legacy/standard non-hybrid subscription verification
                    var legacySuccess = await _subscriptionService.VerifyCheckoutSessionAsync(userId.Value, sid, ct);
                    if (legacySuccess)
                    {
                        return Ok(new { message = "Subscription verified and activated successfully.", status = "Confirmed", isHybrid = false });
                    }
                    return BadRequest(new { message = "Payment not completed or invalid session.", status = "Failed" });
                }
                return BadRequest(new { message = result.Message, status = result.Status });
            }
            catch (KeyNotFoundException)
            {
                // Fallback to legacy/standard non-hybrid subscription verification
                var legacySuccess = await _subscriptionService.VerifyCheckoutSessionAsync(userId.Value, sid, ct);
                if (legacySuccess)
                {
                    return Ok(new { message = "Subscription verified and activated successfully.", status = "Confirmed", isHybrid = false });
                }
                return BadRequest(new { message = "Payment not completed or invalid session.", status = "Failed" });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // POST /api/subscriptions/webhook
        [HttpPost("webhook")]
        [AllowAnonymous]
        public async Task<IActionResult> Webhook()
        {
            var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
            var signature = HttpContext.Request.Headers["Stripe-Signature"].ToString();

            if (string.IsNullOrEmpty(signature))
                return BadRequest();

            try
            {
                await _subscriptionService.HandleStripeWebhookAsync(json, signature);
                return Ok();
            }
            catch (UnauthorizedAccessException)
            {
                return BadRequest();
            }
            catch (Exception)
            {
                return StatusCode(500);
            }
        }

        // GET /api/subscriptions/me
        [HttpGet("me")]
        [Authorize(Policy = AppPolicies.AnyAuthenticated)]
        [ProducesResponseType(typeof(SubscriptionStatusResponse), 200)]
        public async Task<IActionResult> GetMyActiveSubscription()
        {
            var userId = GetCurrentUserId();
            if (userId == null) return Unauthorized();

            var sub = await _subscriptionService.GetActiveSubscriptionAsync(userId.Value);
            var response = new SubscriptionStatusResponse(
                HasActiveSubscription: sub != null,
                ActiveSubscription: sub
            );
            return Ok(response);
        }

        // GET /api/subscriptions/me/history
        [HttpGet("me/history")]
        [Authorize(Policy = AppPolicies.AnyAuthenticated)]
        [ProducesResponseType(typeof(IEnumerable<SubscriptionDto>), 200)]
        public async Task<IActionResult> GetMySubscriptionHistory()
        {
            var userId = GetCurrentUserId();
            if (userId == null) return Unauthorized();

            var subs = await _subscriptionService.GetSubscriptionHistoryAsync(userId.Value);
            return Ok(subs);
        }

        // POST /api/subscriptions/admin/activate
        [HttpPost("admin/activate")]
        [Authorize(Policy = AppPolicies.AdminOnly)]
        [ProducesResponseType(typeof(SubscriptionDto), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> AdminActivate([FromBody] AdminActivateRequest request)
        {
            var adminId = GetCurrentUserId();
            if (adminId == null) return Unauthorized();

            try
            {
                var result = await _subscriptionService.AdminActivateAsync(adminId.Value, request);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // POST /api/subscriptions/admin/cancel/{id}
        [HttpPost("admin/cancel/{id}")]
        [Authorize(Policy = AppPolicies.AdminOnly)]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> AdminCancel(int id, [FromBody] AdminCancelRequest request)
        {
            var adminId = GetCurrentUserId();
            if (adminId == null) return Unauthorized();

            try
            {
                await _subscriptionService.AdminCancelAsync(adminId.Value, id, request.Reason);
                return Ok(new { message = "Subscription cancelled." });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        private int? GetCurrentUserId()
        {
            var claim = User.FindFirstValue("userid")
                        ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub)
                        ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(claim, out var id) ? id : null;
        }
    }
}
