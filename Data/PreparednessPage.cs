
using System.Text.Json;
using DisasterReady.Models;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;

namespace DisasterReady.Data;

public abstract class PreparednessPage<T> : ComponentBase
    where T : class, new()
{
    // =========================================
    // DEPENDENCY INJECTION
    // =========================================

    [Inject]
    protected IDbContextFactory<ApplicationDbContext>
        DbFactory
    { get; set; } = default!;

    [Inject]
    protected AuthenticationStateProvider
        AuthState
    { get; set; } = default!;

    [Inject]
    protected IDataProtectionProvider
        ProtectionProvider
    { get; set; } = default!;

    [Inject]
    protected ILogger<PreparednessPage<T>>
        Logger
    { get; set; } = default!;

    // =========================================
    // COMPONENT STATE
    // =========================================

    protected T State { get; set; } = new();

    protected bool SignedIn { get; private set; }

    protected bool Ready { get; private set; }

    protected bool Busy { get; private set; }

    protected string Message { get; private set; }
        = "Loading your progress...";

    protected abstract string Module { get; }

    // =========================================
    // LOAD SAVED INFORMATION
    // =========================================

    protected override async Task OnInitializedAsync()
    {
        Ready = false;

        try
        {
            var principal =
                (await AuthState.GetAuthenticationStateAsync())
                .User;

            SignedIn =
                principal.Identity?.IsAuthenticated == true;

            // Guests can use the module without saving.
            if (!SignedIn)
            {
                Message =
                    "Guest mode: Sign in to save your progress.";

                Ready = true;

                return;
            }

            await using var db =
                await DbFactory.CreateDbContextAsync();

            // Verify the authenticated user.
            var userId =
                await UserProgressAccess.GetUserIdAsync(
                    principal,
                    db
                );

            if (userId == null)
            {
                Message =
                    "Your session is no longer valid. " +
                    "Please sign in again.";

                return;
            }

            // Retrieve only this user's module record.
            var record = await db.PreparednessRecords
                .AsNoTracking()
                .SingleOrDefaultAsync(r =>
                    r.UserId == userId &&
                    r.Module == Module
                );

            if (record != null)
            {
                // Decrypt the stored information.
                var protector =
                    ProtectionProvider.CreateProtector(
                        "DisasterReady.Preparedness.v1",
                        userId,
                        Module
                    );

                string json =
                    protector.Unprotect(record.ProtectedData);

                State = JsonSerializer.Deserialize<T>(json)
                    ?? throw new InvalidOperationException(
                        "Invalid saved preparedness data."
                    );

                Message =
                    "Your previously saved progress has been restored.";
            }
            else
            {
                Message = "No saved progress yet.";
            }

            Ready = true;
        }
        catch (Exception ex)
        {
            Logger.LogError(
                ex,
                "Unable to load preparedness module {Module}.",
                Module
            );

            Message =
                "Unable to load saved information. " +
                "Refresh the page or check database configuration.";
        }
    }

    // =========================================
    // SAVE INFORMATION
    // =========================================

    protected async Task<bool> SaveProgressAsync(
        int completed,
        int total)
    {
        if (!Ready || Busy)
        {
            return false;
        }

        if (!SignedIn)
        {
            Message =
                "Guest mode: Your changes are temporary.";

            return false;
        }

        if (completed < 0 ||
            total < 0 ||
            completed > total)
        {
            Message = "Invalid progress information.";

            return false;
        }

        Busy = true;

        Message = "Saving your progress...";

        try
        {
            var principal =
                (await AuthState.GetAuthenticationStateAsync())
                .User;

            await using var db =
                await DbFactory.CreateDbContextAsync();

            var userId =
                await UserProgressAccess.GetUserIdAsync(
                    principal,
                    db
                );

            if (userId == null)
            {
                Message =
                    "Your session has expired. Sign in again.";

                return false;
            }

            // Convert the C# object into JSON.
            string json = JsonSerializer.Serialize(State);

            // Protect personal information before storing it.
            var protector =
                ProtectionProvider.CreateProtector(
                    "DisasterReady.Preparedness.v1",
                    userId,
                    Module
                );

            string protectedData = protector.Protect(json);

            DateTime updatedAt = DateTime.UtcNow;

            // Insert a record if it does not exist.
            // Otherwise update the existing record.
            // All interpolated values are SQL parameters.

            await db.Database.ExecuteSqlInterpolatedAsync(
                $"""
                INSERT INTO PreparednessRecords
                (
                    UserId,
                    Module,
                    ProtectedData,
                    Completed,
                    Total,
                    UpdatedAtUtc
                )
                VALUES
                (
                    {userId},
                    {Module},
                    {protectedData},
                    {completed},
                    {total},
                    {updatedAt}
                )
                ON CONFLICT(UserId, Module)
                DO UPDATE SET
                    ProtectedData = excluded.ProtectedData,
                    Completed = excluded.Completed,
                    Total = excluded.Total,
                    UpdatedAtUtc = excluded.UpdatedAtUtc;
                """
            );

            Message = "✓ Progress saved successfully.";

            return true;
        }
        catch (Exception ex)
        {
            Logger.LogError(
                ex,
                "Unable to save preparedness module {Module}.",
                Module
            );

            Message =
                "Unable to save progress. Please retry " +
                "before leaving this page.";

            return false;
        }
        finally
        {
            Busy = false;
        }
    }

    // =========================================
    // DELETE SAVED INFORMATION
    // =========================================

    protected async Task<bool> DeleteProgressAsync()
    {
        if (!Ready || Busy)
        {
            return false;
        }

        if (!SignedIn)
        {
            Message = "Guest information cleared.";

            return true;
        }

        Busy = true;

        try
        {
            var principal =
                (await AuthState.GetAuthenticationStateAsync())
                .User;

            await using var db =
                await DbFactory.CreateDbContextAsync();

            var userId =
                await UserProgressAccess.GetUserIdAsync(
                    principal,
                    db
                );

            if (userId == null)
            {
                Message =
                    "Your session has expired. Sign in again.";

                return false;
            }

            // Delete only the current user's module record.
            await db.PreparednessRecords
                .Where(r =>
                    r.UserId == userId &&
                    r.Module == Module)
                .ExecuteDeleteAsync();

            Message = "Saved information cleared successfully.";

            return true;
        }
        catch (Exception ex)
        {
            Logger.LogError(
                ex,
                "Unable to delete preparedness module {Module}.",
                Module
            );

            Message =
                "Unable to clear saved information. Please retry.";

            return false;
        }
        finally
        {
            Busy = false;
        }
    }
}
