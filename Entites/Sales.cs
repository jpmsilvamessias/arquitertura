namespace ChoperApi.Entites;

public class Sales
{
    public Guid Id { get; set; }
    
    public String SKU { get; set; }
    
    public int Total{ get; set; }
    
    public Product Product { get; set; }
    
    public Client Client { get; set; }
}