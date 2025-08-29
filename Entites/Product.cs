namespace ChoperApi.Entites;

public class Product
{ 
    public Guid Id { get; set; }
    public  string Name{ get; set; }
    public string Description{ get; set; }
    public string Category{ get; set; }
    public string sku{ get; set; }
    public  float Price{ get; set; }
    public int Stock{ get; set; }    
        
    
}