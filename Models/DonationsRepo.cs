using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace RescuePets.Models
{
    public class DonationsRepo
    {
        private static string connectionString = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;

        public static List<Donation> GetDonations()
        {
            List<Donation> donations = new List<Donation>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT DonationID, UserID, UserName, Amount, DonationDate FROM Donation";
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    connection.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Donation donation = new Donation
                            {
                                DonationID = Convert.ToInt32(reader["DonationID"]),
                                UserID = Convert.ToInt32(reader["UserID"]),
                                UserName = reader["UserName"].ToString(),
                                Amount = Convert.ToDecimal(reader["Amount"]),
                                DonationDate = Convert.ToDateTime(reader["DonationDate"])
                            };
                            donations.Add(donation);
                        }
                    }
                    connection.Close();
                }
            }
            return donations;
        }

        public static void SaveDonation(Donation donation)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                var query = "INSERT INTO Donation (UserID,UserName,UserSurname,Amount,DonationDate) " +
                           "VALUES (@UserID,@UserName,@UserSurname,@Amount,@DonationDate)";
                
                using(SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@UserID", donation.UserID);
                    cmd.Parameters.AddWithValue("@UserName",donation.UserName);
                    cmd.Parameters.AddWithValue("@UserSurname", donation.UserSurname);
                    cmd.Parameters.AddWithValue("@Amount", donation.Amount);
                    cmd.Parameters.AddWithValue("@DonationDate", donation.DonationDate);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                }
                           
            }
        }
    }
}