using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BankApi.DTOs;
using BankApi.Models;
using BankApi.Services;
using BankApiMongo.Repositories;
using Moq;
using Xunit;

namespace BankApi.Tests.Services
{
    public class AccountServiceTests
    {
        private readonly Mock<IAccountRepository> _accountRepoMock;
        private readonly Mock<ICustomerRepository> _customerRepoMock;
        private readonly Mock<ITransactionRepository> _transactionRepoMock;
        private readonly AccountService _service;

        public AccountServiceTests()
        {
            _accountRepoMock = new Mock<IAccountRepository>();
            _customerRepoMock = new Mock<ICustomerRepository>();
            _transactionRepoMock = new Mock<ITransactionRepository>();
            _service = new AccountService(_accountRepoMock.Object, _customerRepoMock.Object, _transactionRepoMock.Object);
        }

        [Fact]
        public async Task CreateAsync_ShouldCreateAccount_WhenCustomerExists()
        {
            // Arrange
            var customerId = "cust123";
            var dto = new CreateAccountDto
            {
                CustomerId = customerId,
                AccountType = "Checking",
                Balance = 1000
            };

            _customerRepoMock.Setup(x => x.GetByIdAsync(customerId)).ReturnsAsync(new Customer());
            _accountRepoMock.Setup(x => x.AddAsync(It.IsAny<Account>())).Returns(Task.CompletedTask);

            // Act
            var result = await _service.CreateAsync(dto);

            // Assert
            Assert.Equal(dto.CustomerId, result.CustomerId);
            Assert.Equal(dto.AccountType, result.AccountType);
            Assert.Equal(dto.Balance, result.Balance);
        }

        [Fact]
        public async Task CreateAsync_ShouldThrow_WhenCustomerDoesNotExist()
        {
            // Arrange
            var dto = new CreateAccountDto { CustomerId = "missing" };
            _customerRepoMock.Setup(x => x.GetByIdAsync(dto.CustomerId)).ReturnsAsync((Customer)null);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateAsync(dto));
            Assert.Contains("Customer ID", ex.Message);
        }

        [Fact]
        public async Task DeleteAsync_ShouldDeleteAccount_WhenFound()
        {
            // Arrange
            var accountId = "acc1";
            var account = new Account { Id = accountId };
            var transactions = new List<Transaction> {
                new Transaction { Id = "txn1" },
                new Transaction { Id = "txn2" }
            };

            _accountRepoMock.Setup(r => r.GetByIdAsync(accountId)).ReturnsAsync(account);
            _transactionRepoMock.Setup(r => r.GetFilteredAsync("AccountId", accountId)).ReturnsAsync(transactions);
            _accountRepoMock.Setup(r => r.DeleteManyAsync(It.IsAny<List<string>>())).ReturnsAsync(2L); _accountRepoMock.Setup(r => r.DeleteAsync(accountId)).ReturnsAsync(true);

            // Act
            var result = await _service.DeleteAsync(accountId);

            // Assert
            Assert.True(result);
            _accountRepoMock.Verify(r => r.DeleteManyAsync(It.Is<List<string>>(ids => ids.Count == 2)), Times.Once);
            _accountRepoMock.Verify(r => r.DeleteAsync(accountId), Times.Once);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAccounts()
        {
            // Arrange
            var accounts = new List<Account>
            {
                new Account { Id = "1", CustomerId = "C1", AccountType = "Checking", Balance = 500 }
            };

            _accountRepoMock.Setup(x => x.GetAllAsync()).ReturnsAsync(accounts);

            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.Single(result);
            Assert.Equal("C1", result.First().CustomerId);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnAccountDto_WhenFound()
        {
            // Arrange
            var accountId = "acc1";
            var account = new Account { Id = accountId, CustomerId = "cust1", AccountType = "Savings", Balance = 100 };

            _accountRepoMock.Setup(x => x.GetByIdAsync(accountId)).ReturnsAsync(account);

            // Act
            var result = await _service.GetByIdAsync(accountId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(accountId, result.Id);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnNull_WhenNotFound()
        {
            _accountRepoMock.Setup(x => x.GetByIdAsync("missing")).ReturnsAsync((Account)null);

            var result = await _service.GetByIdAsync("missing");

            Assert.Null(result);
        }

        [Fact]
        public async Task GetByIdWithListAsync_ShouldReturnAccountWithTransactions()
        {
            var accountId = "acc1";
            var account = new Account { Id = accountId, CustomerId = "cust1", AccountType = "Checking", Balance = 200 };
            var transactions = new List<Transaction>
            {
                new Transaction { Id = "t1", AccountId = accountId, Date = DateTime.Now, Amount = 100, Type = "Deposit" }
            };

            _accountRepoMock.Setup(x => x.GetByIdAsync(accountId)).ReturnsAsync(account);
            _transactionRepoMock.Setup(x => x.GetFilteredAsync("AccountId", accountId)).ReturnsAsync(transactions);

            var result = await _service.GetByIdWithListAsync(accountId);

            Assert.NotNull(result);
            Assert.Single(result.Transactions);
        }

        [Fact]
        public async Task GetFilteredAsync_ShouldReturnFilteredAccounts()
        {
            var accounts = new List<Account>
            {
                new Account { Id = "1", CustomerId = "C1", AccountType = "Checking", Balance = 500 }
            };

            _accountRepoMock.Setup(x => x.GetFilteredAsync("CustomerId", "C1")).ReturnsAsync(accounts);

            var result = await _service.GetFilteredAsync("CustomerId", "C1");

            Assert.Single(result);
        }

        [Fact]
        public async Task UpdateAsync_ShouldUpdateAccount()
        {
            var id = "acc1";
            var dto = new UpdateAccountDto
            {
                CustomerId = "cust1",
                AccountType = "Checking",
                Balance = 999
            };

            _accountRepoMock.Setup(x => x.UpdateAsync(id, It.IsAny<Account>())).ReturnsAsync(true);

            var result = await _service.UpdateAsync(id, dto);

            Assert.True(result);
        }
    }
}
