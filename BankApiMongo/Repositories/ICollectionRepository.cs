using BankApi.Models;

namespace BankApiMongo.Repositories
{
    public interface ICollectionRepository<T> where T : class
    {
        Task<List<T>> GetAllAsync();
        Task<List<T>> GetFilteredAsync(string fieldName, string value);
        Task<T?> GetByIdAsync(string id);
        Task AddAsync(T entity);
        Task<bool> UpdateAsync(string id, T entity);
        Task<bool> DeleteAsync(string id);
        Task<long> DeleteManyAsync(List<string> ids);
    }

    public interface ICustomerRepository : ICollectionRepository<Customer> { }
    public interface IAccountRepository : ICollectionRepository<Account> { }
    public interface ITransactionRepository : ICollectionRepository<Transaction> { }

}
