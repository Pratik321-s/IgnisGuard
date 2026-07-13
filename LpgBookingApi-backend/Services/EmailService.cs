using System.Net;
using System.Net.Mail;

namespace LpgBookingApi.Services
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string body);
    }

    public class EmailSettings
    {
        public string SmtpServer { get; set; } = string.Empty;
        public int Port { get; set; } = 587;
        public string SenderName { get; set; } = string.Empty;
        public string SenderEmail { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool EnableSsl { get; set; } = true;
        public bool UseMock { get; set; } = true;
    }

    public class EmailService : IEmailService
    {
        private readonly EmailSettings _emailSettings;

        public EmailService(IConfiguration configuration)
        {
            _emailSettings = configuration.GetSection("EmailSettings").Get<EmailSettings>() ?? new EmailSettings();
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            if (_emailSettings.UseMock)
            {
                var mockFilePath = Path.Combine(Directory.GetCurrentDirectory(), "mock_emails.txt");
                var emailContent = $"\n========================================\n" +
                                   $"Date: {DateTime.Now}\n" +
                                   $"To: {toEmail}\n" +
                                   $"Subject: {subject}\n" +
                                   $"Body:\n{body}\n" +
                                   $"========================================\n";
                await File.AppendAllTextAsync(mockFilePath, emailContent);
                Console.WriteLine($"[MOCK EMAIL SENT to {toEmail}]: {subject}");
                return;
            }

            using (var message = new MailMessage())
            {
                message.From = new MailAddress(_emailSettings.SenderEmail, _emailSettings.SenderName);
                message.To.Add(new MailAddress(toEmail));
                message.Subject = subject;
                message.Body = body;
                message.IsBodyHtml = true;

                using (var client = new SmtpClient(_emailSettings.SmtpServer, _emailSettings.Port))
                {
                    client.UseDefaultCredentials = false;
                    client.Credentials = new NetworkCredential(_emailSettings.SenderEmail, _emailSettings.Password);
                    client.EnableSsl = _emailSettings.EnableSsl;
                    await client.SendMailAsync(message);
                }
            }
        }
    }
}
