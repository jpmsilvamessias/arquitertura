using ChoperApi.Entites;

namespace ChoperApi.repositories;

public interface IProductRepository
{
    public void SaveProduct(Product product);

    public Product FindBySKU(string sku);

    public List<Product> GetProducts();
}
