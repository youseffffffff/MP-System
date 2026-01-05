using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MPBusiness;
using MPDataAccess;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MP_Project.Controllers
{
    [Route("api/Products")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        [HttpGet("GetAllProducts", Name = "GetAllProducts")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<List<clsProductDTO>>>> GetAllProducts()
        {
            var Products = await clsProduct.GetAllProducts();
            if (Products.Count > 0)
                return Ok(Products);
            else
                return NotFound("There Is No Product");
        }


        [HttpGet("GetAllProductsOfSeller/{SellerID}", Name = "GetAllProductsOfSeller")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<List<clsProductDTO>>>> GetAllProductsOfSeller(int SellerID)
        {
            var Products = await clsProduct.GetAllProductsOfSeller(SellerID);
            if (Products.Count > 0)
                return Ok(Products);
            else
                return NotFound("There Is No Product");

        }

        [HttpGet("GetProductByID/{ID}", Name = "GetProductByID")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<clsProductDTO>> GetProductByID(int ID)
        {
            var Product = await clsProduct.Find(ID);
            if (Product == null)
                return NotFound("Product Not Found");

            return Ok(Product.ProductDTO);
        }

        [HttpPost("AddProduct/{ProductDTO}", Name = "AddProduct")]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<clsProductDTO>> AddProduct(clsProductDTO ProductDTO)
        {
            var Product = new clsProduct(ProductDTO, clsProduct.enMode.AddNew);
            if (await Product.Save())
                return Ok(Product);

            return StatusCode(500, "Error In Adding New Product");
        }

        [HttpPut("UpdateProductByID/{ProductDTO}", Name = "UpdateProductByID")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<bool>> UpdateProductByID(clsProductDTO ProductDTO)
        {
            var Product = new clsProduct(ProductDTO, clsProduct.enMode.Update);
            if (await clsProduct.Find(Product.ProductID) == null)
                return NotFound("Product Not Found");

            if (await Product.Save())
                return Ok("Product Updated Successfully");

            return StatusCode(500, "Failed to Update the Product");
        }

        [HttpDelete("DeleteProductByID/{ID}", Name = "DeleteProductByID")]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<bool>> DeleteProductByID(int ID)
        {
            if (await clsProduct.Find(ID) == null)
                return NotFound("Product Not Found");

            if (!await clsProduct.DeleteProduct(ID))
                return StatusCode(500, "Failed to delete the Product");

            if (!await clsImage.DeleteAllImagesForProduct(ID))
                return StatusCode(500, "Failed to delete the Product");


            return Ok("Product Deleted Successfully");

        }
    }
}