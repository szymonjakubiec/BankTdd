using BankTdd.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankTdd.UnitTests.Admin
{
    public class ClientManagerTests
    {
        [Fact]
        public void AddClient_ShouldAddClientToList()
        {
            // Arrange
            var clientManager = new ClientManager();
            var client = new Client { Name = "John Biden" };
            // Act
            clientManager.AddClient(client);
            // Assert
            Assert.Contains(client, clientManager.Clients);
        }

        [Fact]
        public void RemoveClient_ShouldRemoveClientFromList()
        {
            // Arrange
            var clientManager = new ClientManager();
            var client = new Client { Name = "John Biden" };
            clientManager.AddClient(client);
            // Act
            clientManager.Clients.Remove(client);
            // Assert
            Assert.DoesNotContain(client, clientManager.Clients);
        }
    }
}