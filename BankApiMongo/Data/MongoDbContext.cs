using MongoDB.Driver;

namespace BankApi.Data
{
    public class MongoDbContext : IMongoDbContext
    {
        public IMongoDatabase Database { get; }

        public MongoDbContext(IConfiguration config)
        {
            var client = new MongoClient(config["MongoDB:ConnectionString"]);
            Database = client.GetDatabase(config["MongoDB:DatabaseName"]);
        }
    }
}
