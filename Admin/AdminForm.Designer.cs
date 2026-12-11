namespace ProjectInDesktop.Admin
{
    partial class AdminForm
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
            lblAdminLogin = new Label();
            lblUsername = new Label();
            lblPassword = new Label();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            btnLogin = new Button();
            SuspendLayout();
            // 
            // lblAdminLogin
            // 
            lblAdminLogin.AutoSize = true;
            lblAdminLogin.Font = new Font("Gill Sans Ultra Bold", 30F);
            lblAdminLogin.Location = new Point(268, 65);
            lblAdminLogin.Name = "lblAdminLogin";
            lblAdminLogin.Size = new Size(342, 56);
            lblAdminLogin.TabIndex = 0;
            lblAdminLogin.Text = "Admin Login";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 20F);
            lblUsername.Location = new Point(282, 255);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(136, 37);
            lblUsername.TabIndex = 5;
            lblUsername.Text = "Username";
            lblUsername.Click += lblUsername_Click;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 20F);
            lblPassword.Location = new Point(282, 325);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(128, 37);
            lblPassword.TabIndex = 6;
            lblPassword.Text = "Password";
            lblPassword.Click += lblPassword_Click;
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Segoe UI", 20F);
            txtUsername.Location = new Point(453, 255);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(145, 43);
            txtUsername.TabIndex = 7;
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 20F);
            txtPassword.Location = new Point(453, 325);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(145, 43);
            txtPassword.TabIndex = 8;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // btnLogin
            // 
            btnLogin.Font = new Font("Segoe UI", 20F);
            btnLogin.Location = new Point(308, 147);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(247, 82);
            btnLogin.TabIndex = 9;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLogin);
            Controls.Add(txtPassword);
            Controls.Add(txtUsername);
            Controls.Add(lblPassword);
            Controls.Add(lblUsername);
            Controls.Add(lblAdminLogin);
            Name = "AdminForm";
            Text = "AdminForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAdminLogin;
        private Label lblUsername;
        private Label lblPassword;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
    }
}