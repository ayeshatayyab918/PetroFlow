using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Petroflow.Models;

namespace Petroflow.Pages
{
    [AllowAnonymous]
    public class LoginModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly UserManager<ApplicationUser> userManager;

        public LoginModel(
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager)
        {
            this.signInManager = signInManager;
            this.userManager = userManager;
        }

        [BindProperty]
        public LoginInput Input { get; set; } = new();

        [BindProperty]
        public string? ReturnUrl { get; set; }

        [TempData]
        public string? SuccessMessage { get; set; }

        public string? ErrorMessage { get; set; }

        public void OnGet(string? returnUrl = null)
        {
            ReturnUrl = returnUrl;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ErrorMessage = "Please enter a valid email and password.";
                return Page();
            }

            var user = await userManager.FindByEmailAsync(
                Input.Email.Trim());

            if (user == null)
            {
                ErrorMessage = "Invalid email or password.";
                return Page();
            }

            if (!user.EmailConfirmed)
            {
                ErrorMessage = "Please verify your email before signing in.";
                return Page();
            }

            var result = await signInManager.PasswordSignInAsync(
                user,
                Input.Password,
                Input.RememberMe,
                lockoutOnFailure: true);

            if (result.Succeeded)
            {
                if (!string.IsNullOrWhiteSpace(ReturnUrl) &&
                    Url.IsLocalUrl(ReturnUrl))
                {
                    return LocalRedirect(ReturnUrl);
                }

                return LocalRedirect("/");
            }

            if (result.IsLockedOut)
            {
                ErrorMessage =
                    "Your account is temporarily locked. Please try again later.";
            }
            else
            {
                ErrorMessage = "Invalid email or password.";
            }

            return Page();
        }

        public class LoginInput
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; } = string.Empty;

            [Required]
            public string Password { get; set; } = string.Empty;

            public bool RememberMe { get; set; }
        }
    }
}
