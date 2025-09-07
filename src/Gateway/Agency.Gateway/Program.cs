using Serilog;
using Agency.Gateway.Middleware;
using Agency.Gateway.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
builder.Host.UseSerilog((context, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration));

// Add services
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

// Add authentication
builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.Authority = builder.Configuration["Authentication:Authority"];
        options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
        {
            ValidateAudience = false,
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Authentication:Authority"],
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Add rate limiting (commented out for now - can be added later)
// builder.Services.AddRateLimiter(options =>
// {
//     options.AddFixedWindowLimiter("AgencyPolicy", limiterOptions =>
//     {
//         limiterOptions.PermitLimit = 100;
//         limiterOptions.Window = TimeSpan.FromMinutes(1);
//         limiterOptions.QueueProcessingOrder = System.Threading.RateLimiting.QueueProcessingOrder.OldestFirst;
//         limiterOptions.QueueLimit = 10;
//     });
// });

// Add health checks
builder.Services.AddHealthChecks();

// Add memory cache
builder.Services.AddMemoryCache();

// Add custom services
builder.Services.AddGatewayServices(builder.Configuration);

var app = builder.Build();

// Configure middleware pipeline
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseSerilogRequestLogging();

app.UseRouting();

app.UseCors();

app.UseAuthentication();
app.UseAuthorization();

// app.UseRateLimiter();

// Custom middleware
app.UseMiddleware<AgencyIsolationMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<ErrorHandlingMiddleware>();

// Health checks
app.MapHealthChecks("/health");

// YARP reverse proxy
app.MapReverseProxy();

app.Run();
