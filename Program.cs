using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace SmtpTestMailer
{
    class Program
    {
        // Gmail SMTP settings
        private const string SmtpHost = "smtp.gmail.com";
        private const int SmtpPort = 587;

        // Read credentials from GitHub Secrets
        private static readonly string FromEmail =
            Environment.GetEnvironmentVariable("GMAIL_USERNAME")
            ?? throw new InvalidOperationException("GMAIL_USERNAME is missing.");

        private static readonly string AppPassword =
            Environment.GetEnvironmentVariable("GMAIL_APP_PASSWORD")
            ?? throw new InvalidOperationException("GMAIL_APP_PASSWORD is missing.");

        private static readonly string[] ToEmails =
        {
            "dwaynejohnsonjohnson89@gmail.com",
            "syamdeep12345@gmail.com"
        };

        static async Task Main(string[] args)
        {
            Console.WriteLine("SMTP Test Mailer started.");

            await SendTestMailAsync();

            Console.WriteLine("Email execution completed.");
        }

        private static async Task SendTestMailAsync()
        {
            try
            {
                using var client = new SmtpClient(SmtpHost, SmtpPort)
                {
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(
                        FromEmail,
                        AppPassword
                    ),
                    Timeout = 30000
                };

                using var message = new MailMessage
                {
                    From = new MailAddress(FromEmail, "SMTP Test"),
                    Subject = $"SMTP Test Mail - {DateTime.Now:dd-MM-yyyy HH:mm:ss}",
                    Body = $@"
                        <h3>SMTP Test Mail</h3>
                        <p>This is an automated test email.</p>
                        <p>Sent at: {DateTime.Now:dd-MM-yyyy HH:mm:ss}</p>
                    ",
                    IsBodyHtml = true
                };

                foreach (var to in ToEmails)
                {
                    message.To.Add(to);
                }

                await client.SendMailAsync(message);

                Console.WriteLine(
                    $"[{DateTime.Now:HH:mm:ss}] Email sent successfully to: {string.Join(", ", ToEmails)}"
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"[{DateTime.Now:HH:mm:ss}] Email failed: {ex.Message}"
                );

                // Mark the GitHub Actions run as failed
                throw;
            }
        }
    }
}