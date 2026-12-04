using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace ModuleService.Services
{
    /// <summary>
    /// Service responsable de la communication avec l'API LLM (format Chat Completions).
    /// </summary>
    public class IAService
    {
        private readonly HttpClient _httpClient;
        private readonly IAModel _iaModel;

        public IAService(HttpClient httpClient, IOptions<IAModel> options)
        {
            _httpClient = httpClient;
            _iaModel = options.Value;

            if (!string.IsNullOrEmpty(_iaModel.ApiKey))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", _iaModel.ApiKey);
            }
        }

        /// <summary>
        /// Envoie le prompt à l'API IA et retourne le texte généré par le modèle.
        /// </summary>
        public async Task<string> GetContenuGenereAsync(string prompt)
        {
            var requestBody = new
            {
                model = _iaModel.Model,
                messages = new[]
                {
                    new { role = "user", content = prompt }
                }
            };

            var content = new StringContent(
                JsonSerializer.Serialize(requestBody),
                Encoding.UTF8,
                "application/json");

            var response = await _httpClient.PostAsync("chat/completions", content);

            // Gestion des erreurs HTTP
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException(
                    $"L'API IA a retourné le code {(int)response.StatusCode} ({response.ReasonPhrase}) : {errorContent}");
            }

            var responseBody = await response.Content.ReadAsStringAsync();

            // Extraction du texte : format Chat Completions -> choices[0].message.content
            try
            {
                using var document = JsonDocument.Parse(responseBody);
                var messageContent = document.RootElement
                    .GetProperty("choices")[0]
                    .GetProperty("message")
                    .GetProperty("content")
                    .GetString();

                if (string.IsNullOrEmpty(messageContent))
                {
                    throw new InvalidOperationException("L'API IA a retourné une réponse sans contenu.");
                }

                return messageContent;
            }
            catch (Exception ex) when (ex is JsonException || ex is KeyNotFoundException || ex is InvalidOperationException)
            {
                throw new InvalidOperationException(
                    $"La réponse de l'API IA est invalide : {responseBody}", ex);
            }
        }
    }
}
