using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Options;

namespace ViberNotifier.Viber;

public class ViberOptions
{
    // Адреса, за якою викликають наші webhook. Порожня — звітів від агрегаторів не буде
    public string? PublicUrl { get; set; }
    public int[] RetryDelaysSeconds { get; set; } = [];

    [ValidateObjectMembers] public TurboSmsOptions TurboSms { get; set; } = new();
    [ValidateObjectMembers] public AlphaSmsOptions AlphaSms { get; set; } = new();
    [ValidateObjectMembers] public BotOptions Bot { get; set; } = new();
}

public class TurboSmsOptions
{
    [Required, Url] public string BaseUrl { get; set; } = "https://api.turbosms.ua/";
    [Required] public string Token { get; set; } = "";
    [Required] public string ViberSender { get; set; } = "";
    [Required] public string SmsSender { get; set; } = "";
    public string WebhookSecret { get; set; } = "";
}

public class AlphaSmsOptions
{
    [Required, Url] public string BaseUrl { get; set; } = "https://api.alphasms.ua/";
    [Required] public string ApiKey { get; set; } = "";
    [Required] public string ViberSender { get; set; } = "";
    [Required] public string SmsSender { get; set; } = "";
}

public class BotOptions
{
    [Required, Url] public string BaseUrl { get; set; } = "https://chatapi.viber.com/";
    [Required] public string AuthToken { get; set; } = "";
    [Required, MaxLength(28)] public string Name { get; set; } = "";   // ім'я відправника в чаті
    [Required] public string Uri { get; set; } = "";                   // для deep link
}
