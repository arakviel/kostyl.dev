using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace RbacAbacRebacDemo.Security;

public static class DocumentOperations
{
    public static readonly OperationAuthorizationRequirement Read    = new() { Name = nameof(Read) };
    public static readonly OperationAuthorizationRequirement Edit    = new() { Name = nameof(Edit) };
    public static readonly OperationAuthorizationRequirement Delete  = new() { Name = nameof(Delete) };
    public static readonly OperationAuthorizationRequirement Publish = new() { Name = nameof(Publish) };
}

public class DocumentAuthorizationHandler
    : AuthorizationHandler<OperationAuthorizationRequirement, Document>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        OperationAuthorizationRequirement requirement,
        Document document)
    {
        var userId    = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var isAdmin   = context.User.IsInRole("admin");
        var isEditor  = context.User.IsInRole("editor");
        var userDept  = context.User.FindFirst("department")?.Value;
        var clearance = context.User.FindFirst("clearance")?.Value ?? "public";
        var isOwner   = document.OwnerId == userId;

        if (requirement.Name == DocumentOperations.Read.Name)
        {
            if (isAdmin || isOwner || (document.IsPublic && document.Status == "published"))
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }

            if (document.Sensitivity == "secret" && clearance != "secret")
            {
                context.Fail(new AuthorizationFailureReason(
                    this, "Недостатній рівень допуску (потрібен clearance: secret)."));
                return Task.CompletedTask;
            }

            if (document.Sensitivity == "confidential" && userDept != document.Department)
            {
                context.Fail(new AuthorizationFailureReason(
                    this, $"Документ належить іншому відділу ({document.Department})."));
                return Task.CompletedTask;
            }

            context.Succeed(requirement);
            return Task.CompletedTask;
        }

        if (requirement.Name == DocumentOperations.Edit.Name)
        {
            if (isAdmin || (isOwner && document.Status is "draft" or "review"))
            {
                context.Succeed(requirement);
            }
            else
            {
                var reason = isOwner
                    ? $"Неможливо редагувати документ у статусі '{document.Status}'."
                    : "Редагувати документ може лише його власник або адміністратор.";
                context.Fail(new AuthorizationFailureReason(this, reason));
            }
            return Task.CompletedTask;
        }

        if (requirement.Name == DocumentOperations.Delete.Name)
        {
            if (isAdmin || (isOwner && document.Status == "draft"))
            {
                context.Succeed(requirement);
            }
            else
            {
                context.Fail(new AuthorizationFailureReason(
                    this, "Видаляти можна лише власну чернетку (draft) або з роллю admin."));
            }
            return Task.CompletedTask;
        }

        if (requirement.Name == DocumentOperations.Publish.Name)
        {
            if ((isAdmin || isEditor) && document.Status == "review")
            {
                context.Succeed(requirement);
            }
            else
            {
                context.Fail(new AuthorizationFailureReason(
                    this, "Публікувати може лише editor/admin для документа в статусі 'review'."));
            }
            return Task.CompletedTask;
        }

        return Task.CompletedTask;
    }
}
