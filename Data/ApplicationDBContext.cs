using Microsoft.EntityFrameworkCore;
using OnlineProductCatelog.Models;

namespace OnlineProductCatelog.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<Admin> Admins { get; set; }
        public DbSet<Customer> Customers {get; set;}
        public DbSet<Product> Products { get; set; }
    }
}
