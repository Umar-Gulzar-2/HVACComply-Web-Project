using HvacComply.Web.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HvacComply.Web.ViewComponents;

public sealed class ReviewNotificationViewComponent(IAttentionRepository attention) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync(string companyId)
    {
        var openCount = await attention.CountOpenAsync(companyId);
        return View(openCount);
    }
}
