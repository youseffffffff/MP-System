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
using MPUI.Settings;

namespace MPUI.Buyers
{
    public partial class frmAddNewOrEditBuyer : frmFormFormat
    {

        public enum enMode { AddNew = 0, Update = 1 };
        public enMode _Mode = enMode.AddNew;

        private int _BuyerID = -1;


        public frmAddNewOrEditBuyer()
        {
            InitializeComponent();

            _Mode = enMode.AddNew;

            _BuyerID = -1;

            btnSave.BackColor = clsFormat.ColorButton;
                        
        }
        public void Close()
        {
            this.Close();
        }
        public frmAddNewOrEditBuyer(int BuyerID)
        {
            InitializeComponent();

            _Mode = enMode.Update;

            _BuyerID = BuyerID;

            btnSave.BackColor = this.BackColor;

        }

        private async void frmAddNewOrEditBuyer_Load(object sender, EventArgs e)
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    {

                        BuyerDetail.Clear();

                        lblTitle.Text = "Add New Buyer";

                        break;
                    }
                case enMode.Update:
                    {
                        try
                        {
                            if (!await BuyerDetail.Fill(_BuyerID))
                            {
                                MessageBox.Show("Error Loading Buyer Information", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                this.Close();
                                return;

                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error Loading Buyer Information\r\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            this.Close();
                            return;
                        }

                        lblTitle.Text = "Edit Buyer Information";

                        break;
                    }
            }

        }



        private async void btnSave_Click(object sender, EventArgs e)
        {
            clsFormat.InSound.Play();

            if (!BuyerDetail.ValidateFields()) return;

            switch (_Mode)
            {
                case enMode.AddNew:
                    {
                        clsPerson.clsPersonDTO person = await clsPerson.AddPerson(BuyerDetail.person);

                        if (person == null)
                        {
                            MessageBox.Show("Error Adding Person Information", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        else
                        {
                            BuyerDetail.SetPersonID(person.PersonID);

                            clsBuyer.clsBuyerDTO buyer =await clsBuyer.AddBuyer(BuyerDetail.buyer);

                            if (buyer == null)
                            {
                                MessageBox.Show("Error Adding Buyer Information", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                            else
                            {
                                BuyerDetail.SetBuyerID(buyer.BuyerID);

                                MessageBox.Show("Buyer Information Added Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }




                        break;
                    }
                case enMode.Update:
                    {
                        bool IsPersonUpdatedSuccessful = await clsPerson.UpdatePerson(BuyerDetail.person);

                        if (!IsPersonUpdatedSuccessful)
                        {
                            MessageBox.Show("Error Updating Person Information", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        else
                        {
                            //BuyerDetail.SetPersonID(BuyerDetail._buyer.BuyerID);

                            bool IsBuyerUpdatedSuccessful = await clsBuyer.UpdateBuyer(BuyerDetail.buyer);

                            if (!IsBuyerUpdatedSuccessful)
                            {
                                MessageBox.Show("Error Updating Buyer Information", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                            else
                            {
                                MessageBox.Show("Buyer Information Updated Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }


                        break;
                    }
            }
        }
    }
}
