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
using MPUI.Settings;

namespace MPUI.Products
{
    public partial class frmReviewProduct : frmFormFormat
    {

        private int _ProductID;
        clsProduct.clsProductDTO product;
        public frmReviewProduct(int ID)
        {
            InitializeComponent();

            _ProductID = ID;

            ctrlRating1.Mode = ctrlRating.enMode.Adjustable;

            btnReview.BackColor = this.BackColor;
        }

        private async void frmReviewProduct_Load(object sender, EventArgs e)
        {

            product = await clsProduct.GetProductByID(_ProductID);

            lblTitle.Text = $"Review Product: {product.ProductName}";
        }

        private async void btnReview_Click(object sender, EventArgs e)
        {
            clsFormat.InSound.Play();

            int rating = ctrlRating1.Rating;

            string comment = txtCommentInfo.Text.Trim();

            if (rating == 0)
            {
                MessageBox.Show("Please select a rating before submitting your review.", "Rating Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            clsReview.clsReviewDTO review = new clsReview.clsReviewDTO(-1, rating, comment, clsCurrentUser.Buyer.BuyerID, _ProductID, DateTime.Now);

            if (await clsReview.AddReview(review) is not null)
            {
                MessageBox.Show("Your review has been submitted successfully.", "Review Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
                return;
            }
            else
            {
                MessageBox.Show("There was an error submitting your review. Please try again later.", "Submission Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

        }
    }
}
