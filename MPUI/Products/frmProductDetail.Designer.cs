namespace MPUI.Products
{
    partial class frmProductDetail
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            btnSave = new Button();
            ctrlProductDetails1 = new ctrlProductDetails();
            SellerMenue = new ContextMenuStrip(components);
            updateSellerInfoToolStripMenuItem = new ToolStripMenuItem();
            BuyerMenue = new ContextMenuStrip(components);
            Order = new ToolStripMenuItem();
            Review = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)ImageScreen).BeginInit();
            SellerMenue.SuspendLayout();
            BuyerMenue.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Size = new Size(1475, 122);
            // 
            // ImageScreen
            // 
            ImageScreen.Image = null;
            ImageScreen.Size = new Size(1475, 406);
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnSave.BackColor = Color.Transparent;
            btnSave.Font = new Font("Agency FB", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(38, 442);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(251, 52);
            btnSave.TabIndex = 9;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // ctrlProductDetails1
            // 
            ctrlProductDetails1.AutoValidate = AutoValidate.EnablePreventFocusChange;
            ctrlProductDetails1.BackColor = Color.Transparent;
            ctrlProductDetails1.Location = new Point(12, 132);
            ctrlProductDetails1.Name = "ctrlProductDetails1";
            ctrlProductDetails1.Size = new Size(1457, 389);
            ctrlProductDetails1.TabIndex = 10;
            // 
            // SellerMenue
            // 
            SellerMenue.ImageScalingSize = new Size(32, 32);
            SellerMenue.Items.AddRange(new ToolStripItem[] { updateSellerInfoToolStripMenuItem });
            SellerMenue.Name = "ProductMenue";
            SellerMenue.Size = new Size(281, 42);
            SellerMenue.Text = "Product Menue";
            // 
            // updateSellerInfoToolStripMenuItem
            // 
            updateSellerInfoToolStripMenuItem.Name = "updateSellerInfoToolStripMenuItem";
            updateSellerInfoToolStripMenuItem.Size = new Size(280, 38);
            updateSellerInfoToolStripMenuItem.Text = "Update Seller Info";
            updateSellerInfoToolStripMenuItem.Click += UpdateProductInfoToolStripMenuItem_Click;
            // 
            // BuyerMenue
            // 
            BuyerMenue.ImageScalingSize = new Size(32, 32);
            BuyerMenue.Items.AddRange(new ToolStripItem[] { Order, Review });
            BuyerMenue.Name = "ProductMenue";
            BuyerMenue.Size = new Size(163, 80);
            BuyerMenue.Text = "Product Menue";
            // 
            // Order
            // 
            Order.Name = "Order";
            Order.Size = new Size(300, 38);
            Order.Text = "Order";
            Order.Click += Order_Click;
            // 
            // Review
            // 
            Review.Name = "Review";
            Review.Size = new Size(300, 38);
            Review.Text = "Review";
            Review.Click += Review_Click;
            // 
            // frmProductDetail
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1475, 528);
            Controls.Add(ctrlProductDetails1);
            Controls.Add(btnSave);
            Name = "frmProductDetail";
            Text = "ProductDetail";
            Load += frmProductDetail_Load;
            Shown += frmProductDetail_Shown;
            Controls.SetChildIndex(btnSave, 0);
            Controls.SetChildIndex(lblTitle, 0);
            Controls.SetChildIndex(ImageScreen, 0);
            Controls.SetChildIndex(ctrlProductDetails1, 0);
            ((System.ComponentModel.ISupportInitialize)ImageScreen).EndInit();
            SellerMenue.ResumeLayout(false);
            BuyerMenue.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        public ContextMenuStrip BuyerMenue;
        private Button btnSave;
        private ToolStripMenuItem Order;
        private ctrlProductDetails ctrlProductDetails1;
        private ToolStripMenuItem Review;
        private ToolStripMenuItem updateSellerInfoToolStripMenuItem;
        public ContextMenuStrip SellerMenue;
        private ToolStripMenuItem UpdateProductInfoToolStripMenuItem;
    }
}