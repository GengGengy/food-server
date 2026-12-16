using food.Application.Infrastructure.Mail;
using food.Domain.Exceptions;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace food.Infrastructure.Mail
{
    public sealed class MailProvide : IMailProvide
    {
        private readonly IConfiguration _config;

        public MailProvide(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendByYeahAsync(string mailTo, string mailTitle, string mailContent,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(mailTo))
                throw new KnowException(HttpStatusCode.BadRequest, "收件人不能为空");

            var section = _config.GetSection("MailSettings:Yeah");
            var host = section["SMTP"] ?? throw new KnowException(HttpStatusCode.InternalServerError, "缺少配置 MailSettings:Yeah:SMTP");
            var account = section["Account"] ?? throw new KnowException(HttpStatusCode.InternalServerError, "缺少配置 MailSettings:Yeah:Account");
            var password = section["Password"] ?? throw new KnowException(HttpStatusCode.InternalServerError, "缺少配置 MailSettings:Yeah:Password");
            var authorizationCode = section["AuthorizationCode"] ?? throw new KnowException(HttpStatusCode.InternalServerError, "缺少配置 MailSettings:Yeah:AuthorizationCode");
            var port = section["Port"] ?? throw new KnowException(HttpStatusCode.InternalServerError, "缺少配置 MailSettings:Yeah:Port");
            var useSsl = section["EnableSsl"] ?? throw new KnowException(HttpStatusCode.InternalServerError, "缺少配置 MailSettings:Yeah:EnableSsl");

            try
            {
                _ = password;
                var portValue = int.Parse(port);
                var enableSsl = bool.Parse(useSsl);
                var socketOptions = enableSsl
                    ? (portValue == 465 ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.StartTls)
                    : SecureSocketOptions.None;

                var message = new MimeMessage();
                message.From.Add(MailboxAddress.Parse(account));
                message.To.Add(MailboxAddress.Parse(mailTo));
                message.Subject = mailTitle;
                message.Body = new TextPart("plain") { Text = mailContent };

                using var client = new SmtpClient
                {
                    Timeout = 30_000
                };

                await client.ConnectAsync(host, portValue, socketOptions, cancellationToken);
                await client.AuthenticateAsync(account, authorizationCode, cancellationToken);
                await client.SendAsync(new SendRequest(message), cancellationToken);
                await client.DisconnectAsync(true, cancellationToken);
            }
            catch (Exception e) when (e is not KnowException)
            {
                throw new KnowException(HttpStatusCode.InternalServerError,
                    $"发送邮件失败（to={mailTo}）", e);
            }
        }
    }
}
