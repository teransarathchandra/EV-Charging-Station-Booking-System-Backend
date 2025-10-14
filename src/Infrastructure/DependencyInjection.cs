using System.Text;
using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Abstractions.Services;
using Infrastructure.Authentication;
using Infrastructure.Authentication.Google;
using Infrastructure.Authorization;
using Infrastructure.Database;
using Infrastructure.Database.Seeders;
using Infrastructure.DomainEvents;
using Infrastructure.Maps;
using Infrastructure.Services;
using Infrastructure.Services.Email;
using Infrastructure.Time;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using SharedKernel;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration) =>
        services
            .AddServices(configuration)
            .AddDatabase(configuration)
            .AddHealthChecks(configuration)
            .AddAuthenticationInternal(configuration)
            .AddAuthorizationInternal()
            .AddSeeding();

    // Adds and configures application services to the dependency injection container.

    private static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();

        services.AddTransient<IDomainEventsDispatcher, DomainEventsDispatcher>();

        services.AddScoped<IQRCodeService, QRCodeService>();

        // Configure email service
        services.Configure<EmailOptions>(configuration.GetSection(EmailOptions.SectionName));
        services.AddScoped<IEmailService, EmailService>();

        // Configure Google Places service
        services.Configure<GooglePlacesOptions>(configuration.GetSection(GooglePlacesOptions.SectionName));
        services.AddHttpClient<IGooglePlacesService, GooglePlacesService>(client =>
            client.Timeout = TimeSpan.FromSeconds(30));
       
        return services;
    // Adds database-related services to the dependency injection container using configuration settings
    }

    private static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        string? connectionString = configuration.GetConnectionString("Database");

        services.AddDbContext<ApplicationDbContext>(
            options => options.UseMongoDB(connectionString!, "ev-charging-points-booking-system"));

        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<ApplicationDbContext>());

        return services;
    // Adds health check services to the dependency injection container using the provided configuration
    }

    private static IServiceCollection AddHealthChecks(this IServiceCollection services, IConfiguration configuration)
    {
        // Configures health checks and adds MongoDB health monitoring to the service collection
        services
            .AddHealthChecks()
            .AddMongoDb(_ => new MongoDB.Driver.MongoClient(configuration.GetConnectionString("Database")!), name: "mongodb");

        return services;
    // Configures JWT Bearer authentication services within the dependency injection container
    }

    private static IServiceCollection AddAuthenticationInternal(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        
        JwtOptions jwtOptions = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()!;
        
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(o =>
            {
                o.RequireHttpsMetadata = false;
                o.TokenValidationParameters = new TokenValidationParameters
                {
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Secret)),
                    ValidIssuer = jwtOptions.Issuer,
                    ValidAudience = jwtOptions.Audience,
                    ClockSkew = TimeSpan.Zero
                };
            });

        services.AddHttpContextAccessor();
        services.AddScoped<IUserContext, UserContext>();
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<ITokenProvider, TokenProvider>();

        // Google OAuth services
        services.Configure<GoogleOAuthOptions>(configuration.GetSection(GoogleOAuthOptions.SectionName));
        services.AddScoped<IGoogleTokenVerifier, GoogleTokenVerifier>();

        return services;
    // Adds internal authorization services to the dependency injection container
    }

    private static IServiceCollection AddAuthorizationInternal(this IServiceCollection services)
    {
        services.AddAuthorization();

        services.AddScoped<PermissionProvider>();
        services.AddScoped<IRolePermissionService, RolePermissionService>();

        services.AddTransient<IAuthorizationHandler, PermissionAuthorizationHandler>();

        services.AddTransient<IAuthorizationPolicyProvider, PermissionAuthorizationPolicyProvider>();

        return services;
    // Adds seeding-related services to the dependency injection container
    }

    private static IServiceCollection AddSeeding(this IServiceCollection services)
    {
        services.AddScoped<UserRoleSeeder>();
        services.AddScoped<UserSeeder>();
        services.AddScoped<EVOwnerSeeder>();
        services.AddScoped<ChargingStationSeeder>();
        services.AddScoped<BookingSeeder>();
        services.AddScoped<DatabaseSeeder>();
        services.AddScoped<IDataSeeder>(sp => sp.GetRequiredService<DatabaseSeeder>());

        return services;
    }
}
