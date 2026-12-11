namespace photography_management_system_project.Admin
{
    public class AdminRepo
    {
        private AdminModel admin = new AdminModel("admin", "123");

        public AdminModel GetAdmin()
        {
            return admin;
        }
    }
}
