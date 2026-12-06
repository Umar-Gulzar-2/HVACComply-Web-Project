using HvacComply.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace HvacComply.Web.ViewComponents;

public sealed class DashboardStatsViewComponent : ViewComponent
{
    public IViewComponentResult Invoke(DashboardViewModel model) => View(model);
}
