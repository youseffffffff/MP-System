using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MPDataAccess;

namespace MPBusiness
{
    public class clsOrder
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;


        public clsOrderDTO OrderDTO
        {
            get
            {
                return new clsOrderDTO(this.OrderID, this.BuyerID, this.OrderDate, this.TotalAmount, this.Status);
            }
        }

        public int OrderID { get; set; }
        public int BuyerID { get; set; }
        public DateTime OrderDate { get; set; }
        public double TotalAmount { get; set; }
        public enStatus Status { get; set; }

        public clsOrder(clsOrderDTO OrderDTO, enMode Mode = enMode.AddNew)
        {
            this.OrderID = OrderDTO.OrderID;
            this.BuyerID = OrderDTO.BuyerID;
            this.OrderDate = OrderDTO.OrderDate;
            this.TotalAmount = OrderDTO.TotalAmount;
            this.Status = (enStatus)OrderDTO.Status;

            this.Mode = Mode;
        }


        private async Task<bool> _AddOrder()
        {
            this.Status = enStatus.Pending;
            this.TotalAmount = 0;

            this.OrderID = await clsOrders.AddOrder(OrderDTO);
            return (this.OrderID != -1);
        }

        private async Task<bool> _UpdateOrder()
        {
            return await clsOrders.UpdateOrder(OrderDTO);
        }

        public static async Task<List<clsOrderDTO>> GetAllOrders()
        {
            return await clsOrders.GetAllOrders();
        }
        public static async Task<List<clsOrderDTO>> GetAllOrdersOfBuyer(int BuyerID)
        {
            return await clsOrders.GetAllOrdersOfBuyer(BuyerID);
        }
        public static async Task<clsOrder> GetPendingOrderByBuyerID(int BuyerID)
        {

            clsOrderDTO OrderDTO = await clsOrders.GetPendingOrderByBuyerID(BuyerID);

            if (OrderDTO != null)
                return new clsOrder(OrderDTO, enMode.Update);
            else
                return null;
        }
        public static async Task<clsOrderStatusDTO> GetOrderStatusByID(int OrderStatusID)
        {
            clsOrderStatusDTO OrderStatusDTO = await clsOrders.GetOrderStatusByID(OrderStatusID);

            if (OrderStatusDTO != null)
                return OrderStatusDTO;

            return null;
        }

        public static async Task<clsOrder> Find(int ID)
        {
            clsOrderDTO OrderDTO = await clsOrders.GetOrderByID(ID);

            if (OrderDTO != null)
                return new clsOrder(OrderDTO, enMode.Update);
            else
                return null;
        }

        public async Task<bool> Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (await _AddOrder())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;

                case enMode.Update:
                    return await _UpdateOrder();
            }

            return false;
        }

        public static async Task<bool> DeleteOrder(int ID)
        {
            return await clsOrders.DeleteOrder(ID);
        }

        public static async Task<bool> CalcTotalOrderPrice(int ID)
        {

            clsOrder order = await clsOrder.Find(ID);
            if (order == null) return false;

            order.TotalAmount = 0;

            foreach (var i in await clsProductItem.GetAllProductItems())
            {
                if (order.OrderID == i.OrderID)
                    order.TotalAmount += i.TotalItemsPrice;
            }

            return await order.Save();            
        }
    }
}