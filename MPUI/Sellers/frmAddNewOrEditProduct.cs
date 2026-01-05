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
using MPUI.Settings;

namespace MPUI.Sellers
{
    public partial class frmAddNewOrEditProduct : frmFormFormat
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode _Mode = enMode.AddNew;

        private int _ProductID = -1;


        public frmAddNewOrEditProduct(int ProductID)
        {
            InitializeComponent();

            _Mode = enMode.Update;

            _ProductID = ProductID;

            btnSave.BackColor = this.BackColor;

        }
        public frmAddNewOrEditProduct()
        {
            InitializeComponent();

            _Mode = enMode.AddNew;

            btnSave.BackColor = clsFormat.ColorButton;
        }



        private async void resetProductImages()
        {
            var Imagesres = await clsImage.GetAllImagesForProduct(_ProductID);

            //Add -1 Instead _ProductID
            if ((!await clsImage.DeleteAllImagesForProduct(_ProductID) && _Mode == enMode.Update) && Imagesres is not null)
            {
                MessageBox.Show("Error Adding product Image", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int imageorder = 1;

            foreach (var img in ctrlAddNewOrEditProduct1.imagesProduct)
            {
                img.ProductID = _ProductID;
                img.ImageOrder = imageorder;
                var addedImage = await clsImage.AddImage(img);
                if (addedImage == null)
                {
                    MessageBox.Show("Error Adding product Image", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;

                }

                imageorder++;

            }
            imageorder = 1;

        }
        private async void btnSave_Click(object sender, EventArgs e)
        {
            clsFormat.InSound.Play();

            if (!ctrlAddNewOrEditProduct1.IsValidForm()) return;

            switch (_Mode)
            {
                case enMode.AddNew:
                    {
                        clsProduct.clsProductDTO product = await clsProduct.AddProduct(ctrlAddNewOrEditProduct1.product);

                        if (product == null)
                        {
                            MessageBox.Show("Error Adding product Information", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        else
                        {
                            ctrlAddNewOrEditProduct1.productID = product.ProductID;
                            _ProductID = product.ProductID;

                            resetProductImages();



                            MessageBox.Show("product Added Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            _Mode = enMode.Update;

                        }




                        break;
                    }
               
                case enMode.Update:                    
                    {
                        ctrlAddNewOrEditProduct1.productID = _ProductID;

                        bool IsProductUpdatedSuccessful = await clsProduct.UpdateProduct(ctrlAddNewOrEditProduct1.product);

                        if (!IsProductUpdatedSuccessful)
                        {
                            MessageBox.Show("Error Updating Product Information", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;
                        }
                        else
                        {

                            resetProductImages();

                            MessageBox.Show("Buyer Information Updated Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            break;

                        }
                        break;
                    }
            }

            frmAddNewOrEditProduct_Load(null, null);
        }

        private async void frmAddNewOrEditProduct_Load(object sender, EventArgs e)
        {

            ctrlAddNewOrEditProduct1.Clear();

            switch (_Mode)
            {
                case enMode.AddNew:
                    {

                        

                        lblTitle.Text = "Add New Product";

                        break;
                    }
                case enMode.Update:
                    {
                        try
                        {
                            if (!await ctrlAddNewOrEditProduct1.Load(_ProductID))
                            {
                                MessageBox.Show("Error Loading Product Information", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                this.Close();
                                return;

                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error Loading Product Information\r\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            this.Close();
                            return;
                        }

                        lblTitle.Text = "Edit Product Information";

                        break;
                    }
            }

        }
    }
}
