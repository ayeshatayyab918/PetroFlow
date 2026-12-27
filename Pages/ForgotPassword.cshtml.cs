
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using Petroflow.Models;
using Petroflow.Services;

namespace Petroflow.Pages.Account
{
    [AllowAnonymous]
    public class ForgotPasswordModel : PageModel
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IEmailSender emailSender;
        private readonly ILogger<ForgotPasswordModel> logger;

        public ForgotPasswordModel(
            UserManager<ApplicationUser> userManager,
            IEmailSender emailSender,
            ILogger<ForgotPasswordModel> logger)
        {
            this.userManager = userManager;
            this.emailSender = emailSender;
            this.logger = logger;
        }

        [BindProperty]
        public ForgotPasswordInput Input { get; set; } = new();

        public string? Message { get; set; }

        public string? ErrorMessage { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ErrorMessage = "Please enter a valid email address.";
                return Page();
            }

            try
            {
                var user = await userManager.FindByEmailAsync(
                    Input.Email.Trim());

                if (user != null &&
                    await userManager.IsEmailConfirmedAsync(user))
                {
                    var token =
                        await userManager.GeneratePasswordResetTokenAsync(user);

                    var encodedToken =
                        WebEncoders.Base64UrlEncode(
                            Encoding.UTF8.GetBytes(token));

                    // This route and parameter match your existing
                    // Pages/ResetPassword.cshtml.cs file.
                    var resetUrl = Url.Page(
                        "/ResetPassword",
                        pageHandler: null,
                        values: new
                        {
                            email = user.Email,
                            token = encodedToken
                        },
                        protocol: Request.Scheme);

                    if (string.IsNullOrWhiteSpace(resetUrl))
                    {
                        throw new InvalidOperationException(
                            "Could not create the password reset link.");
                    }

                    var safeUrl =
                        HtmlEncoder.Default.Encode(resetUrl);

                    var emailBody = $@"
                        <div style='font-family:Arial,sans-serif;
                                    background:#071322;
                                    padding:30px;
                                    color:#eaf8ff;'>

                            <h2 style='color:#55dced;'>
                                PETROFLOW
                            </h2>

                            <h3>Password Reset Request</h3>

                            <p>
                                We received a request to reset your password.
                            </p>

                            <p>
                                Use the secure link below to choose a new password:
                            </p>

                            <a href='{safeUrl}'
                               style='display:inline-block;
                                      padding:14px 22px;
                                      background:#078da7;
                                      color:white;
                                      text-decoration:none;
                                      border-radius:6px;'>
                                RESET PASSWORD
                            </a>

                            <p style='margin-top:25px;color:#91aebe;'>
                                If you did not request this, you can ignore this email.
                            </p>
                        </div>";

                    await emailSender.SendEmailAsync(
                        user.Email!,
                        "PETROFLOW - Password Reset",
                        emailBody);
                }

                // Do not reveal whether an email is registered.
                Message =
                    "If an eligible account exists for that email, a password-reset link has been sent.";

                return Page();
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "An error occurred while processing a password reset request.");

                ErrorMessage =
                    "We could not process your request. Please try again later.";

                return Page();
            }
        }

        public class ForgotPasswordInput
        {
            [Required(ErrorMessage = "Email address is required.")]
            [EmailAddress(ErrorMessage = "Enter a valid email address.")]
            public string Email { get; set; } = string.Empty;
        }
    }
}
