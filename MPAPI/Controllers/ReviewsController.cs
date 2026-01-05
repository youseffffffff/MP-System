using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MPBusiness;
using MPDataAccess;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MP_Project.Controllers
{
    [Route("api/Reviews")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        [HttpGet("GetAllReviews", Name = "GetAllReviews")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<List<clsReviewDTO>>>> GetAllReviews()
        {
            var Reviews = await clsReview.GetAllReviews();
            if (Reviews.Count > 0)
                return Ok(Reviews);
            else
                return NotFound("There Is No Review");
        }



        [HttpGet("GetAllReviewsForProduct/{ProductID}", Name = "GetAllReviewsForProduct")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<List<clsReviewDTO>>>> GetAllReviewsForProduct(int ProductID)
        {
            var Reviews = await clsReview.GetAllReviewsForProduct(ProductID);
            if (Reviews.Count > 0)
                return Ok(Reviews);
            else
                return NotFound("There Is No Review");

        }

        [HttpGet("GetAllReviewsForBuyer/{BuyerID}", Name = "GetAllReviewsForBuyer")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<List<clsReviewDTO>>>> GetAllReviewsForBuyer(int BuyerID)
        {
            var Reviews = await clsReview.GetAllReviewsForBuyer(BuyerID);

            if (Reviews.Count > 0)
                return Ok(Reviews);
            else
                return NotFound("There Is No Review");


        }




        [HttpGet("GetReviewByID/{ID}", Name = "GetReviewByID")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<clsReviewDTO>> GetReviewByID(int ID)
        {
            var Review = await clsReview.Find(ID);
            if (Review == null)
                return NotFound("Review Not Found");

            return Ok(Review.ReviewDTO);
        }

        [HttpPost("AddReview/{ReviewDTO}", Name = "AddReview")]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<clsReviewDTO>> AddReview(clsReviewDTO ReviewDTO)
        {
            var Review = new clsReview(ReviewDTO, clsReview.enMode.AddNew);
            if (await Review.Save())
                return Ok(Review);

            return StatusCode(500, "Error In Adding New Review");
        }

        [HttpPut("UpdateReviewByID/{ReviewDTO}", Name = "UpdateReviewByID")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<bool>> UpdateReviewByID(clsReviewDTO ReviewDTO)
        {
            var Review = new clsReview(ReviewDTO, clsReview.enMode.Update);
            if (await clsReview.Find(Review.ReviewID) == null)
                return NotFound("Review Not Found");

            if (await Review.Save())
                return Ok("Review Updated Successfully");

            return StatusCode(500, "Failed to Update the Review");
        }

        [HttpDelete("DeleteReviewByID/{ID}", Name = "DeleteReviewByID")]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<bool>> DeleteReviewByID(int ID)
        {
            if (await clsReview.Find(ID) == null)
                return NotFound("Review Not Found");

            if (await clsReview.DeleteReview(ID))
                return Ok("Review Deleted Successfully");

            return StatusCode(500, "Failed to delete the Review");
        }
    }
}