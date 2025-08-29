using ChoperApi.Entites;
using ChoperApi.Interfaces;
using ChoperApi.repositories;

namespace ChoperApi.Services;

public class ClientService : IClientService
{
    private IClientRepositiry _clientRepositiry;

    public ClientService(IClientRepositiry clientRepositiry)
    {
        _clientRepositiry = clientRepositiry;
    }

    public List<String> GetClients()
    {
        List<Client> Clients = _clientRepositiry.GetClients();
        if (_clientRepositiry == null)
        {
            throw new NullReferenceException("_clientRepositiry is null");
        }
        return Clients.Select(p => p.Name).ToList(); 

    }

    public bool FindClientId()
    {
        var Clients = _clientRepositiry.FindBySKU(Guid.NewGuid().ToString());
        
        if (Clients == null)
        {
            return false;
        }
        
        return true;
    }
}