using BankApi.Data;
using BankApi.DTOs;
using BankApi.Models;
using BankApiMongo.Repositories;

namespace BankApi.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly ITransactionRepository _transactionRepository;
        private readonly IAccountRepository _accountRepository;

        public TransactionService(ITransactionRepository transactionRepository, IAccountRepository accountRepository)
        {
            _transactionRepository = transactionRepository;
            _accountRepository = accountRepository;
        }

        public async Task<TransactionDto> CreateAsync(CreateTransactionDto dto)
        {
            var account = await _accountRepository.GetByIdAsync(dto.AccountId);
            if (account == null)
            {
                throw new ArgumentException($"Account ID {dto.AccountId} not found.");
            }

            var transaction = new Transaction
            {
                AccountId = dto.AccountId,
                Date = dto.Date,
                Type = dto.Type,
                Amount = dto.Amount,
            };

            await _transactionRepository.AddAsync(transaction);

            account.Balance += transaction.Amount;
            await _accountRepository.UpdateAsync(account.Id, account);

            return new TransactionDto
            {
                Id = transaction.Id,
                Date = transaction.Date,
                Type = transaction.Type,
                Amount = transaction.Amount,
            };
        }

        public async Task<bool> DeleteAsync(string id)
        {
            return await _transactionRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<TransactionDto>> GetAllAsync()
        {
            var transactions = await _transactionRepository.GetAllAsync();
            return transactions.Select(c => new TransactionDto
            {
                Id = c.Id,
                AccountId = c.AccountId,
                Date = c.Date,
                Type = c.Type,
                Amount = c.Amount,
            });
        }

        public async Task<TransactionDto?> GetByIdAsync(string id)
        {
            var transaction = await _transactionRepository.GetByIdAsync(id);
            if (transaction == null) { return null; }

            return new TransactionDto
            {
                Id = transaction.Id,
                AccountId = transaction.AccountId,
                Date = transaction.Date,
                Type = transaction.Type,
                Amount = transaction.Amount,
            };
        }

        public Task<IEnumerable<TransactionDto>> GetFilteredAsync(string fieldName, string value)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> UpdateAsync(string id, UpdateTransactionDto dto)
        {
            var transaction = new Transaction
            {
                Id = id,
                Date = dto.Date,
                Type = dto.Type,
                Amount = dto.Amount,
            };

            return await _transactionRepository.UpdateAsync(id, transaction);
        }

    }
}
