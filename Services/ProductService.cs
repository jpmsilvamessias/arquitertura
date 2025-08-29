using ChoperApi.Entites;
using ChoperApi.Interfaces;
using ChoperApi.repositories;

namespace ChoperApi.Services;

public class ProductService: IProductService
{
  
  private IProductRepository _productRepository;
  public ProductService(IProductRepository productRepository)
  {
    _productRepository = productRepository;
  }

  public List<string> GetProducts()
  {
    List<Product> products = _productRepository.GetProducts();
    return products.Select(p => p.Name).ToList();
  }

  public void CreateProduct(Product product)
  {
    Product savedProduct = _productRepository.FindBySKU(product.sku);
    if (savedProduct != null)
    {
      throw new Exception("Product already exists");
    }
    _productRepository.SaveProduct(product);
  }

  public bool FindProductId()
  {
     var  productId = _productRepository.FindBySKU(Guid.NewGuid().ToString());

     if (productId == null)
     {
       return false;
     }
     

     return true;
  }
}