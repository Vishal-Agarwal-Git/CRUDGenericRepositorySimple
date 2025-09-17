using CRUDGenericRepositorySimple.Models;
using Microsoft.EntityFrameworkCore;

namespace CRUDGenericRepositorySimple.Data
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options)
        {
        }
        public DbSet<tblEmployee> Employees { get; set; }
    }
}
