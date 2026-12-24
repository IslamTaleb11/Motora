using BusinessLayer.Authorization;
using BusinessLayer.Brevo;
using BusinessLayer.Services;
using Microsoft.AspNetCore.Authorization;
using DataAccessLayer;
using DataAccessLayer.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Swashbuckle.AspNetCore.Annotations;
using System.Text;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<AuthRepository>();
builder.Services.AddScoped<GeneralSettingsRepository>();
builder.Services.AddScoped<GeneralSettingsService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<EmailService>();

// Bind the hierarchical configuration used by local settings and by modern
// deployments. Keep the flat environment-variable fallback because existing
// production deployments set BREVO_API_KEY directly; it is not a child of the
// BrevoSettings section and therefore is not populated by section binding.
builder.Services.Configure<BrevoSettings>(options =>
{
    builder.Configuration.GetSection("BrevoSettings").Bind(options);

    if (string.IsNullOrWhiteSpace(options.ApiKey))
    {
        options.ApiKey = builder.Configuration["BREVO_API_KEY"] ?? string.Empty;
    }
});

builder.Services.AddHttpClient<IEmailService, BrevoEmailService>(
    client =>
    {
        client.BaseAddress = new Uri(
            "https://api.brevo.com/v3/");

        client.DefaultRequestHeaders.Add(
            "accept",
            "application/json");
    });

builder.Services.AddMemoryCache();

// JWT Bearer authentication so login/register tokens are validated
// on protected endpoints ([Authorize]).
var jwtKey = builder.Configuration["JwtOptions:SecurityKey"] ?? "";
var jwtIssuer = builder.Configuration["JwtOptions:Issuer"] ?? "Motora";
var jwtAudience = builder.Configuration["JwtOptions:Audience"] ?? "Motora";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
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
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, CurrentUser>();
builder.Services.AddSingleton<IAuthorizationHandler, PermissionAuthorizationHandler>();

