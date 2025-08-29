using ChoperApi.Entites;
using ChoperApi.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ChoperApi.Controllers;
[ApiController]
[Route("[controller]")]
public class SalesController: ControllerBase
{
    ISalesService _salesService;

    public SalesController(ISalesService salesService)
    {
        _salesService = salesService;
    }

    [HttpPost(Name = "CreateSales")]
    public IActionResult CreateSale([FromBody] Sales sale)
    {
        _salesService.createSale(sale);
        return Ok();
    }
}