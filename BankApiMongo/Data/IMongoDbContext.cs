using MongoDB.Driver;

namespace BankApi.Data
{
    public interface IMongoDbContext
    {
        IMongoDatabase Database { get; }
    }
}
