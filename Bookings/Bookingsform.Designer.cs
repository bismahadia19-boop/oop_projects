namespace ProjectInDesktop.Bookings
{
    partial class Bookingsform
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
            lblbooking = new Label();
            btnShowAll = new Button();
            btnSearch = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSort = new Button();
            btnTotalRevenue = new Button();
            btnHighest = new Button();
            btnLowest = new Button();
            btnAverage = new Button();
            btnBack = new Button();
            dgvBookings = new DataGridView();
            colName = new DataGridViewTextBoxColumn();
            colShootType = new DataGridViewTextBoxColumn();
            colPackage = new DataGridViewTextBoxColumn();
            colHours = new DataGridViewTextBoxColumn();
            colBill = new DataGridViewTextBoxColumn();
            lblName = new Label();
            lblShootType = new Label();
            lblPackage = new Label();
            lblHours = new Label();
            txtName = new TextBox();
            txtHours = new TextBox();
            txtShootType = new ComboBox();
            txtPackage = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvBookings).BeginInit();
            SuspendLayout();
            // 
            // lblbooking
            // 
            lblbooking.BorderStyle = BorderStyle.Fixed3D;
            lblbooking.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblbooking.Location = new Point(397, 9);
            lblbooking.Name = "lblbooking";
            lblbooking.Size = new Size(140, 49);
            lblbooking.TabIndex = 0;
            lblbooking.Text = "Bookings";
            lblbooking.Click += label1_Click;
            // 
            // btnShowAll
            // 
            btnShowAll.Font = new Font("Century", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnShowAll.Location = new Point(12, 400);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(119, 32);
            btnShowAll.TabIndex = 1;
            btnShowAll.Text = "Show all Bookings";
            btnShowAll.UseVisualStyleBackColor = true;
            btnShowAll.Click += btnShowAll_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(173, 400);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(128, 32);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search Bookings";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(325, 407);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(137, 25);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Add Booking";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(489, 407);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(132, 25);
            btnUpdate.TabIndex = 4;
            btnUpdate.Text = "  Update ";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(650, 405);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(115, 25);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Delete ";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSort
            // 
            btnSort.Location = new Point(797, 405);
            btnSort.Name = "btnSort";
            btnSort.Size = new Size(123, 25);
            btnSort.TabIndex = 6;
            btnSort.Text = "Sorting";
            btnSort.UseVisualStyleBackColor = true;
            btnSort.Click += btnSort_Click;
            // 
            // btnTotalRevenue
            // 
            btnTotalRevenue.Location = new Point(12, 457);
            btnTotalRevenue.Name = "btnTotalRevenue";
            btnTotalRevenue.Size = new Size(115, 25);
            btnTotalRevenue.TabIndex = 7;
            btnTotalRevenue.Text = "Total Revenue";
            btnTotalRevenue.UseVisualStyleBackColor = true;
            btnTotalRevenue.Click += btnTotalRevenue_Click;
            // 
            // btnHighest
            // 
            btnHighest.Location = new Point(149, 457);
            btnHighest.Name = "btnHighest";
            btnHighest.Size = new Size(152, 25);
            btnHighest.TabIndex = 8;
            btnHighest.Text = "Highest Paying Client";
            btnHighest.UseVisualStyleBackColor = true;
            btnHighest.Click += btnHighest_Click;
            // 
            // btnLowest
            // 
            btnLowest.Location = new Point(324, 457);
            btnLowest.Name = "btnLowest";
            btnLowest.Size = new Size(138, 25);
            btnLowest.TabIndex = 9;
            btnLowest.Text = "Lowest Paying Client";
            btnLowest.UseVisualStyleBackColor = true;
            btnLowest.Click += btnLowest_Click;
            // 
            // btnAverage
            // 
            btnAverage.Location = new Point(489, 457);
            btnAverage.Name = "btnAverage";
            btnAverage.Size = new Size(138, 25);
            btnAverage.TabIndex = 10;
            btnAverage.Text = "Average Bill Per Client";
            btnAverage.UseVisualStyleBackColor = true;
            btnAverage.Click += btnAverage_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(650, 450);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(128, 32);
            btnBack.TabIndex = 11;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // dgvBookings
            // 
            dgvBookings.AllowUserToAddRows = false;
            dgvBookings.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBookings.Columns.AddRange(new DataGridViewColumn[] { colName, colShootType, colPackage, colHours, colBill });
            dgvBookings.Location = new Point(507, 81);
            dgvBookings.Name = "dgvBookings";
            dgvBookings.Size = new Size(413, 297);
            dgvBookings.TabIndex = 12;
            dgvBookings.CellContentClick += dgvbookings_CellContentClick;
            // 
            // colName
            // 
            colName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colName.DataPropertyName = "Name";
            colName.HeaderText = "Name";
            colName.Name = "colName";
            colName.ReadOnly = true;
            colName.Resizable = DataGridViewTriState.True;
            // 
            // colShootType
            // 
            colShootType.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colShootType.DataPropertyName = "ShootType";
            colShootType.HeaderText = "ShootType";
            colShootType.Name = "colShootType";
            colShootType.ReadOnly = true;
            // 
            // colPackage
            // 
            colPackage.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colPackage.DataPropertyName = "Package";
            colPackage.HeaderText = "Package";
            colPackage.Name = "colPackage";
            colPackage.ReadOnly = true;
            // 
            // colHours
            // 
            colHours.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colHours.DataPropertyName = "Hours";
            colHours.HeaderText = "Hours";
            colHours.Name = "colHours";
            colHours.ReadOnly = true;
            // 
            // colBill
            // 
            colBill.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colBill.DataPropertyName = "Bill";
            colBill.HeaderText = "Bill";
            colBill.Name = "colBill";
            colBill.ReadOnly = true;
            // 
            // lblName
            // 
            lblName.Font = new Font("Goudy Old Style", 12F);
            lblName.Location = new Point(41, 79);
            lblName.Name = "lblName";
            lblName.Size = new Size(108, 24);
            lblName.TabIndex = 13;
            lblName.Text = "Client Name";
            lblName.Click += label2_Click;
            // 
            // lblShootType
            // 
            lblShootType.Font = new Font("Goudy Old Style", 11F);
            lblShootType.Location = new Point(41, 119);
            lblShootType.Name = "lblShootType";
            lblShootType.Size = new Size(108, 24);
            lblShootType.TabIndex = 14;
            lblShootType.Text = "Shoot Type";
            // 
            // lblPackage
            // 
            lblPackage.Font = new Font("Goudy Old Style", 11F);
            lblPackage.Location = new Point(41, 152);
            lblPackage.Name = "lblPackage";
            lblPackage.Size = new Size(76, 24);
            lblPackage.TabIndex = 15;
            lblPackage.Text = "Package";
            lblPackage.Click += label4_Click;
            // 
            // lblHours
            // 
            lblHours.Font = new Font("Goudy Old Style", 11F);
            lblHours.Location = new Point(41, 191);
            lblHours.Name = "lblHours";
            lblHours.Size = new Size(60, 26);
            lblHours.TabIndex = 16;
            lblHours.Text = "Hours";
            lblHours.Click += label5_Click;
            // 
            // txtName
            // 
            txtName.Location = new Point(201, 81);
            txtName.Name = "txtName";
            txtName.Size = new Size(100, 22);
            txtName.TabIndex = 17;
            // 
            // txtHours
            // 
            txtHours.Location = new Point(201, 190);
            txtHours.Name = "txtHours";
            txtHours.Size = new Size(100, 22);
            txtHours.TabIndex = 20;
            // 
            // txtShootType
            // 
            txtShootType.FormattingEnabled = true;
            txtShootType.Items.AddRange(new object[] { "Wedding", "Solo", "Event" });
            txtShootType.Location = new Point(201, 124);
            txtShootType.Name = "txtShootType";
            txtShootType.Size = new Size(121, 24);
            txtShootType.TabIndex = 21;
            // 
            // txtPackage
            // 
            txtPackage.FormattingEnabled = true;
            txtPackage.Items.AddRange(new object[] { "Basic", "Elite", "Premium" });
            txtPackage.Location = new Point(201, 154);
            txtPackage.Name = "txtPackage";
            txtPackage.Size = new Size(121, 24);
            txtPackage.TabIndex = 22;
            txtPackage.SelectedIndexChanged += txtPackage_SelectedIndexChanged;
            // 
            // Bookingsform
            // 
            AutoScaleDimensions = new SizeF(6F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(949, 494);
            Controls.Add(txtPackage);
            Controls.Add(txtShootType);
            Controls.Add(txtHours);
            Controls.Add(txtName);
            Controls.Add(lblHours);
            Controls.Add(lblPackage);
            Controls.Add(lblShootType);
            Controls.Add(lblName);
            Controls.Add(dgvBookings);
            Controls.Add(btnBack);
            Controls.Add(btnAverage);
            Controls.Add(btnLowest);
            Controls.Add(btnHighest);
            Controls.Add(btnTotalRevenue);
            Controls.Add(btnSort);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(btnSearch);
            Controls.Add(btnShowAll);
            Controls.Add(lblbooking);
            Font = new Font("Goudy Old Style", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "Bookingsform";
            Text = "Bookingsform";
            Load += Bookingsform_Load;
            ((System.ComponentModel.ISupportInitialize)dgvBookings).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblbooking;
        private Button btnShowAll;
        private Button btnSearch;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSort;
        private Button btnTotalRevenue;
        private Button btnHighest;
        private Button btnLowest;
        private Button btnAverage;
        private Button btnBack;
        private DataGridView dgvBookings;
        private Label lblName;
        private Label lblShootType;
        private Label lblPackage;
        private Label lblHours;
        private TextBox txtName;
        private TextBox txtHours;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colShootType;
        private DataGridViewTextBoxColumn colPackage;
        private DataGridViewTextBoxColumn colHours;
        private DataGridViewTextBoxColumn colBill;
        private ComboBox txtShootType;
        private ComboBox txtPackage;
    }
}