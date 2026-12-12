using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Options;

namespace SmsNotifier.Sms;

public class SmsOptions
{
    [Required, AllowedValues("turbosms", "alphasms", "twilio")]
    public string DefaultProvider { get; set; } = "turbosms";

    // Адреса, за якою провайдер викликає webhook. Порожня — звітів про доставку не буде.
    // localhost справжній сервіс не досягне, а Twilio такий запит ще й відхилить
    public string? PublicUrl { get; set; }

    public int[] RetryDelaysSeconds { get; set; } = [];

    [Range(1, 100)] public int MaxPerPhonePer10Minutes { get; set; } = 3;

    [ValidateObjectMembers] public TurboSms.TurboSmsOptions TurboSms { get; set; } = new();
    [ValidateObjectMembers] public AlphaSms.AlphaSmsOptions AlphaSms { get; set; } = new();
    [ValidateObjectMembers] public Twilio.TwilioOptions Twilio { get; set; } = new();

    public string? CallbackUrl(string path) => string.IsNullOrEmpty(PublicUrl) ? null : PublicUrl + path;
}
