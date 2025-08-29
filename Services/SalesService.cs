using ChoperApi.Entites;
using ChoperApi.Interfaces;
using ChoperApi.repositories;
using Microsoft.AspNetCore.Http.HttpResults;

namespace ChoperApi.Services;

public class SalesService : ISalesService
{
    private IClientService _clientService;
    private IProductService _productService;
    
    public void createSale(Sales sale)
    {
        if (!_productService.FindProductId())
        {
            throw new Exception("No product found");
        }

        if (!_clientService.FindClientId())
        {
            throw new Exception("No client found");
        }
    }
}

