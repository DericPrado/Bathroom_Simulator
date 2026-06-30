using Cabins.API.Models.Entities;

namespace Cabins.API.Models.Interfaces
{
    public interface ICabinRepository
    {
        public Task Add(Cabin cabin);
        public Task<Cabin> GetCabinById(Guid id);

    }
}
