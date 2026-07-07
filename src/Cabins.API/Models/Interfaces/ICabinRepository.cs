using Cabins.API.Models.Entities;

namespace Cabins.API.Models.Interfaces
{
    public interface ICabinRepository
    {
        public Task<bool> Add(Cabin cabin);
        public Task<Cabin> GetCabinById(Guid id);
        public Task<List<Cabin>> GetAllCabinsFree();
        public Task UpdatePercentageToiletPaper(Guid id, int percentageToiletPaper);
        public Task UpdateCabinStatus(Guid id, int  status);
        public Task DeleteCabinById(Guid id);
        public Task Commit();

    }
}
