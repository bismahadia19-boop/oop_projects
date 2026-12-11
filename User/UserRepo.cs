using System.Collections.Generic;
using System.Data.SqlClient;

namespace photography_management_system_project.User
{
    // DB CHANGE: Feedback ke liye poora CRUD - GetAll, Get, Add, Update, Delete
    public class UserRepo
    {
        // DB CHANGE: connection seedha repo ke andar (server ka naam apne hisaab se badal lein)
        private string connectionString = @"Server=DESKTOP-TM63H8Q\SQLEXPRESS;Database=photography;Integrated Security=True;TrustServerCertificate=True;";
        public List<UserModel> GetAll()
        {
            List<UserModel> result = new List<UserModel>();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandText = "SELECT Id, Message FROM Feedbacks ORDER BY Id";
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        UserModel f = new UserModel(r.GetString(1));
                        f.Id = r.GetInt32(0);
                        result.Add(f);
                    }
                }
            }
            return result;
        }

        public UserModel GetById(int id)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandText = "SELECT Id, Message FROM Feedbacks WHERE Id = @id";
                cmd.Parameters.AddWithValue("@id", id);
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        UserModel f = new UserModel(r.GetString(1));
                        f.Id = r.GetInt32(0);
                        return f;
                    }
                }
            }
            return null;
        }

        public void Add(UserModel f)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandText = "INSERT INTO Feedbacks (Message) VALUES (@msg)";
                cmd.Parameters.AddWithValue("@msg", f.Feedback);
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(UserModel f)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandText = "UPDATE Feedbacks SET Message = @msg WHERE Id = @id";
                cmd.Parameters.AddWithValue("@msg", f.Feedback);
                cmd.Parameters.AddWithValue("@id", f.Id);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandText = "DELETE FROM Feedbacks WHERE Id = @id";
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
