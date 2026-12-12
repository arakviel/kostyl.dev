using SmsNotifier.Models;

namespace SmsNotifier.Sms;

public interface ISmsSender
{
    // Повертає ідентифікатор повідомлення у провайдера
    Task<string> SendAsync(OutgoingSms sms, CancellationToken cancellationToken);
}

// Провайдер відповів відмовою. Мережеві збої сюди не входять: для них результат невідомий
public class SmsSendException(string error, bool isPermanent) : Exception(error)
{
    public bool IsPermanent { get; } = isPermanent;
}
