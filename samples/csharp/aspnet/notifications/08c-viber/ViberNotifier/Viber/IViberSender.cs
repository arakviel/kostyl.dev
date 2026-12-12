using ViberNotifier.Models;

namespace ViberNotifier.Viber;

public interface IViberSender
{
    // Повертає ідентифікатор повідомлення: message_id або message_token
    Task<string> SendAsync(ViberMessage message, CancellationToken cancellationToken);
}

// Сервіс відповів відмовою. Для мережевих збоїв результат невідомий
public class ViberSendException(string error, bool isPermanent) : Exception(error)
{
    public bool IsPermanent { get; } = isPermanent;
}
