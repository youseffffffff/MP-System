namespace MPUI.Sellers
{
    partial class ctrlSellerDetails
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
            grb = new GroupBox();
            lblProductCountInfo = new Label();
            lblSellerNameInfo = new Label();
            lblIsActiveInfo = new Label();
            lblProductsCount = new Label();
            lblSellerName = new Label();
            lblIsActive = new Label();
            grb.SuspendLayout();
            SuspendLayout();
            // 
            // grb
            // 
            grb.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grb.Controls.Add(lblProductCountInfo);
            grb.Controls.Add(lblSellerNameInfo);
            grb.Controls.Add(lblIsActiveInfo);
            grb.Controls.Add(lblProductsCount);
            grb.Controls.Add(lblSellerName);
            grb.Controls.Add(lblIsActive);
            grb.Font = new Font("Comic Sans MS", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grb.ForeColor = SystemColors.HighlightText;
            grb.Location = new Point(7, 9);
            grb.Name = "grb";
            grb.Size = new Size(1329, 156);
            grb.TabIndex = 1;
            grb.TabStop = false;
            grb.Text = "Info";
            grb.Enter += grb_Enter;
            // 
            // lblProductCountInfo
            // 
            lblProductCountInfo.AutoSize = true;
            lblProductCountInfo.Font = new Font("Comic Sans MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblProductCountInfo.Location = new Point(740, 70);
            lblProductCountInfo.Name = "lblProductCountInfo";
            lblProductCountInfo.Size = new Size(67, 33);
            lblProductCountInfo.TabIndex = 8;
            lblProductCountInfo.Text = "????";
            lblProductCountInfo.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblSellerNameInfo
            // 
            lblSellerNameInfo.AutoSize = true;
            lblSellerNameInfo.Font = new Font("Comic Sans MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSellerNameInfo.Location = new Point(224, 70);
            lblSellerNameInfo.Name = "lblSellerNameInfo";
            lblSellerNameInfo.Size = new Size(67, 33);
            lblSellerNameInfo.TabIndex = 7;
            lblSellerNameInfo.Text = "????";
            lblSellerNameInfo.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblIsActiveInfo
            // 
            lblIsActiveInfo.AutoSize = true;
            lblIsActiveInfo.Font = new Font("Comic Sans MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblIsActiveInfo.Location = new Point(1210, 70);
            lblIsActiveInfo.Name = "lblIsActiveInfo";
            lblIsActiveInfo.Size = new Size(67, 33);
            lblIsActiveInfo.TabIndex = 6;
            lblIsActiveInfo.Text = "????";
            lblIsActiveInfo.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblProductsCount
            // 
            lblProductsCount.AutoSize = true;
            lblProductsCount.Font = new Font("Comic Sans MS", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProductsCount.Location = new Point(528, 68);
            lblProductsCount.Name = "lblProductsCount";
            lblProductsCount.Size = new Size(198, 35);
            lblProductsCount.TabIndex = 5;
            lblProductsCount.Text = "Products Count:";
            // 
            // lblSellerName
            // 
            lblSellerName.AutoSize = true;
            lblSellerName.Font = new Font("Comic Sans MS", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSellerName.Location = new Point(48, 68);
            lblSellerName.Name = "lblSellerName";
            lblSellerName.Size = new Size(169, 35);
            lblSellerName.TabIndex = 3;
            lblSellerName.Text = "Seller Name:";
            // 
            // lblIsActive
            // 
            lblIsActive.AutoSize = true;
            lblIsActive.Font = new Font("Comic Sans MS", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblIsActive.Location = new Point(1061, 68);
            lblIsActive.Name = "lblIsActive";
            lblIsActive.Size = new Size(147, 35);
            lblIsActive.TabIndex = 1;
            lblIsActive.Text = "Is Active ?";
            // 
            // ctrlSellerDetails
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            Controls.Add(grb);
            Name = "ctrlSellerDetails";
            Size = new Size(1357, 188);
            grb.ResumeLayout(false);
            grb.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grb;
        private Label lblProductCountInfo;
        private Label lblSellerNameInfo;
        private Label lblIsActiveInfo;
        private Label lblProductsCount;
        private Label lblSellerName;
        private Label lblIsActive;
    }
}
