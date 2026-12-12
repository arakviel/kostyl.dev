namespace SmsNotifier.Sms.Twilio;

// SDK завжди звертається до api.twilio.com. Для локальної імітації підміняємо адресу
public class RedirectHandler(Uri target) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        request.RequestUri = new Uri(target, request.RequestUri!.PathAndQuery);
        return base.SendAsync(request, cancellationToken);
    }
}
