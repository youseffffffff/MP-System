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

namespace MPUI.Products
{
    public partial class ctrlSelectQuantityAndTotalprice : UserControl
    {
        public ctrlSelectQuantityAndTotalprice()
        {
            InitializeComponent();
        }

        private void ctrlSelectQuantityAndTotalprice_KeyPress(object sender, KeyPressEventArgs e)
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
    }
}
