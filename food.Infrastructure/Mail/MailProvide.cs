using food.Application.Infrastructure.Mail;
using food.Domain.Exceptions;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;
using System.Net;
using System.Text;

namespace food.Infrastructure.Mail
{
    public sealed class MailProvide : IMailProvide
    {
        private readonly IConfiguration _config;
        private readonly ILogger<MailProvide> _logger;

        public MailProvide(IConfiguration config, ILogger<MailProvide> logger)
        {
            _config = config;
            _logger = logger;
        }

        public async Task SendByYeahAsync(string mailTo, string mailTitle, string mailContent, string? link = null,
            CancellationToken cancellationToken = default)
            => await SendByYeahAsync(new[] { mailTo }, mailTitle, mailContent, link, cancellationToken);

        public async Task SendByYeahAsync(IEnumerable<string> mailTos, string mailTitle, string mailContent,
            string? link = null, CancellationToken cancellationToken = default)
        {
            var toList = mailTos?
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Select(s => s.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList() ?? new List<string>();

            if (toList.Count == 0)
                throw new KnowException(HttpStatusCode.BadRequest, "收件人不能为空");

            _logger.LogInformation("SendEmail start: toCount={ToCount}, subject={Subject}", toList.Count, mailTitle);

            var section = _config.GetSection("MailSettings:Yeah");
            var host = section["SMTP"] ?? throw new KnowException(HttpStatusCode.InternalServerError, "缺少配置 MailSettings:Yeah:SMTP");
            var account = section["Account"] ?? throw new KnowException(HttpStatusCode.InternalServerError, "缺少配置 MailSettings:Yeah:Account");
            var authorizationCode = section["AuthorizationCode"] ?? throw new KnowException(HttpStatusCode.InternalServerError, "缺少配置 MailSettings:Yeah:AuthorizationCode");
            var port = section["Port"] ?? throw new KnowException(HttpStatusCode.InternalServerError, "缺少配置 MailSettings:Yeah:Port");
            var useSsl = section["EnableSsl"] ?? throw new KnowException(HttpStatusCode.InternalServerError, "缺少配置 MailSettings:Yeah:EnableSsl");

            int portValue = 0;
            bool enableSsl = false;
            try
            {
                portValue = int.Parse(port);
                enableSsl = bool.Parse(useSsl);
                var socketOptions = enableSsl
                    ? (portValue == 465 ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.StartTls)
                    : SecureSocketOptions.None;

                _logger.LogInformation("SendEmail connect: host={Host}, port={Port}, ssl={EnableSsl}, mode={Mode}",
                    host, portValue, enableSsl, socketOptions);

                var resolvedLink = ResolveLink(link);
                var plainContent = BuildPlainContent(mailContent, resolvedLink);
                var htmlContent = BuildHtmlContent(mailTitle, mailContent, resolvedLink);

                var message = new MimeMessage();
                message.From.Add(MailboxAddress.Parse(account));
                foreach (var to in toList)
                    message.Bcc.Add(MailboxAddress.Parse(to));
                message.Subject = mailTitle;
                var bodyBuilder = new BodyBuilder
                {
                    TextBody = plainContent,
                    HtmlBody = htmlContent,
                };
                message.Body = bodyBuilder.ToMessageBody();

                using var client = new SmtpClient { Timeout = 30_000 };
                // 邮件属于已开始的外部副作用，使用独立超时，避免客户端刷新/断开导致 HTTP 请求取消而中断发送
                using var sendCts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
                var sendToken = sendCts.Token;

                await client.ConnectAsync(host, portValue, socketOptions, sendToken);
                await client.AuthenticateAsync(account, authorizationCode, sendToken);
                await client.SendAsync(new SendRequest(message), sendToken);
                await client.DisconnectAsync(true, sendToken);

                _logger.LogInformation("SendEmail success: toCount={ToCount}", toList.Count);
            }
            catch (Exception e) when (e is not KnowException)
            {
                _logger.LogError(e, "SendEmail failed: host={Host}, port={Port}, ssl={EnableSsl}, toCount={ToCount}",
                    host, portValue, enableSsl, toList.Count);
                throw new KnowException(HttpStatusCode.InternalServerError,
                    $"发送邮件失败（收件人数量={toList.Count}）", e);
            }
        }

        /// <summary>
        /// 兼容站内路径、无前导斜杠路径、协议相对地址及完整 http(s) 链接，统一转成可点击的绝对 URL。
        /// 非法或非 http(s) 链接会被忽略，避免生成 javascript: 等危险链接。
        /// </summary>
        private string? ResolveLink(string? link)
        {
            var raw = (link ?? string.Empty).Trim();
            if (raw.Length == 0)
                return null;

            if (Uri.TryCreate(raw, UriKind.Absolute, out var absolute))
            {
                if (IsHttp(absolute))
                    return absolute.AbsoluteUri;
                // 部分平台会把以 / 开头的站内路径解析成 file://；此类仍按站内路径处理，
                // 其余非 http(s) 协议（javascript:、mailto: 等）直接拒绝。
                if (!absolute.Scheme.Equals(Uri.UriSchemeFile, StringComparison.OrdinalIgnoreCase))
                    return null;
            }

            var baseUri = GetFrontendBaseUri();
            if (baseUri is null)
                return null;

            // 协议相对地址：//host/path
            if (raw.StartsWith("//", StringComparison.Ordinal))
            {
                return Uri.TryCreate($"{baseUri.Scheme}:{raw}", UriKind.Absolute, out var protocolRelative) &&
                       IsHttp(protocolRelative)
                    ? protocolRelative.AbsoluteUri
                    : null;
            }

            // 站内路径：/invitations/xxx 或 invitations/xxx
            if (!raw.StartsWith('/'))
                raw = "/" + raw;

            return Uri.TryCreate(baseUri, raw, out var combined) && IsHttp(combined)
                ? combined.AbsoluteUri
                : null;
        }

        private Uri? GetFrontendBaseUri()
        {
            // 前端基础地址统一读取 food-view 配置：Agreement / Host / Port
            var section = _config.GetSection("food-view");
            var agreement = (section["Agreement"] ?? "https").Trim().TrimEnd(':');
            if (!agreement.Equals("http", StringComparison.OrdinalIgnoreCase) &&
                !agreement.Equals("https", StringComparison.OrdinalIgnoreCase))
                return null;

            var host = (section["Host"] ?? string.Empty).Trim();
            if (host.Length == 0)
                return null;

            var port = (section["Port"] ?? string.Empty).Trim();
            var defaultPort = agreement.Equals("https", StringComparison.OrdinalIgnoreCase) ? "443" : "80";
            var authority = host.Contains(':') && !host.StartsWith('[') ? $"[{host}]" : host;
            var url = string.IsNullOrEmpty(port) || port == defaultPort
                ? $"{agreement}://{authority}/"
                : $"{agreement}://{authority}:{port}/";
            return Uri.TryCreate(url, UriKind.Absolute, out var baseUri) && IsHttp(baseUri) ? baseUri : null;
        }

        private static bool IsHttp(Uri uri)
            => uri.Scheme.Equals(Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase) ||
               uri.Scheme.Equals(Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase);

        private static string BuildPlainContent(string mailContent, string? resolvedLink)
        {
            var content = mailContent ?? string.Empty;
            if (string.IsNullOrEmpty(resolvedLink))
                return content;
            return string.IsNullOrEmpty(content)
                ? $"查看链接：{resolvedLink}"
                : $"{content}\n\n查看链接：{resolvedLink}";
        }

        private static string BuildHtmlContent(string mailTitle, string mailContent, string? resolvedLink)
        {
            var safeTitle = WebUtility.HtmlEncode(string.IsNullOrWhiteSpace(mailTitle) ? "FoodView 通知" : mailTitle.Trim());
            var safeContent = WebUtility.HtmlEncode(mailContent ?? string.Empty)
                .Replace("\r\n", "\n")
                .Replace("\r", "\n")
                .Replace("\n", "<br />");

            var sb = new StringBuilder();
            sb.Append("<!DOCTYPE html><html lang=\"zh-CN\"><head>");
            sb.Append("<meta http-equiv=\"Content-Type\" content=\"text/html; charset=utf-8\" />");
            sb.Append("<meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\" />");
            sb.Append($"<title>{safeTitle}</title>");
            sb.Append("</head>");
            sb.Append("<body style=\"margin:0;padding:0;background-color:#f5f7fa;\">");
            sb.Append("<table role=\"presentation\" width=\"100%\" cellpadding=\"0\" cellspacing=\"0\" border=\"0\" style=\"width:100%;background-color:#f5f7fa;\">");
            sb.Append("<tr><td align=\"center\" style=\"padding:28px 12px;\">");
            sb.Append("<table role=\"presentation\" width=\"100%\" cellpadding=\"0\" cellspacing=\"0\" border=\"0\" style=\"width:100%;max-width:560px;background-color:#ffffff;border-radius:14px;overflow:hidden;box-shadow:0 6px 24px rgba(15,23,42,0.08);\">");
            // 顶部品牌栏
            sb.Append("<tr><td style=\"padding:20px 28px;background-color:#ff6b35;background-image:linear-gradient(135deg,#ff7a45 0%,#ff4d4f 100%);font-family:-apple-system,BlinkMacSystemFont,'Segoe UI','PingFang SC','Microsoft YaHei',Arial,sans-serif;font-size:17px;font-weight:700;letter-spacing:0.3px;color:#ffffff;\">FoodView · 今天吃什么</td></tr>");
            // 正文区域
            sb.Append("<tr><td style=\"padding:28px 28px 24px;font-family:-apple-system,BlinkMacSystemFont,'Segoe UI','PingFang SC','Microsoft YaHei',Arial,sans-serif;\">");
            sb.Append($"<h1 style=\"margin:0 0 16px;font-size:18px;line-height:1.5;font-weight:700;color:#1f2329;\">{safeTitle}</h1>");
            sb.Append($"<div style=\"font-size:15px;line-height:1.8;color:#4e5969;word-break:break-word;\">{safeContent}</div>");

            if (!string.IsNullOrEmpty(resolvedLink))
            {
                var safeHref = WebUtility.HtmlEncode(resolvedLink);
                // 链接渲染为按钮；Outlook 等客户端不完整支持圆角/内边距时仍保持可点击
                sb.Append("<table role=\"presentation\" cellpadding=\"0\" cellspacing=\"0\" border=\"0\" style=\"margin:24px 0 0;\">");
                sb.Append("<tr><td align=\"center\" style=\"border-radius:8px;background-color:#ff5a36;\">");
                sb.Append($"<a href=\"{safeHref}\" target=\"_blank\" rel=\"noopener noreferrer\" style=\"display:inline-block;padding:12px 30px;font-family:-apple-system,BlinkMacSystemFont,'Segoe UI','PingFang SC','Microsoft YaHei',Arial,sans-serif;font-size:15px;font-weight:600;line-height:1.4;color:#ffffff;text-decoration:none;border:1px solid #ff5a36;border-radius:8px;background-color:#ff5a36;\">立即查看</a>");
                sb.Append("</td></tr></table>");
                sb.Append("<p style=\"margin:16px 0 0;font-size:12px;line-height:1.6;color:#8c8c8c;word-break:break-all;\">如果按钮无法点击，请复制以下链接到浏览器打开：<br />");
                sb.Append($"<span style=\"color:#86909c;\">{safeHref}</span></p>");
            }

            sb.Append("</td></tr>");
            // 页脚
            sb.Append("<tr><td style=\"padding:16px 28px;background-color:#fafafa;border-top:1px solid #f0f0f0;font-family:-apple-system,BlinkMacSystemFont,'Segoe UI','PingFang SC','Microsoft YaHei',Arial,sans-serif;font-size:12px;line-height:1.6;color:#8c8c8c;\">此邮件由 FoodView 系统自动发送，请勿直接回复。</td></tr>");
            sb.Append("</table>");
            sb.Append("</td></tr></table>");
            sb.Append("</body></html>");
            return sb.ToString();
        }
    }
}
