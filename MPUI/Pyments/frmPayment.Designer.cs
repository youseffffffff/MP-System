namespace MPUI.Pyments
{
    partial class frmPayment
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
            lblTotalPrice = new Label();
            lblTotalPriceInfo = new Label();
            btnPay = new Button();
            cmbPaymentMethodInfo = new ComboBox();
            lblPaymentMethod = new Label();
            lblOrderID = new Label();
            lblOrderIDInfo = new Label();
            ((System.ComponentModel.ISupportInitialize)ImageScreen).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Size = new Size(660, 122);
            lblTitle.Text = "Pyment";
            // 
            // ImageScreen
            // 
            ImageScreen.Image = null;
            ImageScreen.Location = new Point(0, 0);
            ImageScreen.Size = new Size(660, 414);
            // 
            // lblTotalPrice
            // 
            lblTotalPrice.AutoSize = true;
            lblTotalPrice.Font = new Font("Tempus Sans ITC", 10.125F, FontStyle.Bold);
            lblTotalPrice.Location = new Point(97, 156);
            lblTotalPrice.Name = "lblTotalPrice";
            lblTotalPrice.Size = new Size(178, 35);
            lblTotalPrice.TabIndex = 28;
            lblTotalPrice.Text = "Total Price =>";
            // 
            // lblTotalPriceInfo
            // 
            lblTotalPriceInfo.AutoSize = true;
            lblTotalPriceInfo.Font = new Font("Comic Sans MS", 10.875F, FontStyle.Bold);
            lblTotalPriceInfo.ForeColor = Color.SpringGreen;
            lblTotalPriceInfo.Location = new Point(281, 151);
            lblTotalPriceInfo.Name = "lblTotalPriceInfo";
            lblTotalPriceInfo.Size = new Size(65, 40);
            lblTotalPriceInfo.TabIndex = 29;
            lblTotalPriceInfo.Text = "???";
            lblTotalPriceInfo.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnPay
            // 
            btnPay.Anchor = AnchorStyles.Bottom;
            btnPay.BackColor = Color.Transparent;
            btnPay.Font = new Font("Tempus Sans ITC", 10.125F, FontStyle.Bold);
            btnPay.ForeColor = Color.White;
            btnPay.Location = new Point(43, 357);
            btnPay.Name = "btnPay";
            btnPay.Size = new Size(579, 45);
            btnPay.TabIndex = 27;
            btnPay.Text = "Pay";
            btnPay.UseVisualStyleBackColor = false;
            btnPay.Click += btnPay_Click;
            // 
            // cmbPaymentMethodInfo
            // 
            cmbPaymentMethodInfo.FormattingEnabled = true;
            cmbPaymentMethodInfo.Location = new Point(281, 210);
            cmbPaymentMethodInfo.Name = "cmbPaymentMethodInfo";
            cmbPaymentMethodInfo.Size = new Size(340, 40);
            cmbPaymentMethodInfo.TabIndex = 31;
            // 
            // lblPaymentMethod
            // 
            lblPaymentMethod.AutoSize = true;
            lblPaymentMethod.Font = new Font("Tempus Sans ITC", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPaymentMethod.Location = new Point(17, 215);
            lblPaymentMethod.Name = "lblPaymentMethod";
            lblPaymentMethod.Size = new Size(258, 35);
            lblPaymentMethod.TabIndex = 30;
            lblPaymentMethod.Text = "Payment Method =>";
            // 
            // lblOrderID
            // 
            lblOrderID.AutoSize = true;
            lblOrderID.Font = new Font("Tempus Sans ITC", 10.125F, FontStyle.Bold);
            lblOrderID.Location = new Point(122, 274);
            lblOrderID.Name = "lblOrderID";
            lblOrderID.Size = new Size(153, 35);
            lblOrderID.TabIndex = 32;
            lblOrderID.Text = "Order ID =>";
            // 
            // lblOrderIDInfo
            // 
            lblOrderIDInfo.AutoSize = true;
            lblOrderIDInfo.Font = new Font("Comic Sans MS", 10.875F, FontStyle.Bold);
            lblOrderIDInfo.ForeColor = Color.White;
            lblOrderIDInfo.Location = new Point(281, 269);
            lblOrderIDInfo.Name = "lblOrderIDInfo";
            lblOrderIDInfo.Size = new Size(65, 40);
            lblOrderIDInfo.TabIndex = 33;
            lblOrderIDInfo.Text = "???";
            lblOrderIDInfo.TextAlign = ContentAlignment.MiddleRight;
            // 
            // frmPayment
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(660, 414);
            Controls.Add(lblOrderID);
            Controls.Add(lblOrderIDInfo);
            Controls.Add(cmbPaymentMethodInfo);
            Controls.Add(lblPaymentMethod);
            Controls.Add(lblTotalPrice);
            Controls.Add(lblTotalPriceInfo);
            Controls.Add(btnPay);
            Name = "frmPayment";
            Text = "frmPyment";
            Load += frmPyment_Load;
            Controls.SetChildIndex(ImageScreen, 0);
            Controls.SetChildIndex(btnPay, 0);
            Controls.SetChildIndex(lblTotalPriceInfo, 0);
            Controls.SetChildIndex(lblTotalPrice, 0);
            Controls.SetChildIndex(lblPaymentMethod, 0);
            Controls.SetChildIndex(cmbPaymentMethodInfo, 0);
            Controls.SetChildIndex(lblTitle, 0);
            Controls.SetChildIndex(lblOrderIDInfo, 0);
            Controls.SetChildIndex(lblOrderID, 0);
            ((System.ComponentModel.ISupportInitialize)ImageScreen).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTotalPrice;
        private Label lblTotalPriceInfo;
        private Button btnPay;
        private ComboBox cmbPaymentMethodInfo;
        private Label lblPaymentMethod;
        private Label lblOrderID;
        private Label lblOrderIDInfo;
    }
}