using Contracts;
using MassTransit;

namespace MassTransitSaga;

// Орхестратор: єдине місце, де описано порядок кроків і компенсацію
public class PurchaseStateMachine : MassTransitStateMachine<PurchaseState>
{
    public State AwaitingPayment { get; private set; } = null!;
    public State AwaitingAccess { get; private set; } = null!;
    public State Refunding { get; private set; } = null!;
    public State Completed { get; private set; } = null!;
    public State Failed { get; private set; } = null!;
    public State Cancelled { get; private set; } = null!;

    public Event<PurchaseStarted> PurchaseStarted { get; private set; } = null!;
    public Event<PaymentSucceeded> PaymentSucceeded { get; private set; } = null!;
    public Event<PaymentFailed> PaymentFailed { get; private set; } = null!;
    public Event<AccessGranted> AccessGranted { get; private set; } = null!;
    public Event<AccessFailed> AccessFailed { get; private set; } = null!;
    public Event<PaymentRefunded> PaymentRefunded { get; private set; } = null!;

    public PurchaseStateMachine()
    {
        InstanceState(s => s.CurrentState);

        // Як за повідомленням знайти потрібний екземпляр
        Event(() => PurchaseStarted, e => e.CorrelateById(m => m.Message.OrderId));
        Event(() => PaymentSucceeded, e => e.CorrelateById(m => m.Message.OrderId));
        Event(() => PaymentFailed, e => e.CorrelateById(m => m.Message.OrderId));
        Event(() => AccessGranted, e => e.CorrelateById(m => m.Message.OrderId));
        Event(() => AccessFailed, e => e.CorrelateById(m => m.Message.OrderId));
        Event(() => PaymentRefunded, e => e.CorrelateById(m => m.Message.OrderId));

        Initially(
            When(PurchaseStarted)
                .Then(c =>
                {
                    c.Saga.Email = c.Message.Email;
                    c.Saga.Course = c.Message.Course;
                    c.Saga.Amount = c.Message.Amount;
                })
                .Publish(c => new ChargePayment(c.Saga.CorrelationId, c.Saga.Email, c.Saga.Amount))
                .TransitionTo(AwaitingPayment));

        During(AwaitingPayment,
            When(PaymentSucceeded)
                .Publish(c => new GrantAccess(c.Saga.CorrelationId, c.Saga.Email, c.Saga.Course))
                .TransitionTo(AwaitingAccess),
            When(PaymentFailed)
                .Then(c => c.Saga.FailureReason = c.Message.Reason)
                .TransitionTo(Failed));

        During(AwaitingAccess,
            When(AccessGranted)
                .Publish(c => new SendReceipt(c.Saga.CorrelationId, c.Saga.Email, c.Saga.Course))
                .TransitionTo(Completed),
            When(AccessFailed)
                .Then(c => c.Saga.FailureReason = c.Message.Reason)
                .Publish(c => new RefundPayment(c.Saga.CorrelationId, c.Saga.Amount)) // компенсація
                .TransitionTo(Refunding));

        During(Refunding,
            When(PaymentRefunded)
                .TransitionTo(Cancelled));
    }
}
