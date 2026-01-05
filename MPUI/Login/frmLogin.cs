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
using MPUI.Main;
using MPUI.Settings;

namespace MPUI.Login
{
    public partial class frmLogin : frmFormFormat
    {
        public frmLogin()
        {
            InitializeComponent();

            ctrlLogin1.OnLoginSuccessful += CtrlLogin_LoginSuccessful;

            //ImageScreen.Image = SetImageOpacity(ImageScreen.Image, 0.4f);

        }

        private void CtrlLogin_LoginSuccessful(object sender, ctrlLogin.clsLoginInfo e)
        {


            clsCurrentUser.User = e.UserType;

            clsCurrentUser.person = e.Person;

            switch (e.UserType)
            {
                case clsCurrentUser.enLoginType.Buyer:
                    {
                        frmMain main = new frmMain(((clsBuyer.clsBuyerDTO)sender));
                        main.ShowDialog();
                        break;
                    }
                case clsCurrentUser.enLoginType.Seller:
                    {
                        frmMain main = new frmMain(((clsSeller.clsSellerDTO)sender));
                        main.ShowDialog();
                        break;
                    }
            }


            frmLogin_Load(null, null);

        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

        }

        private void ctrlLogin1_Load(object sender, EventArgs e)
        {

        }
    }
}
