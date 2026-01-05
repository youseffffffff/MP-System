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

namespace MPUI.Buyers
{
    public partial class ctrlAddNewOrEditBuyer : UserControl
    {


        public clsPerson.clsPersonDTO person
        {
            get
            {

                int id =
                    lblPersonIDInfo.Text.All(i => char.IsDigit(i)) ?
                    Convert.ToInt32(lblPersonIDInfo.Text) : -1;

                return new clsPerson.clsPersonDTO(
                    id,
                    txtFullNameInfo.Text,
                    txtEmailInfo.Text,
                    txtPhoneInfo.Text,
                    txtAddressInfo.Text,
                    txtUserNameInfo.Text,
                    txtPasswordInfo.Text = string.IsNullOrWhiteSpace(txtPasswordInfo.Text) ? clsCurrentUser.UnHashedPassword : txtPasswordInfo.Text,
                    dtDateOfBirthInfo.Value
                    );
            }

            set
            {
                try
                {
                    person = value;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed To Load Data", "Casting Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
        }
        public clsBuyer.clsBuyerDTO buyer
        {
            get
            {
                int id =    
                    lblBuyerIDInfo.Text.All(i => char.IsDigit(i)) ?    
                    Convert.ToInt32(lblBuyerIDInfo.Text) : -1;


                return new clsBuyer.clsBuyerDTO(
                    Convert.ToInt32(id),
                    Convert.ToInt32(lblPersonIDInfo.Text)
                    );
            }
            set
            {
                try
                {
                    buyer = value;
                }
                catch(Exception ex)
                {
                    MessageBox.Show("Failed To Load Data", "Casting Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
        }

        public ctrlAddNewOrEditBuyer()
        {
            InitializeComponent();
            dtDateOfBirthInfo.MaxDate = DateTime.Now.AddYears(-18);

        }



        clsBuyer.clsBuyerDTO buyerResponse = null;
        clsPerson.clsPersonDTO personResponse = null;
        public async Task<bool> Fill(int BuyerID)
        {



            try
            {
                buyerResponse = await clsBuyer.GetBuyerByID(BuyerID);

                if (buyerResponse != null)
                {
                    personResponse = await clsPerson.GetPersonByID(buyerResponse.PersonID);
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("Error In Load Data", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;

            }

            if (buyerResponse == null || personResponse == null)
            {
                MessageBox.Show("Buyer Not Found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            lblPersonIDInfo.Text = personResponse.PersonID.ToString();
            lblBuyerIDInfo.Text = buyerResponse.BuyerID.ToString();
            txtFullNameInfo.Text = personResponse.FullName;
            txtEmailInfo.Text = personResponse.Email;
            txtPhoneInfo.Text = personResponse.Phone;
            txtAddressInfo.Text = personResponse.Address;
            txtUserNameInfo.Text = personResponse.UserName;
            //txtPasswordInfo.Text = personResponse.Password;
            dtDateOfBirthInfo.Value = personResponse.DateOfBirth;

            return true;
        }
        public void Clear()
        {
            lblPersonIDInfo.Text = "????";
            lblBuyerIDInfo.Text = "????";
            txtFullNameInfo.Text = "";
            txtEmailInfo.Text = "";
            txtPhoneInfo.Text = "";
            txtAddressInfo.Text = "";
            txtUserNameInfo.Text = "";
            txtPasswordInfo.Text = "";
            dtDateOfBirthInfo.Value = DateTime.Now.AddYears(-20);
        }
        public bool ValidateFields()
        {
            if (string.IsNullOrEmpty(txtFullNameInfo.Text))
            {
                MessageBox.Show("Please Enter Full Name", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (string.IsNullOrEmpty(txtEmailInfo.Text))
            {
                MessageBox.Show("Please Enter Email", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (!clsPerson.IsValidEmail(txtEmailInfo.Text))
            {
                MessageBox.Show("Please Enter Valid Email", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (string.IsNullOrEmpty(txtPhoneInfo.Text))
            {
                MessageBox.Show("Please Enter Phone", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (string.IsNullOrEmpty(txtAddressInfo.Text))
            {
                MessageBox.Show("Please Enter Address", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (string.IsNullOrEmpty(txtUserNameInfo.Text))
            {
                MessageBox.Show("Please Enter User Name", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            //if (string.IsNullOrEmpty(txtPasswordInfo.Text))
            //{
            //    MessageBox.Show("Please Enter Password", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    return false;
            //}

            return true;
        }

        public void SetPersonID(int PersonID)
        {
            lblPersonIDInfo.Text = PersonID.ToString();
        }
        public void SetBuyerID(int BuyerID)
        {
            lblBuyerIDInfo.Text = BuyerID.ToString();
        }

        private void txtPhoneInfo_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPhoneInfo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
