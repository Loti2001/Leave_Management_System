// Services/Interfaces/ISmsService.cs
namespace Leave_Management_System.Services.Interfaces
{
    public interface ISmsService
    {
        Task SendSmsAsync(string toNumber, string message);
    }
}

