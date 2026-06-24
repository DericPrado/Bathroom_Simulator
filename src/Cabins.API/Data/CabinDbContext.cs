using Cabins.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Cabins.API.Data
{
    public class CabinDbContext : DbContext
    {
        public CabinDbContext(DbContextOptions<CabinDbContext> options) : base(options) { }
        public DbSet<Cabin> Cabins { get; set; }
    }
}
