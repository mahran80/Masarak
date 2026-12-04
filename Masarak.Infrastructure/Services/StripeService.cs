using Masarak.Application.Interfaces;
using Masarak.Infrastructure.Configurations;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Stripe;
using Stripe.Checkout;

namespace Masarak.Infrastructure.Services
{
    public class StripeService : IStripeService
    {
        private readonly StripeSettings _settings;
        private readonly ILogger<StripeService> _logger;
        private readonly IWebHostEnvironment _env;

        public StripeService(IOptions<StripeSettings> options, ILogger<StripeService> logger, IWebHostEnvironment env)
        {
            _settings = options.Value;
            _logger = logger;
            _env = env;
            StripeConfiguration.ApiKey = _settings.SecretKey;
        }

        public Task<(string CheckoutUrl, string SessionId)> CreateCheckoutSessionAsync(
            int userId, int planId, string planName, decimal price, string currency, 
            string successUrl, string cancelUrl, CancellationToken ct = default)
        {
            return CreateCheckoutSessionAsync(userId, planId, planName, price, currency, successUrl, cancelUrl, null, null, null, null, ct);
        }

        public async Task<(string CheckoutUrl, string SessionId)> CreateCheckoutSessionAsync(
            int userId, int planId, string planName, decimal price, string currency,
            string successUrl, string cancelUrl,
            Guid? requestId,
            string? idempotencyKey,
            DateTime? expiresAt,
            Dictionary<string, string>? metadata,
            CancellationToken ct = default)
        {
            try
            {
                var sessionMetadata = new Dictionary<string, string>
                {
                    { "UserId", userId.ToString() },
                    { "PlanId", planId.ToString() }
                };

                if (requestId.HasValue)
                {
                    sessionMetadata["RequestId"] = requestId.Value.ToString();
                }

                if (metadata != null)
                {
                    foreach (var kvp in metadata)
                    {
                        sessionMetadata[kvp.Key] = kvp.Value;
                    }
                }

                var options = new SessionCreateOptions
                {
                    PaymentMethodTypes = new List<string> { "card" },
                    LineItems = new List<SessionLineItemOptions>
                    {
                        new SessionLineItemOptions
                        {
                            PriceData = new SessionLineItemPriceDataOptions
                            {
                                UnitAmountDecimal = price * 100, // Stripe uses smallest currency unit
                                Currency = currency.ToLowerInvariant(),
                                Recurring = new SessionLineItemPriceDataRecurringOptions { Interval = "month" },
                                ProductData = new SessionLineItemPriceDataProductDataOptions
                                {
                                    Name = planName,
                                },
                            },
                            Quantity = 1,
                        },
                    },
                    Mode = "subscription", // Using subscription mode for automatic billing & prorations
                    SubscriptionData = new SessionSubscriptionDataOptions
                    {
                        Metadata = sessionMetadata
                    },
                    SuccessUrl = successUrl + (successUrl.Contains("?") ? "&" : "?") + "session_id={CHECKOUT_SESSION_ID}",
                    CancelUrl = cancelUrl,
                    ClientReferenceId = $"{userId}_{planId}",
                    Metadata = sessionMetadata
                };

                if (expiresAt.HasValue)
                {
                    // Stripe requires ExpiresAt in UTC and at least 30 minutes in the future
                    var minExpiry = DateTime.UtcNow.AddMinutes(31);
                    options.ExpiresAt = expiresAt.Value > minExpiry ? expiresAt.Value : minExpiry;
                }

                RequestOptions? requestOptions = null;
                if (!string.IsNullOrWhiteSpace(idempotencyKey))
                {
                    requestOptions = new RequestOptions { IdempotencyKey = idempotencyKey };
                }

                var service = new Stripe.Checkout.SessionService();
                var session = await service.CreateAsync(options, requestOptions, cancellationToken: ct);

                return (session.Url, session.Id);
            }
            catch (StripeException ex)
            {
                _logger.LogWarning(ex, "Stripe API call failed: {Message}.", ex.Message);
                if (_env.IsDevelopment())
                {
                    _logger.LogInformation("Falling back to simulated development checkout session.");
                    var mockSessionId = requestId.HasValue ? $"mock_session_{requestId.Value:N}" : $"mock_session_{Guid.NewGuid():N}";
                    var separator = successUrl.Contains("?") ? "&" : "?";
                    var mockUrl = $"{successUrl}{separator}session_id={mockSessionId}";
                    return (mockUrl, mockSessionId);
                }
                throw;
            }
        }

        public async Task<string?> ChangeSubscriptionAsync(
            string stripeSubscriptionId, int newPlanId, string newPlanName, decimal newPrice, string currency, 
            bool isUpgrade, string successUrl, string cancelUrl, CancellationToken ct = default)
        {
            try
            {
                if (stripeSubscriptionId.StartsWith("sub_mock_") && _env.IsDevelopment())
                {
                    return null;
                }

                var service = new Stripe.SubscriptionService();
                var subscription = await service.GetAsync(stripeSubscriptionId, cancellationToken: ct);
                
                var options = new SubscriptionUpdateOptions
                {
                    ProrationBehavior = isUpgrade ? "create_prorations" : "none",
                    Items = new List<SubscriptionItemOptions>
                    {
                        new SubscriptionItemOptions
                        {
                            Id = subscription.Items.Data[0].Id,
                            PriceData = new SubscriptionItemPriceDataOptions
                            {
                                UnitAmountDecimal = newPrice * 100,
                                Currency = currency.ToLowerInvariant(),
                                Recurring = new SubscriptionItemPriceDataRecurringOptions { Interval = "month" },
                                Product = subscription.Items.Data[0].Price.ProductId
                            }
                        }
                    },
                    Metadata = new Dictionary<string, string> { { "PlanId", newPlanId.ToString() } }
                };

                await service.UpdateAsync(stripeSubscriptionId, options, cancellationToken: ct);
                
                return null; // Updated successfully via API, no checkout redirect needed.
            }
            catch (StripeException ex)
            {
                _logger.LogWarning(ex, "Stripe ChangeSubscriptionAsync failed: {Message}.", ex.Message);
                if (_env.IsDevelopment())
                {
                    return null;
                }
                throw;
            }
        }

