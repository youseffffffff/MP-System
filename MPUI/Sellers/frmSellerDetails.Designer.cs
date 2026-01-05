namespace MPUI.Sellers
{
    partial class frmSellerDetails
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
            grbSellerProducts = new GroupBox();
            flowLayoutPanel1 = new FlowLayoutPanel();
            ctrlSellerDetails1 = new ctrlSellerDetails();
            ((System.ComponentModel.ISupportInitialize)ImageScreen).BeginInit();
            grbSellerProducts.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Size = new Size(1699, 122);
            // 
            // ImageScreen
            // 
            ImageScreen.Image = null;
            ImageScreen.Size = new Size(1699, 1043);
            // 
            // grbSellerProducts
            // 
            grbSellerProducts.Controls.Add(flowLayoutPanel1);
            grbSellerProducts.Dock = DockStyle.Fill;
            grbSellerProducts.Font = new Font("Rockwell Condensed", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grbSellerProducts.ForeColor = Color.FromArgb(255, 248, 212);
            grbSellerProducts.Location = new Point(0, 122);
            grbSellerProducts.Name = "grbSellerProducts";
            grbSellerProducts.Size = new Size(1699, 1043);
            grbSellerProducts.TabIndex = 8;
            grbSellerProducts.TabStop = false;
            grbSellerProducts.Text = "Your Products:";
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.Location = new Point(3, 47);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(1693, 993);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // ctrlSellerDetails1
            // 
            ctrlSellerDetails1.BackColor = Color.Transparent;
            ctrlSellerDetails1.Dock = DockStyle.Bottom;
            ctrlSellerDetails1.Location = new Point(0, 974);
            ctrlSellerDetails1.Margin = new Padding(4, 4, 4, 4);
            ctrlSellerDetails1.Name = "ctrlSellerDetails1";
            ctrlSellerDetails1.Size = new Size(1699, 191);
            ctrlSellerDetails1.TabIndex = 10;
            // 
            // frmSellerDetails
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1699, 1165);
            Controls.Add(ctrlSellerDetails1);
            Controls.Add(grbSellerProducts);
            Name = "frmSellerDetails";
            Text = "frmSellerDetails";
            Load += frmSellerDetails_Load;
            Controls.SetChildIndex(lblTitle, 0);
            Controls.SetChildIndex(ImageScreen, 0);
            Controls.SetChildIndex(grbSellerProducts, 0);
            Controls.SetChildIndex(ctrlSellerDetails1, 0);
            ((System.ComponentModel.ISupportInitialize)ImageScreen).EndInit();
            grbSellerProducts.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private GroupBox grbSellerProducts;
        private FlowLayoutPanel flowLayoutPanel1;
        private ctrlSellerDetails ctrlSellerDetails1;
    }
}