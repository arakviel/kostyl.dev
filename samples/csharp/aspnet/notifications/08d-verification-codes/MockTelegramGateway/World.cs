using System.Collections.Concurrent;
using System.Text.RegularExpressions;

public class CodeRequest
{
    public required string RequestId { get; init; }
    public required string Phone { get; init; }
    public string? Code { get; set; }
    public string? Payload { get; set; }
    public string? CallbackUrl { get; set; }
    public string? Delivery { get; set; }   // null: можливість перевірено, повідомлення ще не відправлене
    public bool Refunded { get; set; }
    public int WrongAttempts { get; set; }
    public DateTime SentAt { get; set; }
}

public record Sms(string Phone, string Text, DateTime At);

public class World
{
    public ConcurrentDictionary<string, CodeRequest> Requests { get; } = new();
    public ConcurrentQueue<Sms> Sms { get; } = new();

    public void Clear() { Requests.Clear(); Sms.Clear(); }

    // Імітація «користувач дивиться у телефон»: останній код, що прийшов на номер
    public string LastCode(string phone) =>
        Requests.Values.Where(r => r.Phone == phone && r.Code is not null)
            .Select(r => (At: r.SentAt, Code: r.Code!))
            .Concat(Sms.Where(s => s.Phone == phone)
                .Select(s => (At: s.At, Code: Regex.Match(s.Text, "[0-9]{4,8}").Value)))
            .OrderBy(x => x.At)
            .Select(x => x.Code)
            .LastOrDefault() ?? "";
}
