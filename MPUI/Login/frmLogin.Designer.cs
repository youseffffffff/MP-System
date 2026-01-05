namespace MPUI.Login
{
    partial class frmLogin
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
            ctrlLogin1 = new ctrlLogin();
            ((System.ComponentModel.ISupportInitialize)ImageScreen).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Location = new Point(678, 0);
            lblTitle.Size = new Size(756, 146);
            lblTitle.Text = "Login Screen";
            // 
            // ImageScreen
            // 
            ImageScreen.Dock = DockStyle.Left;
            ImageScreen.Image = Properties.Resources.icons8_login_100;
            ImageScreen.Location = new Point(0, 0);
            ImageScreen.Size = new Size(678, 707);
            // 
            // ctrlLogin1
            // 
            ctrlLogin1.Anchor = AnchorStyles.None;
            ctrlLogin1.BackColor = Color.Transparent;
            ctrlLogin1.BorderStyle = BorderStyle.FixedSingle;
            ctrlLogin1.Location = new Point(697, 214);
            ctrlLogin1.Name = "ctrlLogin1";
            ctrlLogin1.Size = new Size(703, 262);
            ctrlLogin1.TabIndex = 6;
            ctrlLogin1.Load += ctrlLogin1_Load;
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1434, 707);
            Controls.Add(ctrlLogin1);
            Name = "frmLogin";
            Text = "frmLogin";
            Load += frmLogin_Load;
            Controls.SetChildIndex(ImageScreen, 0);
            Controls.SetChildIndex(lblTitle, 0);
            Controls.SetChildIndex(ctrlLogin1, 0);
            ((System.ComponentModel.ISupportInitialize)ImageScreen).EndInit();
            ResumeLayout(false);
        }

        #endregion

        public ctrlLogin ctrlLogin1;
    }
}