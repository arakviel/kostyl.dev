using global::Twilio.Clients;
using global::Twilio.Exceptions;
using global::Twilio.Rest.Api.V2010.Account;
using global::Twilio.Types;
using Microsoft.Extensions.Options;
using SmsNotifier.Models;

namespace SmsNotifier.Sms.Twilio;

public class TwilioSmsSender(ITwilioRestClient client, IOptions<SmsOptions> options) : ISmsSender
{
    public async Task<string> SendAsync(OutgoingSms sms, CancellationToken cancellationToken)
    {
        var twilio = options.Value.Twilio;
        var callback = options.Value.CallbackUrl("/webhooks/twilio");
        try
        {
            // SDK не приймає CancellationToken: таймаут задає HttpClient
            var message = await MessageResource.CreateAsync(
                to: new PhoneNumber(sms.Phone),
                from: twilio.From is "" ? null : new PhoneNumber(twilio.From),
                body: sms.Text,
                statusCallback: callback is null ? null : new Uri(callback),
                client: client);

            return message.Sid;
        }
        catch (ApiException ex)
        {
            // 4xx — запит відхилено; 429 (ліміт частоти) варто повторити
            var permanent = ex.Status is >= 400 and < 500 and not 429;
            throw new SmsSendException($"Twilio {ex.Code}: {ex.Message}", permanent);
        }
    }
}
