using Masarak.Domain.Constants;
using System.Text;
using Masarak.Infrastructure.Configurations;
using Masarak.API.Policies;
using Masarak.Application.Interfaces;
using Masarak.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

namespace Masarak.API.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddJwtAuthentication(
            this IServiceCollection services, IConfiguration configuration)
        {
            var jwtSection = configuration.GetSection("JwtSettings");
            services.Configure<JwtSettings>(jwtSection);

            var jwtSettings = jwtSection.Get<JwtSettings>()
                ?? throw new InvalidOperationException("JwtSettings not configured.");

            // SEC-01B: Fail-fast cryptographic validation of JWT signing key
            ValidateJwtSecretKey(jwtSettings.SecretKey);

            var key = Encoding.UTF8.GetBytes(jwtSettings.SecretKey);

            services
                .AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme    = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultScheme             = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(options =>
                {
                    options.SaveToken = true;
                    options.RequireHttpsMetadata = true; // Enforce HTTPS in production
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer           = true,
                        ValidateAudience         = true,
                        ValidateLifetime         = true,
                        ValidateIssuerSigningKey  = true,
                        ValidIssuer              = jwtSettings.Issuer,
                        ValidAudience            = jwtSettings.Audience,
                        IssuerSigningKey         = new SymmetricSecurityKey(key),
                        ClockSkew                = TimeSpan.Zero  // No slack on expiry
                    };

                    options.Events = new JwtBearerEvents
                    {
                        OnAuthenticationFailed = context =>
                        {
                            if (context.Exception is SecurityTokenExpiredException)
                                context.Response.Headers.Append("Token-Expired", "true");
                            return Task.CompletedTask;
                        },
                        // Phase 4: Forward JWT from query string for SignalR hub auth
                        // (WebSockets can't send Authorization headers)
                        OnMessageReceived = context =>
                        {
                            var accessToken = context.Request.Query["access_token"];
                            var path = context.HttpContext.Request.Path;
                            if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs"))
                            {
                                context.Token = accessToken;
                            }
                            return Task.CompletedTask;
                        }
                    };
                });

            return services;
        }

        public static IServiceCollection AddAuthorizationPolicies(this IServiceCollection services)
        {
            services.AddAuthorization(options =>
            {
                // Single-role policies
                options.AddPolicy(AppPolicies.AdminOnly,
                    p => p.RequireRole(AppRoles.Admin));

                options.AddPolicy(AppPolicies.TeacherOnly,
                    p => p.RequireRole(AppRoles.Teacher));

                options.AddPolicy(AppPolicies.StudentOnly,
                    p => p.RequireRole(AppRoles.Student));

                options.AddPolicy(AppPolicies.ParentOnly,
                    p => p.RequireRole(AppRoles.Parent));

                // Combined policies
                options.AddPolicy(AppPolicies.AdminOrTeacher,
                    p => p.RequireRole(AppRoles.Admin, AppRoles.Teacher));

                options.AddPolicy(AppPolicies.StudentOrParent,
                    p => p.RequireRole(AppRoles.Student, AppRoles.Parent));

                options.AddPolicy(AppPolicies.AnyAuthenticated,
                    p => p.RequireAuthenticatedUser());
            });

            return services;
        }

        public static IServiceCollection AddSwaggerWithJwt(this IServiceCollection services)
        {
            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title   = "Masarak Education API",
                    Version = "v1",
                    Description = "Educational Management System – Phase 2 (Auth & Authorization)"
                });

                var securityScheme = new OpenApiSecurityScheme
                {
                    Name         = "Authorization",
                    Type         = SecuritySchemeType.Http,
                    Scheme       = "bearer",
                    BearerFormat = "JWT",
                    In           = ParameterLocation.Header,
                    Description  = "Enter your JWT token. Example: eyJhbGci..."
                };

                options.AddSecurityDefinition("Bearer", securityScheme);

                options.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id   = "Bearer"
                            }
                        },
                        Array.Empty<string>()
                    }
                });
            });

            return services;
        }

        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Core
            services.AddMemoryCache(); // Keep this for other non-distributed cache usages if any
            
            // Distributed Cache (Redis)
            var redisConnectionString = configuration.GetConnectionString("Redis");
            if (!string.IsNullOrEmpty(redisConnectionString))
            {
                services.AddStackExchangeRedisCache(options =>
                {
                    options.Configuration = redisConnectionString;
                    options.InstanceName = "Masarak_";
                });
            }
            else
            {
                // Fallback for development if Redis is not available
                services.AddDistributedMemoryCache();
            }
            
            // Auth Services
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IJwtService, JwtService>();
            services.AddScoped<IPasswordService, PasswordService>();
            services.AddScoped<IProfileService, ProfileService>();

            // Email Service
            services.Configure<SmtpSettings>(configuration.GetSection("SmtpSettings"));
            services.AddScoped<IEmailService, EmailService>();

            // Admin Services
            services.AddScoped<IAdminUserService, AdminUserService>();

            // Subscription Services
            services.Configure<StripeSettings>(configuration.GetSection("StripeSettings"));
            services.AddScoped<ISubscriptionRepository, Masarak.Infrastructure.Persistence.Repositories.SubscriptionRepository>();
            services.AddScoped<IPlanRepository, Masarak.Infrastructure.Persistence.Repositories.PlanRepository>();
            services.AddScoped<IPaymentRepository, Masarak.Infrastructure.Persistence.Repositories.PaymentRepository>();
            services.AddScoped<IParentStudentLinkRepository, Masarak.Infrastructure.Persistence.Repositories.ParentStudentLinkRepository>();
            services.AddScoped<IUserRepository, Masarak.Infrastructure.Persistence.Repositories.UserRepository>();

            services.AddScoped<IStripeService, StripeService>();
            services.AddScoped<ISubscriptionAccessService, SubscriptionAccessService>();
            services.AddScoped<HybridEnrollmentService>();
            services.AddScoped<ISubscriptionService, SubscriptionService>();

            // ── Phase 2 Academic Core ─────────────────────────────────────────
            services.AddScoped<IGradeRepository, Masarak.Infrastructure.Persistence.Repositories.GradeRepository>();
            services.AddScoped<IClassRepository, Masarak.Infrastructure.Persistence.Repositories.ClassRepository>();
            services.AddScoped<ISubjectRepository, Masarak.Infrastructure.Persistence.Repositories.SubjectRepository>();
            services.AddScoped<ITeachingAssignmentRepository, Masarak.Infrastructure.Persistence.Repositories.TeachingAssignmentRepository>();
            services.AddScoped<IStudentClassRepository, Masarak.Infrastructure.Persistence.Repositories.StudentClassRepository>();
            services.AddScoped<ISessionRepository, Masarak.Infrastructure.Persistence.Repositories.SessionRepository>();

            services.AddSingleton<Masarak.Domain.Services.ScheduleConflictChecker>();
            services.AddScoped<IAcademicService, AcademicService>();
            services.AddScoped<ISessionService, SessionService>();
            services.AddScoped<ISessionAdminService, SessionAdminService>();
            services.AddScoped<IAgoraTokenService, AgoraTokenService>();

            // ── Phase 3 Assessment Core ───────────────────────────────────────
            services.AddScoped<IAssignmentRepository, Masarak.Infrastructure.Persistence.Repositories.AssignmentRepository>();
            services.AddScoped<IExamRepository, Masarak.Infrastructure.Persistence.Repositories.ExamRepository>();
            services.AddScoped<IStudentExamRepository, Masarak.Infrastructure.Persistence.Repositories.StudentExamRepository>();
            services.AddScoped<ISubmissionRepository, Masarak.Infrastructure.Persistence.Repositories.SubmissionRepository>();
            services.AddScoped<IStudentPerformanceRepository, Masarak.Infrastructure.Persistence.Repositories.StudentPerformanceRepository>();
            
            var azureStorageConnectionString = configuration.GetConnectionString("AzureBlobStorage");
            if (!string.IsNullOrEmpty(azureStorageConnectionString))
            {
                services.AddScoped<IFileStorageService, AzureBlobStorageService>();
            }
            else
            {
                services.AddScoped<IFileStorageService, LocalFileStorageService>();
            }
            services.AddScoped<IAssessmentService, AssessmentService>();

            // ── Phase 4 Attendance, Content & Chat ────────────────────────────
            services.AddScoped<IAttendanceRepository, Masarak.Infrastructure.Persistence.Repositories.AttendanceRepository>();
            services.AddScoped<IContentItemRepository, Masarak.Infrastructure.Persistence.Repositories.ContentItemRepository>();
            services.AddScoped<IChatRoomRepository, Masarak.Infrastructure.Persistence.Repositories.ChatRoomRepository>();
            services.AddScoped<IChatMessageRepository, Masarak.Infrastructure.Persistence.Repositories.ChatMessageRepository>();

            services.AddSingleton<Masarak.Domain.Services.AttendanceWindowChecker>();
            services.AddSingleton<Masarak.Domain.Services.ChatRoomAccessPolicy>();

            services.AddScoped<IAttendanceService, AttendanceService>();
            services.AddScoped<IContentService, ContentService>();
            services.AddScoped<IChatService, ChatService>();
            
            // ── Phase 4.5 Lessons ──────────────────────────────────────────────
            services.AddScoped<ITeacherLessonService, LessonService>();
            services.AddScoped<IStudentLessonService, LessonService>();

            // ── Phase 5 AI Recommendations & Analytics ────────────────────────
            services.AddScoped<IAiRecommendationRepository, Masarak.Infrastructure.Persistence.Repositories.AiRecommendationRepository>();
            services.AddScoped<IPerformanceAlertRepository, Masarak.Infrastructure.Persistence.Repositories.PerformanceAlertRepository>();
            services.AddScoped<IAiPromptTemplateRepository, Masarak.Infrastructure.Persistence.Repositories.AiPromptTemplateRepository>();
            services.AddScoped<IAnalyticsSnapshotRepository, Masarak.Infrastructure.Persistence.Repositories.AnalyticsSnapshotRepository>();

            // AI Providers (HttpClient-based)
            services.AddHttpClient("OpenAI");
            services.AddHttpClient("Claude");
            services.AddHttpClient("Gemini");
            services.AddSingleton<Masarak.Infrastructure.Services.AI.OpenAiProvider>();
            services.AddSingleton<Masarak.Infrastructure.Services.AI.ClaudeProvider>();
            services.AddSingleton<Masarak.Infrastructure.Services.AI.GeminiProvider>();
            services.AddSingleton<IAiProviderFactory, Masarak.Infrastructure.Services.AI.AiProviderFactory>();

            services.AddScoped<IAiAnalyticsService, Masarak.Infrastructure.Services.AI.AiAnalyticsService>();

            // ── Phase 6 Notifications & Admin ─────────────────────────────────
            services.AddScoped<INotificationRepository, Masarak.Infrastructure.Persistence.Repositories.NotificationRepository>();
            services.AddScoped<IAdminUserRepository, Masarak.Infrastructure.Persistence.Repositories.AdminUserRepository>();
            services.AddScoped<INotificationService, Masarak.Infrastructure.Services.NotificationService>();
            services.AddScoped<INotificationPushService, Masarak.API.Services.SignalRNotificationPushService>();

            return services;
        }

        /// <summary>
        /// SEC-01B: Validates that the configured JWT signing secret meets minimum cryptographic entropy
        /// and does not match any known placeholder or default string.
        /// </summary>
        public static void ValidateJwtSecretKey(string? secretKey)
        {
            if (string.IsNullOrWhiteSpace(secretKey))
            {
                throw new InvalidOperationException(
                    "CRITICAL SECURITY CONFIGURATION ERROR: JwtSettings:SecretKey is missing or empty.");
            }

            var keyBytes = Encoding.UTF8.GetBytes(secretKey);
            if (keyBytes.Length < 32)
            {
                throw new InvalidOperationException(
                    $"CRITICAL SECURITY CONFIGURATION ERROR: JwtSettings:SecretKey provides insufficient cryptographic entropy ({keyBytes.Length} bytes). " +
                    "Minimum required length for HMAC-SHA256 signing keys is 32 bytes (256 bits).");
            }

            var isPlaceholder = secretKey.Contains("REPLACE_", StringComparison.OrdinalIgnoreCase)
                || secretKey.Contains("TODO", StringComparison.OrdinalIgnoreCase)
                || secretKey.Contains("CHANGEME", StringComparison.OrdinalIgnoreCase)
                || secretKey.Contains("YOUR_SECRET_KEY", StringComparison.OrdinalIgnoreCase)
                || secretKey.Contains("YOUR_KEY", StringComparison.OrdinalIgnoreCase)
                || secretKey.Equals("12345678901234567890123456789012", StringComparison.OrdinalIgnoreCase);

            if (isPlaceholder)
            {
                throw new InvalidOperationException(
                    "CRITICAL SECURITY CONFIGURATION ERROR: JwtSettings:SecretKey is configured with an insecure placeholder or well-known default string. " +
                    "A cryptographically random 256-bit secret key must be supplied via environment variable 'JwtSettings__SecretKey' " +
                    "or local .NET User Secrets ('dotnet user-secrets set \"JwtSettings:SecretKey\" \"<key>\"').");
            }
        }
    }
}
