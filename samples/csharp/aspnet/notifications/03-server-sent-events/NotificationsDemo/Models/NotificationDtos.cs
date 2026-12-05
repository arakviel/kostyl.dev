namespace NotificationsDemo.Models;

public record NotificationResponse(
    int Id,
    string Type,
    string Message,
    string? ActionUrl,
    bool IsRead,
    DateTime CreatedAt
);

public record CreateNotificationRequest(
    int UserId,
    string Type,
    string Message,
    string? ActionUrl
);

public record UnreadCountResponse(int Count);

public record BulkCreateNotificationRequest(
    int[] UserIds,
    string Type,
    string Message,
    string? ActionUrl
);

public record BulkCreateResult(int Created, int[] Ids);
