
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace DisasterReady.Data;

// Obtain the account from trusted server authentication
// state, never from form fields.
public static class UserProgressAccess
{
    public static async Task<string?> GetUserIdAsync(
        ClaimsPrincipal principal,
        ApplicationDbContext db)
    {
        if (principal.Identity?.IsAuthenticated != true)
        {
            return null;
        }

        var id = principal.FindFirstValue(
            ClaimTypes.NameIdentifier
        );

        var stamp = principal.FindFirstValue(
            "AspNet.Identity.SecurityStamp"
        );

        if (string.IsNullOrWhiteSpace(id) ||
            string.IsNullOrEmpty(stamp))
        {
            return null;
        }

        var account = await db.Users
            .AsNoTracking()
            .Where(u => u.Id == id)
            .Select(u => new
            {
                u.Id,
                u.SecurityStamp
            })
            .SingleOrDefaultAsync();

        return account != null &&
               string.Equals(
                   account.SecurityStamp,
                   stamp,
                   StringComparison.Ordinal
               )
            ? account.Id
            : null;
    }
}
