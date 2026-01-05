using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MPBusiness;
using MPDataAccess;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MP_Project.Controllers
{
    [Route("api/ProductCategories")]
    [ApiController]
    public class ProductCategoriesController : ControllerBase
    {
        [HttpGet("GetAllProductCategories", Name = "GetAllProductCategories")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<List<clsProductCategoryDTO>>>> GetAllProductCategories()
        {
            var Categories = await clsProductCategory.GetAllProductCategories();
            if (Categories.Count > 0)
                return Ok(Categories);
            else
                return NotFound("There Is No Product Category");
        }

        [HttpGet("GetProductCategoryByID/{ID}", Name = "GetProductCategoryByID")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<clsProductCategoryDTO>> GetProductCategoryByID(int ID)
        {
            var Category = await clsProductCategory.Find(ID);
            if (Category == null)
                return NotFound("Product Category Not Found");

            return Ok(Category.ProductCategoryDTO);
        }

        [HttpPost("AddProductCategory/{CategoryDTO}", Name = "AddProductCategory")]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<clsProductCategoryDTO>> AddProductCategory(clsProductCategoryDTO CategoryDTO)
        {
            var Category = new clsProductCategory(CategoryDTO, clsProductCategory.enMode.AddNew);
            if (await Category.Save())
                return Ok(Category);

            return StatusCode(500, "Error In Adding New Product Category");
        }

        [HttpPut("UpdateProductCategoryByID/{CategoryDTO}", Name = "UpdateProductCategoryByID")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<bool>> UpdateProductCategoryByID(clsProductCategoryDTO CategoryDTO)
        {
            var Category = new clsProductCategory(CategoryDTO, clsProductCategory.enMode.Update);
            if (await clsProductCategory.Find(Category.CategoryID) == null)
                return NotFound("Product Category Not Found");

            if (await Category.Save())
                return Ok("Product Category Updated Successfully");

            return StatusCode(500, "Failed to Update the Product Category");
        }

        [HttpDelete("DeleteProductCategoryByID/{ID}", Name = "DeleteProductCategoryByID")]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<bool>> DeleteProductCategoryByID(int ID)
        {
            if (await clsProductCategory.Find(ID) == null)
                return NotFound("Product Category Not Found");

            if (await clsProductCategory.DeleteProductCategory(ID))
                return Ok("Product Category Deleted Successfully");

            return StatusCode(500, "Failed to delete the Product Category");
        }
    }
}
