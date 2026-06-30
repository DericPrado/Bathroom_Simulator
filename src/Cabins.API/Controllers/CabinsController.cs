using Microsoft.AspNetCore.Mvc;

namespace Cabins.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CabinsController : ControllerBase
    {
        [HttpPost]
        public Task<IActionResult> CreateCabin([FromBody] int cabinNumber)
        {
            try
            {
                if(cabinNumber == null || cabinNumber == 0)
                {
                    return BadRequest();
                }

                return Ok(res);
            }
            catch (Exception ex) 
            {
                return BadRequest(ex);
            }

        }
    }
}
