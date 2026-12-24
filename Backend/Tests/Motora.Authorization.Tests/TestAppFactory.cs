using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BusinessLayer.Authorization;
using DataAccessLayer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Tokens;
using Shared.Enums;

namespace Motora.Authorization.Tests;

public sealed class TestAppFactory : WebApplicationFactory<Program>
{
    public const string SigningKey = "motora-authorization-tests-signing-key-0123456789";

    private readonly string _databaseName = $"MotoraAuthTests_{Guid.NewGuid():N}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        // UseSetting feeds the host configuration that WebApplicationBuilder reads
        // while Program.cs is executing (ConfigureAppConfiguration runs too late
        // for values captured at startup).
        builder.UseSetting("FrontendUrl", "http://localhost:5173");
        builder.UseSetting("JwtOptions:Issuer", "Motora");
        builder.UseSetting("JwtOptions:Audience", "Motora");
        builder.UseSetting("JwtOptions:SecurityKey", SigningKey);
        builder.UseSetting("ConnectionStrings:DefaultConnection", "Server=localhost;Database=MotoraAuthTests;Trusted_Connection=True;");
        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["FrontendUrl"] = "http://localhost:5173",
                ["JwtOptions:Issuer"] = "Motora",
                ["JwtOptions:Audience"] = "Motora",
                ["JwtOptions:SecurityKey"] = SigningKey,
                ["ConnectionStrings:DefaultConnection"] = "Server=localhost;Database=MotoraAuthTests;Trusted_Connection=True;",
            });
        });
        builder.ConfigureServices(services =>
        {
            var toRemove = services.Where(descriptor =>
                    descriptor.ServiceType == typeof(DbContextOptions<AppDbContext>) ||
                    descriptor.ServiceType == typeof(DbContextOptions) ||
                    (descriptor.ServiceType.IsGenericType &&
                     descriptor.ServiceType.GetGenericTypeDefinition().Name == "IDbContextOptionsConfiguration`1"))
                .ToList();
            foreach (var descriptor in toRemove)
                services.Remove(descriptor);

            services.RemoveAll<AppDbContext>();
            services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase(_databaseName));
        });
    }

    public void Seed(Action<AppDbContext> seed)
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        seed(db);
        db.SaveChanges();
    }

    public static string CreateToken(
        string role,
        int userId = 1,
        int employeeId = 1,
        int? roleId = null,
        bool includePermissionClaims = true,
        IEnumerable<string>? overridePermissions = null,
        bool emailVerified = true)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId.ToString()),
            new("employee_id", employeeId.ToString()),
            new(ClaimTypes.Role, role),
            new("role_id", (roleId ?? (int)Enum.Parse<RoleEnum>(role)).ToString()),
        };
        if (emailVerified)
        {
            claims.Add(new Claim("email_verified_at", DateTime.UtcNow.ToString("O")));
        }
        if (includePermissionClaims)
        {
            foreach (var permission in overridePermissions ?? RolePermissions.GetPermissions(role))
            {
                claims.Add(new Claim("permission", permission));
            }
        }

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SigningKey)),
            SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: "Motora",
            audience: "Motora",
            claims: claims,
            notBefore: DateTime.UtcNow.AddMinutes(-1),
            expires: DateTime.UtcNow.AddMinutes(15),
            signingCredentials: credentials);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
