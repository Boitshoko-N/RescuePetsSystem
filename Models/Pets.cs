using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace RescuePets.Models
{
    public class Pets
    {
        private static string connectionString = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;

        public static List<Pet> GetAllPets()
        {
            List<Pet> pets = new List<Pet>();
            List<int> adoptedPetIds = new List<int>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Step 1: Get all adopted pet IDs
                string adoptionQuery = "SELECT PetID FROM Adoption";
                SqlCommand adoptionCmd = new SqlCommand(adoptionQuery, connection);
                SqlDataReader adoptionReader = adoptionCmd.ExecuteReader();
                while (adoptionReader.Read())
                {
                    adoptedPetIds.Add(Convert.ToInt32(adoptionReader["PetID"]));
                }
                adoptionReader.Close();

                // Step 2: Get all pets with user info
                string petQuery = @"
                 SELECT p.PetID, p.PetName, p.Gender, p.Age, p.Location, p.Breed, 
                   p.Weight, p.PetType, p.PetStory, p.ImageUrl, p.UserID,
                   u.UserName, u.LastName
                  FROM Pet p
                  INNER JOIN [User] u ON p.UserID = u.UserID";

                SqlCommand petCmd = new SqlCommand(petQuery, connection);
                SqlDataReader petReader = petCmd.ExecuteReader();

                while (petReader.Read())
                {
                    Pet pet = new Pet
                    {
                        PetId = Convert.ToInt32(petReader["PetID"]),
                        PetName = petReader["PetName"].ToString(),
                        gender = petReader["Gender"].ToString(),
                        age = Convert.ToInt32(petReader["Age"]),
                        location = petReader["Location"].ToString(),
                        Breed = petReader["Breed"].ToString(),
                        weight = Convert.ToDouble(petReader["Weight"]),
                        PetType = petReader["PetType"].ToString(),
                        PetStory = petReader["PetStory"].ToString(),
                        ImageUrl = petReader["ImageUrl"].ToString(),
                        UserId = Convert.ToInt32(petReader["UserID"]),

                        // Add user info
                        User = new User
                        {
                            Name = petReader["UserName"].ToString(),
                            Lastname = petReader["LastName"].ToString()
                        }
                    };

                    // Step 3: Set status based on Adoption table
                    pet.Status = adoptedPetIds.Contains(pet.PetId) ? "Unavailable" : "Available";

                    pets.Add(pet);
                }

                petReader.Close();
                connection.Close();
            }

            return pets;
        }


        public Pet GetPetById(int id)
        {
            Pet pet = null;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT PetID, PetName, Gender,Age, Location, Breed, Weight, PetType, PetStory, ImageUrl FROM Pet WHERE PetID = @PetID";
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@PetID", id);

                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    pet = new Pet
                    {
                        PetId = Convert.ToInt32(reader["PetID"]),
                        PetName = reader["PetName"].ToString(),
                        gender = reader["Gender"].ToString(),
                        age = Convert.ToInt32(reader["Age"]),
                        location = reader["Location"].ToString(),
                        Breed = reader["Breed"].ToString(),
                        weight = Convert.ToDouble(reader["Weight"]),
                        PetType = reader["PetType"].ToString(),
                        PetStory = reader["PetStory"].ToString(),
                        ImageUrl = reader["ImageUrl"].ToString()
                    };
                }

                connection.Close();
            }

            return pet;
        }
        public static void SavePet(Pet pet)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Pet 
                (PetName, Gender, Age, Weight, PetType, Breed, Location, PetStory, ImageUrl, Status, UserID) 
                VALUES 
                (@PetName, @Gender, @Age, @Weight, @PetType, @Breed, @Location, @PetStory, @ImageUrl, @Status, @UserID)";

                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@PetName", pet.PetName);
                cmd.Parameters.AddWithValue("@Gender", pet.gender);
                cmd.Parameters.AddWithValue("@Age", pet.age);
                cmd.Parameters.AddWithValue("@Weight", pet.weight);
                cmd.Parameters.AddWithValue("@PetType", pet.PetType);
                cmd.Parameters.AddWithValue("@Breed", pet.Breed);
                cmd.Parameters.AddWithValue("@Location", pet.location);
                cmd.Parameters.AddWithValue("@PetStory", pet.PetStory);
                cmd.Parameters.AddWithValue("@ImageUrl", pet.ImageUrl);
                cmd.Parameters.AddWithValue("@Status", pet.Status);
                cmd.Parameters.AddWithValue("@UserID", pet.UserId);

                connection.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public static List<string> GetPetTypes()
        {
            
            

            
            
            List<string> petTypes = new List<string>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT DISTINCT PetType FROM Pet";
                SqlCommand cmd = new SqlCommand(query, connection);
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    petTypes.Add(reader["PetType"].ToString());
                }
            }
            return petTypes;
            
        }

        public static List<string> GetBreedsByType(string petType)
        {
            var breeds = new Dictionary<string, List<string>>()
        {
            { "Dog", new List<string> { "Bulldog", "Golden Retriever", "Labrador" } },
            { "Cat", new List<string> { "Siamese", "Persian", "Maine Coon" } },
            { "Bird", new List<string> { "Parrot", "Canary", "Finch" } }
        };

            return breeds.ContainsKey(petType) ? breeds[petType] : new List<string>();
        }

        public static List<string> GetBreeds()
        {
            List<string> Breeds = new List<string>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT DISTINCT Breed FROM Pet";
                SqlCommand cmd = new SqlCommand(query, connection);
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Breeds.Add(reader["Breed"].ToString());
                }
            }
            return Breeds;
        }

        public static List<string> GetLocations()
        {
            List<string> locations = new List<string>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT DISTINCT Location FROM Pet";
                SqlCommand cmd = new SqlCommand(query, connection);
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    locations.Add(reader["Location"].ToString());
                }
            }
            return locations;
        }
        public static List<Pet> GetPetsByType(string petType)
        {
            var pets = new List<Pet>();

            string query = @"SELECT PetID, PetName, Gender, Age, Weight, PetType, Breed, Location, PetStory, ImageUrl, UserID FROM Pet" + (string.IsNullOrEmpty(petType) ? "" : "WHERE PetType = @PetType");

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                if (!string.IsNullOrEmpty(petType))
                    cmd.Parameters.AddWithValue("@PetType", petType);

                connection.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var pet = new Pet
                        {
                            PetId = Convert.ToInt32(reader["PetID"]),
                            PetName = reader["PetName"].ToString(),
                            gender = reader["Gender"].ToString(),
                            age = Convert.ToInt32(reader["Age"]),
                            weight = Convert.ToDouble(reader["Weight"]),
                            PetType = reader["PetType"].ToString(),
                            Breed = reader["Breed"].ToString(),
                            location = reader["Location"].ToString(),
                            PetStory = reader["PetStory"].ToString(),
                            ImageUrl = reader["ImageUrl"].ToString(),
                            UserId = Convert.ToInt32(reader["UserID"])
                        };

                        pets.Add(pet);
                    }
                }
            }

            return pets;
        }
        public static List<Pet> GetFilteredPets(string petType, string breed, string location)
        {
            List<Pet> pets = new List<Pet>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                
                SqlCommand cmd;

                // Base query with join
                string baseQuery = @"SELECT p.PetID, p.PetName, p.Gender, p.Age, p.Weight, p.PetType,p.Breed, p.Location, p.PetStory, p.ImageUrl, p.UserID, u.UserName, u.LastName FROM Pet p INNER JOIN [User] u ON p.UserID = u.UserID";

                // Case 1: Filter by PetType only
                if (!string.IsNullOrEmpty(petType) && string.IsNullOrEmpty(breed) && string.IsNullOrEmpty(location))
                {
                    string query = baseQuery + " WHERE p.PetType = @PetType";
                    cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@PetType", petType);
                }
                // Case 2: Filter by Location only
                else if (string.IsNullOrEmpty(petType) && string.IsNullOrEmpty(breed) && !string.IsNullOrEmpty(location))
                {
                    string query = baseQuery + " WHERE p.Location = @Location";
                    cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@Location", location);
                }
                // Case 3: Filter by PetType AND Breed
                else if (!string.IsNullOrEmpty(petType) && !string.IsNullOrEmpty(breed) && string.IsNullOrEmpty(location))
                {
                    string query = baseQuery + " WHERE p.PetType = @PetType AND p.Breed = @Breed";
                    cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@PetType", petType);
                    cmd.Parameters.AddWithValue("@Breed", breed);
                }
                // Case 4: Filter by ALL THREE (PetType, Breed, Location)
                else if (!string.IsNullOrEmpty(petType) && !string.IsNullOrEmpty(breed) && !string.IsNullOrEmpty(location))
                {
                    string query = baseQuery + " WHERE p.PetType = @PetType AND p.Breed = @Breed AND p.Location = @Location";
                    cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@PetType", petType);
                    cmd.Parameters.AddWithValue("@Breed", breed);
                    cmd.Parameters.AddWithValue("@Location", location);
                }
                // Case 5: Filter by PetType AND Location
                else if (!string.IsNullOrEmpty(petType) && string.IsNullOrEmpty(breed) && !string.IsNullOrEmpty(location))
                {
                    string query = baseQuery + " WHERE p.PetType = @PetType AND p.Location = @Location";
                    cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@PetType", petType);
                    cmd.Parameters.AddWithValue("@Location", location);
                }
                else
                {
                    // Default: Get all pets
                    cmd = new SqlCommand(baseQuery, connection);
                }

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Pet p = new Pet
                        {
                            PetId = Convert.ToInt32(reader["PetID"]),
                            PetName = reader["PetName"].ToString(),
                            gender = reader["Gender"].ToString(),
                            age = Convert.ToInt32(reader["Age"]),
                            weight = Convert.ToDouble(reader["Weight"]),
                            PetType = reader["PetType"].ToString(),
                            Breed = reader["Breed"].ToString(),
                            location = reader["Location"].ToString(),
                            PetStory = reader["PetStory"].ToString(),
                            ImageUrl = reader["ImageUrl"].ToString(),
                            UserId = Convert.ToInt32(reader["UserID"]),

                            User = new User
                            {
                                Name = reader["UserName"].ToString(),
                                Lastname = reader["LastName"].ToString()
                            }

                        };

                        pets.Add(p);
                    }
                }

                connection.Close();
            }

            return pets;
        }


    }
}