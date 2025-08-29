using ChoperApi.Entites;
using ChoperApi.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ChoperApi.Controllers;

[ApiController]
[Route("cliente/[controller]")]
public class ClientController: ControllerBase
{
    IClientService _clientService;

    public ClientController(IClientService clientService)
    {
        _clientService = clientService;
    }

    [HttpGet(Name = "GetClient")]
    public IActionResult Get()
    {
        List<String> clients = _clientService.GetClients();
        return Ok(clients);
    }

 
    
}

public class EditClientReturn
{
    public Client Data { get; set; }
    public DateTime DateTime { get; set; }
}