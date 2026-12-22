namespace food.Application.Infrastructure.Mail
{
    /// <summary>
    /// 批量发送时的单条邮件内容：每个收件人只会看到自己的收件地址与对应内容
    /// </summary>
    public sealed record BatchMailItem(string MailTo, string MailTitle, string MailContent);

    public interface IMailProvide
    {
        /// <param name="link">
        /// 可选跳转链接：支持站内路径（如 /invitations/xxx）或完整 http(s) 链接，
        /// 邮件正文会转为绝对地址并渲染为可点击的 HTML 链接。
        /// </param>
        Task SendByYeahAsync(string mailTo, string mailTitle, string mailContent, string? link = null,
            CancellationToken cancellationToken = default);

        Task SendByYeahAsync(IEnumerable<string> mailTos, string mailTitle, string mailContent, string? link = null,
            CancellationToken cancellationToken = default);
    }
}
