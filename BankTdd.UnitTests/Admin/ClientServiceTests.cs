using BankTdd.Core;
using BankTdd.Core.Entities;
using BankTdd.Core.Interface;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace BankTdd.UnitTests.Admin
{
    public class ClientServiceTests
    {
        private Mock<IClientRepository> _clientRepositoryMock;
        private ClientService _clientService;
        public ClientServiceTests()
        {
            _clientRepositoryMock = new Mock<IClientRepository>();
            _clientService = new ClientService(_clientRepositoryMock.Object); // .Object - referencing false object
        }

        [Fact]
        public void AddClient_ShouldAddValidClientToList()
        {
            // Arrange
            var client = new Client
            {
                Id = 1,
                Name = "John Biden",
            };
            // Act
            _clientService.AddClient(client);
            // Assert
            _clientRepositoryMock.Verify(repo => repo.AddClient(client), Times.Once);
        }

        [Fact]
        public void AddClient_ShouldThrowException_WhenNameIsNull()
        {
            // Arrange
            Client client = new Client
            {
                Id = 1,
                Name = ""
            }; ;
            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => _clientService.AddClient(client));
            _clientRepositoryMock.Verify(repo => repo.AddClient(It.IsAny<Client>()), Times.Never);
        }

        [Fact]
        public void RemoveClient_ShouldRemoveClientFromList()
        {
            var id = 1;
            // Arrange
            var existingClient = new Client
            {
                Id = id,
                Name = "John Biden"
            };

            _clientRepositoryMock.Setup(repo => repo.GetClient(existingClient.Id)).Returns(existingClient);
            // Act
            _clientService.RemoveClient(existingClient);
            // Assert
            _clientRepositoryMock.Verify(repo => repo.RemoveClient(existingClient), Times.Once);
        }

        [Fact]
        public void RemoveClient_ShouldThrowException_WhenClientDoesNotExist()
        {
            var id = 999;
            // Arrange
            var nonExistingClient = new Client
            {
                Id = id,
                Name = "Non Existing Client"
            };
            _clientRepositoryMock.Setup(repo => repo.GetClient(nonExistingClient.Id)).Returns((Client)null);
            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => _clientService.RemoveClient(nonExistingClient));
            _clientRepositoryMock.Verify(repo => repo.RemoveClient(nonExistingClient), Times.Never);
        }

        [Fact]
        public void GetClientOperationHistory_ShouldReturnClientOperationHistory()
        {
            //Arrange
            var id = 1;

            var account1 = new BankAccount { Id = 10, Number = "123451" };
            var account2 = new BankAccount { Id = 11, Number = "123460" };

            account1.Deposit(100m);
            account2.Deposit(200m);
            account2.TakeLoan(5000m, 0.05m);

            var client = new Client
            {
                Id = id,
                Name = "John Biden",
                BankAccountList = new List<BankAccount> { account1, account2 }
            };

            _clientRepositoryMock.Setup(repo => repo.GetClient(client.Id)).Returns(client);

            // Act
            var operationHistory = _clientService.GetClientOperationHistory(id);

            // Assert
            Assert.NotNull(operationHistory);
            Assert.Equal(3, operationHistory.BankAccountList.Sum(account => account.OperationHistory.Count));

            _clientRepositoryMock.Verify(repo => repo.GetClient(id), Times.Once);
        }

        [Fact]
        public void GetClientOperationHistory_ShouldThrowException_WhenClientDoesNotExist()
        {
            // Arrange
            var id = 999;
            _clientRepositoryMock.Setup(repo => repo.GetClient(id)).Returns((Client)null);
            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => _clientService.GetClientOperationHistory(id));
            _clientRepositoryMock.Verify(repo => repo.GetClient(id), Times.Once);
        }
    }
}