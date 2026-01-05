namespace MPUI
{
    partial class ctrlLogin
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
            lblPassword = new Label();
            lblUserName = new Label();
            txtPassword = new TextBox();
            txtUserName = new TextBox();
            btnLogin = new Button();
            RememberMe = new CheckBox();
            btnNewAcoount = new Button();
            rbSeller = new RadioButton();
            rbBuyer = new RadioButton();
            lblQuesWhoIsTheLogger = new Label();
            SuspendLayout();
            // 
            // lblPassword
            // 
            lblPassword.BackColor = Color.Transparent;
            lblPassword.Cursor = Cursors.PanEast;
            lblPassword.Font = new Font("Stencil", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPassword.ForeColor = SystemColors.ButtonHighlight;
            lblPassword.Location = new Point(19, 52);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(172, 39);
            lblPassword.TabIndex = 6;
            lblPassword.Text = "Password:";
            lblPassword.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblUserName
            // 
            lblUserName.BackColor = Color.Transparent;
            lblUserName.Cursor = Cursors.PanEast;
            lblUserName.Font = new Font("Stencil", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUserName.ForeColor = SystemColors.ButtonHighlight;
            lblUserName.Location = new Point(2, 12);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(195, 39);
            lblUserName.TabIndex = 5;
            lblUserName.Text = "User Name:";
            lblUserName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Stencil", 7.875F, FontStyle.Bold);
            txtPassword.ForeColor = SystemColors.WindowText;
            txtPassword.Location = new Point(188, 52);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(502, 32);
            txtPassword.TabIndex = 8;
            // 
            // txtUserName
            // 
            txtUserName.Font = new Font("Stencil", 7.875F, FontStyle.Bold);
            txtUserName.Location = new Point(188, 12);
            txtUserName.Name = "txtUserName";
            txtUserName.Size = new Size(502, 32);
            txtUserName.TabIndex = 9;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.Transparent;
            btnLogin.Font = new Font("Stencil", 10.125F, FontStyle.Bold);
            btnLogin.ForeColor = Color.Black;
            btnLogin.Location = new Point(460, 89);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(230, 38);
            btnLogin.TabIndex = 10;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            btnLogin.KeyDown += btnLogin_Click;
            // 
            // RememberMe
            // 
            RememberMe.AutoSize = true;
            RememberMe.Checked = true;
            RememberMe.CheckState = CheckState.Checked;
            RememberMe.Font = new Font("Stencil", 7.875F, FontStyle.Italic, GraphicsUnit.Point, 0);
            RememberMe.ForeColor = SystemColors.ButtonHighlight;
            RememberMe.Location = new Point(265, 98);
            RememberMe.Name = "RememberMe";
            RememberMe.Size = new Size(189, 29);
            RememberMe.TabIndex = 11;
            RememberMe.Text = "Remember Me";
            RememberMe.UseVisualStyleBackColor = true;
            // 
            // btnNewAcoount
            // 
            btnNewAcoount.BackColor = Color.Transparent;
            btnNewAcoount.Font = new Font("Stencil", 7.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnNewAcoount.ForeColor = Color.Black;
            btnNewAcoount.Location = new Point(501, 217);
            btnNewAcoount.Name = "btnNewAcoount";
            btnNewAcoount.Size = new Size(189, 30);
            btnNewAcoount.TabIndex = 12;
            btnNewAcoount.Text = "NewAcoount";
            btnNewAcoount.UseVisualStyleBackColor = false;
            btnNewAcoount.Click += btnNewAcoount_Click;
            btnNewAcoount.KeyDown += btnNewAcoount_Click;
            // 
            // rbSeller
            // 
            rbSeller.AutoSize = true;
            rbSeller.Font = new Font("Simplified Arabic Fixed", 7.875F);
            rbSeller.ForeColor = SystemColors.ControlLightLight;
            rbSeller.Location = new Point(175, 219);
            rbSeller.Name = "rbSeller";
            rbSeller.Size = new Size(121, 30);
            rbSeller.TabIndex = 13;
            rbSeller.TabStop = true;
            rbSeller.Text = "Seller";
            rbSeller.UseVisualStyleBackColor = true;
            rbSeller.CheckedChanged += rbSeller_CheckedChanged;
            // 
            // rbBuyer
            // 
            rbBuyer.AutoSize = true;
            rbBuyer.Font = new Font("Simplified Arabic Fixed", 7.875F);
            rbBuyer.ForeColor = SystemColors.ControlLightLight;
            rbBuyer.Location = new Point(175, 183);
            rbBuyer.Name = "rbBuyer";
            rbBuyer.Size = new Size(108, 30);
            rbBuyer.TabIndex = 14;
            rbBuyer.TabStop = true;
            rbBuyer.Text = "Buyer";
            rbBuyer.UseVisualStyleBackColor = true;
            rbBuyer.CheckedChanged += rbBuyer_CheckedChanged;
            // 
            // lblQuesWhoIsTheLogger
            // 
            lblQuesWhoIsTheLogger.BackColor = Color.Transparent;
            lblQuesWhoIsTheLogger.Cursor = Cursors.PanEast;
            lblQuesWhoIsTheLogger.Font = new Font("Stencil", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblQuesWhoIsTheLogger.ForeColor = SystemColors.ButtonHighlight;
            lblQuesWhoIsTheLogger.Location = new Point(3, 197);
            lblQuesWhoIsTheLogger.Name = "lblQuesWhoIsTheLogger";
            lblQuesWhoIsTheLogger.Size = new Size(172, 39);
            lblQuesWhoIsTheLogger.TabIndex = 15;
            lblQuesWhoIsTheLogger.Text = "Are You ?";
            lblQuesWhoIsTheLogger.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ctrlLogin
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(lblQuesWhoIsTheLogger);
            Controls.Add(rbBuyer);
            Controls.Add(rbSeller);
            Controls.Add(btnNewAcoount);
            Controls.Add(RememberMe);
            Controls.Add(btnLogin);
            Controls.Add(txtUserName);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(lblUserName);
            Name = "ctrlLogin";
            Size = new Size(697, 252);
            Load += ctrlLogin_Load;
            KeyPress += ctrlLogin_KeyPress;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPassword;
        private Label lblUserName;
        private TextBox txtPassword;
        private TextBox txtUserName;
        private Button btnLogin;
        private CheckBox RememberMe;
        private Button btnNewAcoount;
        private RadioButton rbSeller;
        private RadioButton rbBuyer;
        private Label lblQuesWhoIsTheLogger;
    }
}
