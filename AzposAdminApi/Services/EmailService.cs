using MailKit.Net.Smtp;
using AzposAdminApi.Settings;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using MailKit;

namespace AzposAdminApi.Services
{
    public record EmailAttachment(string FileName, byte[] Content, string ContentType);

    public interface IEmailHelper
    {
    Task SendEmailAsync(
        string toEmail,
        string subject,
        string htmlBody,
        string? plainTextBody = null,
        IEnumerable<EmailAttachment>? attachments = null,
        CancellationToken cancellationToken = default);
    }

    public class EmailService(IOptions<EmailSettings> options) : IEmailHelper
    {
        private readonly EmailSettings _settings = options.Value;

        public async Task SendEmailAsync(
            string toEmail,
            string subject,
            string htmlBody,
            string? plainTextBody = null,
            IEnumerable<EmailAttachment>? attachments = null,
            CancellationToken cancellationToken = default)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_settings.SenderName, _settings.SenderEmail));
            message.To.Add(MailboxAddress.Parse(toEmail));
            message.Subject = subject;

            var builder = new BodyBuilder
            {
                HtmlBody = htmlBody,
                TextBody = plainTextBody
            };

            if (attachments is not null)
            {
                foreach (var attachment in attachments)
                {
                    builder.Attachments.Add(
                        attachment.FileName,
                        attachment.Content,
                        ContentType.Parse(attachment.ContentType));
                }
            }

            message.Body = builder.ToMessageBody();

            using var client = new SmtpClient(new ProtocolLogger("smtp.log"));

            // Use StartTls for port 587, SslOnConnect for port 465, or None for local test servers like Mailpit
            await client.ConnectAsync(_settings.Host, _settings.Port, SecureSocketOptions.StartTls, cancellationToken);

            if (!string.IsNullOrWhiteSpace(_settings.Username))
            {
                await client.AuthenticateAsync(_settings.Username, _settings.Password, cancellationToken);
            }

            var sendRequest = new SendRequest(message);
            await client.SendAsync(sendRequest, cancellationToken);
            await client.DisconnectAsync(true, cancellationToken);
        }
    }
}