
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server;
using Microsoft.EntityFrameworkCore;

namespace DisasterReady.Data;

public class IdentityRevalidationProvider
    : RevalidatingServerAuthenticationStateProvider
{
    private readonly IDbContextFactory<ApplicationDbContext>
        DbFactory;

    // Constructor.
    public IdentityRevalidationProvider(
        ILoggerFactory loggerFactory,
        IDbContextFactory<ApplicationDbContext> dbFactory)
        : base(loggerFactory)
    {
        DbFactory = dbFactory;
    }

    // Revalidate the authentication state every five minutes.
    protected override TimeSpan RevalidationInterval =>
        TimeSpan.FromMinutes(5);

    // Verify that the authenticated account remains valid.
    protected override async Task<bool>
        ValidateAuthenticationStateAsync(
            AuthenticationState authenticationState,
            CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        await using var db =
            await DbFactory.CreateDbContextAsync(
                cancellationToken
            );

        var userId =
            await UserProgressAccess.GetUserIdAsync(
                authenticationState.User,
                db
            );

        return !string.IsNullOrWhiteSpace(userId);
    }
}
