using ChoperApi.Entites;
using ChoperApi.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ChoperApi.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductController : ControllerBase
{
    private IProductService _productService;

    public ProductController(IProductService productService)
    {
        _productService = productService;
    }
   [HttpGet(Name = "GetProduct")]
    public IActionResult GetProducts()
    {
       List <String> product= _productService.GetProducts(); 
        return Ok();
    }

    public IActionResult CreateProduct(Product product)
    {
        _productService.CreateProduct( new Product());
        return Ok();
    }
    
}