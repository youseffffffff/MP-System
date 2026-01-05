namespace MPUI.Products
{
    partial class frmShowAllProducts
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
            ((System.ComponentModel.ISupportInitialize)ImageScreen).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Comic Sans MS", 28.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Size = new Size(2020, 122);
            // 
            // ImageScreen
            // 
            ImageScreen.Image = null;
            ImageScreen.Location = new Point(0, 0);
            ImageScreen.Size = new Size(2020, 922);
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.Location = new Point(0, 125);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(2020, 797);
            flowLayoutPanel1.TabIndex = 6;
            // 
            // frmShowAllProducts
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            ClientSize = new Size(2020, 922);
            Controls.Add(flowLayoutPanel1);
            Name = "frmShowAllProducts";
            Load += ShowAllProducts_Load;
            Controls.SetChildIndex(ImageScreen, 0);
            Controls.SetChildIndex(flowLayoutPanel1, 0);
            Controls.SetChildIndex(lblTitle, 0);
            ((System.ComponentModel.ISupportInitialize)ImageScreen).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private FlowLayoutPanel flowLayoutPanel1;
    }
}