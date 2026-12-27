namespace Petroflow.Models
{
    public class EmailSettings
    {
        public string GmailAddress { get; set; } = string.Empty;

        public string GmailAppPassword { get; set; } = string.Empty;

        public string SenderName { get; set; } = "PETROFLOW";

        public string Host { get; set; } = "smtp.gmail.com";

        public int Port { get; set; } = 587;
    }
}
