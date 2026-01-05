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
using MPUI.Sellers;
using MPUI.Settings;

namespace MPUI.Products
{
    public partial class frmProductDetail : frmFormFormat
    {
        private int _ProductID;
        public frmProductDetail(int ProductID)
        {
            _ProductID = ProductID;

            InitializeComponent();



            if (clsCurrentUser.Buyer is not null)
            {
                ctrlProductDetails1.ContextMenuStrip = BuyerMenue;
            }
            else if (clsCurrentUser.Seller is not null)
            {
                ctrlProductDetails1.ContextMenuStrip = SellerMenue;
            }


            lblTitle.Text = "Product Details";
        }

        private async void frmProductDetail_Load(object sender, EventArgs e)
        {
            if (await ctrlProductDetails1.Load(_ProductID))
            {
                // Successfully loaded
            }
            else
            {
                MessageBox.Show("Failed to load product details.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private async void Order_Click(object sender, EventArgs e)
        {
            clsFormat.InSound.Play();

            frmOrderProduct frmOrderProduct = new frmOrderProduct(await clsProduct.GetProductByID(_ProductID));
            frmOrderProduct.ShowDialog();
            frmProductDetail_Load(null, null);

        }

        private void Review_Click(object sender, EventArgs e)
        {
            clsFormat.InSound.Play();

            frmReviewProduct form = new frmReviewProduct(_ProductID);
            form.ShowDialog();
            frmProductDetail_Load(null, null);
        }

        private void frmProductDetail_Shown(object sender, EventArgs e)
        {

        }

        private void UpdateProductInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsFormat.InSound.Play();

            frmAddNewOrEditProduct addProduct = new frmAddNewOrEditProduct(_ProductID);
            addProduct.ShowDialog();
            frmProductDetail_Load(null, null);

        }
    }
}
