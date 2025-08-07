using BankApi.Data;
using MongoDB.Driver;

namespace BankApiMongo.Repositories
{
    public class MongoCollectionRepository<T> : ICollectionRepository<T> where T : class
    {
        private readonly IMongoCollection<T> _collection;

        public MongoCollectionRepository(IMongoDbContext context, string collectionName)
        {
            _collection = context.Database.GetCollection<T>(collectionName);
        }

        public async Task<List<T>> GetAllAsync()
        {
            return await _collection.Find(_ => true).ToListAsync();
        }

        public async Task<List<T>> GetFilteredAsync(string fieldName, string value)
        {
            var filter = Builders<T>.Filter.Eq(fieldName, value);
            return await _collection.Find(filter).ToListAsync();
        }

        public async Task<T?> GetByIdAsync(string id)
        {
            var filter = Builders<T>.Filter.Eq("Id", id);
            return await _collection.Find(filter).FirstOrDefaultAsync();
        }

        public async Task AddAsync(T entity)
        {
            await _collection.InsertOneAsync(entity);
        }

        public async Task<bool> UpdateAsync(string id, T entity)
        {
            var filter = Builders<T>.Filter.Eq("Id", id);
            var result = await _collection.ReplaceOneAsync(filter, entity);
            return result.MatchedCount > 0;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var filter = Builders<T>.Filter.Eq("Id", id);
            var result = await _collection.DeleteOneAsync(filter);
            return result.DeletedCount > 0;
        }

        public async Task<long> DeleteManyAsync(List<string> ids)
        {
            var filter = Builders<T>.Filter.In("Id", ids);
            var result = await _collection.DeleteManyAsync(filter);
            return result.DeletedCount; // returns how many documents were deleted
        }

    }
}
