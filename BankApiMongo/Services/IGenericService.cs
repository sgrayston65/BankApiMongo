using BankApi.DTOs;

namespace BankApi.Services
{
    public interface IGenericService<TDto, TCreateDto, TUpdateDto>
    {
        Task<IEnumerable<TDto>> GetAllAsync();
        Task<IEnumerable<TDto>> GetFilteredAsync(string fieldName, string value);
        Task<TDto?> GetByIdAsync(string id);
        Task<TDto> CreateAsync(TCreateDto dto);
        Task<bool> UpdateAsync(string id, TUpdateDto dto);
        Task<bool> DeleteAsync(string id);
    }

    public interface ITransactionService : IGenericService<TransactionDto, CreateTransactionDto, UpdateTransactionDto> { }
}
