// Services/Interfaces/IEmailService.cs
namespace Leave_Management_System.Services.Interfaces
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string htmlBody);
    }
}
