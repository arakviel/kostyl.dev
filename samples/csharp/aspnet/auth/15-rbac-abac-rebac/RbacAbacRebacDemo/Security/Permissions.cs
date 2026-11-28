using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace RbacAbacRebacDemo.Security;

[Flags]
public enum Permission : long
{
    None = 0,

    DocumentRead    = 1L << 0,
    DocumentWrite   = 1L << 1,
    DocumentDelete  = 1L << 2,
    DocumentPublish = 1L << 3,
    TeamManage      = 1L << 4,

    ViewerAll = DocumentRead,
    EditorAll = ViewerAll | DocumentWrite | DocumentPublish,
    AdminAll  = EditorAll | DocumentDelete | TeamManage
}

public class PermissionService
{
    private static readonly Dictionary<string, Permission> RolePermissions = new()
    {
        ["viewer"] = Permission.ViewerAll,
        ["editor"] = Permission.EditorAll,
        ["admin"]  = Permission.AdminAll
    };

    public Permission GetPermissions(IEnumerable<string> roles)
    {
        var result = Permission.None;
        foreach (var role in roles)
        {
            if (RolePermissions.TryGetValue(role, out var perms))
                result |= perms;
        }
        return result;
    }

    public bool HasPermission(IEnumerable<string> roles, Permission required) =>
        (GetPermissions(roles) & required) == required;
}

public class PermissionRequirement(Permission permission) : IAuthorizationRequirement
{
    public Permission Permission { get; } = permission;
}

public class PermissionAuthorizationHandler(PermissionService permissionService)
    : AuthorizationHandler<PermissionRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        var roles = context.User.FindAll(ClaimTypes.Role).Select(c => c.Value);
        if (permissionService.HasPermission(roles, requirement.Permission))
            context.Succeed(requirement);

        return Task.CompletedTask;
    }
}

/// <summary>
/// Динамічно будує політику для будь-якого імені формату "Permission:DocumentDelete".
/// </summary>
public class PermissionPolicyProvider(IOptions<AuthorizationOptions> options)
    : DefaultAuthorizationPolicyProvider(options)
{
    public const string Prefix = "Permission:";

    public override Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        if (policyName.StartsWith(Prefix, StringComparison.OrdinalIgnoreCase) &&
            Enum.TryParse<Permission>(policyName[Prefix.Length..], ignoreCase: true, out var perm))
        {
            var policy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .AddRequirements(new PermissionRequirement(perm))
                .Build();

            return Task.FromResult<AuthorizationPolicy?>(policy);
        }

        return base.GetPolicyAsync(policyName);
    }
}
