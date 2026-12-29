using AiBlogProject.WebApi.Context;
namespace AiBlogProject.WebApi.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;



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
    [HttpPost]
    public IActionResult CreateCategory(Category category)
    {
        _context.Categories.Add(category);
        _context.SaveChanges();// değişikleri kaydet ve veritabanına gönder
        return Ok("Kategori Ekleme İşlemi Başarılı");
    }
    [HttpDelete]
    public IActionResult DeleteCategory(int id)
    {
        var value = _context.Categories.Find(id);
        _context.Categories.Remove(value);
        _context.SaveChanges();
        return Ok("Kategori Silme İşlemi Başarılı");
    }
    [HttpGet("GetCategory")]
    public IActionResult GetCategory(int id)
    {
        var value = _context.Categories.Find(id);
        return Ok(value);

    }
    [HttpPut]
    public IActionResult UpdateCategory(Category category)
    {
        _context.Categories.Update(category);
        _context.SaveChanges();
        return Ok("Kategori Güncelleme İşlemi Başarılı");
    }

}