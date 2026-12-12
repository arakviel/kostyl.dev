using System.ComponentModel.DataAnnotations;

namespace CodeVerifier.Gateway;

public class GatewayOptions
{
    [Required, Url] public string BaseUrl { get; set; } = "https://gatewayapi.telegram.org/";
    [Required] public string Token { get; set; } = "";

    // Межі з документації Gateway
    [Range(4, 8)] public int CodeLength { get; set; } = 6;
    [Range(30, 3600)] public int TtlSeconds { get; set; } = 300;

    // Адреса для звітів про доставку. Порожня — звіти не замовляються
    public string? PublicUrl { get; set; }

    // Підтверджений канал, від імені якого прийде код. Без нього — «Verification Codes»
    public string? SenderUsername { get; set; }
}
