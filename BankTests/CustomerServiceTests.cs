using BankApi.DTOs;
using BankApi.Models;
using BankApi.Services;
using BankApiMongo.Repositories;
using Moq;

namespace BankApi.Tests.Services
{
    public class CustomerServiceTests
    {
        private readonly Mock<ICustomerRepository> _customerRepoMock;
        private readonly Mock<IAccountRepository> _accountRepoMock;
        private readonly Mock<ITransactionRepository> _transactionRepoMock;
        private readonly CustomerService _service;

        public CustomerServiceTests()
        {
            _customerRepoMock = new Mock<ICustomerRepository>();
            _accountRepoMock = new Mock<IAccountRepository>();
            _transactionRepoMock = new Mock<ITransactionRepository>();
            _service = new CustomerService(_customerRepoMock.Object, _accountRepoMock.Object, _transactionRepoMock.Object);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllCustomers()
        {
            var customers = new List<Customer> { new Customer { Id = "1", Name = "Alice" } };
            _customerRepoMock.Setup(x => x.GetAllAsync()).ReturnsAsync(customers);

            var result = await _service.GetAllAsync();

            Assert.Single(result);
            Assert.Equal("Alice", result.First().Name);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnCustomer_WhenExists()
        {
            var customer = new Customer { Id = "1", Name = "Bob" };
            _customerRepoMock.Setup(x => x.GetByIdAsync("1")).ReturnsAsync(customer);

            var result = await _service.GetByIdAsync("1");

            Assert.NotNull(result);
            Assert.Equal("Bob", result.Name);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnNull_WhenNotFound()
        {
            _customerRepoMock.Setup(x => x.GetByIdAsync("missing")).ReturnsAsync((Customer)null);

            var result = await _service.GetByIdAsync("missing");

            Assert.Null(result);
        }

        [Fact]
        public async Task CreateAsync_ShouldAddCustomer_WhenValid()
        {
            var dto = new CreateCustomerDto { Name = "Charlie", Email = "charlie@example.com", Address = "123 St" };

            _customerRepoMock.Setup(x => x.GetAllAsync()).ReturnsAsync(new List<Customer>());
            _customerRepoMock.Setup(x => x.AddAsync(It.IsAny<Customer>())).Returns(Task.CompletedTask);

            var result = await _service.CreateAsync(dto);

            Assert.Equal(dto.Email, result.Email);
        }

        [Fact]
        public async Task CreateAsync_ShouldThrow_WhenEmailInvalid()
        {
            var dto = new CreateCustomerDto { Name = "Charlie", Email = "invalid-email", Address = "123 St" };

            var ex = await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateAsync(dto));
            Assert.Contains("Invalid email", ex.Message);
        }

        [Fact]
        public async Task CreateAsync_ShouldThrow_WhenEmailAlreadyExists()
        {
            var dto = new CreateCustomerDto { Name = "Charlie", Email = "charlie@example.com", Address = "123 St" };
            var existing = new List<Customer> { new Customer { Email = "charlie@example.com" } };

            _customerRepoMock.Setup(x => x.GetAllAsync()).ReturnsAsync(existing);

            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.CreateAsync(dto));
            Assert.Contains("already in use", ex.Message);
        }

        [Fact]
        public async Task GetByIdWithListAsync_ShouldReturnCustomerWithAccounts()
        {
            var customerId = "1";
            var customer = new Customer { Id = customerId, Name = "Dana" };
            var accounts = new List<Account>
            {
                new Account { Id = "A1", CustomerId = customerId, AccountType = "Checking", Balance = 500 }
            };

            _customerRepoMock.Setup(x => x.GetByIdAsync(customerId)).ReturnsAsync(customer);
            _accountRepoMock.Setup(x => x.GetFilteredAsync("CustomerId", customerId)).ReturnsAsync(accounts);

            var result = await _service.GetByIdWithListAsync(customerId);

            Assert.NotNull(result);
            Assert.Single(result.Accounts);
        }

        [Fact]
        public async Task UpdateAsync_ShouldUpdate_WhenValid()
        {
            var id = "1";
            var dto = new UpdateCustomerDto { Name = "Eve", Email = "eve@example.com", Address = "123 Ave" };

            _customerRepoMock.Setup(x => x.UpdateAsync(id, It.IsAny<Customer>())).ReturnsAsync(true);

            var result = await _service.UpdateAsync(id, dto);

            Assert.True(result);
        }

        [Fact]
        public async Task UpdateAsync_ShouldThrow_WhenEmailInvalid()
        {
            var id = "1";
            var dto = new UpdateCustomerDto { Name = "Eve", Email = "bad-email", Address = "123 Ave" };

            var ex = await Assert.ThrowsAsync<ArgumentException>(() => _service.UpdateAsync(id, dto));
            Assert.Contains("Invalid email", ex.Message);
        }

        [Fact]
        public async Task DeleteAsync_ShouldDeleteCustomerAndCascade()
        {
            var customerId = "1";
            var customerDto = new CustomerWithAccountsDto
            {
                Id = customerId,
                Accounts = new List<AccountDto>
                {
                    new AccountDto { Id = "A1" },
                    new AccountDto { Id = "A2" }
                }
            };

            var transactionsA1 = new List<Transaction> {
                new Transaction { Id = "T1" }, new Transaction { Id = "T2" }
            };

            var transactionsA2 = new List<Transaction>();

            _customerRepoMock.Setup(x => x.GetByIdAsync(customerId)).ReturnsAsync(new Customer { Id = customerId });
            _accountRepoMock.Setup(x => x.GetFilteredAsync("CustomerId", customerId))
                .ReturnsAsync(new List<Account>
                {
                    new Account { Id = "A1" },
                    new Account { Id = "A2" }
                });

            _transactionRepoMock.Setup(x => x.GetFilteredAsync("AccountId", "A1"))
                .ReturnsAsync(transactionsA1);
            _transactionRepoMock.Setup(x => x.GetFilteredAsync("AccountId", "A2"))
                .ReturnsAsync(transactionsA2);

            _transactionRepoMock.Setup(x => x.DeleteManyAsync(It.IsAny<List<string>>())).ReturnsAsync(2L);
            _accountRepoMock.Setup(x => x.DeleteManyAsync(It.IsAny<List<string>>())).ReturnsAsync(2L);
            _customerRepoMock.Setup(x => x.DeleteAsync(customerId)).ReturnsAsync(true);

            var result = await _service.DeleteAsync(customerId);

            Assert.True(result);
            _transactionRepoMock.Verify(x => x.DeleteManyAsync(It.Is<List<string>>(ids => ids.Count == 2)), Times.Once);
            _accountRepoMock.Verify(x => x.DeleteManyAsync(It.IsAny<List<string>>()), Times.Once);
            _customerRepoMock.Verify(x => x.DeleteAsync(customerId), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ShouldReturnFalse_WhenCustomerNotFound()
        {
            _customerRepoMock.Setup(x => x.GetByIdAsync("missing")).ReturnsAsync((Customer)null);

            var result = await _service.DeleteAsync("missing");

            Assert.False(result);
        }
    }
}
