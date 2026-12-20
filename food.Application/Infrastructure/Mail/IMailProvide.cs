namespace food.Application.Infrastructure.Mail
{
    /// <summary>
    /// 批量发送时的单条邮件内容：每个收件人只会看到自己的收件地址与对应内容
    /// </summary>
    public sealed record BatchMailItem(string MailTo, string MailTitle, string MailContent);

    public interface IMailProvide
    {
        Task SendByYeahAsync(string mailTo, string mailTitle, string mailContent,
            CancellationToken cancellationToken = default);

        Task SendByYeahAsync(IEnumerable<string> mailTos, string mailTitle, string mailContent,
            CancellationToken cancellationToken = default);
    }
}
