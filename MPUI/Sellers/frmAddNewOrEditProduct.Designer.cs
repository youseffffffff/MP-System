namespace MPUI.Sellers
{
    partial class frmAddNewOrEditProduct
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAddNewOrEditProduct));
            ctrlAddNewOrEditProduct1 = new ctrlAddNewOrEditProduct();
            btnSave = new Button();
            ((System.ComponentModel.ISupportInitialize)ImageScreen).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Size = new Size(1470, 122);
            // 
            // ImageScreen
            // 
            ImageScreen.Image = null;
            ImageScreen.Size = new Size(1470, 484);
            // 
            // ctrlAddNewOrEditProduct1
            // 
            ctrlAddNewOrEditProduct1.BackColor = Color.Transparent;
            ctrlAddNewOrEditProduct1.Location = new Point(12, 135);
            ctrlAddNewOrEditProduct1.Name = "ctrlAddNewOrEditProduct1";
            ctrlAddNewOrEditProduct1.Size = new Size(1452, 401);
            ctrlAddNewOrEditProduct1.TabIndex = 6;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnSave.BackColor = Color.Transparent;
            btnSave.Font = new Font("Agency FB", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(27, 542);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(251, 52);
            btnSave.TabIndex = 9;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // frmAddNewOrEditProduct
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1470, 606);
            Controls.Add(btnSave);
            Controls.Add(ctrlAddNewOrEditProduct1);
            Name = "frmAddNewOrEditProduct";
            Text = "frmAddNewProduct";
            Load += frmAddNewOrEditProduct_Load;
            Controls.SetChildIndex(lblTitle, 0);
            Controls.SetChildIndex(ImageScreen, 0);
            Controls.SetChildIndex(ctrlAddNewOrEditProduct1, 0);
            Controls.SetChildIndex(btnSave, 0);
            ((System.ComponentModel.ISupportInitialize)ImageScreen).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ctrlAddNewOrEditProduct ctrlAddNewOrEditProduct1;
        private Button btnSave;
    }
}