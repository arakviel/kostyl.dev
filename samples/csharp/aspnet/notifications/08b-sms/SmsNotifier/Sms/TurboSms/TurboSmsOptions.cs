using System.ComponentModel.DataAnnotations;

namespace SmsNotifier.Sms.TurboSms;

public class TurboSmsOptions
{
    [Required, Url] public string BaseUrl { get; set; } = "https://api.turbosms.ua/";
    [Required] public string Token { get; set; } = "";
    [Required] public string Sender { get; set; } = "";
    public string WebhookSecret { get; set; } = "";
}
