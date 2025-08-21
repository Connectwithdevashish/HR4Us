using HR4Us.api.Dtos;
using HR4Us.api.ExceptionHandling;
using HR4Us.api.Mappings.Customer;
using HR4Us.api.Models;
using HR4Us.api.Repos.CustomerRepo;

namespace HR4Us.api.Services.CustomerServices;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepo _customerRepo;
    private readonly ILogger<CustomerService> _logger;

    public CustomerService(ILogger<CustomerService> logger,
        ICustomerRepo customerRepo)
    {
        _logger = logger;
        _customerRepo = customerRepo;
    }

    public async Task<CustomerTableDto> CreateAsync(CustomerTableDto customer)
    {
        if (customer == null || string.IsNullOrWhiteSpace(customer.Code)) {
            _logger.LogError("Customer object is null.");
            throw new BusinessExceptions("Customer object cannot be null or empty.");
        }

        TblCustomer tbl_Customer = customer.MappingToTblCustomer();
        var tblCust = await _customerRepo.CreateAsync(tbl_Customer);
        if (tblCust != null)
        {
            _logger.LogInformation("Customer with code {Code} created successfully.", tblCust.Code);
            var cust = tblCust.MappingToCustomerTable();
            return cust;
        }
        else
        {
            _logger.LogError("Failed to create customer with code {Code}", customer.Code);
            throw new BusinessExceptions("Failed to create customer.");
        }
    }

    public async Task<bool> DeleteAsync(string code)
    {
        bool IsSuccess = await _customerRepo.DeleteAsync(code);
        if (IsSuccess)
        {
            _logger.LogInformation("Customer with code {Code} deleted successfully.", code);
            return true;
        }
        else
        {
            _logger.LogWarning("Customer with code {Code} can't be deleted.", code);
            throw new BusinessExceptions("Customer not found or could not be deleted.");
        }
    }

    public async Task<List<CustomerTableDto>> GetAllAsync()
    {
        List<TblCustomer> tbl_Customer = await _customerRepo.GetAllAsync();
        if (tbl_Customer != null && tbl_Customer.Count > 0)
        {
            _logger.LogInformation("Retrieved {Count} customers successfully.", tbl_Customer.Count);
            List<CustomerTableDto> customers = tbl_Customer.MappingToListOfCustomerTable();
            return customers;
        }
        else
        {
            _logger.LogWarning("No customers found.");
            throw new BusinessExceptions("No customers found.");
        }
    }

    public async Task<CustomerTableDto> GetByCodeAsync(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            _logger.LogError("Customer code is null or empty.");
            throw new BusinessExceptions("Customer code cannot be null or empty.");
        }

        TblCustomer? tblCustomer = await _customerRepo.GetByCodeAsync(code);
        if (tblCustomer != null)
        {
            _logger.LogInformation("Customer with code {Code} retrieved successfully.", code);
            var customer = tblCustomer.MappingToCustomerTable();
            return customer;
        }
        else
        {
            _logger.LogWarning("Customer with code {Code} not found.", code);
            throw new BusinessExceptions("Customer not found.");
        }
    }

    public async Task<CustomerTableDto> UpdateAsync(CustomerTableDto customer)
    {
        if (customer == null || string.IsNullOrWhiteSpace(customer.Code))
        {
            _logger.LogError("Customer object is null or Code is empty.");
            throw new BusinessExceptions("Customer object cannot be null or Code cannot be empty.");
        }

        TblCustomer tbl_Customer = customer.MappingToTblCustomer();
        TblCustomer tblCustomer = await _customerRepo.UpdateAsync(tbl_Customer);
        if (tblCustomer != null)
        {
            _logger.LogInformation("Customer with code {Code} updated successfully.", tblCustomer.Code);
            var updatedCustomer = tblCustomer.MappingToCustomerTable();
            return updatedCustomer;
        }
        else
        {
            _logger.LogError("Failed to update customer with code {Code}", customer.Code);
            throw new BusinessExceptions("Failed to update customer.");
        }
    }
}
