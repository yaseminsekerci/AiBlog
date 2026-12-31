using Microsoft.AspNetCore.Mvc;

namespace AiBlogProject.WebUI.Controllers
{
    public class DefaultController : Controller
    {
        public IActionResult Index()
        {
            return View("~/Views/UILayout/Index.cshtml");
        }

    }
}
