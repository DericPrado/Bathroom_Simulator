using Cabins.API.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Cabins.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CabinsController : ControllerBase
    {
        private readonly CabinDbContext _cabinDbContext;

        public CabinsController(CabinDbContext cabinDbContext)
        {
            _cabinDbContext = cabinDbContext;
        }

        [HttpPost]
        public IActionResult<CreatedCabin> CreateCabin([FromBody] RequestCreateCabin cabin)
        {
            try
            {
                var res = _cabinDbContext.Create(cabin);

                return Ok(res);
            }
            catch (Exception ex) 
            {
                return BadRequest(ex);
            }

        }
    }
}
