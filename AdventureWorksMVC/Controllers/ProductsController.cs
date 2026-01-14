using Microsoft.AspNetCore.Mvc;
using AdventureWorks.Business;

namespace AdventureWorks.Controllers
{
    public class ProductsController : Controller
    {
        public ActionResult Category(string name)
        {
            var category = CategoryManager.GetCategoryByName(name);
            if (category == null) return NotFound();
            return View(category);
        }

        public ActionResult Subcategory(string name)
        {
            var subcategory = CategoryManager.GetProductSubcategoryByName(name);
            if (subcategory == null) return NotFound();
            return View(subcategory);
        }
    }
}
