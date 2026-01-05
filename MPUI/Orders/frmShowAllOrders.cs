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

namespace MPUI.Buyers
{
    public partial class frmShowAllOrders : frmFormFormat
    {

        private int _BuyerID;
        public frmShowAllOrders(int BuyerID)
        {

            InitializeComponent();
            _BuyerID = BuyerID;

        }

        private async void frmShowAllOrders_Load(object sender, EventArgs e)
        {
            List<clsOrder.clsOrderDTO> res = await clsOrder.GetAllOrdersOfBuyer(_BuyerID);

            foreach(clsOrder.clsOrderDTO item in res)
            {
                ctrlShortOrderDetails order = new ctrlShortOrderDetails(item.OrderID);
                flowLayoutPanel1.Controls.Add(order);
            }
        }
    }
}
