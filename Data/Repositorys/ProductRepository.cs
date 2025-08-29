using ChoperApi.Data.Context;
using ChoperApi.Entites;
using ChoperApi.repositories;

namespace ChoperApi.Data.Repositorys;

public class ProductRepository: IProductRepository
{
    private readonly BaseContext _db;

    public ProductRepository(BaseContext db)
    {
        _db = db;
    }

    public void SaveProduct(Product product)
    {
        _db.Products.Add(product);
        _db.SaveChanges();
        
    }

    public Product FindBySKU(string sku)
    {
       return _db.Products.Select(p=>p).Where(p=>p.sku == sku).First();
    }

    public List<Product> GetProducts()
    {
        return _db.Products.ToList();
    }
    
}

