using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;

namespace PhoneBook.Services;

internal class EmailSender(IConfiguration configuration)
{
    public async Task SendAsync(string to, string subject, string body)
    {
        var host = configuration["Email:SmtpHost"]
            ?? throw new InvalidOperationException("Missing Email:SmtpHost configuration.");

        if (!int.TryParse(configuration["Email:SmtpPort"], out var port))
            throw new InvalidOperationException("Missing or invalid Email:SmtpPort configuration.");

        var from = configuration["Email:From"]
            ?? throw new InvalidOperationException("Missing Email:From configuration.");

        using var message = new MimeMessage();
        message.From.Add(MailboxAddress.Parse(from));
        message.To.Add(MailboxAddress.Parse(to));
        message.Subject = subject;
        message.Body = new TextPart("plain") { Text = body };

        using var client = new SmtpClient();
        await client.ConnectAsync(host, port, SecureSocketOptions.None);
        await client.SendAsync(message);
        await client.DisconnectAsync(quit: true);
    }
}