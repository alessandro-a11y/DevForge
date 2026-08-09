using Asp.Versioning;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Remove os providers de logging padrão do ASP.NET Core (Console, Debug, etc.)
// para evitar log duplicado — a partir daqui, só o Serilog escreve.
builder.Logging.ClearProviders();

// ---------- Serilog ----------
builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console());

// ---------- Controllers ----------
builder.Services.AddControllers();

// ---------- Swagger / OpenAPI (Swashbuckle) ----------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo
    {
        Title = "DevForge API",
        Version = "v1",
        Description = "Motor de evolução profissional para desenvolvedores — backend-only, open source."
    });
});

// ---------- API Versioning ----------
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
    options.ApiVersionReader = new UrlSegmentApiVersionReader();
})
.AddMvc()
.AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});

// ---------- Health Checks ----------
var connectionString = builder.Configuration.GetConnectionString("DevForge")
    ?? throw new InvalidOperationException("Connection string 'DevForge' not configured.");

builder.Services.AddHealthChecks()
    .AddNpgSql(connectionString, name: "postgres", tags: ["ready"]);

var app = builder.Build();

// ---------- Pipeline ----------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "DevForge API v1");
    });
}

app.UseSerilogRequestLogging();

// Sem HTTPS redirect dentro do container (Kestrel só escuta HTTP na 8080;
// TLS fica a cargo de um proxy reverso quando for pra produção).
app.UseAuthorization();

app.MapControllers();

app.MapHealthChecks("/health");

app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready")
});

app.Run();