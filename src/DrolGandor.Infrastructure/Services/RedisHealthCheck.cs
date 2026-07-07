using Microsoft.Extensions.Diagnostics.HealthChecks;
using StackExchange.Redis;

namespace DrolGandor.Infrastructure.Services;

/// <summary>
/// Simple PING-based health check. Registered as optional: if Redis isn't
/// configured (e.g. local dev without Docker), this reports Degraded
/// rather than crashing the health endpoint.
/// </summary>
public class RedisHealthCheck : IHealthCheck
{
    private readonly IConnectionMultiplexer? _connectionMultiplexer;

    public RedisHealthCheck(IServiceProvider serviceProvider)
    {
        _connectionMultiplexer = serviceProvider.GetService(typeof(IConnectionMultiplexer)) as IConnectionMultiplexer;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        if (_connectionMultiplexer is null)
            return HealthCheckResult.Degraded("Redis is not configured.");

        try
        {
            var db = _connectionMultiplexer.GetDatabase();
            var latency = await db.PingAsync();
            return HealthCheckResult.Healthy($"Redis responded in {latency.TotalMilliseconds}ms.");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("Redis ping failed.", ex);
        }
    }
}
