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

builder.Services.AddPresentationLayerServices(builder.Configuration);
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
