using Cabins.API.Models.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Cabins.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CabinsController : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> CreateCabin([FromServices] ICabinServices cabinServices, [FromBody] int cabinNumber)
        {
            try
            {
                if(cabinNumber == 0)
                {
                    return BadRequest();
                }

                var res = await cabinServices.Add(cabinNumber);
                
                return Ok(res);
            }
            catch (Exception ex) 
            {
                return BadRequest(ex);
            }

        }
    }
}
