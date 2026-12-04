namespace ModuleService.Services
{
    /// <summary>
    /// Paramètres de connexion à l'API IA.
    /// Les valeurs sont lues depuis la configuration (appsettings.json / variables d'environnement).
    /// </summary>
    public class IAModel
    {
        /// <summary>URL de l'endpoint de l'API (format Chat Completions).</summary>
        public string Url { get; set; } = string.Empty;

        /// <summary>Clé d'authentification (Bearer Token). Ne jamais la coder en dur.</summary>
        public string ApiKey { get; set; } = string.Empty;

        /// <summary>Nom du modèle LLM à utiliser.</summary>
        public string Model { get; set; } = string.Empty;
    }
}
