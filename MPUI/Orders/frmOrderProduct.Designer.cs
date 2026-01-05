namespace MPUI.Products
{
    partial class frmOrderProduct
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
            btnOrder = new Button();
            QuantityInfo = new NumericUpDown();
            lblQuantity = new Label();
            lblTotalPrice = new Label();
            lblTotalPriceInfo = new Label();

            ctrlShortcutProductDetails1 = new ctrlShortcutProductDetails();
            ctrlShortcutProductDetails1.Product = Product;

            ((System.ComponentModel.ISupportInitialize)ImageScreen).BeginInit();
            ((System.ComponentModel.ISupportInitialize)QuantityInfo).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Size = new Size(618, 122);
            lblTitle.Text = "Order";
            // 
            // ImageScreen
            // 
            ImageScreen.Image = null;
            ImageScreen.Location = new Point(0, 0);
            ImageScreen.Size = new Size(618, 767);
            // 
            // btnOrder
            // 
            btnOrder.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnOrder.BackColor = Color.Transparent;
            btnOrder.Font = new Font("Agency FB", 19.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnOrder.ForeColor = Color.White;
            btnOrder.Location = new Point(360, 681);
            btnOrder.Name = "btnOrder";
            btnOrder.Size = new Size(246, 77);
            btnOrder.TabIndex = 16;
            btnOrder.Text = "Order";
            btnOrder.UseVisualStyleBackColor = false;
            btnOrder.Click += btnOrderClick;
            // 
            // QuantityInfo
            // 
            QuantityInfo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            QuantityInfo.Location = new Point(170, 716);
            QuantityInfo.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            QuantityInfo.Name = "QuantityInfo";
            QuantityInfo.Size = new Size(144, 39);
            QuantityInfo.TabIndex = 17;
            QuantityInfo.ValueChanged += numericUpDown1_ValueChanged;
            // 
            // lblQuantity
            // 
            lblQuantity.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblQuantity.AutoSize = true;
            lblQuantity.Font = new Font("Comic Sans MS", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQuantity.Location = new Point(35, 716);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(126, 35);
            lblQuantity.TabIndex = 18;
            lblQuantity.Text = "Quantity:";
            // 
            // lblTotalPrice
            // 
            lblTotalPrice.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTotalPrice.AutoSize = true;
            lblTotalPrice.Font = new Font("Comic Sans MS", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalPrice.Location = new Point(8, 681);
            lblTotalPrice.Name = "lblTotalPrice";
            lblTotalPrice.Size = new Size(153, 35);
            lblTotalPrice.TabIndex = 19;
            lblTotalPrice.Text = "Total Price:";
            // 
            // lblTotalPriceInfo
            // 
            lblTotalPriceInfo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTotalPriceInfo.AutoSize = true;
            lblTotalPriceInfo.Font = new Font("Comic Sans MS", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalPriceInfo.ForeColor = Color.SpringGreen;
            lblTotalPriceInfo.Location = new Point(170, 681);
            lblTotalPriceInfo.Name = "lblTotalPriceInfo";
            lblTotalPriceInfo.Size = new Size(57, 35);
            lblTotalPriceInfo.TabIndex = 20;
            lblTotalPriceInfo.Text = "???";
            lblTotalPriceInfo.TextAlign = ContentAlignment.MiddleRight;
            // 
            // ctrlShortcutProductDetails1
            // 
            ctrlShortcutProductDetails1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ctrlShortcutProductDetails1.BackColor = Color.Transparent;
            ctrlShortcutProductDetails1.BorderStyle = BorderStyle.FixedSingle;
            ctrlShortcutProductDetails1.Location = new Point(0, 125);
            ctrlShortcutProductDetails1.Name = "ctrlShortcutProductDetails1";
            ctrlShortcutProductDetails1.Size = new Size(618, 537);
            ctrlShortcutProductDetails1.TabIndex = 21;
            // 
            // frmOrderProduct
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(618, 767);
            Controls.Add(ctrlShortcutProductDetails1);
            Controls.Add(lblTotalPrice);
            Controls.Add(lblQuantity);
            Controls.Add(QuantityInfo);
            Controls.Add(lblTotalPriceInfo);
            Controls.Add(btnOrder);
            Name = "frmOrderProduct";
            Text = "frmOrderProduct";
            Load += frmOrderProduct_Load;
            KeyPress += frmOrderProduct_KeyPress;
            Controls.SetChildIndex(ImageScreen, 0);
            Controls.SetChildIndex(btnOrder, 0);
            Controls.SetChildIndex(lblTotalPriceInfo, 0);
            Controls.SetChildIndex(QuantityInfo, 0);
            Controls.SetChildIndex(lblQuantity, 0);
            Controls.SetChildIndex(lblTotalPrice, 0);
            Controls.SetChildIndex(lblTitle, 0);
            Controls.SetChildIndex(ctrlShortcutProductDetails1, 0);
            ((System.ComponentModel.ISupportInitialize)ImageScreen).EndInit();
            ((System.ComponentModel.ISupportInitialize)QuantityInfo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnOrder;
        private NumericUpDown QuantityInfo;
        private Label lblQuantity;
        private Label lblTotalPrice;
        private Label lblTotalPriceInfo;

        ctrlShortcutProductDetails product;
        private ctrlShortcutProductDetails ctrlShortcutProductDetails1;
    }
}