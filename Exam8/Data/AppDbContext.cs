using Exam8.Models;
using Microsoft.EntityFrameworkCore;

namespace Exam8.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext>options):base(options)
        {
            
        }
        public DbSet<Color> colors { get; set; }
    }
}
