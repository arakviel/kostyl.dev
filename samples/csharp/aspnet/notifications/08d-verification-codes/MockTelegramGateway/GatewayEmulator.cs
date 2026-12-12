using System.Security.Cryptography;

public record GatewayBody(
    string? PhoneNumber, string? RequestId, string? Code, int? CodeLength,
    string? Payload, string? CallbackUrl);

// Імітація чотирьох методів Gateway API. Останні дві цифри номера задають сценарій:
// 00 — у номера немає Telegram; 03 — телефон офлайн, повідомлення протерміновується
public static class GatewayEmulator
{
    public static void MapGateway(this WebApplication app)
    {
        var token = app.Configuration["Token"]!;

        // Як і справжній Gateway, помилки повертаються з HTTP 200 та ok=false
        var api = app.MapGroup("").AddEndpointFilter(async (context, next) =>
            context.HttpContext.Request.Headers.Authorization == $"Bearer {token}"
                ? await next(context)
                : Error("ACCESS_TOKEN_INVALID"));

        api.MapPost("/checkSendAbility", (GatewayBody body, World world) =>
        {
            if (body.PhoneNumber!.EndsWith("00"))
                return Error("MOCK_NO_TELEGRAM");

            var request = Create(world, body.PhoneNumber);
            return Ok(Status(request, charged: true));
        });

        api.MapPost("/sendVerificationMessage", (GatewayBody body, World world, Callbacks callbacks) =>
        {
            if (body.PhoneNumber!.EndsWith("00"))
                return Error("MOCK_NO_TELEGRAM");

            CodeRequest request;
            var charged = body.RequestId is null;
            if (charged)
                request = Create(world, body.PhoneNumber);
            else if (!world.Requests.TryGetValue(body.RequestId!, out request!) || request.Delivery is not null)
                return Error("MOCK_REQUEST_NOT_AVAILABLE");

            var length = body.CodeLength ?? 6;
            request.Code = body.Code
                ?? RandomNumberGenerator.GetInt32((int)Math.Pow(10, length)).ToString($"D{length}");
            request.Payload = body.Payload;
            request.CallbackUrl = body.CallbackUrl;
            request.Delivery = "sent";
            request.SentAt = DateTime.Now;

            _ = DeliverAsync(request, callbacks);
            return Ok(Status(request, charged));
        });

        api.MapPost("/checkVerificationStatus", (GatewayBody body, World world) =>
        {
            if (!world.Requests.TryGetValue(body.RequestId!, out var request))
                return Error("MOCK_REQUEST_NOT_FOUND");

            string? verification = null;
            if (body.Code is not null)
            {
                verification =
                    request.Delivery is "expired" or "revoked" ? "expired"
                    : request.WrongAttempts >= 5 ? "code_max_attempts_exceeded"
                    : body.Code == request.Code ? "code_valid"
                    : "code_invalid";
                if (verification == "code_invalid")
                    request.WrongAttempts++;
            }

            return Ok(Status(request, verification: verification, entered: body.Code));
        });

        api.MapPost("/revokeVerificationMessage", (GatewayBody body, World world) =>
        {
            if (!world.Requests.TryGetValue(body.RequestId!, out var request))
                return Error("MOCK_REQUEST_NOT_FOUND");

            // Доставлене чи прочитане повідомлення вже не видаляється
            if (request.Delivery == "sent")
                request.Delivery = "revoked";
            return Ok(true);
        });
    }

    private static CodeRequest Create(World world, string phone)
    {
        var request = new CodeRequest { RequestId = Guid.NewGuid().ToString("N"), Phone = phone };
        world.Requests[request.RequestId] = request;
        return request;
    }

    private static async Task DeliverAsync(CodeRequest request, Callbacks callbacks)
    {
        // 03: імітація не чекає весь ttl, а одразу показує протермінування й повернення коштів
        string[] steps = request.Phone.EndsWith("03") ? ["expired"] : ["delivered", "read"];

        foreach (var step in steps)
        {
            await Task.Delay(1000);
            if (request.Delivery == "revoked")
                return;

            request.Delivery = step;
            request.Refunded = step == "expired";
            if (request.CallbackUrl is not null)
                await callbacks.SendAsync(request.CallbackUrl, Status(request));
        }
    }

    private static object Status(
        CodeRequest r, bool charged = false, string? verification = null, string? entered = null) => new
    {
        r.RequestId,
        PhoneNumber = r.Phone,
        RequestCost = 0.01m,
        IsRefunded = r.Refunded ? true : (bool?)null,
        RemainingBalance = charged ? 4.99m : (decimal?)null,
        DeliveryStatus = r.Delivery is null
            ? null
            : new { Status = r.Delivery, UpdatedAt = Now() },
        VerificationStatus = verification is null
            ? null
            : new { Status = verification, UpdatedAt = Now(), CodeEntered = entered },
        r.Payload
    };

    private static long Now() => DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    private static IResult Ok(object result) => Results.Ok(new { Ok = true, Result = result });
    private static IResult Error(string error) => Results.Ok(new { Ok = false, Error = error });
}
