using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Threading.RateLimiting;



var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddScoped<EmployeeRepository>();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// ================= JWT =================
var key = Encoding.UTF8.GetBytes("THIS_IS_A_SUPER_SECRET_KEY_12345");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key)
        };
    });


// ================= RATE LIMITING =================
builder.Services.AddRateLimiter(opt =>
{
    opt.AddPolicy("per-user", context =>
    {
        var username =
            context.User.Identity?.IsAuthenticated == true
                ? context.User.Identity.Name!
                : "anonymous";

        return RateLimitPartition.GetFixedWindowLimiter(
            username,
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 30,
                Window = TimeSpan.FromMinutes(1), //this enables that from sigle IP only 30 request can be passed in a minute
                QueueLimit = 0
            });
    });

    opt.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    //opt.OnRejected = (context, _) =>
    //{
    //    context.HttpContext.Response.Headers["Retry-After"] = "60";
    //    return ValueTask.CompletedTask;
    //};
    opt.OnRejected = async (context, _) =>
    {
        context.HttpContext.Response.Headers["Retry-After"] = "60";
        context.HttpContext.Response.ContentType = "application/json";

        var response = new
        {
            message = "Too many requests from this IP. Please try again after 1 minute."
        };

        await context.HttpContext.Response.WriteAsJsonAsync(response);
    };
});

var app = builder.Build();

app.UseMiddleware<IpBlockerMiddleware>();   // Block specific IPs first
//app.UseMiddleware<RateLimitMiddleware>();  // Then rate-limit per IP

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();
app.UseRateLimiter();

app.MapControllers();

app.Run();
