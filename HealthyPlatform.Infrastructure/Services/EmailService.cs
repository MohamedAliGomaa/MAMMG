using HealthyPlatform.Application.Interfaces;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;
using MimeKit.Text;

namespace HealthyPlatform.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;

    public EmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    #region SendEmailAsync
    public async Task SendEmailAsync(string toEmail, string subject, string body)
    {
        var smtpHost = _configuration["SmtpSettings:Host"];
        var smtpPort = int.Parse(_configuration["SmtpSettings:Port"] ?? "587");
        var senderEmail = _configuration["SmtpSettings:SenderEmail"];
        var senderPassword = _configuration["SmtpSettings:SenderPassword"];

        if (string.IsNullOrEmpty(smtpHost) || string.IsNullOrEmpty(senderEmail))
        {
            Console.WriteLine($"[Email Console Log] To: {toEmail} | Subject: {subject} | Body: {body}");
            return;
        }

        var email = new MimeMessage();
        email.From.Add(new MailboxAddress("Healthy Life Support", senderEmail));
        email.To.Add(MailboxAddress.Parse(toEmail));
        email.Subject = subject;
        email.Body = new TextPart(TextFormat.Html) { Text = body };

        using var smtp = new SmtpClient();
        // الاتصال الآمن مع Gmail عبر MailKit
        await smtp.ConnectAsync(smtpHost, smtpPort, SecureSocketOptions.StartTls);
        await smtp.AuthenticateAsync(senderEmail, senderPassword);
        await smtp.SendAsync(email);
        await smtp.DisconnectAsync(true);
    }
    #endregion

}