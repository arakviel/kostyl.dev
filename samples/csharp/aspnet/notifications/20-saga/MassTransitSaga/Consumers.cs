using Contracts;
using MassTransit;

namespace MassTransitSaga;

// Учасники нічого не знають про порядок кроків: отримали команду, відповіли подією

public class ChargePaymentConsumer(ILogger<ChargePaymentConsumer> logger) : IConsumer<ChargePayment>
{
    public async Task Consume(ConsumeContext<ChargePayment> context)
    {
        var command = context.Message;
        if (command.Amount > 10_000)
        {
            // Відмова за правилами предметної області — подія, а не виняток
            logger.LogWarning("Оплату {Id} відхилено", command.OrderId);
            await context.Publish(new PaymentFailed(command.OrderId, "Недостатньо коштів"));
            return;
        }

        logger.LogInformation("Списано {Amount} за замовлення {Id}", command.Amount, command.OrderId);
        await context.Publish(new PaymentSucceeded(command.OrderId));
    }
}

public class GrantAccessConsumer(ILogger<GrantAccessConsumer> logger) : IConsumer<GrantAccess>
{
    public async Task Consume(ConsumeContext<GrantAccess> context)
    {
        var command = context.Message;
        if (command.Course == "closed-course")
        {
            logger.LogWarning("Доступ для {Id} не надано", command.OrderId);
            await context.Publish(new AccessFailed(command.OrderId, "Набір на курс закрито"));
            return;
        }

        logger.LogInformation("Доступ до {Course} надано, замовлення {Id}", command.Course, command.OrderId);
        await context.Publish(new AccessGranted(command.OrderId));
    }
}

public class RefundPaymentConsumer(ILogger<RefundPaymentConsumer> logger) : IConsumer<RefundPayment>
{
    public async Task Consume(ConsumeContext<RefundPayment> context)
    {
        logger.LogInformation("Повернено {Amount} за замовлення {Id}",
            context.Message.Amount, context.Message.OrderId);
        await context.Publish(new PaymentRefunded(context.Message.OrderId));
    }
}

public class SendReceiptConsumer(ILogger<SendReceiptConsumer> logger) : IConsumer<SendReceipt>
{
    public Task Consume(ConsumeContext<SendReceipt> context)
    {
        logger.LogInformation("Квитанцію надіслано на {Email}", context.Message.Email);
        return Task.CompletedTask;
    }
}
