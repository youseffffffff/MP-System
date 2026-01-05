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
    public partial class frmOrderProduct : frmFormFormat
    {

        public clsProduct.clsProductDTO Product;
        clsOrder.clsOrderDTO order;

        public frmOrderProduct(clsProduct.clsProductDTO Product)
        {
            this.Product = Product;

            InitializeComponent();

            ctrlShortcutProductDetails1.ProductID = Product.ProductID;
            ctrlShortcutProductDetails1.Product = Product;


            btnOrder.BackColor = clsFormat.ColorButton;

        }






        // Change This Code And Fix The Bugs And Make it In Business Layer To Usebility
        private async void btnOrderClick(object sender, EventArgs e)
        {
            clsFormat.InSound.Play();

            if (QuantityInfo.Value <= 0)
            {
                MessageBox.Show("Please select a quantity greater than zero.", "Invalid Quantity", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }



            clsProductItem.clsProductItemDTO ProductItem = new clsProductItem.clsProductItemDTO
            (
                -1,
                Convert.ToInt32(QuantityInfo.Value),
                (double)ctrlShortcutProductDetails1.Product.Price,
                ctrlShortcutProductDetails1.ProductID,
                order.OrderID,
                (double)(Convert.ToInt32(QuantityInfo.Value) * ctrlShortcutProductDetails1.Product.Price)
            );


            if (await clsProductItem.AddProductItem(ProductItem) is not null)
            {
                MessageBox.Show("Product added to your order successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Failed to add product to your order. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }



        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            lblTotalPriceInfo.Text = (ctrlShortcutProductDetails1.Product.Price * Convert.ToInt32(QuantityInfo.Value)).ToString();
        }




        async Task<int> setQuantityEange(int OrderID)
        {

            var items = await clsProductItem.GetAllProductItemsByOrderID(OrderID);
            if (items is null) return 0;

            int NumberToRemoveFromQuantity = 0;

            foreach (var item in items)
            {
                if(item.ProductID == Product.ProductID)
                {
                    NumberToRemoveFromQuantity = item.Quantity;
                }

            }
            return NumberToRemoveFromQuantity;
        }
        private async void frmOrderProduct_Load(object sender, EventArgs e)
        {

            order = await clsOrder.GetPendingOrderByBuyerID(clsCurrentUser.Buyer.BuyerID);

            if (order == null)
            {
                order = new clsOrder.clsOrderDTO
                (
                    -1,
                    clsCurrentUser.Buyer.BuyerID,
                    DateTime.Now,
                    0,
                    clsOrder.enStatus.Pending
                );

                if (await clsOrder.AddOrder(order) is null)
                {
                    MessageBox.Show("Failed to create a new order. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }





            QuantityInfo.Maximum = this.Product.QuantityInStock - await setQuantityEange(order.OrderID);

        }

        private void frmOrderProduct_KeyPress(object sender, KeyPressEventArgs e)
        {



        }
    }
}
