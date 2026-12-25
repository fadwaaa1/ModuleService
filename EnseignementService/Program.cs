using EnseignementService.Resilience;
using EnseignementService.Services;
using Polly;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Client HTTP typé vers ModuleService ("catalogue" du TP microservices).
// Ne pas ajouter AddPolicyHandler : la policy est injectée dans CoursRemote
// pour éviter de multiplier les tentatives.
builder.Services.AddHttpClient<CoursRemote>(client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["ModuleService:BaseUrl"] ?? "http://localhost:5028");
});

// Policy de résilience Polly (API classique) : Retry + Circuit Breaker + Timeout + Fallback.
var resilience = builder.Configuration.GetSection("Resilience");
builder.Services.AddSingleton<IAsyncPolicy<HttpResponseMessage>>(sp =>
    ResiliencePolicyFactory.Create(
        sp.GetRequiredService<ILoggerFactory>().CreateLogger("EnseignementService.Resilience"),
        resilience.GetValue("Retry:Count", 3),
        resilience.GetValue("CircuitBreaker:FailureThreshold", 5),
        TimeSpan.FromSeconds(resilience.GetValue("CircuitBreaker:DurationOfBreakSeconds", 30)),
        TimeSpan.FromSeconds(resilience.GetValue("Timeout:Seconds", 3))));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
