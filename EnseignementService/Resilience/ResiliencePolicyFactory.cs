using System.Net;
using Polly;
using Polly.CircuitBreaker;
using Polly.Timeout;

namespace EnseignementService.Resilience
{
    /// <summary>
    /// Fabrique la policy de résilience Polly (API classique) utilisée pour les appels HTTP
    /// vers ModuleService : Retry + Circuit Breaker + Timeout + Fallback.
    /// </summary>
    public static class ResiliencePolicyFactory
    {
        /// <summary>
        /// Erreurs considérées comme transitoires : 5xx, 408, HttpRequestException, TimeoutRejectedException.
        /// Les 404 ne sont jamais réessayés.
        /// </summary>
        public static bool IsTransient(HttpStatusCode statusCode) =>
            statusCode == HttpStatusCode.RequestTimeout ||
            (int)statusCode >= (int)HttpStatusCode.InternalServerError;

        public static IAsyncPolicy<HttpResponseMessage> Create(
            ILogger logger,
            int retryCount,
            int circuitBreakerFailureThreshold,
            TimeSpan circuitBreakerDurationOfBreak,
            TimeSpan timeout)
        {
            var retryPolicy = Policy
                .Handle<HttpRequestException>()
                .Or<TimeoutRejectedException>()
                .OrResult<HttpResponseMessage>(r => IsTransient(r.StatusCode))
                .WaitAndRetryAsync(
                    retryCount,
                    retryAttempt => TimeSpan.FromSeconds(retryAttempt),
                    onRetry: (outcome, delay, attempt, context) =>
                        logger.LogWarning(
                            "Retry {Attempt} après {Delay} : {Error}",
                            attempt,
                            delay,
                            Describe(outcome)));

            var circuitBreakerPolicy = Policy
                .Handle<HttpRequestException>()
                .Or<TimeoutRejectedException>()
                .OrResult<HttpResponseMessage>(r => IsTransient(r.StatusCode))
                .CircuitBreakerAsync(
                    circuitBreakerFailureThreshold,
                    circuitBreakerDurationOfBreak,
                    onBreak: (outcome, breakDelay) =>
                        logger.LogError(
                            "Circuit breaker OUVERT pendant {Delay} : {Error}",
                            breakDelay,
                            Describe(outcome)),
                    onReset: () => logger.LogInformation("Circuit breaker FERMÉ"),
                    onHalfOpen: () => logger.LogInformation("Circuit breaker DEMI-OUVERT"));

            var timeoutPolicy = Policy.TimeoutAsync<HttpResponseMessage>(timeout);

            var fallbackPolicy = Policy
                .Handle<HttpRequestException>()
                .Or<TimeoutRejectedException>()
                .Or<BrokenCircuitException>()
                .OrResult<HttpResponseMessage>(r => IsTransient(r.StatusCode))
                .FallbackAsync(
                    fallbackAction: (outcome, context, cancellationToken) =>
                        Task.FromResult(CreateServiceUnavailableResponse()),
                    onFallbackAsync: (outcome, context) =>
                    {
                        logger.LogWarning("Fallback déclenché : {Error}", Describe(outcome));
                        return Task.CompletedTask;
                    });

            return Policy.WrapAsync(fallbackPolicy, retryPolicy, circuitBreakerPolicy, timeoutPolicy);
        }

        private static HttpResponseMessage CreateServiceUnavailableResponse()
        {
            return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)
            {
                Content = new StringContent(
                    """{"error":"Service temporairement indisponible. Réessayez plus tard."}""",
                    System.Text.Encoding.UTF8,
                    "application/json")
            };
        }

        private static string Describe(DelegateResult<HttpResponseMessage> outcome)
        {
            if (outcome.Exception != null)
            {
                return outcome.Exception.Message;
            }

            return outcome.Result?.StatusCode.ToString() ?? "unknown";
        }
    }
}
