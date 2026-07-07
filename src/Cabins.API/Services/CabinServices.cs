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

        public async Task<List<Cabin>> GetAllCabinsFree()
        {
            return await _repository.GetAllCabinsFree();
        }

        public async Task<bool> Add(int cabinNumber)
        {
            var cabin = new Cabin(cabinNumber);

            var res = await _repository.Add(cabin);
            await _repository.Commit();

            return res;
        }

        public async Task<bool> UpdatePercentageToiletPaper(Guid id, int percentageToiletPaper)
        {
            try
            {
                await _repository.UpdatePercentageToiletPaper(id, percentageToiletPaper);
                return true;
            }
            catch (Exception ex) 
            {
                return false;
            }
        }

        public async Task<bool> UpdateCabinStatus(Guid id, int status)
        {
            try
            {
                await _repository.UpdateCabinStatus(id, status);

                return true;
            }
            catch (Exception ex) 
            {
                return false;
            }
        }

        public async Task<bool> DeleteCabinById(Guid id)
        {
            try
            {
                await _repository.DeleteCabinById(id);

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}
