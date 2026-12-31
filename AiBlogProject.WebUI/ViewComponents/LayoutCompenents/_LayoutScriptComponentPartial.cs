using Microsoft.AspNetCore.Mvc;

namespace AiBlogProject.WebUI.ViewComponents.LayoutComponents
{ 

    public class _LayoutScriptComponentPartial: ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }   
    }
}
