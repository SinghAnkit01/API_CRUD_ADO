using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Threading.Tasks;

public class RateLimitMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IMemoryCache _cache;
    private readonly int _maxRequests = 30;
    private readonly TimeSpan _timeWindow = TimeSpan.FromMinutes(1);

    public RateLimitMiddleware(RequestDelegate next, IMemoryCache cache)
    {
        _next = next;
        _cache = cache;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var ip = context.Connection.RemoteIpAddress?.ToString();
        if (ip != null)
        {
            var key = $"RateLimit_{ip}";
            var count = _cache.Get<int>(key);
            if (count >= _maxRequests)
            {
                context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                await context.Response.WriteAsync("Too many requests from this IP.");
                return;
            }
            _cache.Set(key, count + 1, _timeWindow);
        }

        await _next(context);
    }
}
