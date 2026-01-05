using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MPBusiness;
using MPDataAccess;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MP_Project.Controllers
{
    [Route("api/Payments")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        [HttpGet("GetAllPayments", Name = "GetAllPayments")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<List<clsPaymentDTO>>>> GetAllPayments()
        {
            var Payments = await clsPayment.GetAllPayments();
            if (Payments.Count > 0)
                return Ok(Payments);
            else
                return NotFound("There Is No Payment");
        }

        [HttpGet("GetAllPaymentMethods", Name = "GetAllPaymentMethods")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<List<clsPaymentDTO>>>> GetAllPaymentMethods()
        {
            var Payments = await clsPayment.GetAllPaymentMethods();
            if (Payments.Count > 0)
                return Ok(Payments);
            else
                return NotFound("There Is No PaymentMethods");
        }


        [HttpGet("GetPaymentByID/{ID}", Name = "GetPaymentByID")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<clsPaymentDTO>> GetPaymentByID(int ID)
        {
            var Payment = await clsPayment.Find(ID);
            if (Payment == null)
                return NotFound("Payment Not Found");

            return Ok(Payment.PaymentDTO);
        }

        [HttpPost("AddPayment/{PaymentDTO}", Name = "AddPayment")]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<clsPaymentDTO>> AddPayment(clsPaymentDTO PaymentDTO)
        {
            var Payment = new clsPayment(PaymentDTO, clsPayment.enMode.AddNew);
            if (await Payment.Save())
                return Ok(Payment);

            return StatusCode(500, "Error In Adding New Payment");
        }

        [HttpPut("UpdatePaymentByID/{PaymentDTO}", Name = "UpdatePaymentByID")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<bool>> UpdatePaymentByID(clsPaymentDTO PaymentDTO)
        {
            var Payment = new clsPayment(PaymentDTO, clsPayment.enMode.Update);
            if (await clsPayment.Find(Payment.PaymentID) == null)
                return NotFound("Payment Not Found");

            if (await Payment.Save())
                return Ok("Payment Updated Successfully");

            return StatusCode(500, "Failed to Update the Payment");
        }

        [HttpDelete("DeletePaymentByID/{ID}", Name = "DeletePaymentByID")]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<bool>> DeletePaymentByID(int ID)
        {
            if (await clsPayment.Find(ID) == null)
                return NotFound("Payment Not Found");

            if (await clsPayment.DeletePayment(ID))
                return Ok("Payment Deleted Successfully");

            return StatusCode(500, "Failed to delete the Payment");
        }
    }
}
