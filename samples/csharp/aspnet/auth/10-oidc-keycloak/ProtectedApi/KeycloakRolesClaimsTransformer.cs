using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;

namespace ProtectedApi;

/// <summary>
/// Розгортає вкладені JSON-клейми Keycloak (realm_access.roles та resource_access[client].roles)
/// у плоскі клейми ClaimTypes.Role та client_role, зрозумілі для ASP.NET Core авторизації.
/// </summary>
public sealed class KeycloakRolesClaimsTransformer(IConfiguration config) : IClaimsTransformation
{
    private const string TransformedMarker = "kc_roles_transformed";
    private readonly string _clientId = config["Keycloak:ClientId"] ?? "orders-api";

    public Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        if (principal.Identity is not ClaimsIdentity identity || !identity.IsAuthenticated)
        {
            return Task.FromResult(principal);
        }

        // IClaimsTransformation може викликатися кілька разів на один запит — робимо операцію ідемпотентною
        if (identity.HasClaim(TransformedMarker, "true"))
        {
            return Task.FromResult(principal);
        }

        // 1. Realm-level ролі: {"roles": ["student", "admin"]}
        var realmAccess = identity.FindFirst("realm_access");
        if (realmAccess is not null)
        {
            AddRolesFromJson(identity, realmAccess.Value, ClaimTypes.Role);
        }

        // 2. Client-level ролі: {"orders-api": {"roles": ["orders.read", "orders.write"]}}
        var resourceAccess = identity.FindFirst("resource_access");
        if (resourceAccess is not null)
        {
            using var doc = JsonDocument.Parse(resourceAccess.Value);
            if (doc.RootElement.TryGetProperty(_clientId, out var clientNode) &&
                clientNode.TryGetProperty("roles", out var rolesNode) &&
                rolesNode.ValueKind == JsonValueKind.Array)
            {
                foreach (var role in rolesNode.EnumerateArray())
                {
                    var roleName = role.GetString();
                    if (!string.IsNullOrWhiteSpace(roleName) &&
                        !identity.HasClaim("client_role", roleName))
                    {
                        identity.AddClaim(new Claim("client_role", roleName));
                    }
                }
            }
        }

        identity.AddClaim(new Claim(TransformedMarker, "true"));
        return Task.FromResult(principal);
    }

    private static void AddRolesFromJson(ClaimsIdentity identity, string json, string claimType)
    {
        using var doc = JsonDocument.Parse(json);
        if (!doc.RootElement.TryGetProperty("roles", out var rolesNode) ||
            rolesNode.ValueKind != JsonValueKind.Array)
        {
            return;
        }

        foreach (var role in rolesNode.EnumerateArray())
        {
            var roleName = role.GetString();
            if (!string.IsNullOrWhiteSpace(roleName) &&
                !identity.HasClaim(claimType, roleName))
            {
                identity.AddClaim(new Claim(claimType, roleName));
            }
        }
    }
}
