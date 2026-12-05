using Microsoft.EntityFrameworkCore;
using Wolverine;

namespace WolverineSaga;

public record StartPurchase(Guid PurchaseId, string Course);
public record GrantAccess(Guid PurchaseId, string Course);
public record AccessGranted(Guid PurchaseId);
public record RefundPayment(Guid PurchaseId);
public record PaymentRefunded(Guid PurchaseId);

// Повідомлення, яке Wolverine доставить із затримкою
public record AccessTimeout(Guid PurchaseId) : TimeoutMessage(TimeSpan.FromSeconds(10));

// Saga: стан і обробники в одному класі
public class Purchase : Saga
{
    public Guid Id { get; set; }
    public string Course { get; set; } = "";
    public string State { get; set; } = "";

    public static (Purchase, GrantAccess, AccessTimeout) Start(StartPurchase command)
    {
        var purchase = new Purchase { Id = command.PurchaseId, Course = command.Course, State = "AwaitingAccess" };
        return (purchase, new GrantAccess(purchase.Id, purchase.Course), new AccessTimeout(purchase.Id));
    }

    public void Handle(AccessGranted message, ILogger<Purchase> logger)
    {
        State = "Completed";
        logger.LogInformation("Купівлю {Id} завершено", Id);
    }

    // Відповіді немає надто довго: компенсуємо оплату
    public RefundPayment? Handle(AccessTimeout timeout, ILogger<Purchase> logger)
    {
        if (State != "AwaitingAccess") return null;

        State = "Refunding";
        logger.LogWarning("Купівля {Id}: доступ не надано вчасно", Id);
        return new RefundPayment(Id);
    }

    public void Handle(PaymentRefunded message, ILogger<Purchase> logger)
    {
        State = "Cancelled";
        logger.LogInformation("Купівлю {Id} скасовано", Id);
    }
}

public static class ParticipantsHandler
{
    // «Сервіс доступу»: для курсу silent-course він не відповідає
    public static AccessGranted? Handle(GrantAccess command, ILogger logger)
    {
        if (command.Course != "silent-course") return new AccessGranted(command.PurchaseId);

        logger.LogWarning("Сервіс доступу мовчить: {Id}", command.PurchaseId);
        return null;
    }

    public static PaymentRefunded Handle(RefundPayment command) => new(command.PurchaseId);
}

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Purchase> Purchases => Set<Purchase>();
}
