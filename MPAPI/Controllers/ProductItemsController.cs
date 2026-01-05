using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MPBusiness;
using MPDataAccess;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MP_Project.Controllers
{
    [Route("api/ProductItems")]
    [ApiController]
    public class ProductItemsController : ControllerBase
    {


        //GetAllProductItemsByOrderID

        [HttpGet("GetAllProductItems", Name = "GetAllProductItems")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<List<clsProductItemDTO>>>> GetAllProductItems()
        {
            var ProductItems = await clsProductItem.GetAllProductItems();
            if (ProductItems.Count > 0)
                return Ok(ProductItems);
            else
                return NotFound("There Is No Product Item");
        }

        [HttpGet("GetAllProductItemsByOrderID/{OrderID}", Name = "GetAllProductItemsByOrderID")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<List<clsProductItemDTO>>>> GetAllProductItemsByOrderID(int OrderID)
        {
            var ProductItems = await clsProductItem.GetAllProductItemsByOrderID(OrderID);
            if (ProductItems.Count > 0)
                return Ok(ProductItems);
            else
                return NotFound("There Is No Product Item");
        }

        [HttpGet("GetProductItemByID/{ID}", Name = "GetProductItemByID")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<clsProductItemDTO>> GetProductItemByID(int ID)
        {
            var ProductItem = await clsProductItem.Find(ID);
            if (ProductItem == null)
                return NotFound("Product Item Not Found");

            return Ok(await ProductItem.ProductItemDTO());
        }

        [HttpPost("AddProductItem/{ProductItemDTO}", Name = "AddProductItem")]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<clsProductItemDTO>> AddProductItem(clsProductItemDTO ProductItemDTO)
        {
            if(ProductItemDTO.Quantity <= 0)
            {
                return BadRequest("Quantity Should Not By Zero");
            }

            var ProductItem = new clsProductItem(ProductItemDTO, clsProductItem.enMode.AddNew);
            if (await ProductItem.Save())
                return Ok(ProductItem);

            return StatusCode(500, "Error In Adding New Product Item");
        }

        [HttpPut("UpdateProductItemByID/{ProductItemDTO}", Name = "UpdateProductItemByID")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<bool>> UpdateProductItemByID(clsProductItemDTO ProductItemDTO)
        {



            var ProductItem = new clsProductItem(ProductItemDTO, clsProductItem.enMode.Update);
            if (await clsProductItem.Find(ProductItem.ProductItemID) == null)
                return NotFound("Product Item Not Found");

            if (ProductItemDTO.Quantity <= 0)
            {
                return await DeleteProductItemByID(ProductItemDTO.ProductItemID);
            }

            if (await ProductItem.Save())
                return Ok("Product Item Updated Successfully");

            return StatusCode(500, "Failed to Update the Product Item");
        }

        [HttpDelete("DeleteProductItemByID/{ID}", Name = "DeleteProductItemByID")]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<bool>> DeleteProductItemByID(int ID)
        {
            if (await clsProductItem.Find(ID) == null)
                return NotFound("Product Item Not Found");

            if (await clsProductItem.DeleteProductItem(ID))
                return Ok("Product Item Deleted Successfully");

            return StatusCode(500, "Failed to delete the Product Item");
        }
    }
}