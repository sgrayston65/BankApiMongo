using BankApi.DTOs;

namespace BankApi.Services
{
    public interface IGenericWithListService<TDto, TWithListDto, TCreateDto, TUpdateDto>
    {
        Task<IEnumerable<TDto>> GetAllAsync();
        Task<TDto?> GetByIdAsync(string id);
        Task<TWithListDto?> GetByIdWithListAsync(string id);
        Task<TDto> CreateAsync(TCreateDto dto);
        Task<bool> UpdateAsync(string id, TUpdateDto dto);
        Task<bool> DeleteAsync(string ids);

    }

    public interface ICustomerService : IGenericWithListService<CustomerDto, CustomerWithAccountsDto, CreateCustomerDto, UpdateCustomerDto> { }
    public interface IAccountService : IGenericWithListService<AccountDto, AccountWithTransactionsDto, CreateAccountDto, UpdateAccountDto> { }
}
