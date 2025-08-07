using BankApi.Models;
using BankApi.Data;

namespace BankApiMongo.Repositories
{
    public class CustomerRepository : MongoCollectionRepository<Customer>, ICustomerRepository
    {
        public CustomerRepository(IMongoDbContext context)
            : base(context, "Customers") { }
    }

    public class AccountRepository : MongoCollectionRepository<Account>, IAccountRepository
    {
        public AccountRepository(IMongoDbContext context)
            : base(context, "Accounts") { }
    }

    public class TransactionRepository : MongoCollectionRepository<Transaction>, ITransactionRepository
    {
        public TransactionRepository(IMongoDbContext context)
            : base(context, "Transactions") { }
    }
}
