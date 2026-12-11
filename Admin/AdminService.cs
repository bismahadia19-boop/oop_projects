namespace photography_management_system_project.Admin
{
    public class AdminService
    {
        private AdminRepo repo;

        public AdminService(AdminRepo repo)
        {
            this.repo = repo;
        }

        public bool Login(string username, string password)
        {
            AdminModel a = repo.GetAdmin();
            return username == a.Username && password == a.Password;
        }
    }
}
