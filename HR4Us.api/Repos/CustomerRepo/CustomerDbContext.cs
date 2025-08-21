using HR4Us.api.Models;
using Microsoft.EntityFrameworkCore;

namespace HR4Us.api.Repos.CustomerRepo;

public class CustomerDbContext : DbContext
{
    public CustomerDbContext(DbContextOptions<CustomerDbContext> options) : base(options) { }

    public DbSet<TblCustomer> tblCustomers { get; set; }
}
