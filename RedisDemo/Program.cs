using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddEnvironmentVariables();

builder.Services.AddControllers();

var redisConn = builder.Configuration["REDIS_CONNECTION"] ?? "localhost:6379";

builder.Services.AddSingleton<RedisConnectionFactory>(sp => new RedisConnectionFactory(redisConn));
builder.Services.AddSingleton<IConnectionMultiplexer>(sp => sp.GetRequiredService<RedisConnectionFactory>().Connection);
builder.Services.AddStackExchangeRedisCache(options => options.Configuration = redisConn);
builder.Services.AddSingleton<RedisCacheService>();
builder.Services.AddSingleton<DistributedLockService>();
builder.Services.AddHealthChecks().AddRedis(redisConn, name: "redis");

var app = builder.Build();
app.MapControllers();
app.MapHealthChecks("/health");
app.Run();
