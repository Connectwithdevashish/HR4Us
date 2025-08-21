using HR4Us.api.Dtos;

namespace HR4Us.api.Services.CustomerServices;

public interface ICustomerService
{
    Task<List<CustomerTableDto>> GetAllAsync();
    Task<CustomerTableDto> GetByCodeAsync(string code);
    Task<CustomerTableDto> CreateAsync(CustomerTableDto customer);
    Task<CustomerTableDto> UpdateAsync(CustomerTableDto customer);
    Task<bool> DeleteAsync(string code);
}
