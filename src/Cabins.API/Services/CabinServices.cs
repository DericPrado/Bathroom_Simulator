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
            return await _repository.GetCabinById(id);
        }

        public async Task Add(int cabinNumber)
        {
            var cabin = new Cabin(cabinNumber);

            await _repository.Add(cabin);
        }
    }
}
