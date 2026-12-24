using JetBrains.Annotations;

namespace TaskManager.Api.Endpoints;

[UsedImplicitly(ImplicitUseTargetFlags.Members)]
public sealed record ProjectReportResponse(int Total, int Open, bool HasHigh, string GeneratedAt);
