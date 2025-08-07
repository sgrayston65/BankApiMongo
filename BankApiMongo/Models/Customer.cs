using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace BankApi.Models
{
    public class Customer
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string Name { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }

        [BsonIgnoreIfNull]  // prevents storing empty lists
        public List<Account> Accounts { get; set; } = new List<Account>();
    }
}
