
namespace Petroflow.Services
{
    public interface IEmailSender
    {
        Task SendEmailAsync(
            string recipient,
            string subject,
            string htmlMessage);
    }
}
