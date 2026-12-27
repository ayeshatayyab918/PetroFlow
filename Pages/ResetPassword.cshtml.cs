using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using Petroflow.Models;

namespace Petroflow.Pages.Account
{
    [AllowAnonymous]
    public class ResetPasswordModel : PageModel
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly ILogger<ResetPasswordModel> logger;

        public ResetPasswordModel(
            UserManager<ApplicationUser> userManager,
            ILogger<ResetPasswordModel> logger)
        {
            this.userManager = userManager;
            this.logger = logger;
        }

        [BindProperty]
        public ResetInputModel Input { get; set; } = new();

        public string Message { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;

        public bool TokenIsValid { get; set; }

        public class ResetInputModel
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; } = string.Empty;

            [Required]
            public string Token { get; set; } = string.Empty;

            [Required(ErrorMessage = "Enter your new password.")]
            [StringLength(100, MinimumLength = 8,
                ErrorMessage = "Password must contain at least 8 characters.")]
            public string Password { get; set; } = string.Empty;

            [Required(ErrorMessage = "Please confirm your password.")]
            [Compare(nameof(Password),
                ErrorMessage = "Passwords do not match.")]
            public string ConfirmPassword { get; set; } = string.Empty;
        }

        public void OnGet(string? email, string? token)
        {
            Input.Email = email ?? string.Empty;
            Input.Token = token ?? string.Empty;

            TokenIsValid =
                !string.IsNullOrWhiteSpace(Input.Email) &&
                !string.IsNullOrWhiteSpace(Input.Token);

            if (!TokenIsValid)
            {
                ErrorMessage =
                    "This password reset link is invalid or incomplete.";
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            TokenIsValid = true;

            if (!ModelState.IsValid)
            {
                ErrorMessage =
                    "Please enter valid password details and make sure both passwords match.";

                return Page();
            }

            try
            {
                var user = await userManager.FindByEmailAsync(
                    Input.Email.Trim());

                if (user == null)
                {
                    TokenIsValid = false;
                    ErrorMessage =
                        "This password reset link is invalid or has expired.";

                    return Page();
                }

                byte[] tokenBytes;

                try
                {
                    tokenBytes = WebEncoders.Base64UrlDecode(Input.Token);
                }
                catch (FormatException)
                {
                    TokenIsValid = false;
                    ErrorMessage =
                        "This password reset link is invalid or has expired.";

                    return Page();
                }

                var originalToken = Encoding.UTF8.GetString(tokenBytes);

                var result = await userManager.ResetPasswordAsync(
                    user,
                    originalToken,
                    Input.Password);

                if (result.Succeeded)
                {
                    logger.LogInformation(
                        "Password successfully reset for user.");

                    Message =
                        "Your password has been updated successfully. You can now log in.";

                    TokenIsValid = false;
                    Input.Password = string.Empty;
                    Input.ConfirmPassword = string.Empty;

                    return Page();
                }

                ErrorMessage = string.Join(
                    " ",
                    result.Errors.Select(error => error.Description));

                return Page();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Password reset failed.");

                ErrorMessage =
                    "Something went wrong. Please request a new reset link.";

                return Page();
            }
        }
    }
}
