using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;

public class IpBlockerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly HashSet<string> _blockedIps = new()
    {
        "123.45.67.89", // example blocked IP
        "111.22.33.44"
       // "::1" //::1 is the IPv6 loopback address, basically the equivalent of 127.0.0.1 in IPv4.the server sees ::1 instead of your public IPv4.
    };

    public IpBlockerMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var ip = context.Connection.RemoteIpAddress?.ToString();
        var protocol = context.Request.Protocol; // this checks protocol
        if (ip != null && _blockedIps.Contains(ip))
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            context.Response.ContentType = "application/json"; 
            var response = new
            {
                message = $"This IP ({ip}) has been blocked."
            };
            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
            return;
        }

        await _next(context);
    }
}
