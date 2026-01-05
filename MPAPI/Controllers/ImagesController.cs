using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MPBusiness;
using MPDataAccess;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MP_Project.Controllers
{
    [Route("api/Images")]
    [ApiController]
    public class ImagesController : ControllerBase
    {
        [HttpGet("GetAllImages", Name = "GetAllImages")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<List<clsImageDTO>>>> GetAllImages()
        {
            var Images = await clsImage.GetAllImages();
            if (Images.Count > 0)
                return Ok(Images);
            else
                return NotFound("There Is No Image");
        }


        [HttpGet("GetAllImagesForProduct/{ProductID}", Name = "GetAllImagesForProduct")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<List<clsImageDTO>>>> GetAllImagesForProduct(int ProductID)
        {
            var Images = await clsImage.GetAllImagesForProduct(ProductID);

            if (Images.Count > 0)
                return Ok(Images);

            else
                return NotFound("There Is No Image");
        }


        [HttpGet("GetImageByID/{ID}", Name = "GetImageByID")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<clsImageDTO>> GetImageByID(int ID)
        {
            var Image = await clsImage.Find(ID);
            if (Image == null)
                return NotFound("Image Not Found");

            return Ok(Image.ImageDTO);
        }

        [HttpPost("AddImage/{ImageDTO}", Name = "AddImage")]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<clsImageDTO>> AddImage(clsImageDTO ImageDTO)
        {
            var Image = new clsImage(ImageDTO, clsImage.enMode.AddNew);
            if (await Image.Save())
                return Ok(Image);

            return StatusCode(500, "Error In Adding New Image");
        }

        [HttpPut("UpdateImageByID/{ImageDTO}", Name = "UpdateImageByID")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<bool>> UpdateImageByID(clsImageDTO ImageDTO)
        {
            var Image = new clsImage(ImageDTO, clsImage.enMode.Update);
            if (await clsImage.Find(Image.ImageID) == null)
                return NotFound("Image Not Found");

            if (await Image.Save())
                return Ok("Image Updated Successfully");

            return StatusCode(500, "Failed to Update the Image");
        }

        [HttpDelete("DeleteImageByID/{ID}", Name = "DeleteImageByID")]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<bool>> DeleteImageByID(int ID)
        {
            if (await clsImage.Find(ID) == null)
                return NotFound("Image Not Found");

            if (await clsImage.DeleteImage(ID))
                return Ok("Image Deleted Successfully");

            return StatusCode(500, "Failed to delete the Image");
        }

        [HttpDelete("DeleteAllImagesForProduct/{ProductID}", Name = "DeleteAllImagesForProduct")]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<bool>> DeleteAllImagesForProduct(int ProductID)
        {
            if (await clsImage.GetAllImagesForProduct(ProductID) == null)
                return NotFound("Image Not Found");

            if (await clsImage.DeleteAllImagesForProduct(ProductID))
                return Ok("Image Deleted Successfully");

            return StatusCode(500, "Failed to delete the Image");
        }

    }
}