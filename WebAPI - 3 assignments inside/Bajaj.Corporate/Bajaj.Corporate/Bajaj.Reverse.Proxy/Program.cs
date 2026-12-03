using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRateLimiter(options =>
{
    // Return HTTP 429 Too Many Requests instead of the default 503
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    // Define a named policy (e.g., Fixed Window: 10 requests per 10 seconds)
    options.AddFixedWindowLimiter("fixedPolicy", opt =>
    {
        opt.PermitLimit = 10;
        opt.Window = TimeSpan.FromSeconds(10);
        opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        opt.QueueLimit = 2; // Optional: queues up to 2 excess requests
    });
});

// 1. Add Rate Limiting Policies

// 2. Add YARP and load routes/clusters from appsettings.json
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.UseRateLimiter();
app.MapReverseProxy();

app.Run();
