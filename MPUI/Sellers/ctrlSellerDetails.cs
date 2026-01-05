using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MPUI.AllDTOs;

namespace MPUI.Sellers
{
    public partial class ctrlSellerDetails : UserControl
    {
        private int _SellerID;

        public ctrlSellerDetails()
        {
            InitializeComponent();
        }
        public async Task<bool> Load(int Id)
        {
            _SellerID = Id;


            clsSeller.clsSellerDTO seller = await clsSeller.GetSellerByID(_SellerID);
            clsPerson.clsPersonDTO person = await clsPerson.GetPersonByID(seller.PersonID);

            if (seller == null || person == null)
                return false;

            lblIsActiveInfo.Text = seller.IsActive.ToString();

            lblProductCountInfo.Text = (await clsProduct.GetAllProductsOfSeller(_SellerID))?.Count.ToString() ?? "0";

            lblSellerNameInfo.Text = person.FullName;

            return true;
        }
        private async void grb_Enter(object sender, EventArgs e)
        {

        }
    }
}
