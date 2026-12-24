using JetBrains.Annotations;

namespace TaskManager.Api.Endpoints;

[UsedImplicitly(ImplicitUseTargetFlags.Members)]
public sealed record AssigneeResponse(string Name, string Email);
