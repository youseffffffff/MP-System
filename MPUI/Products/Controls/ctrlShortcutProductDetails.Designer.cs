namespace MPUI.Products
{
    partial class ctrlShortcutProductDetails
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
            lblPrice = new Label();
            imgProductImage = new PictureBox();
            ctrlRating1 = new ctrlRating();
            BuyerMenue = new ContextMenuStrip(components);
            detailsToolStripMenuItem = new ToolStripMenuItem();
            Order = new ToolStripMenuItem();
            Review = new ToolStripMenuItem();
            SellerMenue = new ContextMenuStrip(components);
            updateSellerInfoToolStripMenuItem = new ToolStripMenuItem();
            deleteProductToolStripMenuItem = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)imgProductImage).BeginInit();
            BuyerMenue.SuspendLayout();
            SellerMenue.SuspendLayout();
            SuspendLayout();
            // 
            // lblPrice
            // 
            lblPrice.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblPrice.AutoSize = true;
            lblPrice.Font = new Font("Comic Sans MS", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPrice.ForeColor = Color.SpringGreen;
            lblPrice.Location = new Point(367, 395);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(32, 35);
            lblPrice.TabIndex = 2;
            lblPrice.Text = "$";
            lblPrice.TextAlign = ContentAlignment.MiddleRight;
            // 
            // imgProductImage
            // 
            imgProductImage.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            imgProductImage.Image = Properties.Resources.icons8_no_image_48;
            imgProductImage.Location = new Point(-1, -1);
            imgProductImage.Name = "imgProductImage";
            imgProductImage.Size = new Size(400, 381);
            imgProductImage.SizeMode = PictureBoxSizeMode.Zoom;
            imgProductImage.TabIndex = 0;
            imgProductImage.TabStop = false;
            // 
            // ctrlRating1
            // 
            ctrlRating1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            ctrlRating1.BackColor = Color.Transparent;
            ctrlRating1.Location = new Point(3, 380);
            ctrlRating1.Name = "ctrlRating1";
            ctrlRating1.Size = new Size(217, 53);
            ctrlRating1.TabIndex = 10;
            // 
            // BuyerMenue
            // 
            BuyerMenue.ImageScalingSize = new Size(32, 32);
            BuyerMenue.Items.AddRange(new ToolStripItem[] { detailsToolStripMenuItem, Order, Review });
            BuyerMenue.Name = "ProductMenue";
            BuyerMenue.Size = new Size(163, 118);
            BuyerMenue.Text = "Product Menue";
            // 
            // detailsToolStripMenuItem
            // 
            detailsToolStripMenuItem.Name = "detailsToolStripMenuItem";
            detailsToolStripMenuItem.Size = new Size(162, 38);
            detailsToolStripMenuItem.Text = "Details";
            detailsToolStripMenuItem.Click += detailsToolStripMenuItem_Click;
            // 
            // Order
            // 
            Order.Name = "Order";
            Order.Size = new Size(162, 38);
            Order.Text = "Order";
            Order.Click += Order_Click;
            // 
            // Review
            // 
            Review.Name = "Review";
            Review.Size = new Size(162, 38);
            Review.Text = "Review";
            Review.Click += Review_Click;
            // 
            // SellerMenue
            // 
            SellerMenue.ImageScalingSize = new Size(32, 32);
            SellerMenue.Items.AddRange(new ToolStripItem[] { updateSellerInfoToolStripMenuItem, deleteProductToolStripMenuItem });
            SellerMenue.Name = "ProductMenue";
            SellerMenue.Size = new Size(304, 124);
            SellerMenue.Text = "Product Menue";
            SellerMenue.Opening += SellerMenue_Opening;
            // 
            // updateSellerInfoToolStripMenuItem
            // 
            updateSellerInfoToolStripMenuItem.Name = "updateSellerInfoToolStripMenuItem";
            updateSellerInfoToolStripMenuItem.Size = new Size(303, 38);
            updateSellerInfoToolStripMenuItem.Text = "Update Product Info";
            updateSellerInfoToolStripMenuItem.Click += updateSellerInfoToolStripMenuItem_Click;
            // 
            // deleteProductToolStripMenuItem
            // 
            deleteProductToolStripMenuItem.Name = "deleteProductToolStripMenuItem";
            deleteProductToolStripMenuItem.Size = new Size(303, 38);
            deleteProductToolStripMenuItem.Text = "Delete Product";
            deleteProductToolStripMenuItem.Click += deleteProductToolStripMenuItem_Click;
            // 
            // ctrlShortcutProductDetails
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            BorderStyle = BorderStyle.FixedSingle;
            ContextMenuStrip = BuyerMenue;
            Controls.Add(ctrlRating1);
            Controls.Add(lblPrice);
            Controls.Add(imgProductImage);
            Name = "ctrlShortcutProductDetails";
            Size = new Size(402, 439);
            Load += ctrlShortcutProductDetails_Load;
            ((System.ComponentModel.ISupportInitialize)imgProductImage).EndInit();
            BuyerMenue.ResumeLayout(false);
            SellerMenue.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblPrice;
        private PictureBox imgProductImage;
        private ctrlRating ctrlRating1;
        public ContextMenuStrip BuyerMenue;
        private ToolStripMenuItem Order;
        private ToolStripMenuItem Review;
        public ContextMenuStrip SellerMenue;
        private ToolStripMenuItem updateSellerInfoToolStripMenuItem;
        private ToolStripMenuItem detailsToolStripMenuItem;
        private ToolStripMenuItem deleteProductToolStripMenuItem;
    }
}
