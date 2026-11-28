using DisasterReady.Components;
using DisasterReady.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.DataProtection;

var builder = WebApplication.CreateBuilder(args);

// =========================================
// HOSTING ENVIRONMENT
// =========================================

bool isHosted =
    builder.Environment.IsProduction() &&
    builder.Configuration.GetValue<bool>(
        "Deployment:MonsterAsp"
    );

// =========================================
// DATABASE LOCATION
// =========================================

string databasePath;

if (isHosted)
{
    // Permanent private server directory.
    var privatePath = Path.GetFullPath(
        Path.Combine(
            builder.Environment.ContentRootPath,
            "..",
            "private"
        )
    );

    Directory.CreateDirectory(privatePath);

    databasePath = Path.Combine(
        privatePath,
        "DisasterReady.db"
    );

    // Verify that the server database exists.
    if (!File.Exists(databasePath))
    {
        throw new InvalidOperationException(
            "The hosting database has not been uploaded."
        );
    }

    // Permanent Data Protection keys.
    var keysPath = Path.Combine(
        privatePath,
        "keys"
    );

    Directory.CreateDirectory(keysPath);

    builder.Services.AddDataProtection()
        .SetApplicationName("DisasterReady")
        .PersistKeysToFileSystem(
            new DirectoryInfo(keysPath)
        )
        .SetDefaultKeyLifetime(
            TimeSpan.FromDays(90)
        );
}
else
{
    // Existing local development database.
    databasePath = Path.Combine(
        builder.Environment.ContentRootPath,
        "DisasterReady.db"
    );
}

// =========================================
// BLAZOR SERVICES
// =========================================

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddCascadingAuthenticationState();

builder.Services.AddScoped<
    AuthenticationStateProvider,
    IdentityRevalidationProvider>();

// =========================================
// SQLITE CONFIGURATION
// =========================================

var connectionString =
    new SqliteConnectionStringBuilder
    {
        DataSource = databasePath,

        ForeignKeys = true,

        Mode = isHosted
            ? SqliteOpenMode.ReadWrite
            : SqliteOpenMode.ReadWriteCreate

    }.ToString();

builder.Services.AddDbContextFactory<ApplicationDbContext>(
    options => options.UseSqlite(connectionString)
);

// =========================================
// ASP.NET CORE IDENTITY
// =========================================

builder.Services
    .AddIdentity<IdentityUser, IdentityRole>(options =>
    {
        options.User.RequireUniqueEmail = true;

        options.Password.RequiredLength = 10;

        options.Password.RequireDigit = true;

        options.Password.RequireLowercase = true;

        options.Password.RequireUppercase = true;

        options.Password.RequireNonAlphanumeric = true;

        options.Lockout.AllowedForNewUsers = true;

        options.Lockout.MaxFailedAccessAttempts = 5;

        options.Lockout.DefaultLockoutTimeSpan =
            TimeSpan.FromMinutes(5);

        // Educational demonstration accounts.
        options.SignIn.RequireConfirmedEmail = false;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// =========================================
// SECURITY STAMP VALIDATION
// =========================================

builder.Services.Configure<
    SecurityStampValidatorOptions>(options =>
    {
        options.ValidationInterval =
            TimeSpan.FromMinutes(5);
    });

// =========================================
// AUTHENTICATION COOKIE
// =========================================

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "DisasterReady.Auth";

    options.Cookie.HttpOnly = true;

    options.Cookie.SecurePolicy =
        CookieSecurePolicy.Always;

    options.Cookie.SameSite = SameSiteMode.Lax;

    options.LoginPath = "/account/login";

    options.AccessDeniedPath = "/account/login";

    options.ExpireTimeSpan =
        TimeSpan.FromDays(7);

    options.SlidingExpiration = true;
});

builder.Services.AddAuthorization();

// =========================================
// BUILD APPLICATION
// =========================================

var app = builder.Build();

// =========================================
// ERROR HANDLING
// =========================================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler(
        "/Error",
        createScopeForErrors: true
    );

    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute(
    "/not-found",
    createScopeForStatusCodePages: true
);

app.UseHttpsRedirection();

// Require HTTPS for hosted requests.
if (isHosted)
{
    app.Use(async (context, next) =>
    {
        if (!context.Request.IsHttps)
        {
            context.Response.StatusCode = 403;

            await context.Response.WriteAsync(
                "DisasterReady requires HTTPS."
            );

            return;
        }

        await next();
    });
}

// =========================================
// SECURITY MIDDLEWARE
// =========================================

app.UseAuthentication();

app.UseAuthorization();

app.UseAntiforgery();

// =========================================
// STATIC ASSETS
// =========================================

app.MapStaticAssets();

// =========================================
// AUTHENTICATION ENDPOINTS
// =========================================

app.MapAuthEndpoints();

// =========================================
// BLAZOR ROUTING
// =========================================

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// =========================================
// START APPLICATION
// =========================================

app.Run();
