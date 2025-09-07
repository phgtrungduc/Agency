using Agency.Shared.EventBus.Abstractions;
using Agency.Shared.EventBus.RabbitMQ;
using Agency.AgencyService.Mappings;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Agency.AgencyService.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAgencyServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Add AutoMapper
        services.AddAutoMapper(typeof(AgencyMappingProfile));

        // Add JWT Authentication
        var jwtKey = configuration["Jwt:SecretKey"] ?? "YourSuperSecretKeyThatIsAtLeast32CharactersLong!";
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(jwtKey)),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };
            });

        // Add RabbitMQ
        services.Configure<RabbitMQOptions>(configuration.GetSection("RabbitMQ"));
        services.AddSingleton<IEventBus, RabbitMQEventBus>();

        // Add application services
        services.AddScoped<Services.IAgencyManagementService, Services.AgencyManagementService>();

        return services;
    }
}
