using Cabins.API.Models.Entities;
using Cabins.API.Models.Interfaces;

namespace Cabins.API.Services
{
    public class CabinServices : ICabinServices
    {
        private readonly ICabinRepository _repository;

        public CabinServices(ICabinRepository repository)
        {
            _repository = repository;
        }

        public async Task<Cabin> GetCabinById(Guid id)
        {
            var res = await _repository.GetCabinById(id);
            await _repository.Commit();

            return res;
        }

        public async Task<bool> Add(int cabinNumber)
        {
            var cabin = new Cabin(cabinNumber);

            var res = await _repository.Add(cabin);
            await _repository.Commit();

            return res;
        }
    }
}
