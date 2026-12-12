using System.Net;
using System.Text;

public static class Pages
{
    private const string Style = """
        body { font: 15px/1.5 system-ui, sans-serif; margin: 28px; color: #0f172a; background: #f1f5f9 }
        h1 { font-size: 21px; margin: 0 0 4px } p.hint { margin: 0 0 18px; color: #475569 }
        a { color: #4338ca } button { font: inherit; padding: 7px 14px; border: 0; border-radius: 8px; background: #4f46e5; color: #fff }
        input { font: inherit; padding: 6px 10px; border: 1px solid #cbd5e1; border-radius: 8px }
        """;

    private static string H(string text) => WebUtility.HtmlEncode(text);

    public static string Chat(World world)
    {
        var bubbles = new StringBuilder();
        foreach (var m in world.Chat)
        {
            bubbles.Append($"<div class='row {(m.FromBot ? "bot" : "me")}'><div class=bubble>{H(m.Text)}");
            if (m.ButtonText is not null)
                bubbles.Append($"<a class=action href='{H(m.ButtonUrl!)}'>{H(m.ButtonText)}</a>");
            bubbles.Append($"<small>{m.At:HH:mm} {m.Note}</small></div></div>");
        }

        var webhook = world.WebhookUrl ?? "не зареєстровано";
        var subscribed = world.Subscribed ? "підписаний" : "не підписаний";

        return $$"""
            <!DOCTYPE html>
            <html lang="uk"><head><meta charset="utf-8"><title>MockViber</title>
            <style>{{Style}}
              .layout { display: flex; gap: 28px; align-items: flex-start }
              .phone { width: 400px; background: #e0e7ff; border: 10px solid #1e293b; border-radius: 30px; overflow: hidden }
              .title { background: #4338ca; color: #fff; padding: 12px 16px; font-weight: 600 }
              .chat { height: 420px; overflow-y: auto; padding: 14px; display: flex; flex-direction: column; gap: 10px }
              .row { display: flex } .me { justify-content: flex-end }
              .bubble { max-width: 270px; background: #fff; border-radius: 14px; padding: 9px 13px }
              .me .bubble { background: #c7d2fe }
              .action { display: block; margin-top: 8px; padding: 6px; text-align: center; background: #4f46e5; color: #fff; border-radius: 8px; text-decoration: none }
              small { display: block; color: #64748b; font-size: 12px; text-align: right }
              .send { display: flex; gap: 8px; padding: 10px; background: #fff } .send input { flex: 1 }
              .panel { background: #fff; border-radius: 12px; padding: 18px 22px; width: 460px; box-shadow: 0 1px 3px #0002 }
              .panel form { display: flex; gap: 8px; margin: 8px 0 18px } code { background: #f1f5f9; padding: 1px 6px; border-radius: 4px }
            </style></head><body>
            <h1>MockViber: локальна імітація чат-бота</h1>
            <p class=hint>Ліворуч — телефон користувача, праворуч — його дії. <a href="/business">Business Messages →</a></p>
            <div class=layout>
              <div class=phone>
                <div class=title>KostylShop · бот</div>
                <div class=chat>{{bubbles}}</div>
                <form class=send method=post action="/user/message">
                  <input name=text placeholder="Повідомлення боту" required><button>Надіслати</button>
                </form>
              </div>
              <div class=panel>
                <div>Webhook: <code>{{H(webhook)}}</code></div>
                <div>Користувач {{World.UserName}}: <code>{{subscribed}}</code></div>
                <h3>Відкрити чат за посиланням</h3>
                <form method=post action="/user/open">
                  <input name=context placeholder="context із deep link" size=34><button>Відкрити</button>
                </form>
                <h3>Відписатися від бота</h3>
                <form method=post action="/user/unsubscribe"><button>Відписатися</button></form>
                <a href="/">Оновити чат</a>
              </div>
            </div></body></html>
            """;
    }

    public static string Business(World world)
    {
        var rows = new StringBuilder();
        foreach (var m in world.Business.Reverse())
        {
            var tone = m.Status switch { "прочитано" or "доставлено" => "ok", "немає Viber" => "bad", _ => "wait" };
            var button = m.ButtonText is not null && m.Channel == "viber" && m.Shown.Length > 0
                ? $"<div class=action>{H(m.ButtonText)}</div>" : "";
            rows.Append($"<tr><td>{m.At:HH:mm:ss}</td><td><b>{m.Provider}</b></td><td>+{m.Phone}</td>" +
                        $"<td><span class='channel {m.Channel}'>{m.Channel}</span></td>" +
                        $"<td class=text>{H(m.Shown)}{button}</td><td><span class={tone}>{m.Status}</span></td></tr>");
        }

        return $$"""
            <!DOCTYPE html>
            <html lang="uk"><head><meta charset="utf-8"><title>MockViber: Business Messages</title>
            <meta http-equiv="refresh" content="3">
            <style>{{Style}}
              table { border-collapse: collapse; width: 100%; background: #fff; box-shadow: 0 1px 3px #0002 }
              th, td { text-align: left; padding: 10px 14px; border-bottom: 1px solid #e2e8f0; vertical-align: top }
              th { background: #e2e8f0 } td.text { max-width: 420px }
              span { padding: 2px 10px; border-radius: 10px; white-space: nowrap }
              .ok { background: #dcfce7 } .bad { background: #fee2e2 } .wait { background: #fef3c7 }
              .channel.viber { background: #e0e7ff } .channel.sms { background: #e2e8f0 }
              .action { display: inline-block; margin-top: 6px; padding: 3px 16px; background: #4f46e5; color: #fff; border-radius: 8px }
            </style></head><body>
            <h1>MockViber: Business Messages через агрегатора</h1>
            <p class=hint>Повідомлення нікуди не надсилаються. <a href="/">← Чат із ботом</a></p>
            <table><tr><th>Час</th><th>Провайдер</th><th>Номер</th><th>Канал</th><th>Що отримано</th><th>Статус</th></tr>
            {{rows}}</table></body></html>
            """;
    }
}
