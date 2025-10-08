using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace RescuePets.Models
{
    public class AdoptionRepo
    {
        private static string connectionString = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;

        public static void SaveAdoption(int petId, int userId, DateTime adoptionDate)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Adoption (PetID, UserID, AdoptionDate) VALUES (@PetID, @UserID, @AdoptionDate)";
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@PetID", petId);
                cmd.Parameters.AddWithValue("@UserID", userId);
                cmd.Parameters.AddWithValue("@AdoptionDate", adoptionDate);

                connection.Open();
                cmd.ExecuteNonQuery();
                connection.Close();
            }
        }
        public static int GetAdoptionCount()
        {
            int count = 0;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM Adoption"; 
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    connection.Open();
                    count = (int)cmd.ExecuteScalar(); 
                }
            }

            return count;
        }

        public static List<Adoption> GetAllAdoptions()
        {
            List<Adoption> adoptions = new List<Adoption>();
            using (SqlConnection connection = new SqlConnection(connectionString)) 
            {
                connection.Open();

                string query = @"SELECT a.AdoptionID, a.UserID, a.PetID, p.PetName, u.UserName, u.LastName FROM Adoption a INNER JOIN Pet p ON a.PetID = p.PetID INNER JOIN [User] u ON a.UserID = u.UserID";


                SqlCommand cmd = new SqlCommand(query, connection);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Adoption adoption = new Adoption 
                    {
                        AdoptionID = Convert.ToInt32(reader["AdoptionID"]),
                        UserId = Convert.ToInt32(reader["UserID"]),
                        PetId = Convert.ToInt32(reader["PetID"]),
                        Petname = reader["PetName"].ToString(),
                        Name = reader["UserName"].ToString(),
                        Lastname = reader["LastName"].ToString()
                    };
                    adoptions.Add(adoption);
                }
                connection.Close();
            }
            return adoptions;
        }

    }
}