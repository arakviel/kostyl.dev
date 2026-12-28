using System.Net;

namespace Shop;

/// <summary>
/// HTTP-клієнт платіжного сервісу. Заголовок traceparent додається сам:
/// цим займається HttpClient, тож траса продовжується по той бік.
/// </summary>
public class PaymentClient(HttpClient http)
{
    public async Task<bool> ChargeAsync(int orderId, decimal amount, string cardNumber)
    {
        var response = await http.PostAsJsonAsync("/charge", new { orderId, amount, cardNumber });

        if (response.StatusCode == HttpStatusCode.PaymentRequired)
        {
            return false;
        }

        response.EnsureSuccessStatusCode();
        return true;
    }
}
