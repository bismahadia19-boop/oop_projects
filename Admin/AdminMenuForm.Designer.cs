namespace ProjectInDesktop.Admin
{
    partial class AdminMenuForm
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
            btnBookingMenu = new Button();
            btnLogout = new Button();
            SuspendLayout();
            // 
            // btnBookingMenu
            // 
            btnBookingMenu.Location = new Point(265, 102);
            btnBookingMenu.Name = "btnBookingMenu";
            btnBookingMenu.Size = new Size(274, 82);
            btnBookingMenu.TabIndex = 3;
            btnBookingMenu.Text = "Booking Menu";
            btnBookingMenu.UseVisualStyleBackColor = true;
            btnBookingMenu.Click += btnBookingMenu_Click;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(265, 202);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(274, 114);
            btnLogout.TabIndex = 5;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // AdminMenuForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLogout);
            Controls.Add(btnBookingMenu);
            Name = "AdminMenuForm";
            Text = "AdminMenuForm";
            ResumeLayout(false);
        }

        #endregion

        private Button btnBookingMenu;
        private Button btnLogout;
    }
}