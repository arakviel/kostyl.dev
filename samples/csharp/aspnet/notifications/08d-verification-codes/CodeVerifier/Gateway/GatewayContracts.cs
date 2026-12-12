namespace CodeVerifier.Gateway;

// Кожна відповідь — конверт: {"ok":true,"result":...} або {"ok":false,"error":"..."}
public record GatewayResponse<T>(bool Ok, T? Result, string? Error);

public record SendRequest(
    string PhoneNumber,
    string? RequestId,       // із checkSendAbility: удруге не тарифікується
    int CodeLength,          // код згенерує Telegram
    int Ttl,
    string Payload,          // наші дані, користувач їх не бачить
    string? CallbackUrl,
    string? SenderUsername);

public record RequestStatus(
    string RequestId,
    string PhoneNumber,
    decimal RequestCost,
    bool IsRefunded,
    decimal? RemainingBalance,
    DeliveryStatus? DeliveryStatus,
    VerificationStatus? VerificationStatus,
    string? Payload);

// sent, delivered, read, expired, revoked
public record DeliveryStatus(string Status, long UpdatedAt);

// code_valid, code_invalid, code_max_attempts_exceeded, expired
public record VerificationStatus(string Status, long UpdatedAt, string? CodeEntered);
