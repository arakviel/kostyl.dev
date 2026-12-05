using Hangfire.Dashboard;

namespace NotificationsDemo.Infrastructure;

// Авторизація Dashboard у production: лише автентифіковані адміністратори
public class RoleBasedDashboardAuthFilter : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context)
    {
        var httpContext = context.GetHttpContext();
        return httpContext.User.Identity?.IsAuthenticated == true
            && httpContext.User.IsInRole("Admin");
    }
}
