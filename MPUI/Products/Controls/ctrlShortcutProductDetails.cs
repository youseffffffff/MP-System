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
using MPUI.Properties;
using MPUI.Sellers;
using MPUI.Settings;

namespace MPUI.Products
{
    public partial class ctrlShortcutProductDetails : UserControl
    {
        public int ProductID;
        public clsProduct.clsProductDTO Product;


        public ctrlShortcutProductDetails(clsProduct.clsProductDTO Product)
        {
            InitializeComponent();

            this.Product = Product;
            ProductID = Product.ProductID;
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                switch (clsCurrentUser.User)
                {
                    case clsCurrentUser.enLoginType.Seller:
                        {
                            this.ContextMenuStrip = SellerMenue;

                            imgProductImage.ContextMenuStrip = SellerMenue;
                            break;
                        }

                    case clsCurrentUser.enLoginType.Buyer:
                        {
                            this.ContextMenuStrip = BuyerMenue;
                            imgProductImage.ContextMenuStrip = BuyerMenue;
                            break;
                        }

                }
            }



        }
        public ctrlShortcutProductDetails()
        {
            InitializeComponent();


            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                switch (clsCurrentUser.User)
                {
                    case clsCurrentUser.enLoginType.Seller:
                        {
                            this.ContextMenuStrip = SellerMenue;

                            imgProductImage.ContextMenuStrip = SellerMenue;
                            break;
                        }

                    case clsCurrentUser.enLoginType.Buyer:
                        {
                            this.ContextMenuStrip = BuyerMenue;
                            imgProductImage.ContextMenuStrip = BuyerMenue;
                            break;
                        }

                }
            }



        }

        private async void ctrlShortcutProductDetails_Load(object sender, EventArgs e)
        {



            if (Product == null) return;


            Image image = await clsImage.GetFirstImageForProduct(Product.ProductID);

            if (image == null)
            {
                imgProductImage.Image = Resources.icons8_no_image_48;
            }
            else
            {
                imgProductImage.Image = image;
            }

            lblPrice.Text = $"{Product.Price}" + "$";


            var Rating = await clsReview.GetAllReviewsForProduct(Product.ProductID);


            if (Rating is null)
            {
                ctrlRating1.SetRating(0);
                return;
            }
            else
            {
                ctrlRating1.SetRating(Convert.ToInt32(Rating.Average(R => R.Rating)));
            }


        }

        private void btnShowDetails_Click(object sender, EventArgs e)
        {
        }

        private void Order_Click(object sender, EventArgs e)
        {
            clsFormat.InSound.Play();

            frmOrderProduct frmOrderProduct = new frmOrderProduct(Product);
            frmOrderProduct.ShowDialog();
            ctrlShortcutProductDetails_Load(null, null);

        }

        private void Review_Click(object sender, EventArgs e)
        {
            clsFormat.InSound.Play();

            frmReviewProduct form = new frmReviewProduct(ProductID);
            form.ShowDialog();
            ctrlShortcutProductDetails_Load(null, null);
        }

        private void updateSellerInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsFormat.InSound.Play();

            frmAddNewOrEditProduct frm = new frmAddNewOrEditProduct(ProductID);
            frm.ShowDialog();
            ctrlShortcutProductDetails_Load(null, null);

        }

        private void SellerMenue_Opening(object sender, CancelEventArgs e)
        {

        }

        private void detailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsFormat.InSound.Play();

            frmProductDetail addProduct = new frmProductDetail(ProductID);
            addProduct.ShowDialog();
            ctrlShortcutProductDetails_Load(null, null);

        }

        private async void deleteProductToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(await clsProduct.DeleteProduct(ProductID))
            {
                MessageBox.Show("Delete The Product Successfully");
            }
            else
            {
                MessageBox.Show("Failed To Delete The Product", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }
    }
}
