// Import package for JWT (JSON Web Token) authentication
using Microsoft.AspNetCore.Authentication.JwtBearer;

// Import Entity Framework Core for database operations
using Microsoft.EntityFrameworkCore;

// Import security tools for token validation
using Microsoft.IdentityModel.Tokens;

// Import project database context
using SupportAPI.Data;

// Import custom services (JWT, MongoDB, AI, ML)
using SupportAPI.Services;

// Import encoding functions (used for secret key conversion)
using System.Text;

// Create builder object to configure application services and middleware
var builder = WebApplication.CreateBuilder(args);


// ─────────────────────────────────────────────────────────
// CORS (Cross-Origin Resource Sharing)
// Allows frontend (React) to access backend API
// ─────────────────────────────────────────────────────────
var allowedOrigins = (builder.Configuration["Cors:AllowedOrigins"] ?? "http://localhost:3000")
    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
    .Select(o => o.TrimEnd('/'))
    .ToArray();

builder.Services.AddCors(options =>
{
    // Create policy named "AllowReactApp"
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy

        // Allow requests from configured React frontend origin(s)
        .WithOrigins(allowedOrigins)

        // Allow all request headers
        .AllowAnyHeader()

        // Allow all HTTP methods (GET, POST, PUT, DELETE)
        .AllowAnyMethod();
    });
});


// ─────────────────────────────────────────────────────────
// Database Configuration (SQL Server / PostgreSQL / SQLite)
// Auto-selects provider from ConnectionStrings:DefaultConnection
// ─────────────────────────────────────────────────────────
static string NormalizePostgresConnectionString(string connStr)
{
    if (!connStr.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase) &&
        !connStr.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase))
        return connStr;

    var uri = new Uri(connStr);
    var userInfo = uri.UserInfo.Split(':', 2);
    var user = Uri.UnescapeDataString(userInfo[0]);
    var pass = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : "";
    var db = uri.AbsolutePath.TrimStart('/');
    var port = uri.Port > 0 ? uri.Port : 5432;
    return $"Host={uri.Host};Port={port};Database={db};Username={user};Password={pass};SSL Mode=Require;Trust Server Certificate=true";
}

var defaultConnStr = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=aicare.db";

builder.Services.AddDbContext<AppDbContext>(options =>
{
    if (defaultConnStr.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase) ||
        defaultConnStr.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase) ||
        defaultConnStr.Contains("Host=", StringComparison.OrdinalIgnoreCase))
    {
        options.UseNpgsql(NormalizePostgresConnectionString(defaultConnStr));
    }
    else if (defaultConnStr.Contains(".db", StringComparison.OrdinalIgnoreCase) ||
             (!defaultConnStr.Contains("Server=", StringComparison.OrdinalIgnoreCase) &&
              !defaultConnStr.Contains("LocalDB", StringComparison.OrdinalIgnoreCase) &&
              defaultConnStr.Contains("Data Source=", StringComparison.OrdinalIgnoreCase)))
    {
        options.UseSqlite(defaultConnStr);
    }
    else
    {
        options.UseSqlServer(defaultConnStr);
    }
});


// ─────────────────────────────────────────────────────────
// JWT Authentication Configuration
// Used to secure APIs
// ─────────────────────────────────────────────────────────

// Register JwtService for generating tokens
builder.Services.AddScoped<JwtService>();

// Enable authentication using JWT Bearer scheme
builder.Services.AddAuthentication(
    JwtBearerDefaults.AuthenticationScheme
)

// Configure JWT settings
.AddJwtBearer(options =>
{
    options.TokenValidationParameters =
        new TokenValidationParameters
        {
            // Skip checking issuer
            ValidateIssuer = false,

            // Skip checking audience
            ValidateAudience = false,

            // Check token expiration time
            ValidateLifetime = true,

            // Verify secret signing key
            ValidateIssuerSigningKey = true,

            // Convert secret key into security key
            IssuerSigningKey =
                new SymmetricSecurityKey(

                    // Read secret key from appsettings.json
                    Encoding.UTF8.GetBytes(
                        builder.Configuration["Jwt:Key"]!
                    )
                )
        };
});


// ─────────────────────────────────────────────────────────
// Register Application Services
// ─────────────────────────────────────────────────────────

// Singleton → one object for entire application lifetime
builder.Services.AddSingleton<MongoService>();
builder.Services.AddSingleton<EmailService>();

// Register named HttpClient for Groq API calls (with User-Agent to avoid Cloudflare 1010 block)
builder.Services.AddHttpClient("GroqClient", client =>
{
    client.Timeout = TimeSpan.FromSeconds(15);
    client.DefaultRequestHeaders.Add("User-Agent", "SupportAPI/1.0");
});

// Register named HttpClient for Gemini API failover calls
builder.Services.AddHttpClient("GeminiClient", client =>
{
    client.Timeout = TimeSpan.FromSeconds(20);
    client.DefaultRequestHeaders.Add("User-Agent", "SupportAPI/1.0");
});

// AIService uses IHttpClientFactory → must be Scoped (not Singleton)
builder.Services.AddScoped<AIService>();

// Enable API Controllers
builder.Services.AddControllers();

// Enable endpoint metadata (used by OpenAPI)
builder.Services.AddEndpointsApiExplorer();

// Enable built-in .NET 10 OpenAPI documentation
builder.Services.AddOpenApi();

// Register HttpClient for ML service API calls
builder.Services.AddHttpClient<MLService>();


// Build application
var app = builder.Build();

// ── Ensure Database & Tables Are Created Automatically on Startup ──
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    for (int attempt = 1; attempt <= 5; attempt++)
    {
        try
        {
            db.Database.EnsureCreated();
            Console.WriteLine("✅ [Database] SQL Server database and tables ensured successfully.");
            break;
        }
        catch (Exception ex) when (attempt < 5)
        {
            Console.WriteLine($"⏳ [Database] Waiting for SQL Server (attempt {attempt}/5): {ex.Message}");
            await Task.Delay(3000);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"⚠️ [Database] Startup database check warning: {ex.Message}");
        }
    }

    try
    {
        var mongo = scope.ServiceProvider.GetRequiredService<MongoService>();
        await mongo.CreateIndexesAsync();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"⚠️ [MongoDB] Startup index warning: {ex.Message}");
    }
}


// ─────────────────────────────────────────────────────────
// Middleware Pipeline
// Controls request flow
// ─────────────────────────────────────────────────────────

// Enable OpenAPI endpoint only in development mode
if (app.Environment.IsDevelopment())
{
    // Serves OpenAPI JSON at /openapi/v1.json
    app.MapOpenApi();
}


// Enable CORS
// Must come BEFORE authentication
app.UseCors("AllowReactApp");


// HTTPS disabled because frontend uses HTTP localhost
// app.UseHttpsRedirection();


// Authenticate JWT token
app.UseAuthentication();


// Check authorization rules
app.UseAuthorization();


// Map controller routes
app.MapControllers();


// Start application
app.Run();