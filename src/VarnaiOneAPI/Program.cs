using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Serilog;
using VarnaiOne.Application;
using VarnaiOne.Application.Common.Interfaces;
using VarnaiOne.Infrastructure;
using VarnaiOne.Infrastructure.Security;
using VarnaiOneAPI.Middleware;
using VarnaiOneAPI.Security;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    // 1. Serilog Structured Logging
    builder.Host.UseSerilog((context, services, configuration) => configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
        .Enrich.WithProperty("Application", "VarnaiOneAPI")
        .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] [{CorrelationId}] {Message:lj}{NewLine}{Exception}")
        .WriteTo.File(
            path: "logs/varnaione-.txt",
            rollingInterval: RollingInterval.Day,
            retainedFileCountLimit: 30,
            outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] [{CorrelationId}] {Message:lj}{NewLine}{Exception}"));

    // 2. Clean Architecture Layers
    builder.Services.AddHttpContextAccessor();
    builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
    builder.Services.AddApplication();
    builder.Services.AddInfrastructure(builder.Configuration);

    // 3. Controllers & JSON Serialization
    builder.Services.AddControllers()
        .AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
            options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        });

    builder.Services.AddResponseCompression(options => options.EnableForHttps = true);
    builder.Services.AddHsts(options =>
    {
        options.Preload = true;
        options.IncludeSubDomains = true;
        options.MaxAge = TimeSpan.FromDays(365);
    });

    // 4. Health Checks
    var connectionString = builder.Configuration.GetConnectionString("VarnaiOneDb") ?? string.Empty;
    builder.Services.AddHealthChecks()
        .AddSqlServer(connectionString, name: "sqlserver", tags: ["ready", "db"]);

    // 5. JWT Bearer Authentication (Validates tokens issued by VarnaiAPI)
    var jwtSettings = builder.Configuration.GetSection("JwtSettings");
    var validIssuer = jwtSettings["ValidIssuer"];
    var validAudience = jwtSettings["ValidAudience"];
    var jwksUrl = jwtSettings["JwksUrl"];
    var signingKey = JwtSigningKeyProvider.ResolveSigningKey(builder.Configuration, builder.Environment);

    builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = builder.Environment.IsProduction();
        options.SaveToken = false;

        if (!string.IsNullOrWhiteSpace(jwksUrl))
        {
            options.MetadataAddress = jwksUrl;
        }

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = validIssuer,
            ValidAudience = validAudience,
            IssuerSigningKey = signingKey,
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });

    // 6. Strict Global Fallback Authorization Policy
    var authenticatedPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();

    var requireFamilyTenantPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .RequireAssertion(ctx =>
        {
            // Explicitly block customer/online-lead and delivery-only ecosystem tokens
            var scope = ctx.User.FindFirst(CustomClaimTypes.AppScope)?.Value;
            if (string.Equals(scope, "VarnaiFresh", StringComparison.OrdinalIgnoreCase))
                return false;

            var role = ctx.User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value?.Trim() ?? string.Empty;
            if (string.Equals(role, "Customer", StringComparison.OrdinalIgnoreCase)
                || string.Equals(role, "Delivery", StringComparison.OrdinalIgnoreCase)
                || string.Equals(role, "DeliveryBoy", StringComparison.OrdinalIgnoreCase)
                || string.Equals(role, "Delivery Partner", StringComparison.OrdinalIgnoreCase))
                return false;

            return !string.IsNullOrWhiteSpace(ctx.User.FindFirst(CustomClaimTypes.FamilyId)?.Value)
                || !string.IsNullOrWhiteSpace(ctx.User.FindFirst("family_id")?.Value)
                || !string.IsNullOrWhiteSpace(ctx.User.FindFirst("familyId")?.Value);
        })
        .Build();

    var familyAdminOnlyPolicy = new AuthorizationPolicyBuilder()
        .Combine(requireFamilyTenantPolicy)
        .RequireRole("Admin", "Administrator", "SuperAdmin", "Super Admin")
        .Build();

    builder.Services.AddAuthorizationBuilder()
        .SetDefaultPolicy(authenticatedPolicy)
        .SetFallbackPolicy(authenticatedPolicy)
        .AddPolicy(AuthPolicies.FamilyMemberAccess, authenticatedPolicy)
        .AddPolicy(AuthPolicies.RequireFamilyTenant, requireFamilyTenantPolicy)
        .AddPolicy(AuthPolicies.FamilyAdminOnly, familyAdminOnlyPolicy);

    // 7. Rate Limiting
    builder.Services.AddRateLimiter(options =>
    {
        options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

        options.AddPolicy("ApiPolicy", context =>
        {
            var partitionKey = context.User.FindFirst(CustomClaimTypes.UserId)?.Value
                               ?? context.User.Identity?.Name
                               ?? context.Connection.RemoteIpAddress?.ToString()
                               ?? "anonymous";

            return RateLimitPartition.GetFixedWindowLimiter(partitionKey, _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 120,
                Window = TimeSpan.FromMinutes(1),
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 5
            });
        });

        options.AddPolicy("SensitivePolicy", context =>
        {
            var partitionKey = context.User.FindFirst(CustomClaimTypes.UserId)?.Value
                               ?? context.Connection.RemoteIpAddress?.ToString()
                               ?? "anonymous";

            return RateLimitPartition.GetFixedWindowLimiter($"sensitive:{partitionKey}", _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 20,
                Window = TimeSpan.FromMinutes(1),
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 0
            });
        });
    });

    // 8. Strict CORS Whitelist
    var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowConfigured", policy =>
        {
            policy.SetIsOriginAllowed(origin =>
            {
                if (string.IsNullOrEmpty(origin)) return false;
                if (allowedOrigins.Contains(origin, StringComparer.OrdinalIgnoreCase)) return true;

                if (!builder.Environment.IsProduction())
                {
                    return Uri.TryCreate(origin, UriKind.Absolute, out var uri)
                           && (uri.IsLoopback || uri.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase));
                }
                return false;
            })
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials();
        });
    });

    // 9. Forwarded Headers for Reverse Proxy (Nginx / Cloudflare)
    builder.Services.Configure<ForwardedHeadersOptions>(options =>
    {
        options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
        options.ForwardLimit = 2;
        options.KnownProxies.Add(IPAddress.Loopback);
        options.KnownProxies.Add(IPAddress.IPv6Loopback);
    });

    // 10. Swagger / OpenAPI with Bearer JWT Auth (Development Only)
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options =>
    {
        options.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "VarnaiOne API",
            Version = "v1",
            Description = "Personal & family wealth and health command-center API for the Varnai Ecosystem. Validates JWT Bearer tokens issued by VarnaiAPI.",
            Contact = new OpenApiContact
            {
                Name = "Varnai Engineering",
                Email = "tech@varnai.com"
            }
        });

        options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Description = "Paste the JWT Bearer token issued by VarnaiAPI (without 'Bearer ' prefix).",
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT"
        });

        var bearerSchemeRef = new OpenApiSecuritySchemeReference("Bearer");
        options.AddSecurityRequirement(_ => new OpenApiSecurityRequirement
        {
            [bearerSchemeRef] = new List<string>()
        });
    });

    var app = builder.Build();

    // Log active environment & database target (without credentials)
    var dbTarget = "Unknown";
    try
    {
        var csBuilder = new SqlConnectionStringBuilder(connectionString);
        dbTarget = $"{csBuilder.InitialCatalog} on {csBuilder.DataSource}";
    }
    catch
    {
        dbTarget = "Invalid connection string format";
    }

    Log.Information("VarnaiOneAPI starting in [{Environment}] targeting [{DbTarget}]", app.Environment.EnvironmentName, dbTarget);

    // 11. HTTP Middleware Pipeline
    app.UseMiddleware<CorrelationIdMiddleware>();
    app.UseMiddleware<SecurityHeadersMiddleware>();
    app.UseMiddleware<GlobalExceptionMiddleware>();

    app.UseSerilogRequestLogging(options =>
    {
        options.MessageTemplate = "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms";
    });

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "VarnaiOne API v1");
            c.RoutePrefix = "swagger";
            c.DocumentTitle = "VarnaiOne API Documentation";
        });
        app.MapGet("/", () => Results.Redirect("/swagger")).AllowAnonymous();
    }

    app.UseForwardedHeaders();
    if (app.Environment.IsProduction())
    {
        app.UseHsts();
    }
    app.UseHttpsRedirection();
    app.UseCors("AllowConfigured");
    app.UseResponseCompression();

    app.UseAuthentication();
    app.UseMiddleware<AuditLoggingMiddleware>();
    app.UseRateLimiter();
    app.UseAuthorization();

    // Public probe endpoint for container/reverse-proxy health monitoring
    app.MapHealthChecks("/health", new HealthCheckOptions
    {
        ResponseWriter = async (context, report) =>
        {
            context.Response.ContentType = "application/json";
            var payload = JsonSerializer.Serialize(new
            {
                status = report.Status.ToString(),
                timestampUtc = DateTime.UtcNow,
                checks = report.Entries.Select(e => new
                {
                    name = e.Key,
                    status = e.Value.Status.ToString(),
                    durationMs = Math.Round(e.Value.Duration.TotalMilliseconds, 1)
                })
            });
            await context.Response.WriteAsync(payload);
        }
    }).AllowAnonymous();

    app.MapControllers().RequireRateLimiting("ApiPolicy");

    app.Run();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "VarnaiOneAPI terminated unexpectedly during startup.");
    throw;
}
finally
{
    Log.CloseAndFlush();
}
