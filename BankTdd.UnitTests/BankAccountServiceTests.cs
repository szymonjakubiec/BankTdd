using BankTdd.Core;
using BankTdd.Core.Entities;
using BankTdd.Core.Interfaces;
using Moq;

namespace BankTdd.UnitTests
{
    public class BankAccountServiceTests
    {
        private Mock<IBankAccountRepository> _bankAccountRepositoryMock;
        private BankAccountService _bankAccountService;
        public BankAccountServiceTests()
        {
            _bankAccountRepositoryMock = new Mock<IBankAccountRepository>();
            _bankAccountService = new BankAccountService(_bankAccountRepositoryMock.Object);
        }
        [Fact]
        public void Deposit_ShouldIncreaseBalance()
        {
            // Arrange
            var account = new BankAccount()
            {
                Id = 1,
                Number = "123451",
            };
            decimal depositAmount = 100m;

            _bankAccountRepositoryMock.Setup(repo => repo.GetBankAccount(account.Number)).Returns(account);
            // Act
            _bankAccountService.Deposit(account.Number, depositAmount);
            // Assert
            Assert.Equal(100m, account.Balance);
            _bankAccountRepositoryMock.Verify(repo => repo.UpdateBankAccount(account), Times.Once);
        }

        [Fact]
        public void Deposit_ShouldThrowException_WhenAmountIsNegative()
        {
            // Arrange
            var account = new BankAccount();
            decimal depositAmount = -50m;
            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => _bankAccountService.Deposit(account.Number, depositAmount));
            //_bankAccountRepositoryMock.Verify(repo => repo.GetBankAccount(It.IsAny<string>()), Times.Never);
            _bankAccountRepositoryMock.Verify(repo => repo.UpdateBankAccount(It.IsAny<BankAccount>()), Times.Never);
        }

        [Fact]
        public void Transfer_ShouldTransferFundsBetweenAccounts()
        {
            // Arrange
            var senderAccount = new BankAccount()
            {
                Id = 1,
                Number = "123451",
            };
            var recipientAccount = new BankAccount()
            {
                Id = 2,
                Number = "123460",
            };
            senderAccount.Deposit(50m);

            _bankAccountRepositoryMock.Setup(repo => repo.GetBankAccount(senderAccount.Number)).Returns(senderAccount);
            _bankAccountRepositoryMock.Setup(repo => repo.GetBankAccount(recipientAccount.Number)).Returns(recipientAccount);

            // Act
            _bankAccountService.Transfer(senderAccount.Number, recipientAccount.Number, 50m);

            // Assert
            Assert.Equal(0m, senderAccount.Balance);
            Assert.Equal(50m, recipientAccount.Balance);
            _bankAccountRepositoryMock.Verify(repo => repo.UpdateBankAccount(senderAccount), Times.Once);
            _bankAccountRepositoryMock.Verify(repo => repo.UpdateBankAccount(recipientAccount), Times.Once);
        }

