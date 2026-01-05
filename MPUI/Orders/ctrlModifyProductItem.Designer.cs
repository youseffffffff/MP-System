namespace MPUI.Orders
{
    partial class ctrlModifyProductItem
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
            lblTotalPrice = new Label();
            lblQuantity = new Label();
            QuantityInfo = new NumericUpDown();
            lblTotalPriceInfo = new Label();
            imgProductImage = new PictureBox();
            BuyerMenue = new ContextMenuStrip(components);
            detailsToolStripMenuItem = new ToolStripMenuItem();
            modifyToolStripMenuItem = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)QuantityInfo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)imgProductImage).BeginInit();
            BuyerMenue.SuspendLayout();
            SuspendLayout();
            // 
            // lblTotalPrice
            // 
            lblTotalPrice.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTotalPrice.AutoSize = true;
            lblTotalPrice.Font = new Font("Comic Sans MS", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalPrice.Location = new Point(275, 411);
            lblTotalPrice.Name = "lblTotalPrice";
            lblTotalPrice.Size = new Size(153, 35);
            lblTotalPrice.TabIndex = 36;
            lblTotalPrice.Text = "Total Price:";
            // 
            // lblQuantity
            // 
            lblQuantity.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblQuantity.AutoSize = true;
            lblQuantity.Font = new Font("Comic Sans MS", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQuantity.Location = new Point(0, 411);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(126, 35);
            lblQuantity.TabIndex = 35;
            lblQuantity.Text = "Quantity:";
            // 
            // QuantityInfo
            // 
            QuantityInfo.Font = new Font("Stencil", 7.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            QuantityInfo.Location = new Point(3, 449);
            QuantityInfo.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            QuantityInfo.Name = "QuantityInfo";
            QuantityInfo.Size = new Size(244, 32);
            QuantityInfo.TabIndex = 34;
            QuantityInfo.ValueChanged += numericUpDown1_ValueChanged;
            // 
            // lblTotalPriceInfo
            // 
            lblTotalPriceInfo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTotalPriceInfo.AutoSize = true;
            lblTotalPriceInfo.Font = new Font("Comic Sans MS", 7.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalPriceInfo.ForeColor = Color.SpringGreen;
            lblTotalPriceInfo.Location = new Point(275, 446);
            lblTotalPriceInfo.Name = "lblTotalPriceInfo";
            lblTotalPriceInfo.Size = new Size(49, 30);
            lblTotalPriceInfo.TabIndex = 37;
            lblTotalPriceInfo.Text = "???";
            lblTotalPriceInfo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // imgProductImage
            // 
            imgProductImage.Dock = DockStyle.Top;
            imgProductImage.Location = new Point(0, 0);
            imgProductImage.Name = "imgProductImage";
            imgProductImage.Size = new Size(473, 408);
            imgProductImage.SizeMode = PictureBoxSizeMode.Zoom;
            imgProductImage.TabIndex = 32;
            imgProductImage.TabStop = false;
            // 
            // BuyerMenue
            // 
            BuyerMenue.ImageScalingSize = new Size(32, 32);
            BuyerMenue.Items.AddRange(new ToolStripItem[] { detailsToolStripMenuItem, modifyToolStripMenuItem });
            BuyerMenue.Name = "ProductMenue";
            BuyerMenue.Size = new Size(165, 80);
            BuyerMenue.Text = "Product Menue";
            // 
            // detailsToolStripMenuItem
            // 
            detailsToolStripMenuItem.Name = "detailsToolStripMenuItem";
            detailsToolStripMenuItem.Size = new Size(164, 38);
            detailsToolStripMenuItem.Text = "Details";
            detailsToolStripMenuItem.Click += detailsToolStripMenuItem_Click;
            // 
            // modifyToolStripMenuItem
            // 
            modifyToolStripMenuItem.Name = "modifyToolStripMenuItem";
            modifyToolStripMenuItem.Size = new Size(164, 38);
            modifyToolStripMenuItem.Text = "Modify";
            modifyToolStripMenuItem.Click += modifyToolStripMenuItem_Click;
            // 
            // ctrlModifyProductItem
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            ContextMenuStrip = BuyerMenue;
            Controls.Add(lblTotalPrice);
            Controls.Add(lblQuantity);
            Controls.Add(QuantityInfo);
            Controls.Add(lblTotalPriceInfo);
            Controls.Add(imgProductImage);
            Name = "ctrlModifyProductItem";
            Size = new Size(473, 490);
            Load += ctrlProductItem_Load;
            KeyPress += ctrlModifyProductItem_KeyPress;
            ((System.ComponentModel.ISupportInitialize)QuantityInfo).EndInit();
            ((System.ComponentModel.ISupportInitialize)imgProductImage).EndInit();
            BuyerMenue.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTotalPrice;
        private Label lblQuantity;
        private NumericUpDown QuantityInfo;
        private Label lblTotalPriceInfo;
        private PictureBox imgProductImage;
        public ContextMenuStrip BuyerMenue;
        private ToolStripMenuItem detailsToolStripMenuItem;
        private ToolStripMenuItem modifyToolStripMenuItem;
    }
}
