using ChoperApi.Entites;

namespace ChoperApi.repositories;

public interface IClientRepositiry
{
    List<Client> GetClients();
    
    public Client saveClient(Client client);
    
    public Client FindBySKU(string sku);
}