namespace BankApi.DTOs
{
    public class CreateTransactionDto
    {
        public string AccountId { get; set; }
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
        public string Type { get; set; } // e.g. "Deposit", "Withdrawal"
    }
}
