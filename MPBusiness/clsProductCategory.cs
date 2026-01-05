using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MPDataAccess;

namespace MPBusiness
{
    public class clsProductCategory
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public clsProductCategoryDTO ProductCategoryDTO
        {
            get
            {
                return new clsProductCategoryDTO(this.CategoryID, this.CategoryName);
            }
        }

        public int CategoryID { get; set; }
        public string CategoryName { get; set; }

        public clsProductCategory(clsProductCategoryDTO ProductCategoryDTO, enMode Mode = enMode.AddNew)
        {
            this.CategoryID = ProductCategoryDTO.CategoryID;
            this.CategoryName = ProductCategoryDTO.CategoryName;

            this.Mode = Mode;
        }

        private async Task<bool> _AddProductCategory()
        {
            this.CategoryID = await clsProductCategories.AddProductCategory(ProductCategoryDTO);
            return (this.CategoryID != -1);
        }

        private async Task<bool> _UpdateProductCategory()
        {
            return await clsProductCategories.UpdateProductCategory(ProductCategoryDTO);
        }

        public static async Task<List<clsProductCategoryDTO>> GetAllProductCategories()
        {
            return await clsProductCategories.GetAllProductCategories();
        }

        public static async Task<clsProductCategory> Find(int ID)
        {
            clsProductCategoryDTO ProductCategoryDTO = await clsProductCategories.GetProductCategoryByID(ID);

            if (ProductCategoryDTO != null)
                return new clsProductCategory(ProductCategoryDTO, enMode.Update);
            else
                return null;
        }

        public async Task<bool> Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (await _AddProductCategory())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;

                case enMode.Update:
                    return await _UpdateProductCategory();
            }

            return false;
        }

        public static async Task<bool> DeleteProductCategory(int ID)
        {
            return await clsProductCategories.DeleteProductCategory(ID);
        }
    }
}