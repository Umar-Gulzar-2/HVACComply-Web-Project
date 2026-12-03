using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace HvacComply.Web.Hubs;

[Authorize]
public sealed class CompanyNotificationHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        var companyId = Context.User?.FindFirst("company_id")?.Value;
        if (!string.IsNullOrWhiteSpace(companyId))
            await Groups.AddToGroupAsync(Context.ConnectionId, $"company:{companyId}");

        await base.OnConnectedAsync();
    }
}
