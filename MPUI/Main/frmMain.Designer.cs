namespace MPUI.Main
{
    partial class frmMain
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
            SellerMenu = new MenuStrip();
            ShowSellerProducts = new ToolStripMenuItem();
            AddProduct = new ToolStripMenuItem();
            ShowAllProducts = new ToolStripMenuItem();
            MyBasket = new ToolStripMenuItem();
            BuyerMenu = new MenuStrip();
            Profile = new ToolStripMenuItem();
            updateProfileToolStripMenuItem = new ToolStripMenuItem();
            ShowAllOrdersForBuyer = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)ImageScreen).BeginInit();
            SellerMenu.SuspendLayout();
            BuyerMenu.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = new Font("Cooper Black", 36F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Transparent;
            lblTitle.Location = new Point(0, 216);
            lblTitle.Size = new Size(1514, 705);
            // 
            // ImageScreen
            // 
            ImageScreen.BackColor = Color.Transparent;
            ImageScreen.Image = null;
            ImageScreen.Location = new Point(0, 216);
            ImageScreen.Size = new Size(1514, 705);
            ImageScreen.Visible = false;
            ImageScreen.Click += ImageScreen_Click;
            // 
            // SellerMenu
            // 
            SellerMenu.BackColor = Color.Transparent;
            SellerMenu.ImageScalingSize = new Size(100, 100);
            SellerMenu.Items.AddRange(new ToolStripItem[] { ShowSellerProducts, AddProduct });
            SellerMenu.Location = new Point(0, 108);
            SellerMenu.Name = "SellerMenu";
            SellerMenu.Size = new Size(1514, 108);
            SellerMenu.TabIndex = 10;
            SellerMenu.Text = "SellerMenu";
            SellerMenu.ItemClicked += SellerMenu_ItemClicked;
            // 
            // ShowSellerProducts
            // 
            ShowSellerProducts.Font = new Font("Showcard Gothic", 19.875F);
            ShowSellerProducts.ForeColor = Color.FromArgb(255, 248, 212);
            ShowSellerProducts.Image = Properties.Resources.icons8_online_store_40;
            ShowSellerProducts.Name = "ShowSellerProducts";
            ShowSellerProducts.Size = new Size(120, 104);
            ShowSellerProducts.TextDirection = ToolStripTextDirection.Horizontal;
            ShowSellerProducts.Click += allProductToolStripMenuItem_Click;
            // 
            // AddProduct
            // 
            AddProduct.Image = Properties.Resources.icons8_add_new_100;
            AddProduct.Name = "AddProduct";
            AddProduct.Size = new Size(348, 104);
            AddProduct.Text = "toolStripMenuItem2";
            AddProduct.Click += AddProduct_Click;
            // 
            // ShowAllProducts
            // 
            ShowAllProducts.Font = new Font("Showcard Gothic", 19.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ShowAllProducts.ForeColor = Color.FromArgb(255, 248, 212);
            ShowAllProducts.Image = Properties.Resources.icons8_shopping_cart_941;
            ShowAllProducts.Name = "ShowAllProducts";
            ShowAllProducts.Size = new Size(120, 104);
            ShowAllProducts.Click += toolStripMenuItem1_Click;
            // 
            // MyBasket
            // 
            MyBasket.Font = new Font("Showcard Gothic", 19.875F);
            MyBasket.ForeColor = Color.FromArgb(255, 248, 212);
            MyBasket.Image = Properties.Resources.icons8_basket_48;
            MyBasket.Name = "MyBasket";
            MyBasket.Size = new Size(120, 104);
            MyBasket.Click += myBasketToolStripMenuItem_Click;
            // 
            // BuyerMenu
            // 
            BuyerMenu.BackColor = Color.Transparent;
            BuyerMenu.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BuyerMenu.ImageScalingSize = new Size(100, 100);
            BuyerMenu.Items.AddRange(new ToolStripItem[] { ShowAllProducts, MyBasket, Profile, ShowAllOrdersForBuyer });
            BuyerMenu.Location = new Point(0, 0);
            BuyerMenu.Name = "BuyerMenu";
            BuyerMenu.Size = new Size(1514, 108);
            BuyerMenu.TabIndex = 11;
            BuyerMenu.Text = "menuStrip1";
            // 
            // Profile
            // 
            Profile.DropDownItems.AddRange(new ToolStripItem[] { updateProfileToolStripMenuItem });
            Profile.Image = Properties.Resources.icons8_profile_48;
            Profile.Name = "Profile";
            Profile.Size = new Size(120, 104);
            Profile.Click += Profile_Click;
            // 
            // updateProfileToolStripMenuItem
            // 
            updateProfileToolStripMenuItem.Name = "updateProfileToolStripMenuItem";
            updateProfileToolStripMenuItem.Size = new Size(363, 54);
            updateProfileToolStripMenuItem.Text = "Update Profile";
            updateProfileToolStripMenuItem.Click += updateProfileToolStripMenuItem_Click;
            // 
            // ShowAllOrdersForBuyer
            // 
            ShowAllOrdersForBuyer.Image = Properties.Resources.icons8_search_481;
            ShowAllOrdersForBuyer.Name = "ShowAllOrdersForBuyer";
            ShowAllOrdersForBuyer.Size = new Size(426, 104);
            ShowAllOrdersForBuyer.Text = "toolStripMenuItem1";
            ShowAllOrdersForBuyer.Click += ShowAllOrdersForBuyer_Click;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(1514, 921);
            Controls.Add(SellerMenu);
            Controls.Add(BuyerMenu);
            MainMenuStrip = SellerMenu;
            Name = "frmMain";
            Text = "Main";
            WindowState = FormWindowState.Maximized;
            Load += frmMain_Load;
            Controls.SetChildIndex(BuyerMenu, 0);
            Controls.SetChildIndex(SellerMenu, 0);
            Controls.SetChildIndex(ImageScreen, 0);
            Controls.SetChildIndex(lblTitle, 0);
            ((System.ComponentModel.ISupportInitialize)ImageScreen).EndInit();
            SellerMenu.ResumeLayout(false);
            SellerMenu.PerformLayout();
            BuyerMenu.ResumeLayout(false);
            BuyerMenu.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion


        private ToolStripMenuItem allProductsToolStripMenuItem;
        private MenuStrip SellerMenu;
        private ToolStripMenuItem ShowSellerProducts;
        private Label lblC1;
        private TableLayoutPanel tableLayoutPanel1;
        private ToolStripMenuItem AddProduct;
        private ToolStripMenuItem ShowAllProducts;
        private ToolStripMenuItem MyBasket;
        private MenuStrip BuyerMenu;
        private ToolStripMenuItem Profile;
        private ToolStripMenuItem updateProfileToolStripMenuItem;
        private ToolStripMenuItem ShowAllOrdersForBuyer;
    }
}