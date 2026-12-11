using photography_management_system_project.Booking;
using ProjectInDesktop.Bookings;
using ProjectInDesktop.User;
using ProjectInDesktop.Admin;
namespace ProjectInDesktop
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            button1.BackColor = Color.Yellow;
        }
        private void btnAdmin_Click(object sender, EventArgs e)
        {
            AdminForm af = new AdminForm();
            af.Show();
        }

        private void btnUser_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Welcome to User Panel");
            UserForm uf = new UserForm();
            uf.Show();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
            DialogResult result = MessageBox.Show(
        "Are you sure you want to Exit?",
        "Exit",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
    );

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
        private void label1_Click(object sender, EventArgs e)
        {
          
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
