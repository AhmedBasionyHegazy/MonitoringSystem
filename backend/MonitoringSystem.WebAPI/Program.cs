using Hangfire;
using Microsoft.EntityFrameworkCore;
using MonitoringSystem.Application.Interfaces;
using MonitoringSystem.Infrastructure.Persistence;
using MonitoringSystem.WebAPI.Hubs;
using MonitoringSystem.WebAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Configure to listen on HTTP port 5273
builder.WebHost.UseUrls("http://localhost:5273");

// 1. Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

// 2. Hangfire
builder.Services.AddHangfire(x =>
    x.UseSqlServerStorage(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddHangfireServer();

// 3. CORS - Simple and permissive for development
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.SetIsOriginAllowed(_ => true)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// 4. SignalR
builder.Services.AddSignalR();

// 5. Services
builder.Services.AddScoped<IMetricService, MetricService>();
builder.Services.AddScoped<JwtService>();
builder.Services.AddScoped<MetricBroadcastService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// NO HTTPS REDIRECT for local dev
app.UseRouting();
app.UseCors();

app.UseHangfireDashboard();

// Background jobs
RecurringJob.AddOrUpdate<IMetricService>(
    "CollectMetrics",
    service => service.CollectMetricsAsync(),
    Cron.Minutely);

RecurringJob.AddOrUpdate<MetricBroadcastService>(
    "BroadcastMetrics",
    service => service.BroadcastLatestMetric(),
    "*/1 * * * * *");

app.MapControllers();
app.MapHub<MetricsHub>("/metricsHub");

Console.WriteLine("🚀 Server starting on http://localhost:5273");
app.Run();