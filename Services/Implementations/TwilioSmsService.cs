
// Services/Implementations/TwilioSmsService.cs
using Leave_Management_System.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using Twilio;
using Twilio.Rest.Api.V2010.Account;

namespace Leave_Management_System.Services.Implementations
{
    public class TwilioSmsService : ISmsService
    {
        private readonly IConfiguration _config;
        public TwilioSmsService(IConfiguration config)
        {
            _config = config;
            var accountSid = _config["Twilio:AccountSid"];
            var authToken = _config["Twilio:AuthToken"];
            TwilioClient.Init(accountSid, authToken);
        }

        public async Task SendSmsAsync(string toNumber, string message)
        {
            var fromNumber = _config["Twilio:FromNumber"];
            await MessageResource.CreateAsync(
                to: new Twilio.Types.PhoneNumber(toNumber),
                from: new Twilio.Types.PhoneNumber(fromNumber),
                body: message
            );
        }
    }
}
