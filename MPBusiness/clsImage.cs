using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MPDataAccess;
using System.Drawing;

namespace MPBusiness
{
    public class clsImage
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public clsImageDTO ImageDTO
        {
            get
            {
                return new clsImageDTO(this.ImageID, this.ImageLink, this.ProductID, this.ImageOrder);
            }
        }

        public int ImageID { get; set; }
        public string ImageLink { get; set; }
        public int ProductID { get; set; }
        public int ImageOrder { get; set; }

        public clsImage(clsImageDTO ImageDTO, enMode Mode = enMode.AddNew)
        {
            this.ImageID = ImageDTO.ImageID;
            this.ImageLink = ImageDTO.ImageLink;
            this.ProductID = ImageDTO.ProductID;
            this.ImageOrder = ImageDTO.ImageOrder;

            this.Mode = Mode;
        }

        private async Task<bool> _AddImage()
        {
            this.ImageID = await clsImages.AddImage(ImageDTO);
            return (this.ImageID != -1);
        }

        private async Task<bool> _UpdateImage()
        {
            return await clsImages.UpdateImage(ImageDTO);
        }

        public static async Task<List<clsImageDTO>> GetAllImages()
        {
            return await clsImages.GetAllImages();
        }

        public static async Task<List<clsImageDTO>> GetAllImagesForProduct(int ProductID)
        {
            return await clsImages.GetAllImagesForProduct(ProductID);
        }
        public static async Task<clsImage> Find(int ID)
        {
            clsImageDTO ImageDTO = await clsImages.GetImageByID(ID);

            if (ImageDTO != null)
                return new clsImage(ImageDTO, enMode.Update);
            else
                return null;
        }

        public async Task<bool> Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (await _AddImage())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;

                case enMode.Update:
                    return await _UpdateImage();
            }

            return false;
        }

        public static async Task<bool> DeleteImage(int ID)
        {
            return await clsImages.DeleteImage(ID);
        }

        public static async Task<bool> DeleteAllImagesForProduct(int ProductID)
        {
            return await clsImages.DeleteAllImagesForProduct(ProductID);
        }
    }
}