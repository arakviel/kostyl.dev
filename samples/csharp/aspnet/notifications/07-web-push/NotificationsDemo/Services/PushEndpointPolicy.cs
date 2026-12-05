namespace NotificationsDemo.Services;

// Сервер робить POST на адресу, яку прислав клієнт. Без перевірки це SSRF
public class PushEndpointPolicy(IConfiguration configuration)
{
    private static readonly string[] KnownHosts =
    [
        "fcm.googleapis.com",                 // Chrome, Edge на Android
        "updates.push.services.mozilla.com",  // Firefox
        "web.push.apple.com",                 // Safari
        ".notify.windows.com",                // Edge на Windows
    ];

    public bool IsAllowed(string endpoint)
    {
        if (!Uri.TryCreate(endpoint, UriKind.Absolute, out var uri))
            return false;

        // Додаткові адреси для навчального стенда задаються в конфігурації
        var extra = configuration.GetSection("Push:AllowedOrigins").Get<string[]>() ?? [];
        if (extra.Contains(uri.GetLeftPart(UriPartial.Authority)))
            return true;

        return uri.Scheme == Uri.UriSchemeHttps && KnownHosts.Any(host =>
            host.StartsWith('.') ? uri.Host.EndsWith(host) : uri.Host == host);
    }
}
