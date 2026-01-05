using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MPDataAccess;

namespace MPBusiness
{
    public class clsProduct
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public clsProductDTO ProductDTO
        {
            get
            {
                return new clsProductDTO(this.ProductID, this.ProductName, this.QuantityInStock, this.Description, this.Price,
                    this.CategoryID, this.SellerID);
            }
        }
        
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public int QuantityInStock { get; set; }
        public string Description { get; set; }
        public double Price { get; set; }
        public int CategoryID { get; set; }
        public int SellerID { get; set; }

        public clsProduct(clsProductDTO ProductDTO, enMode Mode = enMode.AddNew)
        {
            this.ProductID = ProductDTO.ProductID;
            this.ProductName = ProductDTO.ProductName;
            this.QuantityInStock = ProductDTO.QuantityInStock;
            this.Description = ProductDTO.Description;
            this.Price = ProductDTO.Price;
            this.CategoryID = ProductDTO.CategoryID;
            this.SellerID = ProductDTO.SellerID;

            this.Mode = Mode;
        }

        private async Task<bool> _AddProduct()
        {
            this.ProductID = await clsProducts.AddProduct(ProductDTO);
            return (this.ProductID != -1);
        }

        private async Task<bool> _UpdateProduct()
        {
            return await clsProducts.UpdateProduct(ProductDTO);
        }

        public static async Task<List<clsProductDTO>> GetAllProducts()
        {
            return await clsProducts.GetAllProducts();
        }

        public static async Task<List<clsProductDTO>> GetAllProductsOfSeller(int SellerID)
        {
            return await clsProducts.GetAllProductsOfSeller(SellerID);

        }
        public static async Task<clsProduct> Find(int ID)
        {
            clsProductDTO ProductDTO = await clsProducts.GetProductByID(ID);

            if (ProductDTO != null)
                return new clsProduct(ProductDTO, enMode.Update);
            else
                return null;
        }

        public async Task<bool> Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (await _AddProduct())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;

                case enMode.Update:
                    return await _UpdateProduct();
            }

            return false;
        }

        public static async Task<bool> DeleteProduct(int ID)
        {
            return await clsProducts.DeleteProduct(ID);
        }
    }
}