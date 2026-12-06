using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace HvacComply.Web.Hubs;

[Authorize(Roles = "Admin")]
public sealed class ReviewHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        var companyId = Context.User?.FindFirst("company_id")?.Value;
        if (!string.IsNullOrWhiteSpace(companyId))
            await Groups.AddToGroupAsync(Context.ConnectionId, $"company:{companyId}:admins");
        await base.OnConnectedAsync();
    }
}
