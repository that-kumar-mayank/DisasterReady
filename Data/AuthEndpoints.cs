
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DisasterReady.Data
{
    public static class AuthEndpoints
    {
        // Register authentication endpoints.
        public static void MapAuthEndpoints(
            this WebApplication app)
        {
            app.MapPost("/auth/register", RegisterAsync)
                .AllowAnonymous();

            app.MapPost("/auth/login", LoginAsync)
                .AllowAnonymous();

            app.MapPost("/auth/logout", LogoutAsync)
                .RequireAuthorization();
        }

        // =========================================
        // REGISTER USER
        // =========================================

        private static async Task<IResult> RegisterAsync(
            [FromForm] string? email,
            [FromForm] string? password,
            [FromForm] string? confirmPassword,
            UserManager<IdentityUser> userManager)
        {
            email = email?.Trim();

            // Validate email address.
            if (string.IsNullOrWhiteSpace(email) ||
                email.Length > 256 ||
                !new EmailAddressAttribute().IsValid(email))
            {
                return Results.LocalRedirect(
                    "/account/register?status=invalid-email"
                );
            }

            // Validate password length.
            if (string.IsNullOrWhiteSpace(password) ||
                password.Length < 10 ||
                password.Length > 128)
            {
                return Results.LocalRedirect(
                    "/account/register?status=weak-password"
                );
            }

            // Check whether both passwords match.
            if (password != confirmPassword)
            {
                return Results.LocalRedirect(
                    "/account/register?status=password-mismatch"
                );
            }

            // Create a new Identity user.
            var user = new IdentityUser
            {
                UserName = email,
                Email = email,
                LockoutEnabled = true
            };

            // Identity validates and securely hashes the password.
            var result = await userManager.CreateAsync(
                user,
                password
            );

            // Handle unsuccessful registration.
            if (!result.Succeeded)
            {
                bool passwordError = result.Errors.Any(
                    error => error.Code.StartsWith("Password")
                );

                if (passwordError)
                {
                    return Results.LocalRedirect(
                        "/account/register?status=weak-password"
                    );
                }

                return Results.LocalRedirect(
                    "/account/register?status=registration-failed"
                );
            }

            // Redirect to login after successful registration.
            return Results.LocalRedirect(
                "/account/login?status=registered"
            );
        }

        // =========================================
        // LOGIN USER
        // =========================================

        private static async Task<IResult> LoginAsync(
            [FromForm] string? email,
            [FromForm] string? password,
            [FromForm] string? remember,
            SignInManager<IdentityUser> signInManager)
        {
            email = email?.Trim();

            // Validate submitted credentials.
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                email.Length > 256 ||
                password.Length > 128)
            {
                return Results.LocalRedirect(
                    "/account/login?status=invalid-login"
                );
            }

            // Authenticate the user using ASP.NET Core Identity.
            var result =
                await signInManager.PasswordSignInAsync(
                    email,
                    password,
                    isPersistent: remember == "true",
                    lockoutOnFailure: true
                );

            // Successful login.
            if (result.Succeeded)
            {
                return Results.LocalRedirect("/");
            }

            // Use a generic error message for failed login.
            return Results.LocalRedirect(
                "/account/login?status=invalid-login"
            );
        }

        // =========================================
        // LOGOUT USER
        // =========================================

        private static async Task<IResult> LogoutAsync(
            [FromForm] string? intent,
            SignInManager<IdentityUser> signInManager)
        {
            if (intent != "logout")
            {
                return Results.BadRequest();
            }

            // Remove the authentication cookie.
            await signInManager.SignOutAsync();

            return Results.LocalRedirect(
                "/account/login?status=logged-out"
            );
        }
    }
}
