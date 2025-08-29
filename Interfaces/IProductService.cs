using ChoperApi.Entites;

namespace ChoperApi.Interfaces;

public interface IProductService
{
    public List<String> GetProducts();
    
    public void CreateProduct(Product product);
    
    public bool FindProductId();
}