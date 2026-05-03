using BankTdd.Core.Entities;
using BankTdd.Core.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankTdd.Core
{
    //it's repository - direct contact with DB
    public class ClientService
    {
        private IClientRepository _repository;

        public ClientService(IClientRepository repository)
        {
            _repository = repository;
        }

        public void AddClient(Client client)
        {
            if (client.Name == string.Empty)
            {
                throw new ArgumentNullException(nameof(client.Name), "Client name cannot be empty.");
            }
            _repository.AddClient(client);
        }

        public Client GetClient(int id)
        {
            return _repository.GetClient(id);
        }

        public void RemoveClient(Client client)
        {
            if (_repository.GetClient(client.Id) == null)
            {
                throw new ArgumentNullException(nameof(client), "Client cannot be null.");
            }
            _repository.RemoveClient(client);
        }
    }
}
