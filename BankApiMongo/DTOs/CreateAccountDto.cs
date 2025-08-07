namespace BankApi.DTOs
{
    public class CreateAccountDto
    {
        public string CustomerId { get; set; }   // link to Customer
        public string AccountType { get; set; }  // e.g. "Checking", "Savings"
        public decimal Balance { get; set; }
    }
}
