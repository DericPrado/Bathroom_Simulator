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
            return await _context.Cabins
                .AnyAsync(c => c.Number.Equals(cabin.Number));
        }

        public async Task<Cabin> GetCabinById(Guid id)
        {
            return await _context.Cabins
                .AsNoTracking()
                .FirstAsync(cabin => cabin.Id.Equals(id));
        }

        public async Task<List<Cabin>> GetAllCabinsFree()
        {
            return await _context.Cabins
                .AsNoTracking()
                .Where(cabin => cabin.Status.Equals(CabinStatus.Free)).ToListAsync();
        }

        public async Task UpdatePercentageToiletPaper(Guid id, int percentageToiletPaper)
        {
            var cabin = await GetCabinById(id);

            cabin.PercentageToiletPaper = percentageToiletPaper;
            _context.Cabins.Update(cabin);
        }

        public async Task UpdateCabinStatus(Guid id, int status)
        {
            var cabin = await GetCabinById(id);

            cabin.Status = (CabinStatus)status;
            _context.Cabins.Update(cabin);
        }

        public async Task DeleteCabinById(Guid id)
        {
            var cabin = await GetCabinById(id);

            cabin.Status = CabinStatus.Inoperative;
            _context.Cabins.Update(cabin);
        }

        public async Task Commit()
        {
            await _context.SaveChangesAsync();
        }
    }
}
