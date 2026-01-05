using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MPBusiness;
using MPDataAccess;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MP_Project.Controllers
{
    [Route("api/Trackings")]
    [ApiController]
    public class TrackingsController : ControllerBase
    {
        [HttpGet("GetAllTrackings", Name = "GetAllTrackings")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<List<clsTrackingDTO>>>> GetAllTrackings()
        {
            var Trackings = await clsTracking.GetAllTrackings();
            if (Trackings.Count > 0)
                return Ok(Trackings);
            else
                return NotFound("There Is No Tracking");
        }

        [HttpGet("GetTrackingByID/{ID}", Name = "GetTrackingByID")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<clsTrackingDTO>> GetTrackingByID(int ID)
        {
            var Tracking = await clsTracking.Find(ID);
            if (Tracking == null)
                return NotFound("Tracking Not Found");

            return Ok(Tracking.TrackingDTO);
        }

        [HttpPost("AddTracking/{TrackingDTO}", Name = "AddTracking")]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<clsTrackingDTO>> AddTracking(clsTrackingDTO TrackingDTO)
        {
            var Tracking = new clsTracking(TrackingDTO, clsTracking.enMode.AddNew);
            if (await Tracking.Save())
                return Ok(Tracking);

            return StatusCode(500, "Error In Adding New Tracking");
        }

        [HttpPut("UpdateTrackingByID/{TrackingDTO}", Name = "UpdateTrackingByID")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<bool>> UpdateTrackingByID(clsTrackingDTO TrackingDTO)
        {
            var Tracking = new clsTracking(TrackingDTO, clsTracking.enMode.Update);
            if (await clsTracking.Find(Tracking.TrackingID) == null)
                return NotFound("Tracking Not Found");

            if (await Tracking.Save())
                return Ok("Tracking Updated Successfully");

            return StatusCode(500, "Failed to Update the Tracking");
        }

        [HttpDelete("DeleteTrackingByID/{ID}", Name = "DeleteTrackingByID")]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<bool>> DeleteTrackingByID(int ID)
        {
            if (await clsTracking.Find(ID) == null)
                return NotFound("Tracking Not Found");

            if (await clsTracking.DeleteTracking(ID))
                return Ok("Tracking Deleted Successfully");

            return StatusCode(500, "Failed to delete the Tracking");
        }
    }
}