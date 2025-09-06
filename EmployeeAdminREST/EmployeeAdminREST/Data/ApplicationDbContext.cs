using EmployeeAdminREST.Models.Enitites;
using Microsoft.EntityFrameworkCore;

namespace EmployeeAdminREST.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        { 
        }

        public DbSet <Employee> Employees { get; set; }
    }
}
