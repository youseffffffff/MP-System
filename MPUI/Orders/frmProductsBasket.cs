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
using MPUI.Pyments;
using MPUI.Settings;
using static MPUI.AllDTOs.clsProductItem;

namespace MPUI.Orders
{
    public partial class frmProductsBasket : frmFormFormat
    {


        private int _OrderID;


        List<clsProductItemDTO> ProductsItems;
        clsOrder.clsOrderDTO Order;

        public frmProductsBasket(int OrderID)
        {
            _OrderID = OrderID;

            InitializeComponent();

            btnShipping.BackColor = clsFormat.ColorButton;



        }

        public void SetEnabled(bool b)
        {
            btnShipping.Enabled = b;
            flowLayoutPanel1.Enabled = b;
            lblTotalPrice.Enabled = b;
            lblTotalPriceInfo.Enabled = b;

        }
        private async void frmProductBasket_Load(object sender, EventArgs e)
        {
            flowLayoutPanel1.Controls.Clear();

            Order = await clsOrder.GetOrderByID(_OrderID);

            ProductsItems = await clsProductItem.GetAllProductItemsByOrderID(_OrderID);

            if(Order.Status != clsOrder.enStatus.Pending)
            {
                SetEnabled(false);
            }

            if (ProductsItems is null)
            {
                MessageBox.Show("There Is No Product Items.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }


            foreach (var item in ProductsItems)
            {
                var ctrl = new ctrlModifyProductItem(item.ProductItemID);

                ctrl.OnModify += frmProductBasket_Load;

                flowLayoutPanel1.Controls.Add(ctrl);
            }

            lblTotalPriceInfo.Text = Order.TotalAmount.ToString() + "$";
            lblOrderStatusInfo.Text = Order.Status.ToString();

        }



        //Emplement Pyment Methods
        private async void btnShipping_Click(object sender, EventArgs e)
        {
            clsFormat.InSound.Play();

            frmPayment frm = new frmPayment(Order);

            frm.ShowDialog();

            frmProductBasket_Load(null, null);
        }
    }
}
