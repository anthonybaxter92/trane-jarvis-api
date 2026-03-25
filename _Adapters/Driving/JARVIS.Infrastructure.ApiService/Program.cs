using Azure.Identity;
using JARVIS.Infrastructure.ApiService.Endpoints;
using JARVIS.Infrastructure.ApiService.Middlewares;
using JARVIS.Infrastructure.ApiService.Setup;
using JARVIS.Infrastructure.Logging;
using SCA.Infrastructure.ApiService.Setup;
using JARVIS.Infrastructure.ApiService.Extensions;
using Dapper;
using JARVIS.Shared.DTOs;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.ConfigureParams(builder.Configuration);

// Agregar el TypeHandler de Dapper para manejar JSON como List<SwitchPortsDTO>
SqlMapper.AddTypeHandler(new JARVIS.Infrastructure.ApiService.Extensions.JsonTypeHandler<List<SwitchPortsDTO>>());
// Agregar el TypeHandler de Dapper para manejar JSON como List<PatchPanelNodesDTO>
SqlMapper.AddTypeHandler(new JARVIS.Infrastructure.ApiService.Extensions.JsonTypeHandler<List<PatchPanelNodesDTO>>());

builder.Services.RegisterServices();
builder.Services.ConfigureSwagger();


builder.Services.AddLoggingServices(builder.Configuration);
builder.Services.Configure<Microsoft.ApplicationInsights.Extensibility.TelemetryConfiguration>(config =>
{
    config.SetAzureTokenCredential(new DefaultAzureCredential());
});

builder.Services.AddApplicationInsightsTelemetry(new Microsoft.ApplicationInsights.AspNetCore.Extensions.ApplicationInsightsServiceOptions
{
    ConnectionString = builder.Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"]
});
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecificOrigin",
        builder => builder.WithOrigins("http://localhost:4200", "http://localhost:57611")
                          .AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowCredentials());
});
builder.Services.AddValidators();




var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(x => x
.AllowAnyOrigin()
.AllowAnyMethod()
.AllowAnyHeader());
app.UseHttpsRedirection();
app.ConfigureSwagger();
app.UseRouting();

app.UseMiddleware<ValidationMiddleware>();
app.MapAuthEndpoints();
app.MapEmployeeEndpoints();
app.MapItemsEndpoints();
app.MapNetworksEndpoints();
app.MapReportingEndpoints();
app.MapOrderEndpoints();
app.MapOrderAccessoryEndpoints();
app.MapCatalogsEndpoints();

app.Run();

internal record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
