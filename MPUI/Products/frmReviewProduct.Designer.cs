namespace MPUI.Products
{
    partial class frmReviewProduct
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
            txtCommentInfo = new TextBox();
            lblComment = new Label();
            lblSetRating = new Label();
            ctrlRating1 = new ctrlRating();
            btnReview = new Button();
            ((System.ComponentModel.ISupportInitialize)ImageScreen).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Stencil", 25.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Size = new Size(1002, 122);
            // 
            // ImageScreen
            // 
            ImageScreen.Image = null;
            ImageScreen.Size = new Size(1002, 143);
            // 
            // txtCommentInfo
            // 
            txtCommentInfo.BackColor = SystemColors.HighlightText;
            txtCommentInfo.Font = new Font("Times New Roman", 9F, FontStyle.Italic);
            txtCommentInfo.Location = new Point(535, 141);
            txtCommentInfo.Margin = new Padding(3, 2, 3, 2);
            txtCommentInfo.Multiline = true;
            txtCommentInfo.Name = "txtCommentInfo";
            txtCommentInfo.Size = new Size(457, 116);
            txtCommentInfo.TabIndex = 10;
            // 
            // lblComment
            // 
            lblComment.AutoSize = true;
            lblComment.Font = new Font("Tempus Sans ITC", 7.875F, FontStyle.Bold);
            lblComment.ForeColor = Color.WhiteSmoke;
            lblComment.Location = new Point(398, 150);
            lblComment.Name = "lblComment";
            lblComment.Size = new Size(134, 27);
            lblComment.TabIndex = 11;
            lblComment.Text = "Comment =>";
            // 
            // lblSetRating
            // 
            lblSetRating.AutoSize = true;
            lblSetRating.Font = new Font("Tempus Sans ITC", 7.875F, FontStyle.Bold);
            lblSetRating.ForeColor = Color.WhiteSmoke;
            lblSetRating.Location = new Point(16, 150);
            lblSetRating.Name = "lblSetRating";
            lblSetRating.Size = new Size(135, 27);
            lblSetRating.TabIndex = 13;
            lblSetRating.Text = "Set Rating =>";
            // 
            // ctrlRating1
            // 
            ctrlRating1.BackColor = Color.Transparent;
            ctrlRating1.Location = new Point(157, 137);
            ctrlRating1.Name = "ctrlRating1";
            ctrlRating1.Size = new Size(227, 59);
            ctrlRating1.TabIndex = 14;
            // 
            // btnReview
            // 
            btnReview.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnReview.BackColor = Color.Transparent;
            btnReview.Font = new Font("Agency FB", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReview.ForeColor = Color.White;
            btnReview.Location = new Point(11, 211);
            btnReview.Name = "btnReview";
            btnReview.Size = new Size(516, 46);
            btnReview.TabIndex = 15;
            btnReview.Text = "Review";
            btnReview.UseVisualStyleBackColor = false;
            btnReview.Click += this.btnReview_Click;
            // 
            // frmReviewProduct
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1002, 265);
            Controls.Add(btnReview);
            Controls.Add(ctrlRating1);
            Controls.Add(lblSetRating);
            Controls.Add(txtCommentInfo);
            Controls.Add(lblComment);
            Name = "frmReviewProduct";
            Text = "frmReviewProduct";
            Load += frmReviewProduct_Load;
            Controls.SetChildIndex(lblTitle, 0);
            Controls.SetChildIndex(ImageScreen, 0);
            Controls.SetChildIndex(lblComment, 0);
            Controls.SetChildIndex(txtCommentInfo, 0);
            Controls.SetChildIndex(lblSetRating, 0);
            Controls.SetChildIndex(ctrlRating1, 0);
            Controls.SetChildIndex(btnReview, 0);
            ((System.ComponentModel.ISupportInitialize)ImageScreen).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCommentInfo;
        private Label lblComment;
        private Label lblSetRating;
        private ctrlRating ctrlRating1;
        private Button btnReview;
    }
}