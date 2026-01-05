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

namespace MPUI.Products
{
    public partial class frmShowAllProducts : frmFormFormat
    {
        public frmShowAllProducts()
        {
            InitializeComponent();

            lblTitle.Text = "All Products";


        }

        private async void ShowAllProducts_Load(object sender, EventArgs e)
        {

            
            List<clsProduct.clsProductDTO> products = await clsProduct.GetAllProducts();


            foreach (clsProduct.clsProductDTO product in products)
            {
                ctrlShortcutProductDetails ctrl = new ctrlShortcutProductDetails(product);
                flowLayoutPanel1.Controls.Add(ctrl);
            }

        }

    }
}
