using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankTdd.Core
{
    public class ClientManager
    {
        public List<Client> Clients { get; private set; }
        public ClientManager()
        {
            Clients = new List<Client>();
        }
        public void AddClient(Client client)
        {
            Clients.Add(client);
        }
    }
}
