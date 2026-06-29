using StackExchange.Redis;
using System;

public class RedisConnectionFactory
{
    private readonly Lazy<ConnectionMultiplexer> _connection;
    public RedisConnectionFactory(string configuration)
    {
        _connection = new Lazy<ConnectionMultiplexer>(() =>
        {
            var options = ConfigurationOptions.Parse(configuration);
            options.AbortOnConnectFail = false;
            options.ConnectRetry = 5;
            options.ConnectTimeout = 5000;
            options.SyncTimeout = 5000;
            options.KeepAlive = 60;
            return ConnectionMultiplexer.Connect(options);
        });
    }
    public ConnectionMultiplexer Connection => _connection.Value;
}
