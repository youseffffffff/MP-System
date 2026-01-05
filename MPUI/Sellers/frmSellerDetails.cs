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
using MPUI.Login;
using MPUI.Products;

namespace MPUI.Sellers
{
    public partial class frmSellerDetails : frmFormFormat
    {

        private int _SellerID;
        public frmSellerDetails(int Id)
        {
            _SellerID = Id;

            InitializeComponent();

            lblTitle.Text = "Seller Details";
        }

        private async void frmSellerDetails_Load(object sender, EventArgs e)
        {
            var items = await clsProduct.GetAllProductsOfSeller(_SellerID);


            //Parallel.ForEach(items, item =>
            //{
            //    ctrlShortcutProductDetails ctrl = new ctrlShortcutProductDetails(item);
            //    flowLayoutPanel1.Controls.Add(ctrl);
            //});



            foreach (var item in items)
            {
                ctrlShortcutProductDetails ctrl = new ctrlShortcutProductDetails(item);
                flowLayoutPanel1.Controls.Add(ctrl);
            }

            if (await ctrlSellerDetails1.Load(_SellerID))
            {
                // Loaded Successfully
            }

        }

        private void ctrlSellerDetails1_Load(object sender, EventArgs e)
        {

        }
    }
}
