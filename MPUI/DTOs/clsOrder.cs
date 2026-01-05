using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace MPUI.AllDTOs
{
    public class clsOrder
    {


        public enum enStatus
        {
            Pending = 1, Processing = 2, Shipped = 3, Delivered = 4,
            Cancelled = 5, Refunded = 6
        };

        public static string status(int status)
        {
            return ((enStatus)status).ToString();
        }
        public class clsOrderDTO
        {
            public int OrderID { get; set; }
            public int BuyerID { get; set; }
            public DateTime OrderDate { get; set; }
            public decimal TotalAmount { get; set; }
            public enStatus Status { get; set; }

            public clsOrderDTO(int orderID, int buyerID, DateTime orderDate, decimal totalAmount, enStatus status)
            {
                this.OrderID = orderID;
                this.BuyerID = buyerID;
                this.OrderDate = orderDate;
                this.TotalAmount = totalAmount;
                this.Status = status;
            }
        }

        public class clsOrderStatusDTO
        {
            public int OrderStatusID { get; set; }
            public string OrderStatusName { get; set; }

            public clsOrderStatusDTO(int OrderStatusID, string OrderStatusName)
            {
                this.OrderStatusID = OrderStatusID;
                this.OrderStatusName = OrderStatusName;
            }
        }

        public static HttpClient httpClient => clsURL.httpClient("Orders");

        public static async Task<List<clsOrderDTO>> GetAllOrders()
        {
            try
            {
                var response = await httpClient.GetAsync("GetAllOrders");

                if (response.IsSuccessStatusCode)
                {
                    var Orders = await response.Content.ReadFromJsonAsync<List<clsOrderDTO>>();
                    if (Orders != null && Orders.Count > 0)
                        return Orders;
                }
            }
            catch (Exception) { }

            return null;
        }
        public static async Task<List<clsOrderDTO>> GetAllOrdersOfBuyer(int BuyerID)
        {
            try
            {
                
                var response = await httpClient.GetAsync($"GetAllOrdersOfBuyer/{BuyerID}");

                if (response.IsSuccessStatusCode)
                {
                    var Orders = await response.Content.ReadFromJsonAsync<List<clsOrderDTO>>();
                    if (Orders != null && Orders.Count > 0)
                        return Orders;
                }
            }
            catch (Exception) { }

            return null;
        }

        public static async Task<clsOrderDTO> GetOrderByID(int id)
        {
            try
            {
                var response = await httpClient.GetAsync($"GetOrderByID/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var Order = await response.Content.ReadFromJsonAsync<clsOrderDTO>();
                    if (Order != null)
                        return Order;
                }
            }
            catch (Exception) { }

            return null;
        }

        public static async Task<clsOrderDTO> GetPendingOrderByBuyerID(int BuyerID)
        {
            try
            {
                var response = await httpClient.GetAsync($"GetPendingOrderByBuyerID/{BuyerID}");

                if (response.IsSuccessStatusCode)
                {
                    var Order = await response.Content.ReadFromJsonAsync<clsOrderDTO>();
                    if (Order != null)
                        return Order;
                }
            }
            catch (Exception) { }

            return null;
        }

        public static async Task<clsOrderStatusDTO> GetOrderStatusByID(int id)
        {
            try
            {
                var response = await httpClient.GetAsync($"GetOrderStatusByID/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var OrderStatus = await response.Content.ReadFromJsonAsync<clsOrderStatusDTO>();
                    if (OrderStatus != null)
                        return OrderStatus;
                }
            }
            catch (Exception) { }

            return null;
        }

        public static async Task<clsOrderDTO> AddOrder(clsOrderDTO newOrder)
        {
            try
            {
                var response = await httpClient.PostAsJsonAsync($"AddOrder/{newOrder}", newOrder);

                if (response.IsSuccessStatusCode)
                {
                    var Order = await response.Content.ReadFromJsonAsync<clsOrderDTO>();
                    if (Order != null)
                        return Order;
                }
            }
            catch (Exception) { }

            return null;
        }

        public static async Task<bool> DeleteOrder(int id)
        {
            try
            {
                var response = await httpClient.DeleteAsync($"DeleteOrderByID/{id}");

                if (response.IsSuccessStatusCode)
                    return true;
            }
            catch (Exception) { }

            return false;
        }

        public static async Task<bool> UpdateOrder(clsOrderDTO updatedOrder)
        {
            try
            {
                var response = await httpClient.PutAsJsonAsync($"UpdateOrderByID/{updatedOrder}", updatedOrder);

                if (response.IsSuccessStatusCode)
                    return true;
            }
            catch (Exception) { }

            return false;
        }
    }
}
