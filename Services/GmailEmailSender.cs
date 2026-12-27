
using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using Petroflow.Models;

namespace Petroflow.Services
{
    public class GmailEmailSender : IEmailSender
    {
        private readonly EmailSettings settings;

        public GmailEmailSender(
            IOptions<EmailSettings> options)
        {
            settings = options.Value;
        }

        public async Task SendEmailAsync(
            string recipient,
            string subject,
            string htmlMessage)
        {
            if (string.IsNullOrWhiteSpace(settings.GmailAddress) ||
                string.IsNullOrWhiteSpace(settings.GmailAppPassword))
            {
                throw new InvalidOperationException(
                    "Gmail settings are missing. Configure them using User Secrets.");
            }

            using var message = new MailMessage();

            message.From = new MailAddress(
                settings.GmailAddress,
                settings.SenderName);

            message.To.Add(recipient);
            message.Subject = subject;
            message.Body = htmlMessage;
            message.IsBodyHtml = true;

            using var client = new SmtpClient(
                settings.Host,
                settings.Port)
            {
                EnableSsl = true,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(
                    settings.GmailAddress,
                    settings.GmailAppPassword)
            };

            await client.SendMailAsync(message);
        }
    }
}
