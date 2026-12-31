using Microsoft.AspNetCore.Mvc;

namespace AiBlogProject.WebUI.ViewComponents.LayoutCompenents
{
    public class _LayoutHeadComponentPartial: ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }   
    }
}

