using AiBlogProject.WebApi.Context;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AiBlogProject.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {

        //class c=new class();
        private readonly BlogAIContext _context;

        public CategoriesController(BlogAIContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult CategoriesList()
        {
            var values = _context.Categories.ToList();
            return Ok(values);  
        }
    }
}
 