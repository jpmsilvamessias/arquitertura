using ChoperApi.Entites;

namespace ChoperApi.Interfaces;

public interface IClientService
{
    public List<String> GetClients();
    
    public bool FindClientId();
    
}