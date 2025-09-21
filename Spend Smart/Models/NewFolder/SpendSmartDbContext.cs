using Microsoft.EntityFrameworkCore;

namespace Spend_Smart.Models.NewFolder
{
    public class SpendSmartDbContext: DbContext
    {
        public DbSet<Expense> Expenses { get; set; }

        public SpendSmartDbContext(DbContextOptions<SpendSmartDbContext> options): base(options)
        {
            
        }
    }
}
