using BankTdd.Core;

namespace BankTdd.UnitTests
{
    public class BankAccountTests
    {
        [Fact]
        public void Deposit_ShouldIncreaseBalance()
        {
            // Arrange
            var account = new BankAccount();
            decimal initialBalance = account.Balance;
            decimal depositAmount = 100m;
            // Act
            account.Deposit(depositAmount);
            // Assert
            Assert.Equal(initialBalance + depositAmount, account.Balance);
        }
    }
}
