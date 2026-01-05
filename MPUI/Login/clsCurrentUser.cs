using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MPUI.AllDTOs;

namespace MPUI.Login
{
    public static class clsCurrentUser
    {
        
        public enum enLoginType
        {
            Buyer,
            Seller
        }

        public static clsPerson.clsPersonDTO person = new clsPerson.clsPersonDTO();

        public static string UnHashedPassword { get; set; }

        public static enLoginType User;  

        public static clsBuyer.clsBuyerDTO Buyer = new clsBuyer.clsBuyerDTO();

        public static clsSeller.clsSellerDTO Seller = new clsSeller.clsSellerDTO();
    }
}
