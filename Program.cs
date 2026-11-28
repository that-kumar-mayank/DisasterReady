
using DisasterReady.Components;
using DisasterReady.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Components.Authorization;

var builder = WebApplication.CreateBuilder(args);

// =========================================
// BLAZOR SERVICES
// =========================================

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddCascadingAuthenticationState();

// Periodically revalidate interactive authentication.
builder.Services.AddScoped<
    AuthenticationStateProvider,
    IdentityRevalidationProvider>();

// =========================================
// SQLITE DATABASE
// =========================================

var databasePath = Path.Combine(
    builder.Environment.ContentRootPath,
    "DisasterReady.db"
);

var connectionString =
    new SqliteConnectionStringBuilder
    {
        DataSource = databasePath
    }.ToString();

builder.Services.AddDbContextFactory<ApplicationDbContext>(
    options =>
        options.UseSqlite(connectionString)
);

// =========================================
// ASP.NET CORE IDENTITY
// =========================================

builder.Services
    .AddIdentity<IdentityUser, IdentityRole>(options =>
    {
        // Require unique email addresses.
        options.User.RequireUniqueEmail = true;

        // Password requirements.
        options.Password.RequiredLength = 10;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = true;

        // Account lockout configuration.
        options.Lockout.AllowedForNewUsers = true;
        options.Lockout.MaxFailedAccessAttempts = 5;

        options.Lockout.DefaultLockoutTimeSpan =
            TimeSpan.FromMinutes(5);

        // Email verification is disabled for
        // local project demonstration.
        options.SignIn.RequireConfirmedEmail = false;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// =========================================
// SECURITY STAMP VALIDATION
// =========================================

// Revalidate Identity authentication cookies.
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

// Enable authorization.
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

// Handle missing pages and empty error responses.
app.UseStatusCodePagesWithReExecute(
    "/not-found",
    createScopeForStatusCodePages: true
);

// =========================================
// SECURITY MIDDLEWARE
// =========================================

app.UseHttpsRedirection();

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
