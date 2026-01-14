
using Microsoft.AspNetCore.Mvc;
using AdventureWorks.Models;
using AdventureWorks.Business;

namespace AdventureWorksMVC.ViewComponents
{
    public class ContentLayoutViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            SiteLayoutModel Header = new SiteLayoutModel();
            Header.ProductCategories = CategoryManager.GetMainCategories();
            return View(Header);
        }
    }
}