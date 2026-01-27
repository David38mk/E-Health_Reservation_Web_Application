using Microsoft.AspNetCore.Identity.UI.Services;
using System.Net;
using System.Net.Mail;

public class SmtpEmailSender : IEmailSender
{
    public Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        var client = new SmtpClient("smtp.gmail.com", 587)
        {
            Credentials = new NetworkCredential("your@email.com", "app-password"),
            EnableSsl = true
        };

        var mail = new MailMessage("your@email.com", email, subject, htmlMessage)
        {
            IsBodyHtml = true
        };

        return client.SendMailAsync(mail);
    }
}
