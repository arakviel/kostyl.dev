namespace CodeVerifier.Verification;

// Той самий контракт POST /sms, що в SmsNotifier з лекції про SMS
public class SmsFallback(HttpClient http)
{
    public async Task SendAsync(string phone, string text, CancellationToken ct)
    {
        using var response = await http.PostAsJsonAsync("sms", new { phone, text }, ct);
        response.EnsureSuccessStatusCode();
    }
}
