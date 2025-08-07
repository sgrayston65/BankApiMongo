namespace BankApi.DTOs
{
    public class CustomerDto
    {
        public string Id { get; set; }     // still exposed if needed
        public string Name { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
    }
}