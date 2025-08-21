using HR4Us.api.ExceptionHandling;
using HR4Us.api.Models;
using Microsoft.EntityFrameworkCore;

namespace HR4Us.api.Repos.CustomerRepo;

public class CustomerRepo : ICustomerRepo
{
    private readonly CustomerDbContext _db;
    private readonly ILogger<CustomerRepo> _logger;
    public CustomerRepo(CustomerDbContext db,
        ILogger<CustomerRepo> logger)
    {
        _logger = logger;
        _db = db;
    }

    public async Task<TblCustomer> CreateAsync(TblCustomer customer)
    {
        try
        {
            await _db.tblCustomers.AddAsync(customer);
            await _db.SaveChangesAsync();

            _logger.LogInformation("Customer with code {Code} created successfully.", customer.Code);

            return customer;
        }
        catch (DbUpdateException dbex)
        {
            _logger.LogError(dbex, "Database create operation failed for Customer with code {Code}", customer.Code);
            throw new DataAccessExceptions("Failed to create customer in the database.", dbex);
        }
    }

    public async Task<bool> DeleteAsync(string code)
    {
        try
        {
            TblCustomer? tbl_Customer = await _db.tblCustomers
            .FirstOrDefaultAsync(x => x.Code == code);

            if(tbl_Customer == null)
            {
                _logger.LogError("Customer with code {Code} not found for deletion.", code);
                return false;
            }

            _db.tblCustomers.Remove(tbl_Customer);
            await _db.SaveChangesAsync();

            _logger.LogInformation("Customer with code {Code} and Name {name} deleted successfully", code, tbl_Customer.Name);

            return true;
        }
        catch(DbUpdateException dbex)
        {
            _logger.LogError(dbex, "Database delete operation failed for Customer with code {Code}", code);
            throw new DataAccessExceptions("Failed to delete customer from the database.", dbex);
        }
    }

    public async Task<List<TblCustomer>> GetAllAsync()
    {
        try
        {
            _logger.LogInformation("Retrieving all customers from the database.");
            return await _db.tblCustomers.AsNoTracking().ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while retrieving all customers.");
            throw new DataAccessExceptions("Failed to retrieve customers from the database.", ex);
        }
    }

    public async Task<TblCustomer?> GetByCodeAsync(string code)
    {
        try
        {    
            _logger.LogInformation("Retrieving customer with code {Code} from the database.", code);
            return await _db.tblCustomers
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Code == code);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while retrieving customer with code {Code}.", code);
            throw new DataAccessExceptions("Failed to retrieve customer from the database.", ex);
        }
    }

    public async Task<TblCustomer> UpdateAsync(TblCustomer customer)
    {
        try
        {
            _db.tblCustomers.Update(customer);
            await _db.SaveChangesAsync();

            _logger.LogInformation("Customer with code {Code} updated successfully.", customer.Code);

            return customer;
        }
        catch(DbUpdateConcurrencyException dbex)
        {
            _logger.LogError(dbex, "Concurrency error while updating customer with code {Code}.", customer.Code);
            throw new DataAccessExceptions("Concurrency error occurred while updating the customer. Please try again.", 
                dbex);
        }
        catch (DbUpdateException dbex)
        {
            _logger.LogError(dbex, "Database update operation failed for Customer with code {Code}", customer.Code);
            throw new DataAccessExceptions("Failed to update customer in the database.", dbex);
        }
    }
}
