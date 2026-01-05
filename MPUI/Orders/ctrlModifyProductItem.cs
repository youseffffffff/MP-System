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
using MPUI.Products;
using MPUI.Properties;
using MPUI.Sellers;
using MPUI.Settings;

namespace MPUI.Orders
{
    public partial class ctrlModifyProductItem : UserControl
    {

        public delegate void WhenModify(object sender, EventArgs e);
        public event WhenModify OnModify;

        private int _ProductItemID;

        public clsProductItem.clsProductItemDTO productItem;
        public clsProduct.clsProductDTO product;
        public clsOrder.clsOrderDTO order;
        public ctrlModifyProductItem(int ProductItemID)
        {
            InitializeComponent();

            _ProductItemID = ProductItemID;

        }

        private async void ctrlProductItem_Load(object sender, EventArgs e)
        {


            this.productItem = await clsProductItem.GetProductItemByID(_ProductItemID);

            this.product = await clsProduct.GetProductByID(productItem.ProductID);

            this.order = await clsOrder.GetOrderByID(productItem.OrderID);

            if (await FillInfo())
            {

            }

        }

        public async Task<bool> FillInfo()
        {


            if (this.productItem is null)
            {
                MessageBox.Show("Failed to load product item details. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            lblTotalPriceInfo.Text = Math.Round(this.productItem.TotalItemsPrice,5).ToString() + "$";


            if (this.order.Status == clsOrder.enStatus.Pending)            
                QuantityInfo.Maximum = this.product.QuantityInStock;



            QuantityInfo.Value = this.productItem.Quantity;



            var res = await clsImage.GetProductImages(this.productItem.ProductID);

            imgProductImage.Image = res.FirstOrDefault()?? Resources.icons8_no_image_48;



            return true;
        }



        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            lblTotalPriceInfo.Text = Math.Round((Convert.ToInt32(QuantityInfo.Value) * productItem.Price),5).ToString() + "$";
        }

        private void ctrlModifyProductItem_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Up)
            {
                QuantityInfo.Value += 1;
            }
            else if (e.KeyChar == (char)Keys.Down)
            {
                if (QuantityInfo.Value > 0)
                {
                    QuantityInfo.Value -= 1;
                }
            }
        }

        private void detailsToolStripMenuItem_Click(object sender, EventArgs e)
        {   
            clsFormat.InSound.Play();

            frmProductDetail addProduct = new frmProductDetail(this.productItem.ProductID);
            addProduct.ShowDialog();
            OnModify?.Invoke(this, null);
        }

        private async void modifyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsFormat.InSound.Play();
            this.productItem.TotalItemsPrice = Convert.ToInt32(QuantityInfo.Value) * productItem.Price;
            this.productItem.Quantity = Convert.ToInt32(QuantityInfo.Value);

            if (await clsProductItem.UpdateProductItem(this.productItem))
            {
                MessageBox.Show("Product item details modified successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);


                OnModify?.Invoke(this, null);
            }
            else
            {
                MessageBox.Show("Failed to modify product item details. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
