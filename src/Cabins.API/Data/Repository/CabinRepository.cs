using Cabins.API.Models.Entities;
using Cabins.API.Models.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Cabins.API.Data.Repository
{
    public class CabinRepository : ICabinRepository
    {
        private readonly CabinDbContext _context;

        public CabinRepository(CabinDbContext context)
        { 
            _context = context;
        }

        public async Task<bool> Add(Cabin cabin)
        {
            await _context.AddAsync(cabin);
            return await _context.Cabins.AsNoTracking()
                .AnyAsync(c => c.Number.Equals(cabin.Number));
        }

        public async Task<Cabin> GetCabinById(Guid id)
        {
            return await _context.Cabins
                .AsNoTracking()
                .FirstAsync(cabin => cabin.Id.Equals(id));
        }

        public async Task Commit()
        {
            await _context.SaveChangesAsync();
        }
    }
}
