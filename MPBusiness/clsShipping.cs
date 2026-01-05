using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MPDataAccess;

namespace MPBusiness
{
    public class clsShipping
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;


        public clsShippingDTO ShippingDTO
        {
            get
            {
                return new clsShippingDTO(this.ShippingID, this.ShippingCompanyID, this.TrackingID, this.OrderID);
            }
        }

        public int ShippingID { get; set; }
        public int ShippingCompanyID { get; set; }
        public int TrackingID { get; set; }
        public int OrderID { get; set; }

        public clsShipping(clsShippingDTO ShippingDTO, enMode Mode = enMode.AddNew)
        {
            this.ShippingID = ShippingDTO.ShippingID;
            this.ShippingCompanyID = ShippingDTO.ShippingCompanyID;
            this.TrackingID = ShippingDTO.TrackingID;
            this.OrderID = ShippingDTO.OrderID;

            this.Mode = Mode;
        }

        private async Task<bool> _AddShipping()
        {

            clsOrder order = await clsOrder.Find(this.OrderID);

            if (order == null) return false;

            var productitems = await clsProductItems.GetAllProductItemsByOrderID(order.OrderID);
            foreach(var item in productitems)
            {
                clsProduct product = await clsProduct.Find(item.ProductID);


                if (product.ProductDTO.QuantityInStock < item.Quantity)
                {
                    throw new Exception("The quantity is insufficient");
                    return false;
                }

                product.QuantityInStock -= item.Quantity;

                if (await product.Save())
                {

                }

            }

            order.Status = enStatus.Shipped;

            if (!await order.Save()) return false;

            this.ShippingID = await clsShippings.AddShipping(ShippingDTO);
            return (this.ShippingID != -1);
        }

        private async Task<bool> _UpdateShipping()
        {
            return await clsShippings.UpdateShipping(ShippingDTO);
        }

        public static async Task<List<clsShippingDTO>> GetAllShippings()
        {
            return await clsShippings.GetAllShippings();
        }

        public static async Task<clsShipping> Find(int ID)
        {
            clsShippingDTO ShippingDTO = await clsShippings.GetShippingByShippingID(ID);

            if (ShippingDTO != null)
                return new clsShipping(ShippingDTO, enMode.Update);
            else
                return null;
        }
        public static async Task<clsShipping> FindByOrderID(int ID)
        {
            clsShippingDTO ShippingDTO = await clsShippings.GetShippingByOrderID(ID);

            if (ShippingDTO != null)
                return new clsShipping(ShippingDTO, enMode.Update);
            else
                return null;
        }

        public async Task<bool> Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (await _AddShipping())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;

                case enMode.Update:
                    return await _UpdateShipping();
            }

            return false;
        }

        public static async Task<bool> DeleteShipping(int ID)
        {
            return await clsShippings.DeleteShipping(ID);
        }
    }
}