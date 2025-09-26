using System.Text;
using MQTTnet;
using MQTTnet.Protocol;

namespace Yr.Receipt.Api;

public sealed class MqttClientService(
    IMqttClient client,
    ILogger<MqttClientService> logger)
{
    private const string Host = "x8788180.ala.us-east-1.emqxsl.com";
    private const int Port = 8883;
    private const string? Username = "guess_orders_api";
    private const string? Password = "fhsuh8743hjb";
    private readonly SemaphoreSlim _connectLock = new(1, 1);

    public async Task PublishAsync(string topic, string payload,
        MqttQualityOfServiceLevel qos = MqttQualityOfServiceLevel.AtLeastOnce,
        bool retain = false, CancellationToken ct = default)
    {
        await EnsureConnectedAsync(ct);

        var message = new MqttApplicationMessageBuilder()
            .WithTopic(topic)
            .WithPayload(Encoding.UTF8.GetBytes(payload))
            .WithQualityOfServiceLevel(qos)
            .WithRetainFlag(retain)
            .Build();

        await client.PublishAsync(message, ct);
    }

    public async Task SubscribeAsync(string topic,
        MqttQualityOfServiceLevel qos = MqttQualityOfServiceLevel.AtLeastOnce,
        CancellationToken ct = default)
    {
        await EnsureConnectedAsync(ct);

        await client.SubscribeAsync(topic, qos, ct);
    }

    private async Task EnsureConnectedAsync(CancellationToken ct)
    {
        if (client.IsConnected)
            return;

        await _connectLock.WaitAsync(ct);
        try
        {
            if (client.IsConnected)
                return;

            var optionsBuilder = new MqttClientOptionsBuilder()
                .WithClientId("Yr Kiosk Hardware Bridge API")
                .WithTcpServer(Host, Port)
                .WithCleanSession()
                .WithCredentials(Username, Password)
                .WithTlsOptions(options => { options.UseTls(); });

            var options = optionsBuilder.Build();

            await client.ConnectAsync(options, ct);
            client.ConnectedAsync += args =>
            {
                logger.LogInformation("MQTT connected.");
                return Task.CompletedTask;
            };
            client.DisconnectedAsync += args =>
            {
                logger.LogWarning(args.Exception, "MQTT disconnected.");
                return Task.CompletedTask;
            };
        }
        finally
        {
            _connectLock.Release();
        }
    }
}