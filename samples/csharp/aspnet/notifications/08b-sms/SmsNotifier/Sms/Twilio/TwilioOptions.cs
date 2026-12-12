using System.ComponentModel.DataAnnotations;

namespace SmsNotifier.Sms.Twilio;

public class TwilioOptions
{
    // Порожньо — справжній Twilio; адреса — локальна імітація
    public string? BaseUrl { get; set; }

    [Required] public string AccountSid { get; set; } = "";
    [Required] public string AuthToken { get; set; } = "";

    // Номер Twilio або alphanumeric sender ID. На trial — виданий тестовий номер
    public string From { get; set; } = "";
}
