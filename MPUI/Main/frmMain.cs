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
using MPUI.Buyers;
using MPUI.Login;
using MPUI.Orders;
using MPUI.Products;
using MPUI.Sellers;
using MPUI.Settings;

namespace MPUI.Main
{
    public partial class frmMain : frmFormFormat
    {
        public frmMain(clsBuyer.clsBuyerDTO buyer)
        {
            InitializeComponent();

        }

        public frmMain(clsSeller.clsSellerDTO seller)
        {
            InitializeComponent();

        }

        private void AllProducts_Click(object sender, EventArgs e)
        {
            frmShowAllProducts allProducts = new frmShowAllProducts();
            allProducts.ShowDialog();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {

            lblTitle.Text = $"Welcome  {clsCurrentUser.person.FullName}";

            switch (clsCurrentUser.User)
            {
                case clsCurrentUser.enLoginType.Buyer:
                    this.MainMenuStrip = BuyerMenu;
                    BuyerMenu.Visible = true;
                    SellerMenu.Visible = false;
                    break;

                case clsCurrentUser.enLoginType.Seller:
                    this.MainMenuStrip = SellerMenu;
                    BuyerMenu.Visible = false;
                    SellerMenu.Visible = true;
                    break;
            }
        }

        private void allProsuctsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowAllProducts allProducts = new frmShowAllProducts();
            allProducts.ShowDialog();
        }


        private void SellerMenu_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void allProductToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsFormat.InSound.Play();
            frmSellerDetails form = new frmSellerDetails(clsCurrentUser.Seller.SellerID);
            form.ShowDialog();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            clsFormat.InSound.Play();
            frmShowAllProducts allProducts = new frmShowAllProducts();
            allProducts.ShowDialog();
        }

        private async void myBasketToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsFormat.InSound.Play();
            var Order = await clsOrder.GetPendingOrderByBuyerID(clsCurrentUser.Buyer.BuyerID);
            if (Order is null || Order.Status != clsOrder.enStatus.Pending)
            {
                MessageBox.Show("There Is No Product Items.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;

            }

            frmProductsBasket basket = new frmProductsBasket(Order.OrderID);
            basket.ShowDialog();
        }

        private void ImageScreen_Click(object sender, EventArgs e)
        {

        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void AddProduct_Click(object sender, EventArgs e)
        {
            clsFormat.InSound.Play();

            frmAddNewOrEditProduct addProduct = new frmAddNewOrEditProduct();
            addProduct.ShowDialog();
        }

        private void Profile_Click(object sender, EventArgs e)
        {

        }

        private void updateProfileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsFormat.InSound.Play();

            frmAddNewOrEditBuyer profile = new frmAddNewOrEditBuyer(clsCurrentUser.Buyer.BuyerID);
            profile.ShowDialog();
        }

        private void ShowAllOrdersForBuyer_Click(object sender, EventArgs e)
        {
            frmShowAllOrders form = new frmShowAllOrders(clsCurrentUser.Buyer.BuyerID);
            form.ShowDialog();

        }
    }
}
