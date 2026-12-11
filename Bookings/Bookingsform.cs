using photography_management_system_project.Booking;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using photography_management_system_project.Booking;

namespace ProjectInDesktop.Bookings
{
    public partial class Bookingsform : Form
    {
        private BookingService service;
        private string selectedBookingName = "";
        public Bookingsform()
        {
            InitializeComponent();
            BookingRepo repo = new BookingRepo();
            service = new BookingService(repo);
        }

        // 11. Back
        private void Button11_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dgvbookings_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void Bookingsform_Load(object sender, EventArgs e)
        {

        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            dgvBookings.DataSource = null;
            dgvBookings.DataSource = service.GetAll();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

            string name = txtName.Text;
            string shoot = txtShootType.Text;
            string package = txtPackage.Text;

            int hours;

            if (name == "" || shoot == "" || package == "")
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            if (!int.TryParse(txtHours.Text, out hours) || hours <= 0)
            {
                MessageBox.Show("Please enter valid hours.");
                return;
            }

            service.AddBooking(name, shoot, package, hours);

            MessageBox.Show("Booking Added Successfully!");

            dgvBookings.DataSource = null;
            dgvBookings.DataSource = service.GetAll();

            txtName.Clear();
            txtShootType.SelectedIndex = -1;
            txtPackage.SelectedIndex = -1;
            txtHours.Clear();

        }

        private void txtPackage_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();

            if (name == "")
            {
                MessageBox.Show("Please enter client name.");
                return;
            }

            var result = service.Search(name);

            dgvBookings.DataSource = null;
            dgvBookings.DataSource = result;

            if (result.Count == 0)
            {
                MessageBox.Show("No booking found!");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedBookingName == "")
            {
                string name = txtName.Text.Trim();

                if (name == "")
                {
                    MessageBox.Show("Please enter client name.");
                    return;
                }

                var result = service.Search(name);

                if (result.Count == 0)
                {
                    MessageBox.Show("Booking not found!");
                    return;
                }

                BookingModel b = result[0];

                selectedBookingName = b.Name;

                txtName.Text = b.Name;
                txtShootType.Text = b.ShootType;
                txtPackage.Text = b.Package;
                txtHours.Text = b.Hours.ToString();

                MessageBox.Show("Booking details loaded. Now edit the details and click Update again.");

                return;
            }

            // Second click: Save updated details
            string newName = txtName.Text.Trim();
            string shoot = txtShootType.Text;
            string package = txtPackage.Text;

            int hours;

            if (newName == "" || shoot == "" || package == "")
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            if (!int.TryParse(txtHours.Text, out hours) || hours <= 0)
            {
                MessageBox.Show("Please enter valid hours.");
                return;
            }

            bool updated = service.UpdateBooking(
                selectedBookingName, newName, shoot, package, hours);

            if (updated)
            {
                MessageBox.Show("Booking Updated Successfully!");

                selectedBookingName = "";

                dgvBookings.DataSource = null;
                dgvBookings.DataSource = service.GetAll();
            }
            else
            {
                MessageBox.Show("Booking not found!");
                selectedBookingName = "";
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();

            if (name == "")
            {
                MessageBox.Show("Please enter client name.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete this booking?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm == DialogResult.Yes)
            {
                bool result = service.DeleteBooking(name);

                if (result)
                {
                    MessageBox.Show("Booking Deleted Successfully!");

                    dgvBookings.DataSource = null;
                    dgvBookings.DataSource = service.GetAll();

                    txtName.Clear();
                }
                else
                {
                    MessageBox.Show("Booking not found!");
                }
            }
        }

        private void btnSort_Click(object sender, EventArgs e)
        {
            dgvBookings.DataSource = null;
            dgvBookings.DataSource = service.SortByBill();

            MessageBox.Show("Bookings Sorted Successfully!");
        }

        private void btnTotalRevenue_Click(object sender, EventArgs e)
        {
            int total = service.TotalRevenue();

            MessageBox.Show(
                "Total Revenue: Rs. " + total,
                "Revenue");
        }

        private void btnHighest_Click(object sender, EventArgs e)
        {
            BookingModel b = service.Highest();

            if (b == null)
            {
                MessageBox.Show("No bookings available!");
                return;
            }

            MessageBox.Show(
                "Highest Paying Client: " + b.Name +
                "\nShoot Type: " + b.ShootType +
                "\nPackage: " + b.Package +
                "\nHours: " + b.Hours +
                "\nBill: Rs. " + b.Bill,
                "Highest Paying Client"
            );
        }

        private void btnLowest_Click(object sender, EventArgs e)
        {
            BookingModel b = service.Lowest();

            if (b == null)
            {
                MessageBox.Show("No bookings available!");
                return;
            }

            MessageBox.Show(
                "Lowest Paying Client: " + b.Name +
                "\nShoot Type: " + b.ShootType +
                "\nPackage: " + b.Package +
                "\nHours: " + b.Hours +
                "\nBill: Rs. " + b.Bill,
                "Lowest Paying Client"
            );

        }

        private void btnAverage_Click(object sender, EventArgs e)
        {
            int average = service.Average();

            MessageBox.Show(
                "Average Bill Per Client: Rs. " + average,
                "Average Bill"
            );
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
