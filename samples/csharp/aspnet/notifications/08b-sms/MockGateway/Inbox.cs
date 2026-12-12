using System.Collections.Concurrent;
using System.Net;
using System.Text;
using SmsNotifier.Sms;

// Прийняті повідомлення зберігаються в пам'яті й показуються на сторінці "/"
public record MockMessage(string Id, string Provider, string Phone, string Text, string RequestKey)
{
    public DateTime ReceivedAt { get; } = DateTime.Now;
    public string Status { get; set; } = "прийнято";
}

public class Inbox
{
    private readonly ConcurrentQueue<MockMessage> _messages = new();
    private readonly ConcurrentDictionary<string, int> _attempts = new();

    public MockMessage Add(string provider, string phone, string text, string requestKey, string? id = null)
    {
        var message = new MockMessage(id ?? Guid.NewGuid().ToString(), provider, phone.TrimStart('+'), text, requestKey);
        _messages.Enqueue(message);
        return message;
    }

    public MockMessage? Find(string provider, string requestKey) =>
        _messages.LastOrDefault(m => m.Provider == provider && m.RequestKey == requestKey);

    public void Clear()
    {
        _messages.Clear();
        _attempts.Clear();
    }

    // Котра це за рахунком спроба надіслати на номер
    public int NextAttempt(string provider, string phone) =>
        _attempts.AddOrUpdate($"{provider}:{phone.TrimStart('+')}", 1, (_, n) => n + 1);

    public string Page()
    {
        var rows = new StringBuilder();
        foreach (var m in _messages.Reverse())
        {
            var info = SmsText.Analyze(m.Text);
            var tone = m.Status switch { "доставлено" => "ok", "не доставлено" => "bad", _ => "wait" };
            rows.Append($"<tr><td>{m.ReceivedAt:HH:mm:ss}</td><td><b>{m.Provider}</b></td><td>+{m.Phone}</td>" +
                        $"<td class=text>{WebUtility.HtmlEncode(m.Text)}</td>" +
                        $"<td>{info.Encoding}, {info.Units} симв., <b>{info.Segments} SMS</b></td>" +
                        $"<td><span class={tone}>{m.Status}</span></td></tr>");
        }

        return $$"""
            <!DOCTYPE html>
            <html lang="uk"><head><meta charset="utf-8"><title>MockGateway</title>
            <meta http-equiv="refresh" content="3">
            <style>
              body { font: 15px/1.5 system-ui, sans-serif; margin: 32px; color: #0f172a; background: #f8fafc }
              h1 { font-size: 22px; margin: 0 0 4px } p { margin: 0 0 20px; color: #475569 }
              table { border-collapse: collapse; width: 100%; background: #fff; box-shadow: 0 1px 3px #0002 }
              th, td { text-align: left; padding: 10px 14px; border-bottom: 1px solid #e2e8f0; vertical-align: top }
              th { background: #e2e8f0 } td.text { max-width: 420px }
              span { padding: 2px 10px; border-radius: 10px; white-space: nowrap }
              .ok { background: #dcfce7 } .bad { background: #fee2e2 } .wait { background: #fef3c7 }
            </style></head><body>
            <h1>MockGateway: локальна імітація SMS-сервісів</h1>
            <p>Повідомлення нікуди не надсилаються. Сторінка оновлюється кожні 3 секунди.</p>
            <table><tr><th>Час</th><th>Провайдер</th><th>Номер</th><th>Текст</th><th>Кодування</th><th>Статус</th></tr>
            {{rows}}</table></body></html>
            """;
    }
}
