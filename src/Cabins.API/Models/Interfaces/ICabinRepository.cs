using Cabins.API.Models.Entities;

namespace Cabins.API.Models.Interfaces
{
    public interface ICabinRepository
    {
        public Task<bool> Add(Cabin cabin);
        public Task<Cabin> GetCabinById(Guid id);
        public Task Commit();

    }
}
