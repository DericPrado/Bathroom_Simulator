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

        public async Task Add(Cabin cabin)
        {
            await _context.AddAsync(cabin);
        }

        public async Task<Cabin> GetCabinById(Guid id)
        {
            return await _context.Cabins
                .AsNoTracking()
                .FirstAsync(cabin => cabin.Id.Equals(id));
        }
    }
}