        public bool ValidateWebhookSignature(string payload, string signature)
        {
            if (string.IsNullOrWhiteSpace(_settings.WebhookSecret) ||
                string.IsNullOrWhiteSpace(payload) ||
                string.IsNullOrWhiteSpace(signature))
            {
                return false;
            }

            try
            {
                EventUtility.ConstructEvent(payload, signature, _settings.WebhookSecret, throwOnApiVersionMismatch: false);
                return true;
            }
            catch (StripeException)
            {
                return false;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }

        public Stripe.Event ParseWebhookEvent(string payload, string signature)
        {
            if (string.IsNullOrWhiteSpace(_settings.WebhookSecret))
                throw new UnauthorizedAccessException("Webhook signing secret is not configured.");

            if (string.IsNullOrWhiteSpace(payload) || string.IsNullOrWhiteSpace(signature))
                throw new UnauthorizedAccessException("Missing webhook payload or Stripe-Signature header.");

            try
            {
                return EventUtility.ConstructEvent(payload, signature, _settings.WebhookSecret, throwOnApiVersionMismatch: false);
            }
            catch (StripeException ex)
            {
                throw new UnauthorizedAccessException("Invalid webhook signature.", ex);
            }
            catch (ArgumentException ex)
            {
                throw new UnauthorizedAccessException("Invalid webhook payload or signature.", ex);
            }
        }

        public async Task<Session?> GetSessionAsync(string sessionId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(sessionId) || sessionId.StartsWith("mock_session_", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            try
            {
                var service = new Stripe.Checkout.SessionService();
                return await service.GetAsync(sessionId, cancellationToken: ct);
            }
            catch (StripeException ex)
            {
                _logger.LogWarning(ex, "Failed to retrieve Stripe session {SessionId}: {Message}", sessionId, ex.Message);
                throw;
            }
        }

        public async Task ExpireSessionAsync(string sessionId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(sessionId) || sessionId.StartsWith("mock_session_", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            try
            {
                var service = new Stripe.Checkout.SessionService();
                await service.ExpireAsync(sessionId, cancellationToken: ct);
            }
            catch (StripeException ex)
            {
                _logger.LogWarning(ex, "Failed to expire Stripe session {SessionId}: {Message}", sessionId, ex.Message);
            }
        }

        public async Task<bool> VerifyRefundAndCancellationAsync(
            string? stripeSessionId,
            string? stripeSubscriptionId,
            string? stripePaymentIntentId,
            CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(stripeSessionId) &&
                string.IsNullOrWhiteSpace(stripeSubscriptionId) &&
                string.IsNullOrWhiteSpace(stripePaymentIntentId))
            {
                return false;
            }

            try
            {
                if (!string.IsNullOrWhiteSpace(stripeSubscriptionId))
                {
                    var subService = new Stripe.SubscriptionService();
                    var stripeSub = await subService.GetAsync(stripeSubscriptionId, cancellationToken: ct);
                    if (stripeSub == null || !string.Equals(stripeSub.Status, "canceled", StringComparison.OrdinalIgnoreCase))
                    {
                        return false;
                    }
                }

                if (!string.IsNullOrWhiteSpace(stripePaymentIntentId))
                {
                    var refundService = new Stripe.RefundService();
                    var refunds = await refundService.ListAsync(
                        new RefundListOptions { PaymentIntent = stripePaymentIntentId, Limit = 10 },
                        cancellationToken: ct);

                    var piService = new Stripe.PaymentIntentService();
                    var pi = await piService.GetAsync(stripePaymentIntentId, cancellationToken: ct);
                    if (pi == null)
                        return false;

                    var succeededRefunded = refunds?.Data?
                        .Where(r => string.Equals(r.Status, "succeeded", StringComparison.OrdinalIgnoreCase))
                        .Sum(r => r.Amount) ?? 0;

                    if (succeededRefunded < pi.AmountReceived || pi.AmountReceived <= 0)
                    {
                        return false;
                    }

                    return true;
                }

                if (!string.IsNullOrWhiteSpace(stripeSessionId))
                {
                    var sessionService = new Stripe.Checkout.SessionService();
                    var session = await sessionService.GetAsync(stripeSessionId, cancellationToken: ct);
                    if (session == null || string.IsNullOrWhiteSpace(session.PaymentIntentId))
                        return false;

                    return await VerifyRefundAndCancellationAsync(null, stripeSubscriptionId ?? session.SubscriptionId, session.PaymentIntentId, ct);
                }

                return false;
            }
            catch (StripeException ex)
            {
                _logger.LogWarning(ex, "Stripe refund/cancellation verification failed closed: {Message}", ex.Message);
                return false;
            }
        }
    }
}
