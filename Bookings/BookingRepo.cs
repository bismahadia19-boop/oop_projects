using System.Collections.Generic;
using System.Data.SqlClient;

namespace photography_management_system_project.Booking
{
    // DB CHANGE: ab List ki jagah SQL Server database use hota hai - sirf SQL, koi logic nahi
    public class BookingRepo
    {
        // DB CHANGE: connection seedha repo ke andar (server ka naam apne hisaab se badal lein)
        private string connectionString = @"Server=DESKTOP-TM63H8Q\SQLEXPRESS;Database=photography;Integrated Security=True;TrustServerCertificate=True;";
        private const string SelectColumns = "SELECT Id, Name, ShootType, Package, Hours, Bill FROM Bookings";

        // ek row se BookingModel banao
        private BookingModel ReadBooking(SqlDataReader r)
        {
            BookingModel b = new BookingModel(
                r.GetString(1), r.GetString(2), r.GetString(3), r.GetInt32(4), r.GetInt32(5));
            b.Id = r.GetInt32(0);
            return b;
        }

        public List<BookingModel> GetAll()
        {
            List<BookingModel> result = new List<BookingModel>();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandText = SelectColumns + " ORDER BY Id";
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                        result.Add(ReadBooking(r));
                }
            }
            return result;
        }

        public void Add(BookingModel b)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandText = "INSERT INTO Bookings (Name, ShootType, Package, Hours, Bill) " +
                                  "VALUES (@name, @shoot, @package, @hours, @bill)";
                cmd.Parameters.AddWithValue("@name", b.Name);
                cmd.Parameters.AddWithValue("@shoot", b.ShootType);
                cmd.Parameters.AddWithValue("@package", b.Package);
                cmd.Parameters.AddWithValue("@hours", b.Hours);
                cmd.Parameters.AddWithValue("@bill", b.Bill);
                cmd.ExecuteNonQuery();
            }
        }

        // DB CHANGE (NEW): list mein object badalna kaafi tha, database mein UPDATE chalana padta hai
        public void Update(BookingModel b)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandText = "UPDATE Bookings SET Name=@name, ShootType=@shoot, Package=@package, " +
                                  "Hours=@hours, Bill=@bill WHERE Id=@id";
                cmd.Parameters.AddWithValue("@name", b.Name);
                cmd.Parameters.AddWithValue("@shoot", b.ShootType);
                cmd.Parameters.AddWithValue("@package", b.Package);
                cmd.Parameters.AddWithValue("@hours", b.Hours);
                cmd.Parameters.AddWithValue("@bill", b.Bill);
                cmd.Parameters.AddWithValue("@id", b.Id);
                cmd.ExecuteNonQuery();
            }
        }

        public void Remove(BookingModel b)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandText = "DELETE FROM Bookings WHERE Id=@id";
                cmd.Parameters.AddWithValue("@id", b.Id);
                cmd.ExecuteNonQuery();
            }
        }

        public List<BookingModel> FindByName(string name)
        {
            List<BookingModel> result = new List<BookingModel>();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandText = SelectColumns + " WHERE Name = @name ORDER BY Id";
                cmd.Parameters.AddWithValue("@name", name);
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                        result.Add(ReadBooking(r));
                }
            }
            return result;
        }
    }
}
