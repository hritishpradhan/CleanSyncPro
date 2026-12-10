using System;
using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Services.Implementations;
using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Services.Interfaces;
using CleanSyncPro.Frontend.Extensions.IdentityAccessManagement;
using CleanSyncPro.Frontend.Services.IdentityAccessManagement;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace CleanSyncPro.Frontend
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var configuration = builder.Configuration;

            // Register DbContext (optional, mostly used by backend)
            builder.Services.AddDbContext<CleanSyncPro.Backend.Data.AppDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            // Logging
            builder.Services.AddLogging();

            // MVC Services with custom view locations
            builder.Services.AddControllersWithViews()
                .AddRazorOptions(options =>
                {
                    options.ViewLocationExpanders.Add(new IamViewLocationExpander());
                });

            // HTTP Context and Session
            builder.Services.AddHttpContextAccessor();

            // ✅ CRITICAL: Distributed Memory Cache for Session Storage
            builder.Services.AddDistributedMemoryCache();

            // ✅ ENHANCED SESSION CONFIGURATION - FIXED CONFLICTS
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
                options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
                options.Cookie.SameSite = SameSiteMode.Lax;
                options.Cookie.Name = "CleanSyncSession";
                options.IOTimeout = TimeSpan.FromMinutes(1); // ✅ ADDED: Session operation timeout
                options.Cookie.MaxAge = TimeSpan.FromHours(24); // ✅ ADDED: Explicit cookie lifetime
            });

            // ✅ ENHANCED ANTIFORGERY CONFIGURATION - MATCHED TO SESSION
            // ✅ CORRECTED ANTIFORGERY CONFIGURATION
            builder.Services.AddAntiforgery(options =>
            {
                options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
                options.Cookie.SameSite = SameSiteMode.Lax;
                options.Cookie.HttpOnly = true;
                options.FormFieldName = "__RequestVerificationToken";
                options.HeaderName = "RequestVerificationToken";
                options.SuppressXFrameOptionsHeader = false;
            });



            // ✅ AUTHENTICATION CONFIGURATION - MATCHED TO SESSION SETTINGS
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultScheme = "Cookies";
                options.DefaultChallengeScheme = "Cookies";
            })
            .AddCookie("Cookies", options =>
            {
                options.LoginPath = "/Auth/Login";
                options.LogoutPath = "/Auth/Logout";
                options.AccessDeniedPath = "/Auth/Login";
                options.ExpireTimeSpan = TimeSpan.FromHours(24);
                options.SlidingExpiration = true;
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
                options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest; // ✅ MATCHED to session
                options.Cookie.SameSite = SameSiteMode.Lax; // ✅ MATCHED to session
            });

            // Authorization services
            builder.Services.AddAuthorization();

            // Register named HttpClient "BackendApi" with BaseAddress for API integration
            builder.Services.AddHttpClient("BackendApi", client =>
            {
                client.BaseAddress = new Uri("https://localhost:7287/");
            });

            // HTTP Client services
            builder.Services.AddHttpClient();
            builder.Services.AddHttpClient<IamApiService>();
            builder.Services.AddScoped<IamApiService>();

            // Admin API Service
            builder.Services.AddHttpClient<AdminApiService>();
            builder.Services.AddScoped<AdminApiService>();
            builder.Services.AddHttpClient<ISystemHealthService, SystemHealthService>();

            // Session support (used for JWT, user info, etc.)
            builder.Services.AddSession(options =>
            {
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
                options.IdleTimeout = TimeSpan.FromMinutes(30);
            });

            // Access session from views/controllers
            builder.Services.AddHttpContextAccessor();

            // Add CORS for API communication
            builder.Services.AddCors(options =>
            {
                options.AddDefaultPolicy(policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            });

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            // Apply CORS policy
            //app.UseCors("AllowAll");
            app.UseCors();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseSession();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
