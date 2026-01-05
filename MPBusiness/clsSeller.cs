using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MPDataAccess;

namespace MPBusiness
{
    public class clsSeller
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public clsSellerDTO SellerDTO
        {
            get
            {
                return new clsSellerDTO(this.SellerID, this.IsActive, this.PersonID);
            }
        }

        public int SellerID { get; set; }
        public int PersonID { get; set; }
        public bool IsActive { get; set; }

        public clsSeller(clsSellerDTO SellerDTO, enMode Mode = enMode.AddNew)
        {
            this.SellerID = SellerDTO.SellerID;
            this.IsActive = SellerDTO.IsActive;
            this.PersonID = SellerDTO.PersonID;

            this.Mode = Mode;
        }

        private async Task<bool> _AddSeller()
        {
            this.SellerID = await clsSellers.AddSeller(SellerDTO);
            return (this.SellerID != -1);
        }

        private async Task<bool> _UpdateSeller()
        {
            return await clsSellers.UpdateSeller(SellerDTO);
        }

        public static async Task<List<clsSellerDTO>> GetAllSellers()
        {
            return await clsSellers.GetAllSellers();
        }

        public static async Task<clsSeller> Find(int ID)
        {
            clsSellerDTO SellerDTO = await clsSellers.GetSellerByID(ID);

            if (SellerDTO != null)
                return new clsSeller(SellerDTO, enMode.Update);
            else
                return null;
        }
        public static async Task<clsSeller> Find(string UserName, string Password)
        {
            clsSellerDTO SellerDTO = await clsSellers.GetSellerByUserNameAndPassword(UserName, clsPasswordSecurity.ComputeHash(Password));

            if (SellerDTO != null)
                return new clsSeller(SellerDTO, enMode.Update);
            else
                return null;
        }

        public async Task<bool> Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (await _AddSeller())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;

                case enMode.Update:
                    return await _UpdateSeller();
            }

            return false;
        }

        public static async Task<bool> DeleteSeller(int ID)
        {
            return await clsSellers.DeleteSeller(ID);
        }
    }
}