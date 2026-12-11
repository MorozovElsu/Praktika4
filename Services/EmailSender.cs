
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using NotifyWebApp.Models;

namespace NotifyWebApp.Services
{
    public class EmailSender : IEmailSender
    {
        private readonly EmailSettings _settings;

        public EmailSender(IOptions<EmailSettings> options)
        {
            _settings = options.Value;
        }

        public async Task SendAsync(
            string recipient,
            string subject,
            string body,
            IFormFile? attachment)
        {
            if (string.IsNullOrWhiteSpace(_settings.SmtpServer) ||
                string.IsNullOrWhiteSpace(_settings.SenderEmail) ||
                string.IsNullOrWhiteSpace(_settings.Username) ||
                string.IsNullOrWhiteSpace(_settings.Password))
            {
                throw new InvalidOperationException(
                    "Не заполнены настройки почтового сервера.");
            }

            var message = new MimeMessage();

            message.From.Add(
                new MailboxAddress(
                    _settings.SenderName,
                    _settings.SenderEmail));

            message.To.Add(
                MailboxAddress.Parse(recipient));

            message.Subject = subject;

            var builder = new BodyBuilder
            {
                TextBody = body
            };

            if (attachment != null && attachment.Length > 0)
            {
                using var memoryStream = new MemoryStream();

                await attachment.CopyToAsync(memoryStream);

                var contentType = string.IsNullOrWhiteSpace(
                    attachment.ContentType)
                    ? "application/octet-stream"
                    : attachment.ContentType;

                builder.Attachments.Add(
                    attachment.FileName,
                    memoryStream.ToArray(),
                    ContentType.Parse(contentType));
            }

            message.Body = builder.ToMessageBody();

            using var client = new SmtpClient();

            var socketOptions = _settings.UseSsl
                ? SecureSocketOptions.SslOnConnect
                : SecureSocketOptions.StartTls;

            await client.ConnectAsync(
                _settings.SmtpServer,
                _settings.SmtpPort,
                socketOptions);

            await client.AuthenticateAsync(
                _settings.Username,
                _settings.Password);

            await client.SendAsync(message);

            await client.DisconnectAsync(true);
        }
    }
}
