using HR4Us.api.Models;

namespace HR4Us.api.Repos.CustomerRepo;

public interface ICustomerRepo
{
    Task<List<TblCustomer>> GetAllAsync();
    Task<TblCustomer?> GetByCodeAsync(string code);
    Task<TblCustomer> CreateAsync(TblCustomer customer);
    Task<TblCustomer> UpdateAsync(TblCustomer customer);
    Task<bool> DeleteAsync(string code);
}
