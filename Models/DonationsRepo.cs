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
    }
}