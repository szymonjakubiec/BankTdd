using BankTdd.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankTdd.Core.Interfaces
{
    public interface IBankAccountRepository
    {
        public BankAccount GetBankAccount(string accountNumber);
        void UpdateBankAccount(BankAccount account);
    }
}
