using System.Net;
using EnseignementService.Resilience;
using EnseignementService.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace EnseignementService.Tests
{
    public class ResilienceTests
    {
        [Fact]
        public async Task GetCoursAsync_Succes_Apres_Retry()
        {
            var handler = new FakeHandler();
            handler.Enqueue(HttpStatusCode.InternalServerError);
            handler.Enqueue(HttpStatusCode.OK);

            var remote = CreateRemote(handler, retryCount: 3, timeout: TimeSpan.FromSeconds(3));

            using var response = await remote.GetCoursAsync(5);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(2, handler.Calls);
            Assert.Contains("/api/app/cours/5", handler.LastRequestUri);
        }

        [Fact]
        public async Task GetCoursAsync_Echecs_Declenche_Fallback_503()
        {
            var handler = new FakeHandler();
            handler.Enqueue(HttpStatusCode.InternalServerError);
            handler.Enqueue(HttpStatusCode.InternalServerError);

            var remote = CreateRemote(handler, retryCount: 1, timeout: TimeSpan.FromSeconds(3));

            using var response = await remote.GetCoursAsync(5);

            Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
            Assert.Equal(2, handler.Calls);
            var body = await response.Content.ReadAsStringAsync();
            Assert.Contains("indisponible", body);
        }

        [Fact]
        public async Task GetCoursAsync_Timeout_Declenche_Fallback_503()
        {
            var handler = new FakeHandler();
            handler.EnqueueDelay(TimeSpan.FromSeconds(5));
            handler.EnqueueDelay(TimeSpan.FromSeconds(5));

            var remote = CreateRemote(handler, retryCount: 1, timeout: TimeSpan.FromMilliseconds(50));

            using var response = await remote.GetCoursAsync(5);

            Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        }

        [Fact]
        public async Task GetCoursAsync_CircuitBreaker_Souvre_Apres_Echecs()
        {
            var handler = new FakeHandler();
            handler.Enqueue(HttpStatusCode.InternalServerError);
            handler.Enqueue(HttpStatusCode.InternalServerError);
            // retryCount=1 + threshold=2 : le 1er appel fait 2 tentatives en échec
            // et ouvre le circuit. Le 2e appel est rejeté sans appeler le handler.
            var remote = CreateRemote(
                handler,
                retryCount: 1,
                failureThreshold: 2,
                breakDuration: TimeSpan.FromSeconds(30),
                timeout: TimeSpan.FromSeconds(3));

            using var first = await remote.GetCoursAsync(5);
            Assert.Equal(HttpStatusCode.ServiceUnavailable, first.StatusCode);
            Assert.Equal(2, handler.Calls);

            using var second = await remote.GetCoursAsync(5);
            Assert.Equal(HttpStatusCode.ServiceUnavailable, second.StatusCode);
            Assert.Equal(2, handler.Calls);
        }

        [Fact]
        public async Task GetCoursAsync_404_Nest_Pas_Reessaie()
        {
            var handler = new FakeHandler();
            handler.Enqueue(HttpStatusCode.NotFound);

            var remote = CreateRemote(handler, retryCount: 3, timeout: TimeSpan.FromSeconds(3));

            using var response = await remote.GetCoursAsync(999);

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.Equal(1, handler.Calls);
        }

        private static CoursRemote CreateRemote(
            FakeHandler handler,
            int retryCount = 3,
            int failureThreshold = 5,
            TimeSpan? breakDuration = null,
            TimeSpan? timeout = null)
        {
            var policy = ResiliencePolicyFactory.Create(
                NullLogger.Instance,
                retryCount,
                failureThreshold,
                breakDuration ?? TimeSpan.FromSeconds(30),
                timeout ?? TimeSpan.FromSeconds(3));

            var client = new HttpClient(handler) { BaseAddress = new Uri("http://module-service") };
            return new CoursRemote(client, policy);
        }

        private sealed class FakeHandler : HttpMessageHandler
        {
            private readonly Queue<Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>>> _responses = new();

            public int Calls { get; private set; }
            public string? LastRequestUri { get; private set; }

            public void Enqueue(HttpStatusCode statusCode)
            {
                _responses.Enqueue((_, _) => Task.FromResult(new HttpResponseMessage(statusCode)));
            }

            public void EnqueueDelay(TimeSpan delay)
            {
                _responses.Enqueue(async (_, ct) =>
                {
                    await Task.Delay(delay, ct);
                    return new HttpResponseMessage(HttpStatusCode.OK);
                });
            }

            protected override async Task<HttpResponseMessage> SendAsync(
                HttpRequestMessage request,
                CancellationToken cancellationToken)
            {
                Calls++;
                LastRequestUri = request.RequestUri?.ToString();

                var next = _responses.Count > 0
                    ? _responses.Dequeue()
                    : ((_, _) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)));

                return await next(request, cancellationToken);
            }
        }
    }
}
