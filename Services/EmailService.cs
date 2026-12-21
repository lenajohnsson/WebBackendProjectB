using System.Net.Security;
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Hosting;
using MimeKit;

public class EmailService : IEmailSender
{
    private readonly IHostEnvironment _environment;

    public EmailService(IHostEnvironment environment)
    {
        _environment = environment;
    }

    public async Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        var pickupDirectory = Path.Combine(_environment.ContentRootPath, "TempMail");
        var message = new MimeMessage();

        message.From.Add(MailboxAddress.Parse("test@test.com"));
        message.To.Add(MailboxAddress.Parse(email));
        message.Subject = subject;
        message.Body = new TextPart("html")
        {
            Text = htmlMessage
        };

        await SaveToPickupDirectory(message, pickupDirectory);
        await Task.CompletedTask;
    }

    public async Task SendEmail(MimeMessage message)
    {
        message.From.Add(new MailboxAddress("Sender Name", "fromemail"));

        using (var client = new SmtpClient())
        {
            client.ServerCertificateValidationCallback = (sender, certificate, chain, SslPolicyErrors) => true;
            client.Connect("smtp.example.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
            client.Authenticate("smtp_username", "smtp_password");

            await client.SendAsync(message);
            client.Disconnect(true);
        }
    }

    private async Task SaveToPickupDirectory(MimeMessage message, string pickupDirectory)
    {
        if (!Directory.Exists(pickupDirectory))
        {
            Directory.CreateDirectory(pickupDirectory);
        }

        var path = Path.Combine(pickupDirectory, Guid.NewGuid().ToString() + ".eml");

        using (var stream = File.Create(path))
        {
            await message.WriteToAsync(stream);
        }
    }
}