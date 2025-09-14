using Microsoft.AspNetCore.Mvc;

namespace Asp_Task_Generic.Controllers
{
    public class CategoryController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
