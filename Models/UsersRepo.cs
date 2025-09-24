using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace RescuePets.Models
{
    public class UsersRepo
    {
        private static string connectionString = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;

        public static List<User> GetAllUsers()
        {
            List<User> users = new List<User>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT UserID,UserName,LastName,PhoneNumber From [User]";
                SqlCommand usercmd = new SqlCommand(query, connection);
                connection.Open();
                SqlDataReader userReader = usercmd.ExecuteReader();
                while (userReader.Read())
                {
                    User user = new User
                    {
                        UserId = Convert.ToInt32(userReader["UserID"]),
                        Name = userReader["UserName"].ToString(),
                        Lastname = userReader["LastName"].ToString(),
                        PhoneNumber = userReader["PhoneNumber"].ToString()
                    };
                    users.Add(user);
                }
                connection.Close();
            }
            return users;
        }
        public static List<User> GetAllUserNames()
        {
            List<User> usernames = new List<User>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT UserID, UserName,LastName FROM [User]"; 
                SqlCommand cmd = new SqlCommand(query, connection);
                connection.Open();
                SqlDataReader userReader = cmd.ExecuteReader();

                while (userReader.Read())
                {
                    User user = new User
                    {
                        UserId = Convert.ToInt32(userReader["UserID"]), 
                        Name = userReader["UserName"].ToString(),
                        Lastname = userReader["LastName"].ToString()
                    };
                    usernames.Add(user);
                }
            }
            return usernames;
        }
        public static List<string> GetPhoneNumbers()
        {
            List<string> phoneNumbers = new List<string>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT PhoneNumber FROM [User]";
                SqlCommand cmd = new SqlCommand(query, connection);
                

                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    phoneNumbers.Add(reader["PhoneNumber"].ToString());
                }
            }

            return phoneNumbers;
        }

        public static List<string> GetPhoneNumbersByUser(int userId)
        {
            var phones = new List<string>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT PhoneNumber FROM [User] WHERE UserID=@UserId";
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@UserId", userId);
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    phones.Add(reader["PhoneNumber"].ToString());
                }
            }
            return phones;
        }


    }
}