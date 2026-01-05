using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MPBusiness;
using MPDataAccess;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MP_Project.Controllers
{
    [Route("api/Orders")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        [HttpGet("GetAllOrders", Name = "GetAllOrders")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<List<clsOrderDTO>>>> GetAllOrders()
        {
            var Orders = await clsOrder.GetAllOrders();
            if (Orders.Count > 0)
                return Ok(Orders);
            else
                return NotFound("There Is No Order");
        }

        [HttpGet("GetAllOrdersOfBuyer/{BuyerID}", Name = "GetAllOrdersOfBuyer")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<List<clsOrderDTO>>>> GetAllOrdersOfBuyer(int BuyerID)
        {
            var Orders = await clsOrder.GetAllOrdersOfBuyer(BuyerID);
            if (Orders.Count > 0)
                return Ok(Orders);
            else
                return NotFound("There Is No Order");
        }



        [HttpGet("GetOrderByID/{ID}", Name = "GetOrderByID")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<clsOrderDTO>> GetOrderByID(int ID)
        {
            var Order = await clsOrder.Find(ID);
            if (Order == null)
                return NotFound("Order Not Found");

            return Ok(Order.OrderDTO);
        }


        [HttpGet("GetPendingOrderByBuyerID/{BuyerID}", Name = "GetPendingOrderByBuyerID")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<clsOrderDTO>> GetPendingOrderByBuyerID(int BuyerID)
        {
            var Order = await clsOrder.GetPendingOrderByBuyerID(BuyerID);
            if (Order == null)
                return NotFound("Order Not Found");

            return Ok(Order.OrderDTO);
        }


        [HttpGet("GetOrderStatusByID/{ID}", Name = "GetOrderStatusByID")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<clsOrderStatusDTO>> GetOrderStatusByID(int ID)
        {
            var OrderStatus = await clsOrder.GetOrderStatusByID(ID);

            if (OrderStatus == null)
                return NotFound("Order Status Not Found");

            return Ok(OrderStatus);
        }


        [HttpPost("AddOrder/{OrderDTO}", Name = "AddOrder")]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<clsOrderStatusDTO>> AddOrder(clsOrderDTO OrderDTO)
        {
            var Order = new clsOrder(OrderDTO, clsOrder.enMode.AddNew);
            if (await Order.Save())
                return Ok(Order);

            return StatusCode(500, "Error In Adding New Order");
        }

        [HttpPut("UpdateOrderByID/{OrderDTO}", Name = "UpdateOrderByID")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<bool>> UpdateOrderByID(clsOrderDTO OrderDTO)
        {
            var Order = new clsOrder(OrderDTO, clsOrder.enMode.Update);
            if (await clsOrder.Find(Order.OrderID) == null)
                return NotFound("Order Not Found");

            if (await Order.Save())
                return Ok("Order Updated Successfully");

            return StatusCode(500, "Failed to Update the Order");
        }

        [HttpDelete("DeleteOrderByID/{ID}", Name = "DeleteOrderByID")]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<bool>> DeleteOrderByID(int ID)
        {
            if (await clsOrder.Find(ID) == null)
                return NotFound("Order Not Found");

            if (await clsOrder.DeleteOrder(ID))
                return Ok("Order Deleted Successfully");

            return StatusCode(500, "Failed to delete the Order");
        }
    }
}