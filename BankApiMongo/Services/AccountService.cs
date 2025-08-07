using BankApi.DTOs;
using BankApi.Models;
using BankApiMongo.Repositories;

namespace BankApi.Services
{
    public class AccountService : IAccountService
    {
        private readonly IAccountRepository _accountRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly ITransactionRepository _transactionRepository;

        public AccountService(IAccountRepository accountRepository, 
            ICustomerRepository customerRepository,
            ITransactionRepository transactionRepository)
        {
            _accountRepository = accountRepository;
            _customerRepository = customerRepository;
            _transactionRepository = transactionRepository;
        }

        public async Task<AccountDto> CreateAsync(CreateAccountDto dto)
        {
            if (await _customerRepository.GetByIdAsync(dto.CustomerId) == null)
            {
                throw new ArgumentException($"Customer ID {dto.CustomerId} not found.");
            }

            var account = new Account
            {
                CustomerId = dto.CustomerId,
                AccountType = dto.AccountType,
                Balance = dto.Balance,
            };

            await _accountRepository.AddAsync(account);

            return new AccountDto
            {
                Id = account.Id,
                CustomerId = dto.CustomerId,
                AccountType = dto.AccountType,
                Balance = dto.Balance,
            };
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var account = await GetByIdWithListAsync(id);
            if (account == null) { return false; }

            var transactionIds = account.Transactions?.Select(t => t.Id).ToList() ?? new List<string>();
            await _accountRepository.DeleteManyAsync(transactionIds);

            return await _accountRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<AccountDto>> GetAllAsync()
        {
            var accounts = await _accountRepository.GetAllAsync();
            return accounts.Select(c => new AccountDto
            {
                Id = c.Id,
                CustomerId = c.CustomerId,
                AccountType = c.AccountType,
                Balance = c.Balance,
            });
        }

        public async Task<AccountDto?> GetByIdAsync(string id)
        {
            var account = await _accountRepository.GetByIdAsync(id);
            if (account == null) { return null; }

            return new AccountDto
            {
                Id = account.Id,
                CustomerId = account.Id,
                AccountType = account.AccountType,
                Balance = account.Balance,
            };
        }

        public async Task<AccountWithTransactionsDto?> GetByIdWithListAsync(string id)
        {
            var account = await _accountRepository.GetByIdAsync(id);
            if (account == null) { return null; }

            var transactions = await _transactionRepository.GetFilteredAsync("AccountId", id);
            var transactionsDto = new List<TransactionDto>();
            foreach (var transaction in transactions)
            {
                var dto = new TransactionDto
                {
                    Id = transaction.Id,
                    AccountId = transaction.AccountId,
                    Date = transaction.Date,
                    Amount = transaction.Amount,
                    Type = transaction.Type
                };
                transactionsDto.Add(dto);
            }

            return new AccountWithTransactionsDto
            {
                Id = account.Id,
                CustomerId = account.Id,
                AccountType = account.AccountType,
                Balance = account.Balance,
                Transactions = transactionsDto
            };
        }

        public async Task<IEnumerable<AccountDto>> GetFilteredAsync(string fieldName, string value)
        {
            var accounts = await _accountRepository.GetFilteredAsync(fieldName, value);
            var accountDtos = new List<AccountDto>();
            if (accounts == null) { return accountDtos; }

            foreach (var account in accounts)
            {
                var dto = new AccountDto
                {
                    Id = account.Id,
                    CustomerId = account.Id,
                    AccountType = account.AccountType,
                    Balance = account.Balance,
                };
                accountDtos.Add(dto);
            }
            return accountDtos;
        }

        public async Task<bool> UpdateAsync(string id, UpdateAccountDto dto)
        {
            var account = new Account
            {
                Id = id,
                CustomerId = dto.CustomerId,
                AccountType = dto.AccountType,
                Balance = dto.Balance,
            };

            return await _accountRepository.UpdateAsync(id, account);
        }
    }
}
