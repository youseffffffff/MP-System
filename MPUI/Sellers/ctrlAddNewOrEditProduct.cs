using System.Data;
using System.Diagnostics.Metrics;
using System.Windows.Forms;
using MPUI.AllDTOs;
using MPUI.Login;

namespace MPUI.Sellers
{
    public partial class ctrlAddNewOrEditProduct : UserControl
    {


        private clsProduct.clsProductDTO? _product;
        private clsSeller.clsSellerDTO? _seller;
        private clsPerson.clsPersonDTO? _person;
        public List<clsImage.clsImageDTO> imagesProduct = new List<clsImage.clsImageDTO>();



        public int productID =-1;
        public clsProduct.clsProductDTO product
        {
            get
            {
                if (!IsValidForm())
                {
                    return null;
                }

                _product = new clsProduct.clsProductDTO(
                    productID: productID,
                    productName: lblProductNameInfo.Text,
                    QuantityInStock: int.Parse(lblQuantityInStockInfo.Text),
                    description: lblDescriptionInfo.Text,
                    price: decimal.Parse(lblPriceInfo.Text),
                    categoryID: Categories.FirstOrDefault(c => c.CategoryName == cmbCategory.Text).CategoryID,
                    sellerID: _seller.SellerID
                    );
                return _product;
            }
        }
        public clsSeller.clsSellerDTO seller
        {
            get
            {
                return _seller?? clsCurrentUser.Seller;
            }
            set { seller = value ?? clsCurrentUser.Seller; }

        }
        public clsPerson.clsPersonDTO person
        {
            get
            {
                return _person?? clsCurrentUser.person;
            }
            set { person = value ?? clsCurrentUser.person; }

        }
    
        

        public ctrlAddNewOrEditProduct()
        {
            InitializeComponent();

        }

        private async void LoadImages(List<string> imagePaths)
        {
            TapImages.TabPages.Clear();


            foreach (var img in imagePaths)
            {
                TabPage tabPage = new TabPage("Image " + (TapImages.TabPages.Count + 1));
                PictureBox pictureBox = new PictureBox();
                pictureBox.Image = await clsImage.GetImageByLink(img);
                pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
                pictureBox.Dock = DockStyle.Fill;

                tabPage.Controls.Add(pictureBox);

                TapImages.TabPages.Add(tabPage);
            }

        }

        public async Task<bool> Load(int ProductID)
        {
            try
            {
                _product = await clsProduct.GetProductByID(ProductID);
                _seller = await clsSeller.GetSellerByID(_product.SellerID);
                _person = await clsPerson.GetPersonByID(_seller.PersonID);


                if (_product != null)
                {
                    lblProductNameInfo.Text = _product.ProductName.ToString();
                    lblSellerNameInfo.Text = _person.FullName.ToString();
                    lblPriceInfo.Text = _product.Price.ToString();
                    lblQuantityInStockInfo.Text = _product.QuantityInStock.ToString();
                    lblDescriptionInfo.Text = _product.Description.ToString();
                    imagesProduct = await clsImage.GetAllImagesForProduct(_product.ProductID);
                    if(imagesProduct is null)
                    {
                        imagesProduct = new List<clsImage.clsImageDTO>();
                    }
                    productID = _product.ProductID;
                    cmbCategory.SelectedIndex = cmbCategory.FindString(Categories.FirstOrDefault(c => c.CategoryID == _product.CategoryID).CategoryName);


                    if (imagesProduct != null && imagesProduct.Count > 0)
                    {
                        List<string> imagePaths = imagesProduct.Select(img => img.ImageLink).ToList();
                        LoadImages(imagePaths);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;

            }

            return true;
        }
        public void Clear()
        {
            lblProductNameInfo.Text = "";
            lblPriceInfo.Text = "";
            lblQuantityInStockInfo.Text = "";
            lblDescriptionInfo.Text = "";
            lblSellerNameInfo.Text = clsCurrentUser.person.FullName.ToString();

            TapImages.TabPages.Clear();

            grb_Enter(null, null);
        }


        private void resetImageOrder()
        {
            int order = 1;
            foreach(TabPage page in TapImages.TabPages)
            {
                page.Text = $"Image {order}";
                order++;
            }
        }
        private void RemoveImage_Click(object sender, EventArgs e)
        {
            if (TapImages.TabPages.Count == 0)
                return;

            if (TapImages.SelectedIndex < 0 || TapImages.SelectedIndex >= TapImages.TabPages.Count)
                return;

            if (MessageBox.Show("Are you sure you want to delete this image?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                return;


            //if (clsImage.DeleteImageByProductIDAndIndex(product.ProductID, TapImages.SelectedIndex).Result == false)
            //{
            //    MessageBox.Show("Failed to delete the image from the database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    return;
            //}

            int index = TapImages.SelectedIndex;

            TapImages.TabPages.RemoveAt(index);
            imagesProduct.RemoveAt(index);

            resetImageOrder();
        }

        string selectedFile;
        int counter = 1;
        private async void AddImage_Click(object sender, EventArgs e)
        {
            try
            {



                Thread t = new Thread(() =>
                {
                    if (openFileDialog1.ShowDialog() == DialogResult.OK)
                    {
                        selectedFile = openFileDialog1.FileName;

                        this.Invoke(new Action(async () =>
                        {
                            var uploadedImageLink = await clsImage.GetImageByLink(selectedFile);
                            if (uploadedImageLink is null)
                            {
                                MessageBox.Show("Failed to upload image.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }


                            clsImage.clsImageDTO image = new clsImage.clsImageDTO
                            (
                                -1,
                                selectedFile,
                                _product != null ? _product.ProductID : -1,
                                counter
                                );

                            imagesProduct.Add(image);

                            List<string> imagePaths = imagesProduct.Select(img => img.ImageLink).ToList();

                            LoadImages(imagePaths);
                        }));
                    }

                    counter++;

                });



                t.SetApartmentState(ApartmentState.STA);


                await Task.Run(() => t.Start());


            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public bool IsValidForm()
        {

            if (string.IsNullOrEmpty(lblProductNameInfo.Text))
            {
                MessageBox.Show("Please enter Product Name", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (!decimal.TryParse(lblPriceInfo.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Please enter a valid Price", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (!int.TryParse(lblQuantityInStockInfo.Text, out int quantity) || quantity < 0)
            {
                MessageBox.Show("Please enter a valid Quantity In Stock", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (string.IsNullOrEmpty(lblDescriptionInfo.Text))
            {
                MessageBox.Show("Please enter Description", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (TapImages.TabPages.Count == 0)
            {
                MessageBox.Show("Please add at least one image", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private void lblQuantityInStockInfo_KeyPress(object sender, KeyPressEventArgs e)
        {
            // يسمح فقط بالأرقام ومفاتيح التحكم مثل Backspace
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // يمنع إدخال الحرف
            }
        }


        List<clsProductCategory.clsProductCategoryDTO> Categories = new List<clsProductCategory.clsProductCategoryDTO>();
        private async void grb_Enter(object sender, EventArgs e)
        {
            cmbCategory.Items.Clear();

            var categories = await clsProductCategory.GetAllProductCategories();
            foreach (var category in categories)
            {
                if (cmbCategory.Items.Contains(category.CategoryName) == false)
                {
                    Categories.Add(category);
                    cmbCategory.Items.Add(category.CategoryName);
                }
            }

            _person = clsCurrentUser.person;
            _seller = clsCurrentUser.Seller;


        }
    }
}
