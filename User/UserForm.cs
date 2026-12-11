using photography_management_system_project.Booking;
using photography_management_system_project.User;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System;
using System.Windows.Forms;
using photography_management_system_project.Booking;

namespace ProjectInDesktop.User
{
    public partial class UserForm : Form
    {
        private UserService userService;
        private BookingService bookingService;
        public UserForm()
        {
            UserRepo userRepo = new UserRepo();
            userService = new UserService(userRepo);

            BookingRepo bookingRepo = new BookingRepo();
            bookingService = new BookingService(bookingRepo);
            InitializeComponent();
        }

        private void UserForm_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
       "Available Packages:\n\n" +
       "Basic Package - Rs. 1000 per hour\n" +
       "Elite Package - Rs. 2000 per hour\n" +
       "Premium Package - Rs. 3000 per hour",
       "All Packages"
   );
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void lblSearch_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void lblShootTypesList_Click(object sender, EventArgs e)
        {

        }

        private void txtPackagesList_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvUserBookings_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void btnUser_Click(object sender, EventArgs e)
        {

        }

        private void btnViewDatails_Click(object sender, EventArgs e)
        {
            string name = txtSearch.Text.Trim();

            if (name == "")
            {
                MessageBox.Show("Please enter your name.");
                return;
            }

            var result = bookingService.Search(name);

            dgvUserBookings.DataSource = null;
            dgvUserBookings.DataSource = result;

            if (result.Count == 0)
            {
                MessageBox.Show("No booking found!");
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string name = txtSearch.Text.Trim();

            if (name == "")
            {
                MessageBox.Show("Please enter your name.");
                return;
            }

            var result = bookingService.Search(name);

            dgvUserBookings.DataSource = null;
            dgvUserBookings.DataSource = result;

            if (result.Count == 0)
            {
                MessageBox.Show("No booking found!");
            }
        }

        private void btnShootTypes_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
       "Available Shoot Types:\n\n" +
       "Wedding\n" +
       "Solo\n" +
       "Event",
       "All Shoot Types"
   );
        }

        private void btnCheckBill_Click(object sender, EventArgs e)
        {
            string name = txtSearch.Text.Trim();

            if (name == "")
            {
                MessageBox.Show("Please enter your name.");
                return;
            }

            var result = bookingService.Search(name);

            if (result.Count == 0)
            {
                MessageBox.Show("No booking found!");
                return;
            }

            string billDetails = "";

            foreach (var booking in result)
            {
                billDetails += "Name: " + booking.Name +
                               "\nBill: Rs. " + booking.Bill + "\n\n";
            }

            MessageBox.Show(billDetails, "Your Bill");
        }

        private void btnDiscount_Click(object sender, EventArgs e)
        {
            string name = txtSearch.Text.Trim();

            if (name == "")
            {
                MessageBox.Show("Please enter your name.");
                return;
            }

            var result = bookingService.Search(name);

            if (result.Count == 0)
            {
                MessageBox.Show("No booking found!");
                return;
            }

            decimal discount = 0;

            foreach (var booking in result)
            {
                if (booking.Bill > 4000)
                {
                    discount += booking.Bill * 0.05m;
                }
            }

            MessageBox.Show("Your Discount: Rs. " + discount);
        }

        private void btnFeedback_Click(object sender, EventArgs e)
        {
            string feedback = Microsoft.VisualBasic.Interaction.InputBox(
        "Enter your feedback:",
        "Feedback"
    );

            if (feedback.Trim() == "")
            {
                MessageBox.Show("Please enter feedback.");
                return;
            }

            userService.SaveFeedback(feedback);

            MessageBox.Show("Feedback submitted successfully!");
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
             DialogResult result = MessageBox.Show(
        "Are you sure you want to Logout?",
        "Logout",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
    );

    if (result == DialogResult.Yes)
    {
        this.Close();
    }
        }
    }
}
