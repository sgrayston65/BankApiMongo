using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace BankApi.Models
{
    public class Account
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string CustomerId { get; set; }   // link to Customer
        public string AccountType { get; set; }  // e.g. "Checking", "Savings"
        public decimal Balance { get; set; }

        [BsonIgnoreIfNull]  // prevents storing empty lists
        public List<Transaction> Transactions { get; set; } = new List<Transaction>();

    }
}
