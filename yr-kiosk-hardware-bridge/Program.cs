using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using MQTTnet;
using MQTTnet.Protocol;
using Yr.Receipt.Api;
using Yr.Receipt.Api.dto;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
builder.Services.AddSingleton<IMqttClient>(_ => new MqttClientFactory().CreateMqttClient());
builder.Services.AddSingleton<MqttClientService>();

builder.Services.AddHealthChecks()
    .AddCheck("basic_health_check",
        new BasicHealthCheck(),
        HealthStatus.Unhealthy,
        new[] { "basic" });

builder.Logging.AddConsole();

var app = builder.Build();

if (app.Environment.IsDevelopment()) 
    app.MapOpenApi();

app.UseHttpsRedirection();

app.MapPost("/hotfolder_order/{agentId:guid}",
        async (ILogger<HotFolderOrderJob> logger,
            HotFolderOrderJob request,
            MqttClientService client,
            [FromRoute(Name = "agentId")] Guid agentId) =>
        {
            logger.LogInformation(
                "Received order request {OrderId}",
                request.HotFolderOrder.OrderId);

            var path = $"/yr/hw/hotfolder_order/print/{agentId}";
            logger.LogInformation(
                "Forwarding to agent {AgentId}",
                agentId);

            var payload = JsonSerializer.Serialize(request);
            await client.PublishAsync(path, payload,
                MqttQualityOfServiceLevel.AtMostOnce);
        })
    .AddEndpointFilter(new StaticTokenFilter("srjguhsie74htsdjfga74"))
    .WithName("PostHardwareAgentOrder");

app.Run();