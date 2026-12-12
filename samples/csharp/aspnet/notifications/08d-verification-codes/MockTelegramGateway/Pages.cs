using System.Net;
using System.Text;

public static class Pages
{
    private const string Style = """
        body { font: 15px/1.5 system-ui, sans-serif; margin: 28px; color: #0f172a; background: #f1f5f9 }
        h1 { font-size: 21px; margin: 0 0 4px } p.hint { margin: 0 0 18px; color: #475569 }
        .columns { display: flex; gap: 28px; align-items: flex-start }
        .phone { width: 430px; background: #dbe4f0; border: 10px solid #1e293b; border-radius: 30px; overflow: hidden }
        .phone header { padding: 14px 18px; background: #fff; font-weight: 700; border-bottom: 1px solid #cbd5e1 }
        .phone header small { display: block; font-weight: 400; color: #64748b }
        .messages { padding: 14px; min-height: 330px }
        .bubble { background: #fff; border-radius: 14px; padding: 10px 14px; margin-bottom: 10px }
        .bubble b { font: 700 22px/1.6 ui-monospace, monospace; letter-spacing: 2px }
        .bubble small { display: flex; justify-content: space-between; color: #64748b }
        a { color: #4338ca }
        """;

    private static string H(string text) => WebUtility.HtmlEncode(text);

    public static string Chat(World world)
    {
        var telegram = new StringBuilder();
        foreach (var r in world.Requests.Values.Where(r => r.Code is not null).OrderBy(r => r.SentAt))
            telegram.Append($"""
                <div class=bubble>Код підтвердження<br><b>{H(r.Code!)}</b>
                <small><span>на {H(r.Phone)}</span><span>{r.SentAt:HH:mm:ss} · {Label(r.Delivery)}</span></small></div>
                """);

        var sms = new StringBuilder();
        foreach (var s in world.Sms)
            sms.Append($"""
                <div class=bubble>{H(s.Text)}
                <small><span>на {H(s.Phone)}</span><span>{s.At:HH:mm:ss}</span></small></div>
                """);

        return $$"""
            <!DOCTYPE html>
            <html lang=uk><meta charset=utf-8><title>MockTelegramGateway</title><style>{{Style}}</style>
            <h1>MockTelegramGateway: що отримали користувачі</h1>
            <p class=hint>Нічого не надсилається ні в Telegram, ні SMS. <a href="/">Оновити</a></p>
            <div class=columns>
              <div class=phone><header>Verification Codes<small>чат у Telegram</small></header>
                <div class=messages>{{telegram}}</div></div>
              <div class=phone><header>SMS<small>резервний канал</small></header>
                <div class=messages>{{sms}}</div></div>
            </div>
            </html>
            """;
    }

    private static string Label(string? delivery) => delivery switch
    {
        "sent" => "відправлено",
        "delivered" => "доставлено",
        "read" => "прочитано",
        "expired" => "протерміновано",
        "revoked" => "відкликано",
        _ => ""
    };
}
