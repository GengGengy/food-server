
namespace food.Application.Infrastructure.Mail
{
    public interface IMailProvide
    {
        Task SendByYeahAsync(string mailTo, string mailTitle, string mailContent,
            CancellationToken cancellationToken = default);
    }
}
