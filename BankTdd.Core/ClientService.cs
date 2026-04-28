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
            this._repository = repository;
        }

        public void AddClient(Client client)
        {
            _repository.AddClient(client);
        }

        public void RemoveClient(Client client)
        {
            _repository.RemoveClient(client);
        }
    }
}
