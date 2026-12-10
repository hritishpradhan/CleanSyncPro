using System.Text;
using CleanSyncPro.Backend.Data;
using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.RealTime;
using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Services.Implementations;
using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Services.Interfaces;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Security;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Services;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Services.Interfaces;
using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Repositories;
using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Services;
using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Services.Implementations;
using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Services.Interfaces;
using CleanSyncPro.Backend.Modules.WorkerManagement.Services;
using CleanSyncPro.Backend.Modules.WorkerManagement.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using QuestPDF.Infrastructure;

namespace CleanSyncPro.Backend
{
    public class Program
    {
        public static void Main(string[] args)
        {
            QuestPDF.Settings.License = LicenseType.Community;
            var builder = WebApplication.CreateBuilder(args);

            var services = builder.Services;
            var config = builder.Configuration;
            // Register new IAM services
            builder.Services.AddHttpClient(); // Required for geolocation and breach checking services
            builder.Services.AddScoped<IRoleService, RoleService>();
            builder.Services.AddScoped<ISessionService, SessionService>();
            builder.Services.AddScoped<ISecurityService, SecurityService>();

            // Register HttpClient for SecurityService and SessionService
            builder.Services.AddHttpClient<ISecurityService, SecurityService>();
            builder.Services.AddHttpClient<ISessionService, SessionService>();

            builder.Services.AddHttpClient(); // Required for geolocation service
            builder.Services.AddScoped<IRoleService, RoleService>();
            builder.Services.AddScoped<ISessionService, SessionService>();
            builder.Services.AddHttpClient();
            builder.Services.AddScoped<ISessionService, SessionService>();

            // =========================== Database ===========================
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(config.GetConnectionString("DefaultConnection")));

            // ================= Identity Access Management ===================
            builder.Services.AddScoped<IAuditLogService, AuditLogService>();
            builder.Services.AddScoped<JwtTokenGenerator>(); // REMOVED DUPLICATE
            builder.Services.AddScoped<IAuthService, AuthService>();



            // ================ Intelligent Booking Engine ===================
            services.AddScoped<IBookingService, BookingService>();
            services.AddScoped<IPricingService, PricingService>();
            services.AddScoped<ISchedulingService, SchedulingService>();
            services.AddScoped<IRuleEngine, RuleEngine>();

            // Waitlist repository for booking service
            services.AddScoped<IWaitlistRepository, WaitlistRepository>();

            // JobAssignment service
            services.AddScoped<IJobAssignmentService, JobAssignmentService>();

            // ==================== Worker Management =========================

            services.AddScoped<IWorkerService, WorkerService>();
            services.AddSingleton<IOperationService, OperationsService>();
            services.AddScoped<IQualityService, QualityService>();
            services.AddScoped<IVerificationService, VerificationService>();

            // ================= Analytics & Reporting ========================
            services.AddScoped<IAnalyticsService, AnalyticsService>();
            services.AddScoped<IReportingService, ReportingService>();
            services.AddScoped<IPredictionService, PredictionService>();
            services.AddScoped<ISystemHealthService, SystemHealthService>();
            services.AddSignalR();
            services.AddSingleton<KpiAlertBroadcaster>();

            // ================ Admin Dashboard Services ======================
            //services.AddScoped<IAdminDashboardService, AdminDashboardService>();

            // =================== Real-Time SignalR Support ==================
            services.AddSignalR();
            services.AddSingleton<KpiAlertBroadcaster>();

            //Add CORS services
            builder.Services.AddCors(options =>
            {
                options.AddDefaultPolicy(
                    policy =>
                    {

                        policy.WithOrigins("https://localhost:7186", "http://localhost:5041")
                              .AllowAnyHeader()
                              .AllowAnyMethod();
                    });
            });
            // =================== Authentication & Security ==================
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
               .AddJwtBearer(options =>
               {
                   options.TokenValidationParameters = new TokenValidationParameters
                   {
                       ValidateIssuer = true,
                       ValidateAudience = true,
                       ValidateLifetime = true,
                       ValidateIssuerSigningKey = true,
                       ValidIssuer = builder.Configuration["Jwt:Issuer"], // CHANGED FROM JwtSettings:Issuer
                       ValidAudience = builder.Configuration["Jwt:Audience"], // CHANGED FROM JwtSettings:Audience  
                       IssuerSigningKey = new SymmetricSecurityKey(
                           Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])) // CHANGED FROM JwtSettings:SecretKey
                   };
               });

            services.AddAuthorization();

            // ===================== Controllers + JSON =======================
            services.AddControllers()
                .AddJsonOptions(options =>
                {
                    // Preserve PascalCase property names in JSON responses
                    options.JsonSerializerOptions.PropertyNamingPolicy = null;
                });

            // ======================== Swagger ===============================
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "CleanSyncPro API",
                    Version = "v1"
                });

                // JWT Bearer token support in Swagger UI
                c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                {
                    Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token in the text input below.",
                    Name = "Authorization",
                    In = Microsoft.OpenApi.Models.ParameterLocation.Header,
                    Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
                    Scheme = "Bearer"
                });

                c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement()
                {
                    {
                        new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                        {
                            Reference = new Microsoft.OpenApi.Models.OpenApiReference
                            {
                                Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            },
                            Scheme = "oauth2",
                            Name = "Bearer",
                            In = Microsoft.OpenApi.Models.ParameterLocation.Header,
                        },
                        new List<string>()
                    }
                });
            });

            // ======================= App Startup ============================

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy
                        .AllowAnyOrigin() // Or use .WithOrigins("https://localhost:7287") for specific
                        .AllowAnyMethod()
                        .AllowAnyHeader();
                });
            }); 
            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "CleanSyncPro API v1");
                });
            }
            else
            {
                app.UseExceptionHandler("/error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthentication();
            // ✅ INLINE TOKEN VALIDATION MIDDLEWARE (ADDED)
            app.Use(async (context, next) =>
            {
                if (context.User?.Identity?.IsAuthenticated ?? false)
                {
                    var token = context.Request.Headers["Authorization"].ToString()?.Replace("Bearer ", "");
                    if (!string.IsNullOrEmpty(token))
                    {
                        using var scope = app.Services.CreateScope();
                        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                        var session = await dbContext.Sessions.FirstOrDefaultAsync(s =>
                            s.Token == token && !s.IsRevoked && s.ExpiresAt > DateTime.UtcNow);
                        if (session == null)
                        {
                            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                            await context.Response.WriteAsync("Token has been revoked or expired.");
                            return;
                        }
                    }
                }
                await next();
            });

            app.UseCors("AllowAll");
            app.UseAuthorization();
            app.MapControllers();

            // Map SignalR hubs
            app.MapHub<AnalyticsHub>("/analyticsHub");

            app.Run();

        }
    }
}
