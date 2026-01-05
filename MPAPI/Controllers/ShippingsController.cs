using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MPBusiness;
using MPDataAccess;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MP_Project.Controllers
{
    [Route("api/Shippings")]
    [ApiController]
    public class ShippingsController : ControllerBase
    {
        [HttpGet("GetAllShippings", Name = "GetAllShippings")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<List<clsShippingDTO>>>> GetAllShippings()
        {
            var Shippings = await clsShipping.GetAllShippings();
            if (Shippings.Count > 0)
                return Ok(Shippings);
            else
                return NotFound("There Is No Shipping");
        }

        [HttpGet("GetShippingByID/{ID}", Name = "GetShippingByID")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<clsShippingDTO>> GetShippingByID(int ID)
        {
            var Shipping = await clsShipping.Find(ID);
            if (Shipping == null)
                return NotFound("Shipping Not Found");

            return Ok(Shipping.ShippingDTO);
        }

        [HttpPost("AddShipping/{ShippingDTO}", Name = "AddShipping")]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<clsShippingDTO>> AddShipping(clsShippingDTO ShippingDTO)
        {
            var Shipping = new clsShipping(ShippingDTO, clsShipping.enMode.AddNew);
            if (await Shipping.Save())
                return Ok(Shipping);

            return StatusCode(500, "Error In Adding New Shipping");
        }

        [HttpPut("UpdateShippingByID/{ShippingDTO}", Name = "UpdateShippingByID")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<bool>> UpdateShippingByID(clsShippingDTO ShippingDTO)
        {
            var Shipping = new clsShipping(ShippingDTO, clsShipping.enMode.Update);
            if (await clsShipping.Find(Shipping.ShippingID) == null)
                return NotFound("Shipping Not Found");

            if (await Shipping.Save())
                return Ok("Shipping Updated Successfully");

            return StatusCode(500, "Failed to Update the Shipping");
        }

        [HttpDelete("DeleteShippingByID/{ID}", Name = "DeleteShippingByID")]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<bool>> DeleteShippingByID(int ID)
        {
            if (await clsShipping.Find(ID) == null)
                return NotFound("Shipping Not Found");

            if (await clsShipping.DeleteShipping(ID))
                return Ok("Shipping Deleted Successfully");

            return StatusCode(500, "Failed to delete the Shipping");
        }
    }
}