namespace SmsNotifier.Sms;

public record SmsInfo(string Encoding, int Units, int Segments);

// Скільки SMS коштує текст. Правила стандарту GSM 03.38
public static class SmsText
{
    private const string Basic =
        "@£$¥èéùìòÇ\nØø\rÅåΔ_ΦΓΛΩΠΨΣΘΞÆæßÉ !\"#¤%&'()*+,-./0123456789:;<=>?" +
        "¡ABCDEFGHIJKLMNOPQRSTUVWXYZÄÖÑÜ§¿abcdefghijklmnopqrstuvwxyzäöñüà";

    // Ці символи в GSM-7 займають два місця
    private const string Extended = "^{}\\[~]|€\f";

    public static SmsInfo Analyze(string text)
    {
        var isGsm = text.All(c => Basic.Contains(c) || Extended.Contains(c));

        // Одна SMS: 160 або 70. Частина довгого повідомлення: 153 або 67
        var (units, single, part) = isGsm
            ? (text.Sum(c => Extended.Contains(c) ? 2 : 1), 160, 153)
            : (text.Length, 70, 67);   // Length рахує одиниці UTF-16

        var segments = units <= single ? 1 : (units + part - 1) / part;
        return new SmsInfo(isGsm ? "GSM-7" : "UCS-2", units, segments);
    }
}
