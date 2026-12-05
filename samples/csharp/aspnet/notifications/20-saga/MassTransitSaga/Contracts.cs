namespace Contracts;

// Команди: «зроби»
public record ChargePayment(Guid OrderId, string Email, decimal Amount);
public record GrantAccess(Guid OrderId, string Email, string Course);
public record RefundPayment(Guid OrderId, decimal Amount);
public record SendReceipt(Guid OrderId, string Email, string Course);

// Події: «сталося»
public record PurchaseStarted(Guid OrderId, string Email, string Course, decimal Amount);
public record PaymentSucceeded(Guid OrderId);
public record PaymentFailed(Guid OrderId, string Reason);
public record AccessGranted(Guid OrderId);
public record AccessFailed(Guid OrderId, string Reason);
public record PaymentRefunded(Guid OrderId);
