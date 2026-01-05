using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MPDataAccess;

namespace MPBusiness
{
    public class clsProductItem
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public async Task<clsProductItemDTO> ProductItemDTO()
        {                
            return new clsProductItemDTO(this.ProductItemID, this.Quantity,await this.Price(), this.ProductID, this.OrderID, await this.TotalItemsPrice());            
        }

        public int ProductItemID { get; set; }
        public int Quantity { get; set; }
        public async Task<double> Price()
        {
            clsProduct product = await clsProduct.Find(this.ProductID); 

            return product.Price;
        }
        public async Task<double> TotalItemsPrice() 
        {
            return await Price() * Quantity;
        }
        public int ProductID { get; set; }
        public int OrderID { get; set; }

        public clsProductItem(clsProductItemDTO ProductItemDTO, enMode Mode = enMode.AddNew)
        {
            this.ProductItemID = ProductItemDTO.ProductItemID;
            this.Quantity = ProductItemDTO.Quantity;
            this.ProductID = ProductItemDTO.ProductID;
            this.OrderID = ProductItemDTO.OrderID;

            this.Mode = Mode;
        }


        private async Task<bool> CheckIfSameProduct()
        {
            clsProductItem ProductItem = await clsProductItem.Find(this.ProductID, this.OrderID);

            if (ProductItem != null)
            {



                ProductItem.Quantity += this.Quantity;

                if (await ProductItem.Save())
                    return true;
                else
                    return false;
            }

            return false;
        }
        private async Task<bool> _AddProductItem()
        {
            if (await clsShipping.FindByOrderID(this.OrderID) != null)
            {
                return false;

            }

            if (await CheckIfSameProduct())
            {
                await clsOrder.CalcTotalOrderPrice(this.OrderID);
                return true;

            }



            this.ProductItemID = await clsProductItems.AddProductItem(await ProductItemDTO());


            if(this.ProductItemID != -1)
            {
                await clsOrder.CalcTotalOrderPrice(this.OrderID);
                return true;

            }
            else
            {
                await clsOrder.CalcTotalOrderPrice(this.OrderID);
                return false;
            }
        }

        private async Task<bool> _UpdateProductItem()
        {

            if (await clsProductItems.UpdateProductItem(await ProductItemDTO()))
            {
                await clsOrder.CalcTotalOrderPrice(this.OrderID);
                return true;
            }
            else
            {
                return false;
            }
        }

        public static async Task<List<clsProductItemDTO>> GetAllProductItems()
        {
            return await clsProductItems.GetAllProductItems();
        }
        public static async Task<List<clsProductItemDTO>> GetAllProductItemsByOrderID(int OrderID)
        {
            return await clsProductItems.GetAllProductItemsByOrderID(OrderID);
        }
        public static async Task<clsProductItem> Find(int ID)
        {
            clsProductItemDTO ProductItemDTO = await clsProductItems.GetProductItemByID(ID);

            if (ProductItemDTO != null)
                return new clsProductItem(ProductItemDTO, enMode.Update);
            else
                return null;
        }
        public static async Task<clsProductItem> Find(int ProductID, int OrderID)
        {
            clsProductItemDTO ProductItemDTO = await clsProductItems.GetProductItemByProductIDAndOrderID(ProductID, OrderID);

            if (ProductItemDTO != null)
                return new clsProductItem(ProductItemDTO, enMode.Update);
            else
                return null;

            
        }
        public async Task<bool> Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (await _AddProductItem())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;

                case enMode.Update:
                    return await _UpdateProductItem();
            }

            return false;
        }

        public static async Task<bool> DeleteProductItem(int ID)
        {
            clsProductItem item = await clsProductItem.Find(ID);

            if (await clsProductItems.DeleteProductItem(ID))
            {

                await clsOrder.CalcTotalOrderPrice(item.OrderID);

                return true;
            }

            else
            {
                return false;
            }
        }
    }
}