using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MPBusiness;
using MPDataAccess;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MP_Project.Controllers
{
    [Route("api/Buyers")]
    [ApiController]
    public class BuyersController : ControllerBase
    {
        [HttpGet("GetAllBuyers", Name = "GetAllBuyers")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<List<clsBuyerDTO>>>> GetAllBuyers()
        {
            var Buyers = await clsBuyer.GetAllBuyers();
            if (Buyers.Count > 0)
                return Ok(Buyers);
            else
                return NotFound("There Is No Buyer");
        }

        [HttpGet("GetBuyerByID/{ID}", Name = "GetBuyerByID")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<clsBuyerDTO>> GetBuyerByID(int ID)
        {
            var Buyer = await clsBuyer.Find(ID);
            if (Buyer == null)
                return NotFound("Buyer Not Found");

            return Ok(Buyer.BuyerDTO);
        }

        [HttpGet("GetBuyerByUserNameAndPassword/{UserName}/{Password}", Name = "GetBuyerByUserNameAndPassword")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<clsBuyerDTO>> GetBuyerByUserNameAndPassword(string UserName, string Password)
        {
            var Buyer = await clsBuyer.Find(UserName, Password);


            if (Buyer == null)
                return NotFound("Buyer Not Found");

            return Ok(Buyer.BuyerDTO);
        }

        [HttpPost("AddBuyer/{BuyerDTO}", Name = "AddBuyer")]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<clsBuyerDTO>> AddBuyer(clsBuyerDTO BuyerDTO)
        {
            var Buyer = new clsBuyer(BuyerDTO, clsBuyer.enMode.AddNew);
            if (await Buyer.Save())
                return Ok(Buyer);

            return StatusCode(500, "Error In Adding New Buyer");
        }

        [HttpPut("UpdateBuyerByID/{BuyerDTO}", Name = "UpdateBuyerByID")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<bool>> UpdateBuyerByID(clsBuyerDTO BuyerDTO)
        {
            var Buyer = new clsBuyer(BuyerDTO, clsBuyer.enMode.Update);
            if (await clsBuyer.Find(Buyer.BuyerID) == null)
                return NotFound("Buyer Not Found");

            if (await Buyer.Save())
                return Ok("Buyer Updated Successfully");

            return StatusCode(500, "Failed to Update the Buyer");
        }

        [HttpDelete("DeleteBuyerByID/{ID}", Name = "DeleteBuyerByID")]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<bool>> DeleteBuyerByID(int ID)
        {
            if (await clsBuyer.Find(ID) == null)
                return NotFound("Buyer Not Found");

            if (await clsBuyer.DeleteBuyer(ID))
                return Ok("Buyer Deleted Successfully");

            return StatusCode(500, "Failed to delete the Buyer");
        }
    }
}