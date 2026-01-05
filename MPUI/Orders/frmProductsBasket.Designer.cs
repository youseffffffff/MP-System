namespace MPUI.Orders
{
    partial class frmProductsBasket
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
            flowLayoutPanel1 = new FlowLayoutPanel();
            groupBox1 = new GroupBox();
            btnShipping = new Button();
            lblTotalPrice = new Label();
            lblTotalPriceInfo = new Label();
            lblOrderStatusInfo = new Label();
            lblOrderStatus = new Label();
            ((System.ComponentModel.ISupportInitialize)ImageScreen).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Stencil", 25.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Size = new Size(2043, 122);
            lblTitle.Text = "Products Basket";
            // 
            // ImageScreen
            // 
            ImageScreen.Image = null;
            ImageScreen.Location = new Point(0, 0);
            ImageScreen.Size = new Size(2043, 973);
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.Location = new Point(3, 47);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(2020, 703);
            flowLayoutPanel1.TabIndex = 6;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.Controls.Add(flowLayoutPanel1);
            groupBox1.Font = new Font("Rockwell Condensed", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.ForeColor = Color.FromArgb(255, 248, 212);
            groupBox1.Location = new Point(9, 141);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(2026, 753);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Your Pasket";
            // 
            // btnShipping
            // 
            btnShipping.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnShipping.BackColor = Color.Transparent;
            btnShipping.Font = new Font("Agency FB", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnShipping.ForeColor = Color.White;
            btnShipping.Location = new Point(12, 909);
            btnShipping.Name = "btnShipping";
            btnShipping.Size = new Size(251, 52);
            btnShipping.TabIndex = 9;
            btnShipping.Text = "Shipping";
            btnShipping.UseVisualStyleBackColor = false;
            btnShipping.Click += btnShipping_Click;
            // 
            // lblTotalPrice
            // 
            lblTotalPrice.AutoSize = true;
            lblTotalPrice.Font = new Font("Comic Sans MS", 10.875F, FontStyle.Bold);
            lblTotalPrice.Location = new Point(649, 909);
            lblTotalPrice.Name = "lblTotalPrice";
            lblTotalPrice.Size = new Size(220, 40);
            lblTotalPrice.TabIndex = 25;
            lblTotalPrice.Text = "Total Price =>";
            // 
            // lblTotalPriceInfo
            // 
            lblTotalPriceInfo.AutoSize = true;
            lblTotalPriceInfo.Font = new Font("Comic Sans MS", 10.875F, FontStyle.Bold);
            lblTotalPriceInfo.ForeColor = Color.SpringGreen;
            lblTotalPriceInfo.Location = new Point(875, 909);
            lblTotalPriceInfo.Name = "lblTotalPriceInfo";
            lblTotalPriceInfo.Size = new Size(65, 40);
            lblTotalPriceInfo.TabIndex = 26;
            lblTotalPriceInfo.Text = "???";
            lblTotalPriceInfo.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblOrderStatusInfo
            // 
            lblOrderStatusInfo.AutoSize = true;
            lblOrderStatusInfo.Font = new Font("Comic Sans MS", 10.875F, FontStyle.Bold);
            lblOrderStatusInfo.ForeColor = Color.Snow;
            lblOrderStatusInfo.Location = new Point(467, 909);
            lblOrderStatusInfo.Name = "lblOrderStatusInfo";
            lblOrderStatusInfo.Size = new Size(65, 40);
            lblOrderStatusInfo.TabIndex = 28;
            lblOrderStatusInfo.Text = "???";
            lblOrderStatusInfo.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblOrderStatus
            // 
            lblOrderStatus.AutoSize = true;
            lblOrderStatus.Font = new Font("Comic Sans MS", 10.875F, FontStyle.Bold);
            lblOrderStatus.Location = new Point(302, 909);
            lblOrderStatus.Name = "lblOrderStatus";
            lblOrderStatus.Size = new Size(159, 40);
            lblOrderStatus.TabIndex = 27;
            lblOrderStatus.Text = "Status =>";
            // 
            // frmProductsBasket
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2043, 973);
            Controls.Add(lblOrderStatus);
            Controls.Add(lblOrderStatusInfo);
            Controls.Add(lblTotalPrice);
            Controls.Add(lblTotalPriceInfo);
            Controls.Add(btnShipping);
            Controls.Add(groupBox1);
            Name = "frmProductsBasket";
            Text = "frmProductBasket";
            Load += frmProductBasket_Load;
            Controls.SetChildIndex(ImageScreen, 0);
            Controls.SetChildIndex(groupBox1, 0);
            Controls.SetChildIndex(btnShipping, 0);
            Controls.SetChildIndex(lblTotalPriceInfo, 0);
            Controls.SetChildIndex(lblTotalPrice, 0);
            Controls.SetChildIndex(lblOrderStatusInfo, 0);
            Controls.SetChildIndex(lblOrderStatus, 0);
            Controls.SetChildIndex(lblTitle, 0);
            ((System.ComponentModel.ISupportInitialize)ImageScreen).EndInit();
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel flowLayoutPanel1;
        private GroupBox groupBox1;
        private Button btnShipping;
        private Label lblTotalPrice;
        private Label lblTotalPriceInfo;
        private Label lblOrderStatusInfo;
        private Label lblOrderStatus;
    }
}