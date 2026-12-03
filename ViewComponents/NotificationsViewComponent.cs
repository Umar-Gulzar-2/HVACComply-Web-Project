using HvacComply.Web.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace HvacComply.Web.ViewComponents;

public sealed class NotificationsViewComponent(
    IAttentionRepository attentionRepository,
    IMemoryCache cache) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var companyId = HttpContext.User.FindFirst("company_id")?.Value;
        if (string.IsNullOrWhiteSpace(companyId))
            return View(0);

        var cacheKey = $"open-attention:{companyId}";
        if (!cache.TryGetValue(cacheKey, out int count))
        {
            count = await attentionRepository.CountOpenAsync(companyId);
            cache.Set(cacheKey, count, TimeSpan.FromSeconds(20));
        }

        return View(count);
    }
}
