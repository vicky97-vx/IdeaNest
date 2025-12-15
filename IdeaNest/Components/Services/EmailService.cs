using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;

public class EmailService
{
    private readonly IConfiguration _config;

    public EmailService(IConfiguration config)
    {
        _config = config;
    }

    public async Task<bool> SendNewsletterEmailAsync(string to)
    {
        try
        {
            var smtpHost = _config["Brevo:Host"];
            var smtpPort = int.Parse(_config["Brevo:Port"]);
            var smtpUser = _config["Brevo:Username"];
            var smtpPass = _config["Brevo:Password"];
            var fromEmail = _config["Brevo:FromEmail"];
            var fromName = _config["Brevo:FromName"];

            var message = new MailMessage();
            message.From = new MailAddress(fromEmail, fromName);
            message.To.Add(to);
            //message.Subject = subject;
            //message.Body = htmlContent;
            message.IsBodyHtml = true;

            var client = new SmtpClient(smtpHost, smtpPort)
            {
                EnableSsl = true,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(smtpUser, smtpPass)
            };

            await client.SendMailAsync(message);
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"SMTP Error: {ex.Message}");
            return false;
        }
    }
}

