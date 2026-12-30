using Microsoft.AspNetCore.Mvc;

namespace AiBlogProject.WebUI.Controllers
{
    public class UILayoutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
