using System.Drawing.Imaging;

namespace MPUI
{
    partial class frmFormFormat
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        public static Image SetImageOpacity(Image image, float opacity)
        {
            Bitmap bmp = new Bitmap(image.Width, image.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                ColorMatrix matrix = new ColorMatrix();
                matrix.Matrix33 = opacity; // قيمة الشفافية من 0.0 إلى 1.0

                ImageAttributes attributes = new ImageAttributes();
                attributes.SetColorMatrix(matrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);

                g.DrawImage(image, new Rectangle(0, 0, bmp.Width, bmp.Height),
                    0, 0, image.Width, image.Height,
                    GraphicsUnit.Pixel, attributes);
            }
            return bmp;
        }


        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            ImageScreen = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)ImageScreen).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Cursor = Cursors.IBeam;
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Stencil", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.DarkGray;
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(1692, 122);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "Title";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ImageScreen
            // 
            ImageScreen.Dock = DockStyle.Fill;
            ImageScreen.Image = Properties.Resources.icons8_shopping_cart_100;
            ImageScreen.Location = new Point(0, 122);
            ImageScreen.Name = "ImageScreen";
            ImageScreen.Size = new Size(1692, 864);
            ImageScreen.SizeMode = PictureBoxSizeMode.Zoom;
            ImageScreen.TabIndex = 5;
            ImageScreen.TabStop = false;
            // 
            // frmFormFormat
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSlateGray;
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(1692, 986);
            Controls.Add(ImageScreen);
            Controls.Add(lblTitle);
            DoubleBuffered = true;
            ForeColor = Color.Transparent;
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "frmFormFormat";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Format";
            FormClosing += frmFormFormat_FormClosing;
            ((System.ComponentModel.ISupportInitialize)ImageScreen).EndInit();
            ResumeLayout(false);
        }

        #endregion
        public Label lblTitle;
        public PictureBox ImageScreen;
    }
}
