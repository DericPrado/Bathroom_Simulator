using Cabins.API.Models.Entities;

namespace Cabins.API.Models.Interfaces
{
    public interface ICabinServices
    {
        public Task<Cabin> GetCabinById(Guid id);
        public Task<bool> Add(int cabinNumber);
        public Task<List<Cabin>> GetAllCabinsFree();
        public Task<bool> UpdatePercentageToiletPaper(Guid id, int percentageToiletPaper);
        public Task<bool> UpdateCabinStatus(Guid id, int status);
        public Task<bool> DeleteCabinById(Guid id);
    }
}
