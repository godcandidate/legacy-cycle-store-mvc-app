
using Microsoft.AspNetCore.Mvc;
using AdventureWorks.Models;

namespace AdventureWorks.ViewComponents
{
    public class HeaderLayoutViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            SiteLayoutModel Header = new SiteLayoutModel();
            return View(Header);
        }
    }
}