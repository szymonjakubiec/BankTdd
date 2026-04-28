using BankTdd.Core;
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
            var client = new Client { 
                Id = 1,
                Name = "John Biden" 
            };
            // Act
            _clientService.AddClient(client);
            // Assert
            _clientRepositoryMock.Verify(repo => repo.AddClient(client), Times.Once);
        }

        [Fact]
        public void RemoveClient_ShouldRemoveClientFromList()
        {
            var id = 1;
            // Arrange
            var existingClient = new Client { 
                Id = id, 
                Name = "John Biden" 
            };

            _clientRepositoryMock.Setup(repo => repo.GetClient(id)).Returns(existingClient);
            // Act
            _clientService.RemoveClient(existingClient);
            // Assert
            _clientRepositoryMock.Verify(repo => repo.RemoveClient(existingClient), Times.Once);
        }
    }
}