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
using MPUI.Orders;
using MPUI.Properties;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static MPUI.AllDTOs.clsProductItem;

namespace MPUI.Pyments
{
    public partial class ctrlShortOrderDetails : UserControl
    {

        int _OrderID;
        clsOrder.clsOrderDTO _Order;
        public ctrlShortOrderDetails(int OrderID)
        {
            InitializeComponent();

            _OrderID = OrderID;

        }



        private async void ctrlShortOrderDetails_Load(object sender, EventArgs e)
        {
            _Order = await clsOrder.GetOrderByID(_OrderID);


            lblTotalPrice.Text = $"Total Price => {Math.Round(_Order.TotalAmount, 5)}$";
            grbOrderInto.Text = $"Order ID: {_Order.OrderID}";
            lblStatus.Text = $"Status => {_Order.Status.ToString()}";


            List<clsProductItemDTO> ProductItems = await clsProductItem.GetAllProductItemsByOrderID(_OrderID);

            List<PictureBox> productImages = new List<PictureBox> { imgProductImage1, imgProductImage2, imgProductImage3, imgProductImage4 };


            int imgcount = 0;
            foreach (var item in ProductItems.Take(4).ToList())
            {
                List<Image> productImage = await clsImage.GetProductImages(item.ProductID);
                productImages[imgcount].Image = productImage.FirstOrDefault();
                imgcount++;
            }




        }

        private void btnShowDetails_Click(object sender, EventArgs e)
        {

        }

        private void ShowDetails_Click(object sender, EventArgs e)
        {
            frmProductsBasket frm = new frmProductsBasket(_OrderID);            
            
            //frm.SetEnabled(_Order.Status == clsOrder.enStatus.Pending);

            frm.ShowDialog();
        }
    }
}
