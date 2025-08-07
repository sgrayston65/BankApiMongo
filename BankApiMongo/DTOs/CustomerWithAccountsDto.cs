using BankApi.Models;

namespace BankApi.DTOs
{
    public class CustomerWithAccountsDto
    {
        public string Id { get; set; }     // still exposed if needed
        public string Name { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public List<AccountDto> Accounts { get; set; } = new List<AccountDto>();
    }
}