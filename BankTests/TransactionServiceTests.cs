using BankApi.DTOs;
using BankApi.Models;
using BankApi.Services;
using BankApiMongo.Repositories;
using Moq;
using System.Transactions;
using Transaction = BankApi.Models.Transaction;

namespace BankApi.Tests.Services
{
    public class TransactionServiceTests
    {
        private readonly Mock<ITransactionRepository> _transactionRepoMock;
        private readonly Mock<IAccountRepository> _accountRepoMock;
        private readonly TransactionService _service;

        public TransactionServiceTests()
        {
            _transactionRepoMock = new Mock<ITransactionRepository>();
            _accountRepoMock = new Mock<IAccountRepository>();
            _service = new TransactionService(_transactionRepoMock.Object, _accountRepoMock.Object);
        }

        [Fact]
        public async Task CreateAsync_ShouldAddTransactionAndUpdateAccountBalance()
        {
            // Arrange
            var accountId = "account123";
            var dto = new CreateTransactionDto
            {
                AccountId = accountId,
                Date = DateTime.UtcNow,
                Type = "Deposit",
                Amount = 100
            };

            var account = new Account { Id = accountId, Balance = 200 };
            _accountRepoMock.Setup(r => r.GetByIdAsync(accountId)).ReturnsAsync(account);
            _transactionRepoMock.Setup(r => r.AddAsync(It.IsAny<Transaction>())).Returns(Task.CompletedTask);
            _accountRepoMock.Setup(r => r.UpdateAsync(accountId, account)).ReturnsAsync(true);

            // Act
            var result = await _service.CreateAsync(dto);

            // Assert
            Assert.Equal(dto.Amount, result.Amount);
            Assert.Equal(dto.Type, result.Type);
            Assert.Equal(dto.Date, result.Date);
            _transactionRepoMock.Verify(r => r.AddAsync(It.IsAny<Transaction>()), Times.Once);
            _accountRepoMock.Verify(r => r.UpdateAsync(accountId, It.Is<Account>(a => a.Balance == 300)), Times.Once);
        }

        [Fact]
        public async Task CreateAsync_ShouldThrowException_WhenAccountNotFound()
        {
            // Arrange
            var dto = new CreateTransactionDto { AccountId = "invalid" };
            _accountRepoMock.Setup(r => r.GetByIdAsync(dto.AccountId)).ReturnsAsync((Account)null);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateAsync(dto));
            Assert.Contains("Account ID", ex.Message);
        }

        [Fact]
        public async Task DeleteAsync_ShouldReturnTrue_WhenTransactionDeleted()
        {
            // Arrange
            var id = "txn123";
            _transactionRepoMock.Setup(r => r.DeleteAsync(id)).ReturnsAsync(true);

            // Act
            var result = await _service.DeleteAsync(id);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnTransactionDtos()
        {
            // Arrange
            var transactions = new List<Transaction>
            {
                new Transaction { Id = "1", AccountId = "A", Date = DateTime.UtcNow, Type = "Deposit", Amount = 100 }
            };
            _transactionRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(transactions);

            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.Single(result);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnTransactionDto_WhenFound()
        {
            // Arrange
            var txn = new Transaction { Id = "txn1", AccountId = "acc1", Date = DateTime.UtcNow, Type = "Withdraw", Amount = 50 };
            _transactionRepoMock.Setup(r => r.GetByIdAsync("txn1")).ReturnsAsync(txn);

            // Act
            var result = await _service.GetByIdAsync("txn1");

            // Assert
            Assert.NotNull(result);
            Assert.Equal(txn.Id, result.Id);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnNull_WhenNotFound()
        {
            // Arrange
            _transactionRepoMock.Setup(r => r.GetByIdAsync("missing")).ReturnsAsync((Transaction)null);

            // Act
            var result = await _service.GetByIdAsync("missing");

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task UpdateAsync_ShouldUpdateTransaction()
        {
            // Arrange
            var id = "txn1";
            var dto = new UpdateTransactionDto { Date = DateTime.UtcNow, Type = "Withdraw", Amount = -100 };
            _transactionRepoMock.Setup(r => r.UpdateAsync(id, It.IsAny<Transaction>())).ReturnsAsync(true);

            // Act
            var result = await _service.UpdateAsync(id, dto);

            // Assert
            Assert.True(result);
        }
    }
}
