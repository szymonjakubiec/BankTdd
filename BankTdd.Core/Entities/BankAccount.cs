using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankTdd.Core.Entities
{
    public class BankAccount
    {
        public int Id { get; set; }
        public string Number { get; set; } // 6 digits
        public decimal Balance { get; private set; }
        public List<Loan> LoanList { get; set; } // in a moment
        public List<Operation> OperationHistory { get; set; }

        public BankAccount()
        {
            Balance = 0m;
            LoanList = new List<Loan>();
            OperationHistory = new List<Operation>();
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Deposit amount must be positive.");
            }
            Balance += amount;
            OperationHistory.Add(new Operation
            {
                Amount = amount,
                BankAccountNumber = Number,
                Date = DateTime.Now,
                Type = "Deposit"
            });
        }

        public void Withdraw(decimal amount)
        {
            Balance -= amount;
        }

        public void TakeLoan(decimal principal, decimal interestRate)
        {
            Balance += principal;
            LoanList.Add(new Loan
            {
                Principal = principal,
                BankAccountNumber = Number,
                InterestRate = interestRate
            });
            OperationHistory.Add(new Operation
            {
                Amount = principal,
                BankAccountNumber = Number,
                Date = DateTime.Now,
                Type = "Loan"
            });
        }
    }
}
