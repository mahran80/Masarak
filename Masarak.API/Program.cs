using Masarak.API;
using Masarak.API.Extensions;
using Masarak.Infrastructure.Persistence;
using Masarak.Infrastructure.Persistence.Seeders;
using Masarak.Application.Interfaces;
using Masarak.Application.Exceptions;
using Masarak.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using MassTransit;
using Microsoft.AspNetCore.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// ── Database (uses Data/Context.cs with all 26 entities) ─────────────────────
builder.Services.AddDbContext<Context>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sql => {
            sql.EnableRetryOnFailure(maxRetryCount: 3, maxRetryDelay: TimeSpan.FromSeconds(5), errorNumbersToAdd: null);
            sql.MigrationsAssembly("Masarak.Infrastructure");
        }));

// ── HTTP Context Accessor (needed by LocalFileStorageService) ────────────────
builder.Services.AddHttpContextAccessor();

// ── Application Services ──
builder.Services.AddApplicationServices(builder.Configuration);

// ── Background Jobs ──
builder.Services.AddHostedService<Masarak.Infrastructure.Services.ExamAutoExpireJob>();
builder.Services.AddHostedService<Masarak.Infrastructure.Services.AbsentMarkingBackgroundJob>();

// ── SignalR (Phase 4: ChatHub) ────────────────────────────────────────────────
var redisConn = builder.Configuration.GetConnectionString("Redis");
var signalRBuilder = builder.Services.AddSignalR();
if (!string.IsNullOrEmpty(redisConn))
{
    signalRBuilder.AddStackExchangeRedis(redisConn, options =>
    {
        options.Configuration.ChannelPrefix = new StackExchange.Redis.RedisChannel("MasarakSignalR", StackExchange.Redis.RedisChannel.PatternMode.Literal);
    });
}

// ── MassTransit ──
builder.Services.AddMassTransit(x =>
{
    // Phase 3 consumers
    x.AddConsumer<Masarak.Infrastructure.Messaging.ExamGradedConsumer>();
    x.AddConsumer<Masarak.Infrastructure.Messaging.AssignmentGradedConsumer>();
    x.AddConsumer<Masarak.Infrastructure.Messaging.PerformanceRecalculatedAiConsumer>(); // Phase 5

    // Phase 6 notification consumers
    x.AddConsumer<Masarak.Infrastructure.Messaging.SubscriptionActivatedNotificationConsumer>();
    x.AddConsumer<Masarak.Infrastructure.Messaging.SubscriptionExpiringNotificationConsumer>();
    x.AddConsumer<Masarak.Infrastructure.Messaging.ExamFullyGradedNotificationConsumer>();
    x.AddConsumer<Masarak.Infrastructure.Messaging.AssignmentGradedNotificationConsumer>();
    x.AddConsumer<Masarak.Infrastructure.Messaging.SessionScheduledNotificationConsumer>();
    x.AddConsumer<Masarak.Infrastructure.Messaging.AlertCreatedNotificationConsumer>();
    x.AddConsumer<Masarak.Infrastructure.Messaging.ParentReportReadyNotificationConsumer>();
    x.AddConsumer<Masarak.Infrastructure.Messaging.PaymentFailedNotificationConsumer>();

    x.UsingInMemory((context, cfg) =>
    {
        cfg.UseMessageRetry(retry =>
        {
            retry.Handle<RetryableAssessmentException>();
            retry.Intervals(TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(4));
        });
        cfg.ConfigureEndpoints(context);
    });
});

// ── JWT Authentication ────────────────────────────────────────────────────────
builder.Services.AddJwtAuthentication(builder.Configuration);

// ── Authorization Policies ────────────────────────────────────────────────────
builder.Services.AddAuthorizationPolicies();

// ── Controllers ───────────────────────────────────────────────────────────────
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Serialize enums as strings ("Active", "Pending") not integers (0, 1)
        options.JsonSerializerOptions.Converters.Add(
            new System.Text.Json.Serialization.JsonStringEnumConverter());
    });

// ── Swagger with JWT support ──────────────────────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerWithJwt();

// ── CORS ──────────────────────────────────────────────────────────────────────
builder.Services.AddCors(options =>
    options.AddPolicy("AllowFrontend", policy =>
        policy.WithOrigins(
                builder.Configuration.GetSection("Cors:AllowedOrigins")
                       .Get<string[]>() ?? ["http://localhost:3000"])
              .AllowAnyMethod().AllowAnyHeader().AllowCredentials()));

// ── Rate Limiting ─────────────────────────────────────────────────────────────
builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("FileUploadPolicy", opt =>
    {
        opt.Window = TimeSpan.FromMinutes(1);
        opt.PermitLimit = 5; // Max 5 uploads per minute
        opt.QueueProcessingOrder = System.Threading.RateLimiting.QueueProcessingOrder.OldestFirst;
        opt.QueueLimit = 2;
    });
});

// ─────────────────────────────────────────────────────────────────────────────
var app = builder.Build();

// ── Seed on startup ───────────────────────────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var db  = scope.ServiceProvider.GetRequiredService<Context>();
    var pwd = scope.ServiceProvider.GetRequiredService<IPasswordService>();
    if (db.Database.IsRelational())
    {
        await db.Database.MigrateAsync();          // apply pending migrations
    }
    else
    {
        await db.Database.EnsureCreatedAsync();
    }
    
    // Core Seeders
    await DatabaseSeeder.SeedRolesAsync(db);
    await DatabaseSeeder.SeedAdminUserAsync(db, pwd, app.Configuration, app.Environment);
    await DatabaseSeeder.SeedPlansAsync(db);
    await DatabaseSeeder.SeedChatRoomsAsync(db);
    await DatabaseSeeder.SeedAiPromptTemplatesAsync(db);
    
    // Enterprise Seeder (will skip automatically if already seeded)
    // await Masarak.Infrastructure.Persistence.Seeders.EnterpriseSeeder.SeedAllAsync(db, pwd);
}
    
// ── Middleware Pipeline ───────────────────────────────────────────────────────
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Masarak API v1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseMiddleware<Masarak.API.Extensions.GlobalExceptionMiddleware>();
app.UseHttpsRedirection();
app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/uploads/exam-answers", StringComparison.OrdinalIgnoreCase))
    {
        context.Response.StatusCode = StatusCodes.Status404NotFound;
        return;
    }

    await next();
});
app.UseStaticFiles();
app.UseCors("AllowFrontend");
app.UseRateLimiter();
app.UseAuthentication();   // ← must come before UseAuthorization
app.UseAuthorization();
app.UseMiddleware<Masarak.API.Extensions.SubscriptionAccessMiddleware>();
app.MapControllers();
app.MapHub<Masarak.API.Hubs.ChatHub>("/hubs/chat"); // Phase 4: SignalR ChatHub
app.MapHub<Masarak.API.Hubs.NotificationHub>("/hubs/notifications"); // Phase 6: SignalR NotificationHub
app.MapHub<Masarak.API.Hubs.LiveSessionHub>("/hubs/live-session"); // Phase 2: SignalR LiveSessionHub
app.Run();

public partial class Program { }
