using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Portfolio.Services;

public sealed class SmtpEmailService(IOptions<EmailSettings> options) : IEmailService
{
    private readonly EmailSettings _cfg = options.Value;

    public async Task SendContactAsync(string name, string fromEmail, string message)
    {
        var mail = new MimeMessage();
        mail.From.Add(new MailboxAddress("Portfolio Contact", _cfg.From));
        mail.To.Add(new MailboxAddress("Tomás López Meza", _cfg.To));
        mail.ReplyTo.Add(new MailboxAddress(name, fromEmail));
        mail.Subject = $"[Portfolio] Mensaje de {name}";

        mail.Body = new TextPart("plain")
        {
            Text = $"De: {name} <{fromEmail}>\n\n{message}"
        };

        using var client = new SmtpClient();
        await client.ConnectAsync(_cfg.SmtpHost, _cfg.SmtpPort, SecureSocketOptions.StartTls);
        await client.AuthenticateAsync(_cfg.Username, _cfg.Password);
        await client.SendAsync(mail);
        await client.DisconnectAsync(true);
    }
}
