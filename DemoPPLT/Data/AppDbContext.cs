using DemoPPLT.Models;
using Microsoft.EntityFrameworkCore;

namespace DemoPPLT.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<AccessLog> AccessLogs { get; set; }
    }
}
