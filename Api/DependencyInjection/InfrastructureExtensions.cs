using Api.Middlewares;
using Core.Application.Interfaces.RepositoryAbstractions;
using Core.Application.Interfaces.ServiceAbstractions;
using Core.Domain.Entities.Identity;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Api.DependencyInjection
{
    public static class InfrastructureExtensions
    {
        public static IServiceCollection AddDatabaseService(this IServiceCollection services, IConfiguration config)
        {
            services.AddDbContext<TenantStoreDbContext>(opt =>
                opt.UseNpgsql(config.GetConnectionString("DefaultConnection"), npgsqlOptions =>
                    npgsqlOptions.MigrationsHistoryTable("__EFMigrationsHistory_Tenant")));
            services.AddDbContext<AppMonitorDbContext>(opt => 
                opt.UseNpgsql(config.GetConnectionString("DefaultConnection"), npgsqlOptions =>
                    npgsqlOptions.MigrationsHistoryTable("__EFMigrationsHistory_App")));

            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = config.GetConnectionString("Redis");
            });

            return services;
        }



        public static IServiceCollection AddAuth(this IServiceCollection services, IConfiguration config)
        {
            var jwtKey = config["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key not configured");

            if (jwtKey.Length < 32)
                throw new InvalidOperationException("JWT Key must be at least 32 characters long");

            // 1. Identity first
            services.AddIdentity<User, Role>(options =>
            {
                options.Password.RequiredLength = 8;
                options.User.RequireUniqueEmail = false;
            })
            .AddEntityFrameworkStores<AppMonitorDbContext>()
            .AddSignInManager<SignInManager<User>>()
            .AddUserManager<UserManager<User>>()
            .AddRoleManager<RoleManager<Role>>();

            // 2. JWT registered last, explicitly setting it as default
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
                .AddJwtBearer(opts =>
                {
                    opts.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = config["Jwt:Issuer"],
                        ValidAudience = config["Jwt:Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
                    };

                    opts.Events = new JwtBearerEvents
                    {
                        OnAuthenticationFailed = context =>
                        {
                            var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
                            logger.LogError(context.Exception, "Authentication failed: {Message}", context.Exception.Message);
                            return Task.CompletedTask;
                        },
                        OnTokenValidated = context =>
                        {
                            var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
                            logger.LogInformation("Token validated successfully");
                            return Task.CompletedTask;
                        }
                    };
                });

            services.AddAuthorization();
            services.AddScoped<IAuthorizationHandler, AppPermissionHandler>();

            return services;
        }

        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddScoped<IAppRepository, AppRepository>();
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

            // Services
            services.AddScoped<IHealthCheckService, HealthCheckService>();
            services.AddScoped<IIncidentService, IncidentService>();
            services.AddScoped<IDbConnectionFactory, DbConnectionFactory>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddTransient<ITokenService, TokenService>();
            services.AddScoped<IMetricsService, MetricsService>();
            services.AddScoped<IApplicationService, ApplicationService>();
            services.AddScoped<INotificationService, NotificationService>();
            services.AddScoped<IPermissionCacheService, PermissionCacheService>();
            services.AddScoped<ITenantService, TenantService>();
            //services.AddScoped<IAlertService, AlertService>();

            // Background worker
            services.AddHostedService<MonitoringWorker>();
            services.AddHostedService<DbCleanupWorker>();



            services.AddHttpClient("monitor", client =>
            {
                client.Timeout = TimeSpan.FromSeconds(30); // must be > retry total time
                client.DefaultRequestHeaders.Add("User-Agent", "AppMonitor/1.0");
            })
            .AddStandardResilienceHandler(options =>
            {
                options.Retry.MaxRetryAttempts = 2;
                options.Retry.Delay = TimeSpan.FromSeconds(2);
                options.CircuitBreaker.SamplingDuration = TimeSpan.FromSeconds(30);
                options.AttemptTimeout.Timeout = TimeSpan.FromSeconds(10);
            });

            return services;
        }
    }
}
