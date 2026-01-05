using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MPDataAccess;

namespace MPBusiness
{
    public class clsBuyer
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public clsBuyerDTO BuyerDTO
        {
            get
            {
                return new clsBuyerDTO(this.BuyerID, this.PersonID);
            }
        }

        public int BuyerID { get; set; }
        public int PersonID { get; set; }

        public clsBuyer(clsBuyerDTO BuyerDTO, enMode Mode = enMode.AddNew)
        {
            this.BuyerID = BuyerDTO.BuyerID;
            this.PersonID = BuyerDTO.PersonID;

            this.Mode = Mode;
        }

        private async Task<bool> _AddBuyer()
        {
            this.BuyerID = await clsBuyers.AddBuyer(BuyerDTO);
            return (this.BuyerID != -1);
        }

        private async Task<bool> _UpdateBuyer()
        {
            return await clsBuyers.UpdateBuyer(BuyerDTO);
        }

        public static async Task<List<clsBuyerDTO>> GetAllBuyers()
        {
            return await clsBuyers.GetAllBuyers();
        }

        public static async Task<clsBuyer> Find(int ID)
        {
            clsBuyerDTO BuyerDTO = await clsBuyers.GetBuyerByID(ID);

            if (BuyerDTO != null)
                return new clsBuyer(BuyerDTO, enMode.Update);
            else
                return null;
        }

        public static async Task<clsBuyer> Find(string UserName, string Password)
        {
            clsBuyerDTO BuyerDTO = await clsBuyers.GetBuyerByUserNameAndPassword(UserName, clsPasswordSecurity.ComputeHash(Password));

            if (BuyerDTO != null)
                return new clsBuyer(BuyerDTO, enMode.Update);
            else
                return null;
        }

        public async Task<bool> Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (await _AddBuyer())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;

                case enMode.Update:
                    return await _UpdateBuyer();
            }

            return false;
        }

        public static async Task<bool> DeleteBuyer(int ID)
        {
            return await clsBuyers.DeleteBuyer(ID);
        }
    }
}