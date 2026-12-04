using Microsoft.EntityFrameworkCore;
using TestCaseBugTracker.Models;

namespace TestCaseBugTracker.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<TestCase> TestCases { get; set; }
    }
}