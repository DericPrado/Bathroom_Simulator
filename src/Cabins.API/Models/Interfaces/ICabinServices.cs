using Cabins.API.Models.Entities;

namespace Cabins.API.Models.Interfaces
{
    public interface ICabinServices
    {
        public Task<Cabin> GetCabinById(Guid id);
        public Task<bool> Add(int cabinNumber);
    }
}
