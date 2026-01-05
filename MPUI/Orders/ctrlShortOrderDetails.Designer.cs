namespace MPUI.Pyments
{
    partial class ctrlShortOrderDetails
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
            imgProductImage1 = new PictureBox();
            imgProductImage2 = new PictureBox();
            imgProductImage3 = new PictureBox();
            imgProductImage4 = new PictureBox();
            BuyerMenue = new ContextMenuStrip(components);
            ShowDetails = new ToolStripMenuItem();
            grbOrderInto = new GroupBox();
            lblStatus = new Label();
            ((System.ComponentModel.ISupportInitialize)imgProductImage1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)imgProductImage2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)imgProductImage3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)imgProductImage4).BeginInit();
            BuyerMenue.SuspendLayout();
            grbOrderInto.SuspendLayout();
            SuspendLayout();
            // 
            // lblTotalPrice
            // 
            lblTotalPrice.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTotalPrice.AutoSize = true;
            lblTotalPrice.Font = new Font("Comic Sans MS", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalPrice.ForeColor = Color.SpringGreen;
            lblTotalPrice.Location = new Point(6, 495);
            lblTotalPrice.Name = "lblTotalPrice";
            lblTotalPrice.Size = new Size(57, 35);
            lblTotalPrice.TabIndex = 11;
            lblTotalPrice.Text = "???";
            lblTotalPrice.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // imgProductImage1
            // 
            imgProductImage1.Location = new Point(27, 53);
            imgProductImage1.Name = "imgProductImage1";
            imgProductImage1.Size = new Size(200, 200);
            imgProductImage1.SizeMode = PictureBoxSizeMode.Zoom;
            imgProductImage1.TabIndex = 10;
            imgProductImage1.TabStop = false;
            // 
            // imgProductImage2
            // 
            imgProductImage2.Location = new Point(223, 53);
            imgProductImage2.Name = "imgProductImage2";
            imgProductImage2.Size = new Size(200, 200);
            imgProductImage2.SizeMode = PictureBoxSizeMode.Zoom;
            imgProductImage2.TabIndex = 13;
            imgProductImage2.TabStop = false;
            // 
            // imgProductImage3
            // 
            imgProductImage3.Location = new Point(27, 250);
            imgProductImage3.Name = "imgProductImage3";
            imgProductImage3.Size = new Size(200, 200);
            imgProductImage3.SizeMode = PictureBoxSizeMode.Zoom;
            imgProductImage3.TabIndex = 14;
            imgProductImage3.TabStop = false;
            // 
            // imgProductImage4
            // 
            imgProductImage4.Location = new Point(223, 250);
            imgProductImage4.Name = "imgProductImage4";
            imgProductImage4.Size = new Size(200, 200);
            imgProductImage4.SizeMode = PictureBoxSizeMode.Zoom;
            imgProductImage4.TabIndex = 15;
            imgProductImage4.TabStop = false;
            // 
            // BuyerMenue
            // 
            BuyerMenue.ImageScalingSize = new Size(32, 32);
            BuyerMenue.Items.AddRange(new ToolStripItem[] { ShowDetails });
            BuyerMenue.Name = "ProductMenue";
            BuyerMenue.Size = new Size(301, 86);
            BuyerMenue.Text = "Product Menue";
            // 
            // ShowDetails
            // 
            ShowDetails.Name = "ShowDetails";
            ShowDetails.Size = new Size(300, 38);
            ShowDetails.Text = "Details";
            ShowDetails.Click += ShowDetails_Click;
            // 
            // grbOrderInto
            // 
            grbOrderInto.Controls.Add(imgProductImage2);
            grbOrderInto.Controls.Add(imgProductImage1);
            grbOrderInto.Controls.Add(lblTotalPrice);
            grbOrderInto.Controls.Add(lblStatus);
            grbOrderInto.Controls.Add(imgProductImage3);
            grbOrderInto.Controls.Add(imgProductImage4);
            grbOrderInto.Font = new Font("Comic Sans MS", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grbOrderInto.ForeColor = SystemColors.ControlLightLight;
            grbOrderInto.Location = new Point(3, 3);
            grbOrderInto.Name = "grbOrderInto";
            grbOrderInto.Size = new Size(445, 541);
            grbOrderInto.TabIndex = 18;
            grbOrderInto.TabStop = false;
            grbOrderInto.Text = "Order";
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Comic Sans MS", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatus.ForeColor = Color.White;
            lblStatus.Location = new Point(6, 460);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(57, 35);
            lblStatus.TabIndex = 17;
            lblStatus.Text = "???";
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ctrlShortOrderDetails
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            ContextMenuStrip = BuyerMenue;
            Controls.Add(grbOrderInto);
            Name = "ctrlShortOrderDetails";
            Size = new Size(451, 548);
            Load += ctrlShortOrderDetails_Load;
            ((System.ComponentModel.ISupportInitialize)imgProductImage1).EndInit();
            ((System.ComponentModel.ISupportInitialize)imgProductImage2).EndInit();
            ((System.ComponentModel.ISupportInitialize)imgProductImage3).EndInit();
            ((System.ComponentModel.ISupportInitialize)imgProductImage4).EndInit();
            BuyerMenue.ResumeLayout(false);
            grbOrderInto.ResumeLayout(false);
            grbOrderInto.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Label lblTotalPrice;
        private PictureBox imgProductImage1;
        private PictureBox imgProductImage2;
        private PictureBox imgProductImage3;
        private PictureBox imgProductImage4;
        public ContextMenuStrip BuyerMenue;
        private ToolStripMenuItem ShowDetails;
        private Label lblStatus;
        private GroupBox grbOrderInto;
    }
}
