namespace ProjectInDesktop.User
{
    partial class UserForm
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
            TextBox txtPackagesList;
            lblUser = new Label();
            btnViewDatails = new Button();
            btnSearch = new Button();
            btnPackages = new Button();
            btnShootTypes = new Button();
            btnCheckBill = new Button();
            btnDiscount = new Button();
            btnFeedback = new Button();
            btnLogout = new Button();
            dgvUserBookings = new DataGridView();
            lblFeedback = new Label();
            txtFeedback = new TextBox();
            txtSearch = new TextBox();
            lblSearch = new Label();
            lblBill = new Label();
            lblDiscount = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            lblBillValue = new Label();
            lblDiscountValue = new Label();
            lblPackagesList = new Label();
            lblShootTypesList = new Label();
            txtShootTypesList = new TextBox();
            txtPackagesList = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvUserBookings).BeginInit();
            SuspendLayout();
            // 
            // txtPackagesList
            // 
            txtPackagesList.Location = new Point(168, 218);
            txtPackagesList.Multiline = true;
            txtPackagesList.Name = "txtPackagesList";
            txtPackagesList.ReadOnly = true;
            txtPackagesList.Size = new Size(100, 90);
            txtPackagesList.TabIndex = 22;
            txtPackagesList.TextChanged += txtPackagesList_TextChanged;
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Gill Sans Ultra Bold", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUser.Location = new Point(432, 30);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(103, 39);
            lblUser.TabIndex = 0;
            lblUser.Text = "USER";
            lblUser.Click += label1_Click;
            // 
            // btnViewDatails
            // 
            btnViewDatails.Location = new Point(7, 401);
            btnViewDatails.Name = "btnViewDatails";
            btnViewDatails.Size = new Size(181, 41);
            btnViewDatails.TabIndex = 1;
            btnViewDatails.Text = "View Your Booking Details";
            btnViewDatails.UseVisualStyleBackColor = true;
            btnViewDatails.Click += btnViewDatails_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(209, 401);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(154, 41);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search Your Booking ";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnPackages
            // 
            btnPackages.Location = new Point(371, 419);
            btnPackages.Name = "btnPackages";
            btnPackages.Size = new Size(181, 23);
            btnPackages.TabIndex = 3;
            btnPackages.Text = "View All Packages";
            btnPackages.UseVisualStyleBackColor = true;
            btnPackages.Click += button3_Click;
            // 
            // btnShootTypes
            // 
            btnShootTypes.Location = new Point(567, 419);
            btnShootTypes.Name = "btnShootTypes";
            btnShootTypes.Size = new Size(124, 23);
            btnShootTypes.TabIndex = 4;
            btnShootTypes.Text = "View All Shoot Types";
            btnShootTypes.UseVisualStyleBackColor = true;
            btnShootTypes.Click += btnShootTypes_Click;
            // 
            // btnCheckBill
            // 
            btnCheckBill.Location = new Point(732, 419);
            btnCheckBill.Name = "btnCheckBill";
            btnCheckBill.Size = new Size(154, 23);
            btnCheckBill.TabIndex = 5;
            btnCheckBill.Text = "Check Your Bill";
            btnCheckBill.UseVisualStyleBackColor = true;
            btnCheckBill.Click += btnCheckBill_Click;
            // 
            // btnDiscount
            // 
            btnDiscount.Location = new Point(12, 466);
            btnDiscount.Name = "btnDiscount";
            btnDiscount.Size = new Size(75, 23);
            btnDiscount.TabIndex = 6;
            btnDiscount.Text = "Discount";
            btnDiscount.UseVisualStyleBackColor = true;
            btnDiscount.Click += btnDiscount_Click;
            // 
            // btnFeedback
            // 
            btnFeedback.Location = new Point(113, 466);
            btnFeedback.Name = "btnFeedback";
            btnFeedback.Size = new Size(75, 23);
            btnFeedback.TabIndex = 7;
            btnFeedback.Text = "FeedBack";
            btnFeedback.UseVisualStyleBackColor = true;
            btnFeedback.Click += btnFeedback_Click;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(209, 466);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(75, 23);
            btnLogout.TabIndex = 8;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // dgvUserBookings
            // 
            dgvUserBookings.AllowUserToAddRows = false;
            dgvUserBookings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUserBookings.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUserBookings.Location = new Point(432, 72);
            dgvUserBookings.Name = "dgvUserBookings";
            dgvUserBookings.ReadOnly = true;
            dgvUserBookings.Size = new Size(465, 314);
            dgvUserBookings.TabIndex = 9;
            dgvUserBookings.CellContentClick += dgvUserBookings_CellContentClick;
            // 
            // lblFeedback
            // 
            lblFeedback.AutoSize = true;
            lblFeedback.Location = new Point(59, 90);
            lblFeedback.Name = "lblFeedback";
            lblFeedback.Size = new Size(84, 15);
            lblFeedback.TabIndex = 10;
            lblFeedback.Text = "Your Feedback";
            // 
            // txtFeedback
            // 
            txtFeedback.Location = new Point(168, 82);
            txtFeedback.Multiline = true;
            txtFeedback.Name = "txtFeedback";
            txtFeedback.Size = new Size(100, 23);
            txtFeedback.TabIndex = 11;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(168, 118);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(100, 23);
            txtSearch.TabIndex = 12;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(44, 126);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(99, 15);
            lblSearch.TabIndex = 13;
            lblSearch.Text = "Enter Your Name:";
            lblSearch.Click += lblSearch_Click;
            // 
            // lblBill
            // 
            lblBill.AutoSize = true;
            lblBill.Location = new Point(59, 164);
            lblBill.Name = "lblBill";
            lblBill.Size = new Size(53, 15);
            lblBill.TabIndex = 14;
            lblBill.Text = "Your Bill:";
            // 
            // lblDiscount
            // 
            lblDiscount.AutoSize = true;
            lblDiscount.Location = new Point(44, 197);
            lblDiscount.Name = "lblDiscount";
            lblDiscount.Size = new Size(84, 15);
            lblDiscount.TabIndex = 15;
            lblDiscount.Text = "Your Discount:";
            lblDiscount.Click += label2_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(168, 156);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 16;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(168, 189);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(100, 23);
            textBox2.TabIndex = 17;
            // 
            // lblBillValue
            // 
            lblBillValue.AutoSize = true;
            lblBillValue.Location = new Point(290, 156);
            lblBillValue.Name = "lblBillValue";
            lblBillValue.Size = new Size(28, 15);
            lblBillValue.TabIndex = 18;
            lblBillValue.Text = "Rs.0";
            // 
            // lblDiscountValue
            // 
            lblDiscountValue.AutoSize = true;
            lblDiscountValue.Location = new Point(290, 197);
            lblDiscountValue.Name = "lblDiscountValue";
            lblDiscountValue.Size = new Size(28, 15);
            lblDiscountValue.TabIndex = 19;
            lblDiscountValue.Text = "Rs.0";
            // 
            // lblPackagesList
            // 
            lblPackagesList.AutoSize = true;
            lblPackagesList.Location = new Point(36, 265);
            lblPackagesList.Name = "lblPackagesList";
            lblPackagesList.Size = new Size(107, 15);
            lblPackagesList.TabIndex = 20;
            lblPackagesList.Text = "Available Packages";
            // 
            // lblShootTypesList
            // 
            lblShootTypesList.AutoSize = true;
            lblShootTypesList.Location = new Point(36, 348);
            lblShootTypesList.Name = "lblShootTypesList";
            lblShootTypesList.Size = new Size(121, 15);
            lblShootTypesList.TabIndex = 21;
            lblShootTypesList.Text = "Available Shoot Types";
            lblShootTypesList.Click += lblShootTypesList_Click;
            // 
            // txtShootTypesList
            // 
            txtShootTypesList.Location = new Point(168, 323);
            txtShootTypesList.Multiline = true;
            txtShootTypesList.Name = "txtShootTypesList";
            txtShootTypesList.ReadOnly = true;
            txtShootTypesList.Size = new Size(103, 72);
            txtShootTypesList.TabIndex = 23;
            // 
            // UserForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(942, 501);
            Controls.Add(txtShootTypesList);
            Controls.Add(txtPackagesList);
            Controls.Add(lblShootTypesList);
            Controls.Add(lblPackagesList);
            Controls.Add(lblDiscountValue);
            Controls.Add(lblBillValue);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(lblDiscount);
            Controls.Add(lblBill);
            Controls.Add(lblSearch);
            Controls.Add(txtSearch);
            Controls.Add(txtFeedback);
            Controls.Add(lblFeedback);
            Controls.Add(dgvUserBookings);
            Controls.Add(btnLogout);
            Controls.Add(btnFeedback);
            Controls.Add(btnDiscount);
            Controls.Add(btnCheckBill);
            Controls.Add(btnShootTypes);
            Controls.Add(btnPackages);
            Controls.Add(btnSearch);
            Controls.Add(btnViewDatails);
            Controls.Add(lblUser);
            Name = "UserForm";
            Text = "UserForm";
            Load += UserForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvUserBookings).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblUser;
        private Button btnViewDatails;
        private Button btnSearch;
        private Button btnPackages;
        private Button btnShootTypes;
        private Button btnCheckBill;
        private Button btnDiscount;
        private Button btnFeedback;
        private Button btnLogout;
        private DataGridView dgvUserBookings;
        private Label lblFeedback;
        private TextBox txtFeedback;
        private TextBox txtSearch;
        private Label lblSearch;
        private Label lblBill;
        private Label lblDiscount;
        private TextBox textBox1;
        private TextBox textBox2;
        private Label lblBillValue;
        private Label lblDiscountValue;
        private Label lblPackagesList;
        private Label lblShootTypesList;
        private TextBox txtPackagesList;
        private TextBox txtShootTypesList;
    }
}