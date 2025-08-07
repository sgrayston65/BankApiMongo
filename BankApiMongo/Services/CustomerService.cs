using System.Text.RegularExpressions;
using BankApi.DTOs;
using BankApi.Models;
using BankApiMongo.Repositories;

namespace BankApi.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IAccountRepository _accountRepository;
        private readonly ITransactionRepository _transactionRepository;

        public CustomerService(ICustomerRepository repository, 
            IAccountRepository accountRepository, ITransactionRepository transactionRepository)
        {
            _customerRepository = repository;
            _accountRepository = accountRepository;
            _transactionRepository = transactionRepository;
        }

        public async Task<IEnumerable<CustomerDto>> GetAllAsync()
        {
            var customers = await _customerRepository.GetAllAsync();
            return customers.Select(c => new CustomerDto
            {
                Id = c.Id,
                Name = c.Name,
                Email = c.Email,
                Address = c.Address
            });
        }

        public async Task<CustomerDto?> GetByIdAsync(string id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);
            if (customer == null) return null;

            return new CustomerDto
            {
                Id = customer.Id,
                Name = customer.Name,
                Email = customer.Email,
                Address = customer.Address
            };
        }

        public async Task<CustomerWithAccountsDto?> GetByIdWithListAsync(string id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);
            if (customer == null) return null;

            var accounts = await _accountRepository.GetFilteredAsync("CustomerId", customer.Id);

            var accountDtoList = new List<AccountDto>();

            foreach (var account in accounts)
            {
                var dto = new AccountDto
                {
                    Id = account.Id,
                    CustomerId = account.Id,
                    AccountType = account.AccountType,
                    Balance = account.Balance,
                };
                accountDtoList.Add(dto);
            }

            return new CustomerWithAccountsDto
            {
                Id = customer.Id,
                Address = customer.Address,
                Name = customer.Name,
                Email = customer.Email,
                Accounts = accountDtoList,
            };
        }

        public async Task<CustomerDto> CreateAsync(CreateCustomerDto dto)
        {
            // Email validation rule
            if (!IsValidEmail(dto.Email))
                throw new ArgumentException("Invalid email address format.");

            // Check for duplicate email
            var existing = await _customerRepository.GetAllAsync();
            if (existing.Any(c => c.Email.Equals(dto.Email, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Email address already in use.");

            var customer = new Customer
            {
                Name = dto.Name,
                Email = dto.Email,
                Address = dto.Address
            };

            await _customerRepository.AddAsync(customer);

            return new CustomerDto
            {
                Id = customer.Id,
                Name = customer.Name,
                Email = customer.Email,
                Address = customer.Address
            };
        }

        public async Task<bool> UpdateAsync(string id, UpdateCustomerDto dto)
        {
            if (!IsValidEmail(dto.Email))
                throw new ArgumentException("Invalid email address format.");

            var customer = new Customer
            {
                Id = id,
                Name = dto.Name,
                Email = dto.Email,
                Address = dto.Address
            };

            return await _customerRepository.UpdateAsync(id, customer);
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var customer = await GetByIdWithListAsync(id);
            if (customer == null) { return false; }

            // delete transactions
            foreach (var account in customer.Accounts)
            {
                var transactions = await _transactionRepository.GetFilteredAsync("AccountId", account.Id);
                var transactionIds = transactions?.Select(t => t.Id).ToList() ?? new List<string>();
                if (transactionIds.Any())
                {
                    await _transactionRepository.DeleteManyAsync(transactionIds);
                }
            }

            // delete accounts
            var accountIds = customer.Accounts?.Select(a => a.Id).ToList() ?? new List<string>();
            if (accountIds.Any())
            {
                await _accountRepository.DeleteManyAsync(accountIds);
            }

            // delete customer
            return await _customerRepository.DeleteAsync(id);
        }

        // Simple regex email validation
        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;

            // Basic regex for email format
            return Regex.IsMatch(email,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
                RegexOptions.IgnoreCase);
        }
    }
}
