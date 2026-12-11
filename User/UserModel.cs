namespace photography_management_system_project.User
{
    // User ka feedback
    public class UserModel
    {
        public int Id { get; set; }
        public string Feedback { get; set; }

        public UserModel(string feedback)
        {
            Feedback = feedback;
        }
    }
}
