using EmployeeAdameroBCTECH.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeAdameroBCTECH.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions dbContextOptions) : base (dbContextOptions)
        {
            
        }

        public DbSet<Employee> Employees {  get; set; }
    }
}
