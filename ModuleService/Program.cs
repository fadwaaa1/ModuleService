using System.ClientModel;
using System.Net.Http.Headers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using ModuleService.Infra;
using ModuleService.Repositories;
using ModuleService.Services;
using OpenAI;
using OpenAI.Chat;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("conn");

builder.Services.AddDbContext<ApplicationContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddScoped<IDao, AppRepository>();
builder.Services.AddScoped<IService, AppService>();

// Configuration du service IA (Url, ApiKey, Model depuis appsettings.json / variables d'environnement)
builder.Services.Configure<IAModel>(builder.Configuration.GetSection("IA"));
builder.Services.AddHttpClient<IAService>((sp, client) =>
{
    var iaModel = sp.GetRequiredService<IOptions<IAModel>>().Value;
    client.BaseAddress = new Uri(iaModel.Url.TrimEnd('/') + "/");
    client.Timeout = TimeSpan.FromSeconds(120);
    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    client.DefaultRequestHeaders.UserAgent.ParseAdd("ModuleService");
});

builder.Services.AddSingleton(sp =>
{
    var groq = sp.GetRequiredService<IConfiguration>().GetSection("Groq");
    var apiKey = groq["ApiKey"];
    if (string.IsNullOrWhiteSpace(apiKey))
    {
        apiKey = "missing-groq-api-key";
    }

    return new ChatClient(
        model: groq["Model"] ?? string.Empty,
        credential: new ApiKeyCredential(apiKey),
        options: new OpenAIClientOptions
        {
            Endpoint = new Uri(groq["Url"] ?? string.Empty)
        });
});

builder.Services.AddControllers();

// 1. Ajouter le générateur Swagger (Version simplifiée sans OpenApiInfo)
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // 2. Activer le middleware Swagger et l'interface UI
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "ModuleService API V1");
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();