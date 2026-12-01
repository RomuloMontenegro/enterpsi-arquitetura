using EnterPsi.Repositories;
using EnterPsi.Services;

var builder = WebApplication.CreateBuilder(args);

var port = Environment.GetEnvironmentVariable("PORT") ?? "5000";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

builder.Services.AddControllers();
builder.Services.AddHttpClient();

builder.Services.AddScoped<PacienteRepository>();
builder.Services.AddScoped<SessaoRepository>();
builder.Services.AddScoped<PacienteService>();
builder.Services.AddScoped<SessaoService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

app.UseCors("AllowAll");
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "ok", servico = "enterpsi-api" }));

app.Run();