using System.Collections.Generic;

namespace photography_management_system_project.User
{
    public class UserService
    {
        private UserRepo repo;

        public UserService(UserRepo repo)
        {
            this.repo = repo;
        }

        public void SaveFeedback(string msg)
        {
            repo.Add(new UserModel(msg));
        }

        // DB CHANGE (NEW): baaki CRUD methods
        public List<UserModel> GetAllFeedbacks()
        {
            return repo.GetAll();
        }

        public UserModel GetFeedback(int id)
        {
            return repo.GetById(id);
        }

        public bool UpdateFeedback(int id, string newMsg)
        {
            UserModel f = repo.GetById(id);
            if (f == null)
                return false;

            f.Feedback = newMsg;
            repo.Update(f);
            return true;
        }

        public bool DeleteFeedback(int id)
        {
            if (repo.GetById(id) == null)
                return false;

            repo.Delete(id);
            return true;
        }
    }
}
