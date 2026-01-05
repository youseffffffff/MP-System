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
using MPUI.Settings;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace MPUI
{
    public partial class ctrlLogin : UserControl
    {
        public string Password;
        public string UserName;


        public class clsLoginInfo : EventArgs
        {
            public clsCurrentUser.enLoginType UserType { get; set; }
            public clsPerson.clsPersonDTO Person { get; set; }
            public clsLoginInfo(clsCurrentUser.enLoginType e, clsPerson.clsPersonDTO personID)
            {
                this.UserType = e;
                this.Person = personID;
            }
        }

        public delegate void LoginEventHandler(object sender, clsLoginInfo e);
        public event LoginEventHandler OnLoginSuccessful;

        public ctrlLogin()
        {
            InitializeComponent();
            reset();

        }

        private void reset()
        {

            clsCurrentUser.person = null;
            clsCurrentUser.Seller = null;
            clsCurrentUser.Buyer = null;

            clsCurrentUser.UnHashedPassword = "";
            Password = "";
            UserName = "";

        }
        private async void btnLogin_Click(object sender, EventArgs e)
        {
            clsFormat.InSound.Play();

            reset();


            //check if buyer or seller
            if (rbBuyer.Checked == false && rbSeller.Checked == false)
            {
                MessageBox.Show("Please Select Account Type", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(txtUserName.Text))
            {
                MessageBox.Show("Please Enter The User Name", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("Please Enter The Password", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }




            if (rbBuyer.Checked)
            {
                clsCurrentUser.Buyer = await clsBuyer.GetBuyerByUserNameAndPassword(txtUserName.Text, txtPassword.Text);
            }
            else if (rbSeller.Checked)
            {
                clsCurrentUser.Seller = await clsSeller.GetSellerByUserNameAndPassword(txtUserName.Text, txtPassword.Text);
            }

            if (clsCurrentUser.Buyer != null || clsCurrentUser.Seller != null)
            {
                if (RememberMe.Checked)
                {

                    if (clsRememberMe.SetValue(txtUserName.Text, txtPassword.Text))
                    {

                    }

                }
                else
                {
                    if (clsRememberMe.DeleteValue())
                    {

                    }
                }

                clsCurrentUser.UnHashedPassword = txtPassword.Text;

                if (clsCurrentUser.Buyer != null)
                {
                    clsLoginInfo info = new clsLoginInfo(clsCurrentUser.enLoginType.Buyer, await clsPerson.GetPersonByID(clsCurrentUser.Buyer.PersonID));
                    clsCurrentUser.User = clsCurrentUser.enLoginType.Buyer;
                    OnLoginSuccessful?.Invoke(clsCurrentUser.Buyer, info);
                }
                else if (clsCurrentUser.Seller != null)
                {
                    if (!clsCurrentUser.Seller.IsActive)
                    {
                        MessageBox.Show("Your Seller Account is Deactivated. Please Contact Support.", "Account Deactivated", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    clsLoginInfo info = new clsLoginInfo(clsCurrentUser.enLoginType.Seller, await clsPerson.GetPersonByID(clsCurrentUser.Seller.PersonID));
                    clsCurrentUser.User = clsCurrentUser.enLoginType.Seller;

                    OnLoginSuccessful?.Invoke(clsCurrentUser.Seller, info);
                }


    
            }
            else
            {
                MessageBox.Show("Incurrect UserName Or Password", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ctrlLogin_Load(object sender, EventArgs e)
        {

            if (clsRememberMe.GetValue(ref UserName, ref Password))
            {
                txtPassword.Text = Password;
                txtUserName.Text = UserName;

            }
            else
            {

            }
        }

        private void btnNewAcoount_Click(object sender, EventArgs e)
        {
            clsFormat.InSound.Play();
            //check if buyer or seller
            if (rbBuyer.Checked == false && rbSeller.Checked == false)
            {
                MessageBox.Show("Please Select Account Type", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (rbBuyer.Checked)
            {
                frmAddNewOrEditBuyer form = new frmAddNewOrEditBuyer();
                form.ShowDialog();
            }
            else if (rbSeller.Checked)
            {
                //frmAddNewOrEditSeller form = new frmAddNewOrEditSeller();
                //form.ShowDialog();
            }

        }

        private void ctrlLogin_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnLogin.PerformClick();
            }
        }

        private void rbBuyer_CheckedChanged(object sender, EventArgs e)
        {
            clsFormat.InSound.Play();

        }

        private void rbSeller_CheckedChanged(object sender, EventArgs e)
        {
            clsFormat.InSound.Play();

        }

 

        private void btnNewAcoount_Click(object sender, KeyEventArgs e)
        {

        }
    }
}
