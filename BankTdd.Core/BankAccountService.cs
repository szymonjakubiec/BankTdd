using BankTdd.Core.Entities;
using BankTdd.Core.Interfaces;

namespace BankTdd.Core
{
    public class BankAccountService
    {
        private IBankAccountRepository _repository;
        public BankAccountService(IBankAccountRepository repository)
        {
            _repository = repository;
        }
        private bool AccountNumberIsValid(string number)
        {
            if (number.Length != 6 || !number.All(char.IsDigit))
            {
                return false;
            }
            var n = 0;
            for (int i = 0; i < number.Length - 1; i++)
            {
                n += int.Parse(number[i].ToString());//Convert.ToInt32(number[i]);
            }

            return n % 2 == int.Parse(number.Last().ToString());
        }
        public void Deposit(string accountNumber, decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Deposit amount must be positive.");
            }
            var account = _repository.GetBankAccount(accountNumber);
            account.Deposit(amount);
            _repository.UpdateBankAccount(account);
        }

        public void Transfer(string number1, string number2, decimal amount)
        {
            if (!AccountNumberIsValid(number1) || !AccountNumberIsValid(number2))
            {
                throw new ArgumentException("Invalid account number.");
            }

            var account1 = _repository.GetBankAccount(number1);
            var account2 = _repository.GetBankAccount(number2);

            if (account1.Balance < amount)
            {
                throw new InvalidOperationException("Insufficient funds for transfer.");
            }

            account1.Withdraw(amount);
            account2.Deposit(amount);

            _repository.UpdateBankAccount(account1);
            _repository.UpdateBankAccount(account2);
        }

        public void TakeLoan(string accountNumber, decimal principal, decimal interestRate)
        {
            if (!AccountNumberIsValid(accountNumber)) 
            {
                throw new ArgumentException("Invalid account number.");
            }
            if (principal <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(principal), "Principal amount must be positive.");
            }
            if (interestRate <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(interestRate), "Interest rate must be positive.");
            }

            var account = _repository.GetBankAccount(accountNumber);
            account.TakeLoan(principal, interestRate);
            _repository.UpdateBankAccount(account);
        }

        public List<Operation> ShowOperationHistory(string accountNumber)
        {
            if (!AccountNumberIsValid(accountNumber))
            {
                throw new ArgumentException("Invalid account number.");
            }
            var account = _repository.GetBankAccount(accountNumber);
            return account.OperationHistory;
        }
    }
}
