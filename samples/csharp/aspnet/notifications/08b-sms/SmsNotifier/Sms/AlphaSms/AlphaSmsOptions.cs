using System.ComponentModel.DataAnnotations;

namespace SmsNotifier.Sms.AlphaSms;

public class AlphaSmsOptions
{
    [Required, Url] public string BaseUrl { get; set; } = "https://api.alphasms.ua/";
    [Required] public string ApiKey { get; set; } = "";
    [Required] public string Sender { get; set; } = "";
}