        [Fact]
        public void Transfer_ShouldThrowException_WhenAmountIsNegative()
        {
            // Arrange
            var senderAccount = new BankAccount()
            {
                Id = 1,
                Number = "123451",
            };
            var recipientAccount = new BankAccount()
            {
                Id = 2,
                Number = "123460",
            };

            _bankAccountRepositoryMock.Setup(repo => repo.GetBankAccount(senderAccount.Number)).Returns(senderAccount);
            _bankAccountRepositoryMock.Setup(repo => repo.GetBankAccount(recipientAccount.Number)).Returns(recipientAccount);

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => _bankAccountService.Transfer(senderAccount.Number, recipientAccount.Number, -50m));
            _bankAccountRepositoryMock.Verify(repo => repo.UpdateBankAccount(It.IsAny<BankAccount>()), Times.Never);
        }

        [Fact]
        public void Transfer_ShouldThrowException_WhenAccountNumberIsInvalid()
        {
            // Arrange
            var senderAccount = new BankAccount()
            {
                Id = 1,
                Number = "123451",
            };
            var recipientAccount = new BankAccount()
            {
                Id = 2,
                Number = "123461",
            };
            senderAccount.Deposit(50m);

            _bankAccountRepositoryMock.Setup(repo => repo.GetBankAccount(senderAccount.Number)).Returns(senderAccount);
            _bankAccountRepositoryMock.Setup(repo => repo.GetBankAccount(recipientAccount.Number)).Returns(recipientAccount);

            // Act & Assert
            Assert.Throws<ArgumentException>(() => _bankAccountService.Transfer(senderAccount.Number, recipientAccount.Number, 50m));
            _bankAccountRepositoryMock.Verify(repo => repo.UpdateBankAccount(It.IsAny<BankAccount>()), Times.Never);
        }

        [Fact]
        public void Transfer_ShouldThrowException_WhenSenderBalanceIsInsufficient()
        {
            // Arrange
            var senderAccount = new BankAccount()
            {
                Id = 1,
                Number = "123451",
            };
            var recipientAccount = new BankAccount()
            {
                Id = 2,
                Number = "123460",
            };
            _bankAccountRepositoryMock.Setup(repo => repo.GetBankAccount(senderAccount.Number)).Returns(senderAccount);
            _bankAccountRepositoryMock.Setup(repo => repo.GetBankAccount(recipientAccount.Number)).Returns(recipientAccount);

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => _bankAccountService.Transfer(senderAccount.Number, recipientAccount.Number, 50m));
            _bankAccountRepositoryMock.Verify(repo => repo.UpdateBankAccount(It.IsAny<BankAccount>()), Times.Never);
        }

        [Fact]
        public void TakeLoan_ShouldIncreaseBalance()
        {
            // Arrange
            var account = new BankAccount()
            {
                Id = 1,
                Number = "123451",
            };

            _bankAccountRepositoryMock.Setup(repo => repo.GetBankAccount(account.Number)).Returns(account);

            // Act
            _bankAccountService.TakeLoan(account.Number, 1000m, 0.05m);

            // Assert
            Assert.Equal(1000m, account.Balance);
            _bankAccountRepositoryMock.Verify(repo => repo.UpdateBankAccount(account), Times.Once);
        }

        [Fact]
        public void TakeLoan_ShouldThrowException_WhenPrincipalIsNegative()
        {
            // Arrange
            var account = new BankAccount()
            {
                Id = 1,
                Number = "123451",
            };
            _bankAccountRepositoryMock.Setup(repo => repo.GetBankAccount(account.Number)).Returns(account);
            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => _bankAccountService.TakeLoan(account.Number, -1000m, 0.05m));
            _bankAccountRepositoryMock.Verify(repo => repo.UpdateBankAccount(It.IsAny<BankAccount>()), Times.Never);
        }

        [Fact]
        public void TakeLoan_ShouldThrowException_WhenInterestRateIsNegative()
        {
            // Arrange
            var account = new BankAccount()
            {
                Id = 1,
                Number = "123451",
            };
            _bankAccountRepositoryMock.Setup(repo => repo.GetBankAccount(account.Number)).Returns(account);
            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => _bankAccountService.TakeLoan(account.Number, 1000m, -0.05m));
            _bankAccountRepositoryMock.Verify(repo => repo.UpdateBankAccount(It.IsAny<BankAccount>()), Times.Never);
        }

        [Fact]
        public void TakeLoan_ShouldThrowException_WhenAccountNumberIsInvalid()
        {
            // Arrange
            var account = new BankAccount()
            {
                Id = 1,
                Number = "123461",
            };
            _bankAccountRepositoryMock.Setup(repo => repo.GetBankAccount(account.Number)).Returns(account);
            // Act & Assert
            Assert.Throws<ArgumentException>(() => _bankAccountService.TakeLoan(account.Number, 1000m, 0.05m));
            _bankAccountRepositoryMock.Verify(repo => repo.UpdateBankAccount(It.IsAny<BankAccount>()), Times.Never);
        }

        [Fact]
        public void ShowOperationHistory_ShouldReturnOperationHistory()
        {
            // Arrange
            var account = new BankAccount()
            {
                Id = 1,
                Number = "123451",
            };

            account.Deposit(100m);
            _bankAccountRepositoryMock.Setup(repo => repo.GetBankAccount(account.Number)).Returns(account);
            // Act
            var operationHistory = _bankAccountService.ShowOperationHistory(account.Number);
            // Assert
            Assert.Equal(100m, operationHistory[0].Amount);
            Assert.Equal("Deposit", operationHistory[0].Type);
        }

        [Fact]
        public void ShowOperationHistory_ShouldThrowException_WhenAccountNumberIsInvalid()
        {
            // Arrange
            var account = new BankAccount()
            {
                Id = 1,
                Number = "123461",
            };
            _bankAccountRepositoryMock.Setup(repo => repo.GetBankAccount(account.Number)).Returns(account);
            // Act & Assert
            Assert.Throws<ArgumentException>(() => _bankAccountService.ShowOperationHistory(account.Number));
        }
    }
}
