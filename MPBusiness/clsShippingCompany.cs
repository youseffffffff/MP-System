using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MPDataAccess;

namespace MPBusiness
{
    public class clsShippingCompany
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public clsShippingCompanyDTO ShippingCompanyDTO
        {
            get
            {
                return new clsShippingCompanyDTO(this.ShippingCompanyID, this.ShippingCompanyName);
            }
        }

        public int ShippingCompanyID { get; set; }
        public string ShippingCompanyName { get; set; }

        public clsShippingCompany(clsShippingCompanyDTO ShippingCompanyDTO, enMode Mode = enMode.AddNew)
        {
            this.ShippingCompanyID = ShippingCompanyDTO.ShippingCompanyID;
            this.ShippingCompanyName = ShippingCompanyDTO.ShippingCompanyName;

            this.Mode = Mode;
        }

        private async Task<bool> _AddShippingCompany()
        {
            this.ShippingCompanyID = await clsShippingCompanies.AddShippingCompany(ShippingCompanyDTO);
            return (this.ShippingCompanyID != -1);
        }

        private async Task<bool> _UpdateShippingCompany()
        {
            return await clsShippingCompanies.UpdateShippingCompany(ShippingCompanyDTO);
        }

        public static async Task<List<clsShippingCompanyDTO>> GetAllShippingCompanies()
        {
            return await clsShippingCompanies.GetAllShippingCompanies();
        }

        public static async Task<clsShippingCompany> Find(int ID)
        {
            clsShippingCompanyDTO ShippingCompanyDTO = await clsShippingCompanies.GetShippingCompanyByID(ID);

            if (ShippingCompanyDTO != null)
                return new clsShippingCompany(ShippingCompanyDTO, enMode.Update);
            else
                return null;
        }
        public static async Task<clsShippingCompany> GetRandomShippingCompany()
        {
            clsShippingCompanyDTO ShippingCompanyDTO = await clsShippingCompanies.GetRandomShippingCompany();

            if (ShippingCompanyDTO != null)
                return new clsShippingCompany(ShippingCompanyDTO, enMode.Update);
            else
                return null;
        }
        public async Task<bool> Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (await _AddShippingCompany())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;

                case enMode.Update:
                    return await _UpdateShippingCompany();
            }

            return false;
        }

        public static async Task<bool> DeleteShippingCompany(int ID)
        {
            return await clsShippingCompanies.DeleteShippingCompany(ID);
        }
    }
}