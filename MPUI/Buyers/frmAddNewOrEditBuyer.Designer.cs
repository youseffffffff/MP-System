namespace MPUI.Buyers
{
    partial class frmAddNewOrEditBuyer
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
            btnSave = new Button();
            BuyerDetail = new ctrlAddNewOrEditBuyer();
            ((System.ComponentModel.ISupportInitialize)ImageScreen).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Size = new Size(1329, 122);
            // 
            // ImageScreen
            // 
            ImageScreen.Image = null;
            ImageScreen.Location = new Point(0, 0);
            ImageScreen.Size = new Size(1329, 650);
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnSave.BackColor = Color.Transparent;
            btnSave.Font = new Font("Agency FB", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(31, 573);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(251, 52);
            btnSave.TabIndex = 8;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // BuyerDetail
            // 
            BuyerDetail.BackColor = Color.Transparent;
            BuyerDetail.Font = new Font("Tahoma", 7.875F);
            BuyerDetail.Location = new Point(20, 158);
            BuyerDetail.Margin = new Padding(3, 2, 3, 2);
            BuyerDetail.Name = "BuyerDetail";
            BuyerDetail.Size = new Size(1298, 408);
            BuyerDetail.TabIndex = 10;
            // 
            // frmAddNewOrEditBuyer
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1329, 650);
            Controls.Add(BuyerDetail);
            Controls.Add(btnSave);
            Name = "frmAddNewOrEditBuyer";
            Text = "frmAddNewOrEditBuyer";
            Load += frmAddNewOrEditBuyer_Load;
            Controls.SetChildIndex(ImageScreen, 0);
            Controls.SetChildIndex(lblTitle, 0);
            Controls.SetChildIndex(btnSave, 0);
            Controls.SetChildIndex(BuyerDetail, 0);
            ((System.ComponentModel.ISupportInitialize)ImageScreen).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnSave;
        private ctrlAddNewOrEditBuyer BuyerDetail;
    }
}