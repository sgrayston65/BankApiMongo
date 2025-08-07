namespace BankApi.DTOs
{
    public class AccountDto
    {
        public string Id { get; set; }
        public string CustomerId { get; set; }   // link to Customer
        public string AccountType { get; set; }  // e.g. "Checking", "Savings"
        public decimal Balance { get; set; }
    }
}