builder.Services.AddAuthorization(options =>
{
    foreach (var permission in Permissions.All)
    {
        options.AddPolicy(permission, policy =>
        {
            policy.RequireAuthenticatedUser();
            policy.AddRequirements(new PermissionRequirement(permission));
        });
    }

    // Secure every endpoint by default: unauthenticated calls receive 401,
    // even if a controller action forgot an explicit [Authorize] attribute.
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

var globalLimiterExcludedPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
{
    "/api/auth/login",
    "/api/auth/register",
    "/api/auth/forgot-password",
    "/api/auth/verify-email",
    "/api/auth/resend-verification"
};

builder.Services.AddRateLimiter(options =>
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

builder.Services.AddControllers();
builder.Services.AddScoped<CustomerService>();
builder.Services.AddScoped<CustomerRepository>();
// Suppliers
builder.Services.AddScoped<DataAccessLayer.Repositories.SupplierRepository>();
builder.Services.AddScoped<BusinessLayer.Services.SupplierService>();
builder.Services.AddScoped<DataAccessLayer.Repositories.PartBrandRepository>();
builder.Services.AddScoped<BusinessLayer.Services.PartBrandService>();
builder.Services.AddScoped<DataAccessLayer.Repositories.PartCategoryRepository>();
builder.Services.AddScoped<BusinessLayer.Services.PartCategoryService>();
builder.Services.AddScoped<DataAccessLayer.Repositories.PaymentMethodRepository>();
builder.Services.AddScoped<BusinessLayer.Services.PaymentMethodService>();
builder.Services.AddScoped<DataAccessLayer.Repositories.PartRepository>();
builder.Services.AddScoped<BusinessLayer.Services.PartService>();
builder.Services.AddScoped<DataAccessLayer.Repositories.SupplierPartRepository>();
builder.Services.AddScoped<BusinessLayer.Services.SupplierPartService>();
builder.Services.AddScoped<DataAccessLayer.Repositories.PartsPurchaseRepository>();
builder.Services.AddScoped<BusinessLayer.Services.PartsPurchaseService>();
builder.Services.AddScoped<DataAccessLayer.Repositories.StockMovementRepository>();
builder.Services.AddScoped<BusinessLayer.Services.StockMovementService>();
builder.Services.AddScoped<DataAccessLayer.Repositories.StockReservationRepository>();
builder.Services.AddScoped<BusinessLayer.Services.StockReservationService>();
builder.Services.AddScoped<VehicleService>();
builder.Services.AddScoped<DataAccessLayer.Repositories.VehicleRepository>();
builder.Services.AddScoped<EmployeeService>();
builder.Services.AddScoped<EmployeeRepository>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<UserRepository>();
// Register employee services and repository
builder.Services.AddScoped<BusinessLayer.Services.EmployeeService>();
builder.Services.AddScoped<DataAccessLayer.Repositories.EmployeeRepository>();
// Appointments
builder.Services.AddScoped<DataAccessLayer.Repositories.AppointmentRepository>();
builder.Services.AddScoped<BusinessLayer.Services.AppointmentService>();
// Customer complaints
builder.Services.AddScoped<DataAccessLayer.Repositories.CustomerComplaintRepository>();
builder.Services.AddScoped<BusinessLayer.Services.CustomerComplaintService>();
// Vehicle check-ins
builder.Services.AddScoped<DataAccessLayer.Repositories.VehicleCheckInRepository>();
builder.Services.AddScoped<BusinessLayer.Services.VehicleCheckInService>();
// Repair order employee work sessions
builder.Services.AddScoped<RepairOrderServiceEmployeeWorkSessionsRepository>();
builder.Services.AddScoped<RepairOrderServiceEmployeeWorkSessionsService>();
// Repair order service employee additional hours
builder.Services.AddScoped<RepairOrderServiceEmployeeAdditionalHoursRepository>();
builder.Services.AddScoped<RepairOrderServiceEmployeeAdditionalHoursService>();
// Vehicle repairs
builder.Services.AddScoped<VehicleRepairRepository>();
builder.Services.AddScoped<VehicleRepairService>();
// Repair order amendments
builder.Services.AddScoped<RepairOrderAmendmentRepository>();
builder.Services.AddScoped<RepairOrderAmendmentService>();
builder.Services.AddScoped<RepairOrderAmendmentServiceEmployeeWorkSessionsRepository>();
builder.Services.AddScoped<RepairOrderAmendmentWorkSessionsService>();
builder.Services.AddScoped<RepairOrderAmendmentAdditionalHoursRepository>();
builder.Services.AddScoped<RepairOrderAmendmentAdditionalHoursService>();
// Repair order employee earnings
builder.Services.AddScoped<RepairOrderEmployeeEarningRepository>();
builder.Services.AddScoped<RepairOrderEmployeeEarningService>();
builder.Services.AddScoped<RepairOrderEmployeeEarningDetailRepository>();
builder.Services.AddScoped<RepairOrderEmployeeEarningDetailService>();
// Payrolls
builder.Services.AddScoped<PayrollRepository>();
builder.Services.AddScoped<PayrollService>();
builder.Services.AddScoped<PayrollDetailRepository>();
builder.Services.AddScoped<PayrollDetailService>();
builder.Services.AddScoped<EmployeePaymentRepository>();
builder.Services.AddScoped<EmployeePaymentService>();
// Dashboard
builder.Services.AddScoped<DashboardRepository>();
builder.Services.AddScoped<DashboardService>();
// Repair order invoices
builder.Services.AddScoped<RepairOrderInvoiceRepository>();
builder.Services.AddScoped<RepairOrderInvoiceService>();
builder.Services.AddScoped<RepairOrderPaymentRepository>();
builder.Services.AddScoped<RepairOrderPaymentService>();

// Blob storage for vehicle damage photos (private container + SAS read URLs)
builder.Services.Configure<BusinessLayer.Storage.AzureBlobOptions>(
    builder.Configuration.GetSection(BusinessLayer.Storage.AzureBlobOptions.SectionName));
builder.Services.AddSingleton<BusinessLayer.Storage.IBlobStorage, BusinessLayer.Storage.AzureBlobStorage>();
// Vehicle inspections
builder.Services.AddScoped<DataAccessLayer.Repositories.VehicleInspectionRepository>();
builder.Services.AddScoped<BusinessLayer.Services.VehicleInspectionService>();
builder.Services.AddScoped<DataAccessLayer.Repositories.RepairOrderRepository>();
builder.Services.AddScoped<BusinessLayer.Services.RepairOrderService>();
builder.Services.AddScoped<DataAccessLayer.Repositories.ServiceRepository>();
builder.Services.AddScoped<BusinessLayer.Services.ServiceService>();
builder.Services.AddScoped<DataAccessLayer.Repositories.InspectionItemRepository>();
builder.Services.AddScoped<BusinessLayer.Services.InspectionItemService>();





// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c => c.EnableAnnotations());

var frontendUrl = builder.Configuration["FrontendUrl"]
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

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins(frontendOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod());
});

builder.Services.AddHsts(options =>
{
    options.Preload = true;
    options.IncludeSubDomains = true;
    options.MaxAge = TimeSpan.FromDays(365);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseSwagger();
//app.UseSwaggerUI();

// In Development the Vite frontend calls the backend over plain HTTP,
// so skip HTTPS/HSTS redirection during development. In production enforce HSTS
// and redirect HTTP -> HTTPS.
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseCors("Frontend");

app.UseMiddleware<PresentationLayer.Middleware.ForbiddenAccessMiddleware>();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// Enable rate limiting middleware
app.UseRateLimiter();

// Blocks authenticated users whose JWT has no "email_verified_at" claim.
// Anonymous calls (login/register) and unauthenticated requests pass through.
app.UseMiddleware<PresentationLayer.Middleware.EmailVerifiedMiddleware>();

// Global error handling should be earliest in pipeline to catch downstream exceptions.
//app.UseMiddleware<PresentationLayer.Middleware.ErrorHandlingMiddleware>();

app.MapControllers();

app.Run();

/// <summary>
/// Exposed so integration tests can host the real application pipeline.
/// </summary>
public partial class Program { }
