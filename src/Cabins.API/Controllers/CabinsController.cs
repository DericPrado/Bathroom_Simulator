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
                    return StatusCode(StatusCodes.Status400BadRequest, "Cabin number cannot be empty!");
                }
                else
                {
                    var res = await cabinServices.Add(cabinNumber);
                    if(res)
                    {
                        return StatusCode(StatusCodes.Status201Created, "The cabin has been registered!");
                    }
                    else
                    {
                        return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while registering the cabin.");
                    }

                }

            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }

        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetCabinById([FromServices] ICabinServices cabinServices, [FromRoute] Guid id)
        {
            try
            {
                if(id == Guid.Empty)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "Id cannot be empty!");
                }
                else
                {
                    var res = await cabinServices.GetCabinById(id);
                    if (res == null)
                        return StatusCode(StatusCodes.Status404NotFound, "No cabin found with the provided ID.");
                    else
                        return StatusCode(StatusCodes.Status200OK, res);

                }
            }
            catch (Exception ex) 
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }
    }
}
