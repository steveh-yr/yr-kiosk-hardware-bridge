using MQTTnet.Diagnostics.Logger;

namespace Yr.Receipt.Api;

public class MqttServerLogger : IMqttNetLogger
{
    private readonly object _consoleSyncRoot = new();
    
    public void Publish(MqttNetLogLevel logLevel, string source, string message,
        object[] parameters, Exception exception)
    {
        var foregroundColor = logLevel switch
        {
            MqttNetLogLevel.Verbose => ConsoleColor.White,
            MqttNetLogLevel.Info => ConsoleColor.Green,
            MqttNetLogLevel.Warning => ConsoleColor.DarkYellow,
            MqttNetLogLevel.Error => ConsoleColor.Red,
            _ => ConsoleColor.White
        };

        if (parameters?.Length > 0) message = string.Format(message, parameters);

        lock (_consoleSyncRoot)
        {
            Console.ForegroundColor = foregroundColor;
            Console.WriteLine(message);

            if (exception != null) Console.WriteLine(exception);
        } 
    }

    public bool IsEnabled => true;
}