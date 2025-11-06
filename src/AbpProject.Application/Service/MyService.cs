using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

[Authorize]                                                                         
public class MyService : ApplicationService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public MyService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Task<string> GetCurrentUserIdAsync()
    {
        // Dùng ApplicationService.CurrentUser (null-safe)
        return Task.FromResult(CurrentUser?.Id?.ToString() ?? "No user logged in");
    }

    // Debug helper: gọi từ một Razor Page handler để in ra trạng thái principal/claims
    public Task<string> DebugCurrentPrincipalAsync()
    {
        var sb = new StringBuilder();

        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null)
        {
            sb.AppendLine("HttpContext is null (not inside an HTTP request).");
            return Task.FromResult(sb.ToString());
        }

        var user = httpContext.User;
        sb.AppendLine($"IsAuthenticated: {user?.Identity?.IsAuthenticated}");
        sb.AppendLine($"AuthenticationType: {user?.Identity?.AuthenticationType}");
        sb.AppendLine("Claims:");
        if (user?.Claims != null && user.Claims.Any())
        {
            foreach (var c in user.Claims)
            {
                sb.AppendLine($"  {c.Type} = {c.Value}");
            }
        }
        else
        {
            sb.AppendLine("  (no claims)");
        }

        // Also show ABP CurrentUser info
        sb.AppendLine($"ABP CurrentUser Id: {CurrentUser?.Id?.ToString() ?? "(null)"}");
        sb.AppendLine($"ABP CurrentUser Name: {CurrentUser?.UserName ?? "(null)"}");
        sb.AppendLine($"ABP CurrentUser IsAuthenticated: {CurrentUser?.IsAuthenticated}");

        return Task.FromResult(sb.ToString());
    }
}