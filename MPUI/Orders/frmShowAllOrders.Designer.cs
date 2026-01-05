namespace MPUI.Buyers
{
    partial class frmShowAllOrders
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
            lblTitle.Size = new Size(1871, 133);
            lblTitle.Text = "You'r Orders History";
            // 
            // ImageScreen
            // 
            ImageScreen.Image = null;
            ImageScreen.Location = new Point(0, 0);
            ImageScreen.Size = new Size(1871, 893);
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.Location = new Point(0, 136);
            flowLayoutPanel1.Margin = new Padding(0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(1871, 757);
            flowLayoutPanel1.TabIndex = 6;
            // 
            // frmShowAllOrders
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1871, 893);
            Controls.Add(flowLayoutPanel1);
            Name = "frmShowAllOrders";
            Text = "You'r Orders History";
            Load += frmShowAllOrders_Load;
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