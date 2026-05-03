using BankTdd.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankTdd.Core.Interface
{
    public interface IClientRepository
    {
        void AddClient(Client client);
        Client GetClient(int id);
        void RemoveClient(Client client);
    }
}
