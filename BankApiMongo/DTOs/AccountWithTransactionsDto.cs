namespace BankApi.DTOs
{
    public class AccountWithTransactionsDto
    {
        public string Id { get; set; }
        public string CustomerId { get; set; }   // link to Customer
        public string AccountType { get; set; }  // e.g. "Checking", "Savings"
        public decimal Balance { get; set; }

        public List<TransactionDto> Transactions { get; set; } = new List<TransactionDto>();
    }
}
