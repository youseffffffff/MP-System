namespace MPUI.Products
{
    partial class ctrlSelectQuantityAndTotalprice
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
            lblTotalPrice = new Label();
            lblQuantity = new Label();
            QuantityInfo = new NumericUpDown();
            lblTotalPriceInfo = new Label();
            ((System.ComponentModel.ISupportInitialize)QuantityInfo).BeginInit();
            SuspendLayout();
            // 
            // lblTotalPrice
            // 
            lblTotalPrice.AutoSize = true;
            lblTotalPrice.Font = new Font("Comic Sans MS", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalPrice.Location = new Point(344, 26);
            lblTotalPrice.Name = "lblTotalPrice";
            lblTotalPrice.Size = new Size(153, 35);
            lblTotalPrice.TabIndex = 23;
            lblTotalPrice.Text = "Total Price:";
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Font = new Font("Comic Sans MS", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQuantity.Location = new Point(3, 23);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(126, 35);
            lblQuantity.TabIndex = 22;
            lblQuantity.Text = "Quantity:";
            // 
            // QuantityInfo
            // 
            QuantityInfo.Location = new Point(135, 22);
            QuantityInfo.Name = "QuantityInfo";
            QuantityInfo.Size = new Size(172, 39);
            QuantityInfo.TabIndex = 21;
            // 
            // lblTotalPriceInfo
            // 
            lblTotalPriceInfo.AutoSize = true;
            lblTotalPriceInfo.Font = new Font("Comic Sans MS", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalPriceInfo.ForeColor = Color.SpringGreen;
            lblTotalPriceInfo.Location = new Point(503, 26);
            lblTotalPriceInfo.Name = "lblTotalPriceInfo";
            lblTotalPriceInfo.Size = new Size(57, 35);
            lblTotalPriceInfo.TabIndex = 24;
            lblTotalPriceInfo.Text = "???";
            lblTotalPriceInfo.TextAlign = ContentAlignment.MiddleRight;
            // 
            // ctrlSelectQuantityAndTotalprice
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            Controls.Add(lblTotalPrice);
            Controls.Add(lblQuantity);
            Controls.Add(QuantityInfo);
            Controls.Add(lblTotalPriceInfo);
            Name = "ctrlSelectQuantityAndTotalprice";
            Size = new Size(565, 78);
            KeyPress += ctrlSelectQuantityAndTotalprice_KeyPress;
            ((System.ComponentModel.ISupportInitialize)QuantityInfo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTotalPrice;
        private Label lblQuantity;
        private NumericUpDown QuantityInfo;
        private Label lblTotalPriceInfo;
    }
}
