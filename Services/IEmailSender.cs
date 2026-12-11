
using Microsoft.AspNetCore.Http;

namespace NotifyWebApp.Services
{
    public interface IEmailSender
    {
        Task SendAsync(
            string recipient,
            string subject,
            string body,
            IFormFile? attachment);
    }
}
