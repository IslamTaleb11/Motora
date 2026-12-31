using BusinessLayer.Authorization;
using BusinessLayer.Brevo;
using BusinessLayer.Services;
using DataAccessLayer;
using DataAccessLayer.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Threading.RateLimiting;

namespace Microsoft.Extensions.DependencyInjection
{
    public static class DependencyInjection
    {

        public static IServiceCollection AddPresentationLayerServices(this IServiceCollection services,IConfiguration configuration)
        {
            services.AddControllers();
            services
                .AddDBService(configuration)
                .AddBrevoSettingsService(configuration)
                .AddHttpClientServices()
                .AddCacheSettingsService()
                .AuthenticationAndAddAuthorizationService(configuration)
                .AddRateLimitingService()
                .AddScopedServiceAndRepositoryService(configuration)
                .AddSwaggerService()
                .AddHstsService()
                .AddCorsSettingsService(configuration);

            return services;
        }

        private static IServiceCollection AddDBService(this IServiceCollection services,IConfiguration configuration)
        {

            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            return services;
        }
        private static IServiceCollection AddBrevoSettingsService(this IServiceCollection services,IConfiguration configuration)
        {
            // Bind the hierarchical configuration used by local settings and by modern
            // deployments. Keep the flat environment-variable fallback because existing
            // production deployments set BREVO_API_KEY directly; it is not a child of the
            // BrevoSettings section and therefore is not populated by section binding.
            services.Configure<BrevoSettings>(options =>
            {
                configuration.GetSection("BrevoSettings").Bind(options);

                if (string.IsNullOrWhiteSpace(options.ApiKey))
                {
                    options.ApiKey = configuration["BREVO_API_KEY"] ?? string.Empty;
                }
            });
            return services;
        }
        private static IServiceCollection AddHttpClientServices(this IServiceCollection services)
        {
            services.AddHttpClient<IEmailService, BrevoEmailService>(
            client =>
            {
                client.BaseAddress = new Uri(
                    "https://api.brevo.com/v3/");

                client.DefaultRequestHeaders.Add(
                    "accept",
                    "application/json");
            });
            return services;
        }
        private static IServiceCollection AddCacheSettingsService(this IServiceCollection services)
        {
            services.AddMemoryCache();

            return services;
        }
        private static IServiceCollection AuthenticationAndAddAuthorizationService(this IServiceCollection services,IConfiguration configuration)
        {
            // JWT Bearer authentication so login/register tokens are validated
            // on protected endpoints ([Authorize]).
            var jwtKey = configuration["JwtOptions:SecurityKey"] ?? "";
            var jwtIssuer = configuration["JwtOptions:Issuer"] ?? "Motora";
            var jwtAudience = configuration["JwtOptions:Audience"] ?? "Motora";

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = jwtIssuer,
                        ValidAudience = jwtAudience,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
                        ClockSkew = TimeSpan.Zero,
                    };
                });
            services.AddHttpContextAccessor();

            services.AddAuthorization(options =>
            {
                // Register exactly one role-based policy per permission, containing
                // every role that is allowed to use that permission.
                var allPermissions = RolePermissions.Map
                    .SelectMany(entry => entry.Value)
                    .Distinct();

                foreach (var permission in allPermissions)
                {
                    var allowedRoles = RolePermissions.Map
                        .Where(entry => entry.Value.Contains(permission))
                        .Select(entry => entry.Key.ToString())
                        .ToArray();

                    options.AddPolicy(permission, policy =>
                    {
                        policy.RequireRole(allowedRoles);
                    });
                }

                // Secure every endpoint by default: unauthenticated calls receive 401,
                // even if a controller action forgot an explicit [Authorize] attribute.
                options.FallbackPolicy = new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .Build();
            });


            return services;
        }
        private static IServiceCollection AddRateLimitingService(this IServiceCollection services)
        {
            var globalLimiterExcludedPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "/api/auth/login",
                "/api/auth/register",
                "/api/auth/forgot-password",
                "/api/auth/verify-email",
                "/api/auth/resend-verification"
            };

            services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

                options.OnRejected = async (context, cancellationToken) =>
                {
                    var path = context.HttpContext.Request.Path.Value ?? string.Empty;

                    context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                    context.HttpContext.Response.Headers.RetryAfter = "60";

                    if (path.Equals("/api/auth/resend-verification", StringComparison.OrdinalIgnoreCase))
                    {
                        await context.HttpContext.Response.WriteAsJsonAsync(
                            new { message = "Too many verification email requests. Please wait 1 minute before trying again." },
                            cancellationToken);
                        return;
                    }

                    await context.HttpContext.Response.WriteAsJsonAsync(
                        new { message = "Too many requests. Please try again later." },
                        cancellationToken);
                };

                // Global limiter applies to all endpoints except authentication endpoints
                // that have their own policies or verification-token handling.
                options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
                {
                    var remoteIp = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

                    if (globalLimiterExcludedPaths.Contains(httpContext.Request.Path.Value ?? string.Empty))
                        return RateLimitPartition.GetNoLimiter<string>("excluded");

                    return RateLimitPartition.GetTokenBucketLimiter(remoteIp, _ => new TokenBucketRateLimiterOptions
                    {
                        TokenLimit = 60,
                        TokensPerPeriod = 60,
                        ReplenishmentPeriod = TimeSpan.FromMinutes(1),
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        QueueLimit = 0,
                        AutoReplenishment = true
                    });
                });

                // Specific stricter policies for sensitive endpoints
                options.AddPolicy("LoginPolicy", httpContext =>
                {
                    var remoteIp = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                    return RateLimitPartition.GetTokenBucketLimiter(remoteIp, _ => new TokenBucketRateLimiterOptions
                    {
                        TokenLimit = 10,
                        TokensPerPeriod = 10,
                        ReplenishmentPeriod = TimeSpan.FromMinutes(1),
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        QueueLimit = 0,
                        AutoReplenishment = true
                    });
                });

                options.AddPolicy("RegisterPolicy", httpContext =>
                {
                    var remoteIp = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                    return RateLimitPartition.GetTokenBucketLimiter(remoteIp, _ => new TokenBucketRateLimiterOptions
                    {
                        TokenLimit = 10,
                        TokensPerPeriod = 10,
                        ReplenishmentPeriod = TimeSpan.FromMinutes(3),
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        QueueLimit = 0,
                        AutoReplenishment = true
                    });
                });

                options.AddPolicy("ResendVerificationPolicy", httpContext =>
                {
                    var remoteIp = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                    return RateLimitPartition.GetTokenBucketLimiter(remoteIp, _ => new TokenBucketRateLimiterOptions
                    {
                        TokenLimit = 1,
                        TokensPerPeriod = 1,
                        ReplenishmentPeriod = TimeSpan.FromMinutes(1),
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        QueueLimit = 0,
                        AutoReplenishment = true
                    });
                });

                options.AddPolicy("ForgotPasswordPolicy", httpContext =>
                {
                    var remoteIp = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                    return RateLimitPartition.GetTokenBucketLimiter(remoteIp, _ => new TokenBucketRateLimiterOptions
                    {
                        TokenLimit = 1,
                        TokensPerPeriod = 1,
                        ReplenishmentPeriod = TimeSpan.FromMinutes(1),
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        QueueLimit = 0,
                        AutoReplenishment = true
                    });
                });


            });

            return services;
        }
        private static IServiceCollection AddScopedServiceAndRepositoryService(this IServiceCollection services,IConfiguration configuration)
        {
            services.AddScoped<AuthRepository>();
            services.AddScoped<GeneralSettingsRepository>();
            services.AddScoped<GeneralSettingsService>();
            services.AddScoped<AuthService>();
            services.AddScoped<EmailService>();
            services.AddScoped<CustomerService>();
            services.AddScoped<CustomerRepository>();
            // Suppliers
            services.AddScoped<DataAccessLayer.Repositories.SupplierRepository>();
            services.AddScoped<BusinessLayer.Services.SupplierService>();
            services.AddScoped<DataAccessLayer.Repositories.PartBrandRepository>();
            services.AddScoped<BusinessLayer.Services.PartBrandService>();
            services.AddScoped<DataAccessLayer.Repositories.PartCategoryRepository>();
            services.AddScoped<BusinessLayer.Services.PartCategoryService>();
            services.AddScoped<DataAccessLayer.Repositories.PaymentMethodRepository>();
            services.AddScoped<BusinessLayer.Services.PaymentMethodService>();
            services.AddScoped<DataAccessLayer.Repositories.PartRepository>();
            services.AddScoped<BusinessLayer.Services.PartService>();
            services.AddScoped<DataAccessLayer.Repositories.SupplierPartRepository>();
            services.AddScoped<BusinessLayer.Services.SupplierPartService>();
            services.AddScoped<DataAccessLayer.Repositories.PartsPurchaseRepository>();
            services.AddScoped<BusinessLayer.Services.PartsPurchaseService>();
            services.AddScoped<DataAccessLayer.Repositories.StockMovementRepository>();
            services.AddScoped<BusinessLayer.Services.StockMovementService>();
            services.AddScoped<DataAccessLayer.Repositories.StockReservationRepository>();
            services.AddScoped<BusinessLayer.Services.StockReservationService>();
            services.AddScoped<VehicleService>();
            services.AddScoped<DataAccessLayer.Repositories.VehicleRepository>();
            services.AddScoped<EmployeeService>();
            services.AddScoped<EmployeeRepository>();
            services.AddScoped<UserService>();
            services.AddScoped<UserRepository>();
            // Register employee services and repository
            services.AddScoped<BusinessLayer.Services.EmployeeService>();
            services.AddScoped<DataAccessLayer.Repositories.EmployeeRepository>();
            // Appointments
            services.AddScoped<DataAccessLayer.Repositories.AppointmentRepository>();
            services.AddScoped<BusinessLayer.Services.AppointmentService>();
            // Customer complaints
            services.AddScoped<DataAccessLayer.Repositories.CustomerComplaintRepository>();
            services.AddScoped<BusinessLayer.Services.CustomerComplaintService>();
            // Vehicle check-ins
            services.AddScoped<DataAccessLayer.Repositories.VehicleCheckInRepository>();
            services.AddScoped<BusinessLayer.Services.VehicleCheckInService>();
            // Repair order employee work sessions
            services.AddScoped<RepairOrderServiceEmployeeWorkSessionsRepository>();
            services.AddScoped<RepairOrderServiceEmployeeWorkSessionsService>();
            // Repair order service employee additional hours
            services.AddScoped<RepairOrderServiceEmployeeAdditionalHoursRepository>();
            services.AddScoped<RepairOrderServiceEmployeeAdditionalHoursService>();
            // Vehicle repairs
            services.AddScoped<VehicleRepairRepository>();
            services.AddScoped<VehicleRepairService>();
            // Repair order amendments
            services.AddScoped<RepairOrderAmendmentRepository>();
            services.AddScoped<RepairOrderAmendmentService>();
            services.AddScoped<RepairOrderAmendmentServiceEmployeeWorkSessionsRepository>();
            services.AddScoped<RepairOrderAmendmentWorkSessionsService>();
            services.AddScoped<RepairOrderAmendmentAdditionalHoursRepository>();
            services.AddScoped<RepairOrderAmendmentAdditionalHoursService>();
            // Repair order employee earnings
            services.AddScoped<RepairOrderEmployeeEarningRepository>();
            services.AddScoped<RepairOrderEmployeeEarningService>();
            services.AddScoped<RepairOrderEmployeeEarningDetailRepository>();
            services.AddScoped<RepairOrderEmployeeEarningDetailService>();
            // Payrolls
            services.AddScoped<PayrollRepository>();
            services.AddScoped<PayrollService>();
            services.AddScoped<PayrollDetailRepository>();
            services.AddScoped<PayrollDetailService>();
            services.AddScoped<EmployeePaymentRepository>();
            services.AddScoped<EmployeePaymentService>();
            // Dashboard
            services.AddScoped<DashboardRepository>();
            services.AddScoped<DashboardService>();
            services.AddScoped<MechanicDashboardRepository>();
            services.AddScoped<MechanicDashboardService>();
            // Repair order invoices
            services.AddScoped<RepairOrderInvoiceRepository>();
            services.AddScoped<RepairOrderInvoiceService>();
            services.AddScoped<RepairOrderPaymentRepository>();
            services.AddScoped<RepairOrderPaymentService>();

            // Blob storage for vehicle damage photos (private container + SAS read URLs)
            services.Configure<BusinessLayer.Storage.AzureBlobOptions>(
                configuration.GetSection(BusinessLayer.Storage.AzureBlobOptions.SectionName));
            services.AddSingleton<BusinessLayer.Storage.IBlobStorage, BusinessLayer.Storage.AzureBlobStorage>();
            // Vehicle inspections
            services.AddScoped<DataAccessLayer.Repositories.VehicleInspectionRepository>();
            services.AddScoped<BusinessLayer.Services.VehicleInspectionService>();
            services.AddScoped<DataAccessLayer.Repositories.RepairOrderRepository>();
            services.AddScoped<BusinessLayer.Services.RepairOrderService>();
            services.AddScoped<DataAccessLayer.Repositories.ServiceRepository>();
            services.AddScoped<BusinessLayer.Services.ServiceService>();
            services.AddScoped<DataAccessLayer.Repositories.InspectionItemRepository>();
            services.AddScoped<BusinessLayer.Services.InspectionItemService>();

            return services;
        }
        private static IServiceCollection AddSwaggerService(this IServiceCollection services)
        {

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(options =>
            {
                options.EnableAnnotations();
                // Use full type names to avoid schemaId collisions for nested enums
                // (e.g. AppointmentStatusEnum+enStatus vs CheckInStatusEnum+enStatus).
                options.CustomSchemaIds(type => (type.FullName ?? type.Name).Replace("+", "."));

                options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = Microsoft.OpenApi.Models.ParameterLocation.Header,
                    Description = "Enter your JWT access token."
                });

                options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
                {
                    {
                        new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                        {
                            Reference = new Microsoft.OpenApi.Models.OpenApiReference
                            {
                                Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        Array.Empty<string>()
                    }
                });
            });

            return services;
        }
        private static IServiceCollection AddHstsService(this IServiceCollection services)
        {
            services.AddHsts(options =>
            {
                options.Preload = true;
                options.IncludeSubDomains = true;
                options.MaxAge = TimeSpan.FromDays(365);
            });
            return services;
        }
        private static IServiceCollection AddCorsSettingsService(this IServiceCollection services,IConfiguration configuration)
        {
            var frontendUrl = configuration["FrontendUrl"]
                     ?? throw new InvalidOperationException("FrontendUrl is not configured.");

            // The site is reachable through both hostnames. The browser Origin header
            // includes the www subdomain, so allowing only the apex domain does not match
            // requests made from https://www.motora.software.
            var frontendOrigins = new[]
            {
                frontendUrl.TrimEnd('/'),
                "https://motora.software",
                "https://www.motora.software"
            };

            services.AddCors(options =>
            {
                options.AddPolicy("Frontend", policy =>
                    policy.WithOrigins(frontendOrigins)
                        .AllowAnyHeader()
                        .AllowAnyMethod());
            }       );

            return services;
        }
    }
}


