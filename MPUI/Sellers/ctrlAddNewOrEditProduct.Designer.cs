namespace MPUI.Sellers
{
    partial class ctrlAddNewOrEditProduct
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            grbImages = new GroupBox();
            ImageMenue = new ContextMenuStrip(components);
            Order = new ToolStripMenuItem();
            Review = new ToolStripMenuItem();
            TapImages = new TabControl();
            tabPage3 = new TabPage();
            tabPage4 = new TabPage();
            grb = new GroupBox();
            cmbCategory = new ComboBox();
            lblCategory = new Label();
            lblDescriptionInfo = new TextBox();
            lblDescription = new Label();
            lblQuantityInStockInfo = new TextBox();
            lblSellerNameInfo = new TextBox();
            lblQuantityInStock = new Label();
            lblPriceInfo = new TextBox();
            lblProductNameInfo = new TextBox();
            lblPrice = new Label();
            lblSellerName = new Label();
            lblProductName = new Label();
            openFileDialog1 = new OpenFileDialog();
            grbImages.SuspendLayout();
            ImageMenue.SuspendLayout();
            TapImages.SuspendLayout();
            grb.SuspendLayout();
            SuspendLayout();
            // 
            // grbImages
            // 
            grbImages.ContextMenuStrip = ImageMenue;
            grbImages.Controls.Add(TapImages);
            grbImages.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            grbImages.ForeColor = SystemColors.ControlLight;
            grbImages.Location = new Point(1063, 24);
            grbImages.Margin = new Padding(3, 2, 3, 2);
            grbImages.Name = "grbImages";
            grbImages.Padding = new Padding(3, 2, 3, 2);
            grbImages.Size = new Size(365, 362);
            grbImages.TabIndex = 16;
            grbImages.TabStop = false;
            grbImages.Text = "Images";
            // 
            // ImageMenue
            // 
            ImageMenue.ImageScalingSize = new Size(32, 32);
            ImageMenue.Items.AddRange(new ToolStripItem[] { Order, Review });
            ImageMenue.Name = "ProductMenue";
            ImageMenue.Size = new Size(205, 80);
            ImageMenue.Text = "Product Menue";
            // 
            // Order
            // 
            Order.Name = "Order";
            Order.Size = new Size(204, 38);
            Order.Text = "Delete";
            Order.Click += RemoveImage_Click;
            // 
            // Review
            // 
            Review.Name = "Review";
            Review.Size = new Size(204, 38);
            Review.Text = "Add Image";
            Review.Click += AddImage_Click;
            // 
            // TapImages
            // 
            TapImages.ContextMenuStrip = ImageMenue;
            TapImages.Controls.Add(tabPage3);
            TapImages.Controls.Add(tabPage4);
            TapImages.Font = new Font("Comic Sans MS", 7.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TapImages.Location = new Point(10, 30);
            TapImages.Name = "TapImages";
            TapImages.SelectedIndex = 0;
            TapImages.Size = new Size(343, 324);
            TapImages.TabIndex = 22;
            // 
            // tabPage3
            // 
            tabPage3.ContextMenuStrip = ImageMenue;
            tabPage3.ForeColor = Color.Transparent;
            tabPage3.Location = new Point(8, 44);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(327, 272);
            tabPage3.TabIndex = 0;
            tabPage3.Text = "tabPage3";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // tabPage4
            // 
            tabPage4.ContextMenuStrip = ImageMenue;
            tabPage4.Location = new Point(8, 44);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(3);
            tabPage4.Size = new Size(327, 272);
            tabPage4.TabIndex = 1;
            tabPage4.Text = "tabPage4";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // grb
            // 
            grb.Controls.Add(cmbCategory);
            grb.Controls.Add(lblCategory);
            grb.Controls.Add(lblDescriptionInfo);
            grb.Controls.Add(lblDescription);
            grb.Controls.Add(lblQuantityInStockInfo);
            grb.Controls.Add(lblSellerNameInfo);
            grb.Controls.Add(lblQuantityInStock);
            grb.Controls.Add(lblPriceInfo);
            grb.Controls.Add(grbImages);
            grb.Controls.Add(lblProductNameInfo);
            grb.Controls.Add(lblPrice);
            grb.Controls.Add(lblSellerName);
            grb.Controls.Add(lblProductName);
            grb.Font = new Font("Comic Sans MS", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grb.ForeColor = SystemColors.HighlightText;
            grb.Location = new Point(12, -2);
            grb.Name = "grb";
            grb.Size = new Size(1429, 384);
            grb.TabIndex = 20;
            grb.TabStop = false;
            grb.Text = "Info";
            grb.Enter += grb_Enter;
            // 
            // cmbCategory
            // 
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(224, 221);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(827, 48);
            cmbCategory.TabIndex = 26;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Tempus Sans ITC", 7.875F, FontStyle.Bold);
            lblCategory.Location = new Point(93, 221);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(125, 27);
            lblCategory.TabIndex = 24;
            lblCategory.Text = "Category =>";
            // 
            // lblDescriptionInfo
            // 
            lblDescriptionInfo.BackColor = SystemColors.HighlightText;
            lblDescriptionInfo.Font = new Font("Times New Roman", 9F, FontStyle.Italic);
            lblDescriptionInfo.Location = new Point(224, 276);
            lblDescriptionInfo.Margin = new Padding(3, 2, 3, 2);
            lblDescriptionInfo.Multiline = true;
            lblDescriptionInfo.Name = "lblDescriptionInfo";
            lblDescriptionInfo.Size = new Size(827, 103);
            lblDescriptionInfo.TabIndex = 23;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Tempus Sans ITC", 7.875F, FontStyle.Bold);
            lblDescription.Location = new Point(71, 276);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(147, 27);
            lblDescription.TabIndex = 9;
            lblDescription.Text = "Description =>";
            // 
            // lblQuantityInStockInfo
            // 
            lblQuantityInStockInfo.BackColor = SystemColors.HighlightText;
            lblQuantityInStockInfo.Font = new Font("Times New Roman", 9F, FontStyle.Italic);
            lblQuantityInStockInfo.Location = new Point(224, 180);
            lblQuantityInStockInfo.Margin = new Padding(3, 2, 3, 2);
            lblQuantityInStockInfo.Name = "lblQuantityInStockInfo";
            lblQuantityInStockInfo.Size = new Size(827, 35);
            lblQuantityInStockInfo.TabIndex = 22;
            lblQuantityInStockInfo.KeyPress += lblQuantityInStockInfo_KeyPress;
            // 
            // lblSellerNameInfo
            // 
            lblSellerNameInfo.BackColor = SystemColors.HighlightText;
            lblSellerNameInfo.Font = new Font("Times New Roman", 9F, FontStyle.Italic);
            lblSellerNameInfo.Location = new Point(224, 138);
            lblSellerNameInfo.Margin = new Padding(3, 2, 3, 2);
            lblSellerNameInfo.Name = "lblSellerNameInfo";
            lblSellerNameInfo.ReadOnly = true;
            lblSellerNameInfo.Size = new Size(827, 35);
            lblSellerNameInfo.TabIndex = 21;
            // 
            // lblQuantityInStock
            // 
            lblQuantityInStock.AutoSize = true;
            lblQuantityInStock.Font = new Font("Tempus Sans ITC", 7.875F, FontStyle.Bold);
            lblQuantityInStock.Location = new Point(9, 180);
            lblQuantityInStock.Name = "lblQuantityInStock";
            lblQuantityInStock.Size = new Size(209, 27);
            lblQuantityInStock.TabIndex = 11;
            lblQuantityInStock.Text = "Quantity In Stock =>";
            // 
            // lblPriceInfo
            // 
            lblPriceInfo.BackColor = SystemColors.HighlightText;
            lblPriceInfo.Font = new Font("Times New Roman", 9F, FontStyle.Italic);
            lblPriceInfo.Location = new Point(224, 97);
            lblPriceInfo.Margin = new Padding(3, 2, 3, 2);
            lblPriceInfo.Name = "lblPriceInfo";
            lblPriceInfo.Size = new Size(827, 35);
            lblPriceInfo.TabIndex = 20;
            lblPriceInfo.KeyPress += lblQuantityInStockInfo_KeyPress;
            // 
            // lblProductNameInfo
            // 
            lblProductNameInfo.BackColor = SystemColors.HighlightText;
            lblProductNameInfo.Font = new Font("Times New Roman", 9F, FontStyle.Italic);
            lblProductNameInfo.Location = new Point(224, 56);
            lblProductNameInfo.Margin = new Padding(3, 2, 3, 2);
            lblProductNameInfo.Name = "lblProductNameInfo";
            lblProductNameInfo.Size = new Size(827, 35);
            lblProductNameInfo.TabIndex = 19;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Font = new Font("Tempus Sans ITC", 7.875F, FontStyle.Bold);
            lblPrice.Location = new Point(131, 97);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(85, 27);
            lblPrice.TabIndex = 5;
            lblPrice.Text = "Price =>";
            // 
            // lblSellerName
            // 
            lblSellerName.AutoSize = true;
            lblSellerName.Font = new Font("Tempus Sans ITC", 7.875F, FontStyle.Bold);
            lblSellerName.Location = new Point(65, 138);
            lblSellerName.Name = "lblSellerName";
            lblSellerName.Size = new Size(153, 27);
            lblSellerName.TabIndex = 3;
            lblSellerName.Text = "Seller Name =>";
            // 
            // lblProductName
            // 
            lblProductName.AutoSize = true;
            lblProductName.Font = new Font("Tempus Sans ITC", 7.875F, FontStyle.Bold);
            lblProductName.Location = new Point(38, 56);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(178, 27);
            lblProductName.TabIndex = 1;
            lblProductName.Text = "Product Name =>";
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // ctrlAddNewOrEditProduct
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            Controls.Add(grb);
            Name = "ctrlAddNewOrEditProduct";
            Size = new Size(1452, 395);
            grbImages.ResumeLayout(false);
            ImageMenue.ResumeLayout(false);
            TapImages.ResumeLayout(false);
            grb.ResumeLayout(false);
            grb.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private GroupBox grbImages;
        private GroupBox grb;
        private Label lblQuantityInStock;
        private Label lblDescription;
        private Label lblPrice;
        private Label lblSellerName;
        private Label lblProductName;
        private TabControl TapImages;
        private TabPage tabPage3;
        private TabPage tabPage4;
        private TextBox lblDescriptionInfo;
        private TextBox lblQuantityInStockInfo;
        private TextBox lblSellerNameInfo;
        private TextBox lblPriceInfo;
        private TextBox lblProductNameInfo;
        public ContextMenuStrip ImageMenue;
        private ToolStripMenuItem Order;
        private ToolStripMenuItem Review;
        private OpenFileDialog openFileDialog1;
        private TextBox lblCategoryInfo;
        private Label lblCategory;
        private ComboBox cmbCategory;
    }
}
