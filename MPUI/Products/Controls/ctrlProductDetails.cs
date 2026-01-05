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
using MPUI.Properties;

namespace MPUI.Products
{
    public partial class ctrlProductDetails : UserControl
    {

        public clsProduct.clsProductDTO product;
        public clsSeller.clsSellerDTO seller;
        public clsPerson.clsPersonDTO person;
        public ctrlProductDetails()
        {
            InitializeComponent();
        }


        private void AddImage(Image img)
        {
            TabPage tabPage = new TabPage("Image " + (TapImages.TabPages.Count + 1));
            PictureBox pictureBox = new PictureBox();
            pictureBox.Image = img;
            pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox.Dock = DockStyle.Fill;

            tabPage.Controls.Add(pictureBox);

            TapImages.TabPages.Add(tabPage);
        }
        private async void LoadImages(List<string> imagePaths)
        {
            TapImages.TabPages.Clear();


            foreach (var img in imagePaths)
            {
                AddImage(await clsImage.GetImageByLink(img));
            }

        }


        public async Task<bool> Load(int ProductID)
        {
            try
            {
                product = await clsProduct.GetProductByID(ProductID);
                seller = await clsSeller.GetSellerByID(product.SellerID);
                person = await clsPerson.GetPersonByID(seller.PersonID);


                if (product != null)
                {
                    lblProductNameInfo.Text = product.ProductName.ToString();
                    lblSellerNameInfo.Text = person.FullName.ToString();
                    lblPriceInfo.Text = product.Price.ToString();
                    lblQuantityInStockInfo.Text = product.QuantityInStock.ToString();
                    lblDescriptionInfo.Text = product.Description.ToString();




                    var images = await clsImage.GetAllImagesForProduct(product.ProductID);

                    if (images != null && images.Count > 0)
                    {
                        List<string> imagePaths = images.Select(img => img.ImageLink).ToList();
                        LoadImages(imagePaths);
                    }
                    else
                    {
                        TapImages.TabPages.Clear();
                        AddImage(Resources.icons8_no_image_48);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;

            }

            var Rating = await clsReview.GetAllReviewsForProduct(product.ProductID);


            if (Rating is null)
            {
                ctrlRating1.SetRating(0);
            }
            else
            {
                ctrlRating1.SetRating(Convert.ToInt32(Rating.Average(R => R.Rating)));
            }

            return true;
        }

    }
}
