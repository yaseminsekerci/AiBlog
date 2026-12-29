using AiBlogProject.WebApi.Context;
using AiBlogProject.WebApi.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AiBlogProject.WebApi.Controllers;
[Route("api/[controller]")]
[ApiController]

public class ProductController : ControllerBase
{
    private readonly BlogAIContext _context;
    public ProductController(BlogAIContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult ProductList()
    {
        var values = _context.Products.ToList();
        return Ok(values);
    }
    [HttpPost]
    public IActionResult AddProduct(Product product)
    {
        _context.Add(product);
        _context.SaveChanges();
        return Ok("Ürün Ekleme İşlemi Başarılı");
    }
    [HttpDelete]
    public IActionResult DeleteProduct(int id)
    {
        var value = _context.Products.Find(id);
        _context.Remove(value);
        _context.SaveChanges();
        return Ok("Ürün Silme İşlemi Başarılı");
    }
    [HttpGet]
    public IActionResult GetProduct(int id)
    {
        var value = _context.Products.Find(id);
        return Ok(value);

    }
    [HttpPut]
    public IActionResult UpdateProduct(Product product)
    {
        
        _context.Products.Update(product)   ;
        _context.SaveChanges();
        return Ok("Ürün Güncelleme İşlemi Başarılı");
    }
}

