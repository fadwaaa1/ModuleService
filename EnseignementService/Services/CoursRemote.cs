using Polly;

namespace EnseignementService.Services
{
    /// <summary>
    /// Client HTTP typé vers ModuleService (rôle "catalogue" du TP microservices).
    /// La policy de résilience est injectée ; ne pas ajouter AddPolicyHandler
    /// sur le HttpClient pour éviter de multiplier les tentatives.
    /// </summary>
    public class CoursRemote
    {
        private readonly HttpClient _httpClient;
        private readonly IAsyncPolicy<HttpResponseMessage> _policy;

        public CoursRemote(HttpClient httpClient, IAsyncPolicy<HttpResponseMessage> policy)
        {
            _httpClient = httpClient;
            _policy = policy;
        }

        public async Task<HttpResponseMessage> GetCoursAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _policy.ExecuteAsync(
                ct => _httpClient.GetAsync($"/api/app/cours/{id}", ct),
                cancellationToken);
        }
    }
}
