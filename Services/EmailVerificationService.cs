
using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using Petroflow.Models;

namespace Petroflow.Services
{
    public class EmailVerificationService
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IEmailSender emailSender;
        private readonly IPasswordHasher<ApplicationUser> passwordHasher;
        private readonly ILogger<EmailVerificationService> logger;

        public EmailVerificationService(
            UserManager<ApplicationUser> userManager,
            IEmailSender emailSender,
            IPasswordHasher<ApplicationUser> passwordHasher,
            ILogger<EmailVerificationService> logger)
        {
            this.userManager = userManager;
            this.emailSender = emailSender;
            this.passwordHasher = passwordHasher;
            this.logger = logger;
        }

        // SEND VERIFICATION CODE
        public async Task<(bool Success, string Message)> SendCodeAsync(
            ApplicationUser user)
        {
            if (user.EmailConfirmed)
                return (true, "This email address is already verified.");

            if (string.IsNullOrWhiteSpace(user.Email))
                return (false, "The account does not have a valid email address.");

            var now = DateTimeOffset.UtcNow;

            if (user.VerificationCodeSentAtUtc.HasValue &&
                now - user.VerificationCodeSentAtUtc.Value < TimeSpan.FromSeconds(60))
            {
                return (false,
                    "Please wait 60 seconds before requesting another code.");
            }

            string code = RandomNumberGenerator
                .GetInt32(0, 1_000_000)
                .ToString("D6");

            user.VerificationCodeHash =
                passwordHasher.HashPassword(user, code);

            user.VerificationCodeExpiresAtUtc = now.AddMinutes(10);
            user.VerificationCodeSentAtUtc = now;
            user.VerificationCodeAttempts = 0;

            var updateResult = await userManager.UpdateAsync(user);

            if (!updateResult.Succeeded)
            {
                logger.LogError(
                    "Could not save verification code for user.");

                return (false,
                    "Could not prepare the verification code. Please try again.");
            }

            string safeName = System.Net.WebUtility.HtmlEncode(
                user.DisplayName ?? "User");

            string emailBody = $"""
                <div style="font-family:Arial,sans-serif;
                            background:#071426;
                            color:#ffffff;
                            padding:30px;
                            border-radius:12px;">

                    <h1 style="color:#35d9ff;">PETROFLOW</h1>

                    <h2>Email Verification</h2>

                    <p>Hello {safeName},</p>

                    <p>
                        Use the verification code below
                        to confirm your Petroflow account.
                    </p>

                    <div style="background:#102b46;
                                padding:20px;
                                text-align:center;
                                border-radius:10px;
                                font-size:32px;
                                letter-spacing:8px;
                                color:#35d9ff;
                                font-weight:bold;">
                        {code}
                    </div>

                    <p>This code expires in 10 minutes.</p>

                    <p>
                        If you did not request this account,
                        you can ignore this email.
                    </p>

                    <p style="color:#9bb3c9;">
                        PETROFLOW SECURITY SYSTEM
                    </p>
                </div>
                """;

            try
            {
                await emailSender.SendEmailAsync(
                    user.Email,
                    "Your Petroflow Verification Code",
                    emailBody);

                logger.LogInformation(
                    "Verification email sent successfully.");

                return (true,
                    "A verification code has been sent to your email address.");
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Could not send a verification email.");

                user.VerificationCodeHash = null;
                user.VerificationCodeExpiresAtUtc = null;
                user.VerificationCodeSentAtUtc = null;
                user.VerificationCodeAttempts = 0;

                var cleanupResult = await userManager.UpdateAsync(user);

                if (!cleanupResult.Succeeded)
                {
                    logger.LogError(
                        "Could not clear failed verification code.");
                }

                return (false,
                    "The email could not be sent. Check the Gmail configuration and try again.");
            }
        }

        // VERIFY CODE
        public async Task<(bool Success, string Message)> VerifyCodeAsync(
            string email,
            string enteredCode)
        {
            if (string.IsNullOrWhiteSpace(email))
                return (false, "Email address is missing.");

            var user = await userManager.FindByEmailAsync(email.Trim());

            if (user == null)
                return (false, "Invalid email or verification code.");

            if (user.EmailConfirmed)
                return (true, "Your email is already verified.");

            if (string.IsNullOrWhiteSpace(user.VerificationCodeHash) ||
                !user.VerificationCodeExpiresAtUtc.HasValue)
            {
                return (false,
                    "No active verification code exists. Request a new one.");
            }

            if (user.VerificationCodeExpiresAtUtc.Value <= DateTimeOffset.UtcNow)
            {
                user.VerificationCodeHash = null;
                user.VerificationCodeExpiresAtUtc = null;
                user.VerificationCodeSentAtUtc = null;
                user.VerificationCodeAttempts = 0;

                var expiryUpdate = await userManager.UpdateAsync(user);

                if (!expiryUpdate.Succeeded)
                    logger.LogError("Could not clear expired verification code.");

                return (false, "Your code has expired. Request a new code.");
            }

            if (user.VerificationCodeAttempts >= 5)
            {
                return (false,
                    "Too many incorrect attempts. Request a new code.");
            }

            string code = enteredCode?.Trim() ?? "";

            if (code.Length != 6 || !code.All(char.IsDigit))
            {
                return (false,
                    "Enter the six-digit verification code.");
            }

            var verificationResult =
                passwordHasher.VerifyHashedPassword(
                    user,
                    user.VerificationCodeHash,
                    code);

            if (verificationResult == PasswordVerificationResult.Failed)
            {
                user.VerificationCodeAttempts++;

                var attemptUpdate = await userManager.UpdateAsync(user);

                if (!attemptUpdate.Succeeded)
                    logger.LogError("Could not update verification attempts.");

                return (false, "The verification code is incorrect.");
            }

            // CONFIRM EMAIL
            user.EmailConfirmed = true;

            // CLEAR VERIFICATION DATA
            user.VerificationCodeHash = null;
            user.VerificationCodeExpiresAtUtc = null;
            user.VerificationCodeSentAtUtc = null;
            user.VerificationCodeAttempts = 0;

            var confirmationResult = await userManager.UpdateAsync(user);

            if (!confirmationResult.Succeeded)
            {
                logger.LogError(
                    "Email confirmation update failed: {Errors}",
                    string.Join(", ",
                        confirmationResult.Errors.Select(e => e.Description)));

                return (false,
                    "Email confirmation failed. Please try again.");
            }

            logger.LogInformation(
                "Email successfully verified for user.");

            return (true,
                "Your email has been verified successfully. You can now log in.");
        }
    }
}
