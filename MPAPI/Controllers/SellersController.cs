using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MPBusiness;
using MPDataAccess;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MP_Project.Controllers
{
    [Route("api/Sellers")]
    [ApiController]
    public class SellersController : ControllerBase
    {
        [HttpGet("GetAllSellers", Name = "GetAllSellers")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<List<clsSellerDTO>>>> GetAllSellers()
        {
            var Sellers = await clsSeller.GetAllSellers();
            if (Sellers.Count > 0)
                return Ok(Sellers);
            else
                return NotFound("There Is No Seller");
        }

        [HttpGet("GetSellerByID/{ID}", Name = "GetSellerByID")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<clsSellerDTO>> GetSellerByID(int ID)
        {
            var Seller = await clsSeller.Find(ID);
            if (Seller == null)
                return NotFound("Seller Not Found");

            return Ok(Seller.SellerDTO);
        }


        [HttpGet("GetSellerByUserNameAndPassword/{UserName}/{Password}", Name = "GetSellerByUserNameAndPassword")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<clsSellerDTO>> GetSellerByUserNameAndPassword(string UserName, string Password)
        {
            var Seller = await clsSeller.Find(UserName, Password);
            if (Seller == null)
                return NotFound("Seller Not Found");

            return Ok(Seller.SellerDTO);
        }


        [HttpPost("AddSeller/{SellerDTO}", Name = "AddSeller")]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<clsSellerDTO>> AddSeller(clsSellerDTO SellerDTO)
        {
            var Seller = new clsSeller(SellerDTO, clsSeller.enMode.AddNew);
            if (await Seller.Save())
                return Ok(Seller);

            return StatusCode(500, "Error In Adding New Seller");
        }

        [HttpPut("UpdateSellerByID/{SellerDTO}", Name = "UpdateSellerByID")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<bool>> UpdateSellerByID(clsSellerDTO SellerDTO)
        {
            var Seller = new clsSeller(SellerDTO, clsSeller.enMode.Update);
            if (await clsSeller.Find(Seller.SellerID) == null)
                return NotFound("Seller Not Found");

            if (await Seller.Save())
                return Ok("Seller Updated Successfully");

            return StatusCode(500, "Failed to Update the Seller");
        }

        [HttpDelete("DeleteSellerByID/{ID}", Name = "DeleteSellerByID")]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<bool>> DeleteSellerByID(int ID)
        {
            if (await clsSeller.Find(ID) == null)
                return NotFound("Seller Not Found");

            if (await clsSeller.DeleteSeller(ID))
                return Ok("Seller Deleted Successfully");

            return StatusCode(500, "Failed to delete the Seller");
        }
    }
}