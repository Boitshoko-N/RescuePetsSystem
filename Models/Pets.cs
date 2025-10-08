using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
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

               

                
                string petQuery = @"
                 SELECT p.PetID, p.PetName, p.Gender, p.Age, p.Location, b.BreedName, 
                   p.Weight, pt.TypeName, p.PetStory, p.ImageUrl,p.Status, p.UserID,
                   u.UserName, u.LastName
                  FROM Pet p
                  INNER JOIN [User] u ON p.UserID = u.UserID
                  INNER JOIN PetType pt ON p.PetTypeID = pt.PetTypeID
                  INNER JOIN Breed b ON b.BreedID = p.BreedID";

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
                        Breed = petReader["BreedName"].ToString(),
                        weight = Convert.ToDouble(petReader["Weight"]),
                        PetType = petReader["TypeName"].ToString(),
                        PetStory = petReader["PetStory"].ToString(),
                        ImageUrl = petReader["ImageUrl"].ToString(),
                        UserId = Convert.ToInt32(petReader["UserID"]),
                        Status = petReader["Status"].ToString(),

                        // Add user info
                        User = new User
                        {
                            Name = petReader["UserName"].ToString(),
                            Lastname = petReader["LastName"].ToString()
                        }
                    };

                    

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
                string query = "SELECT p.PetID, p.PetName, p.Gender,p.Age, p.Location, b.BreedName, p.Weight, pt.TypeName, p.PetStory, p.ImageUrl FROM Pet p " +
                    "INNER JOIN PetType pt ON p.PetTypeID = pt.PetTypeID " +
                    "INNER JOIN Breed b ON b.BreedID = p.BreedID  WHERE p.PetID = @PetID";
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
                        Breed = reader["BreedName"].ToString(),
                        weight = Convert.ToDouble(reader["Weight"]),
                        PetType = reader["TypeName"].ToString(),
                        PetStory = reader["PetStory"].ToString(),
                        ImageUrl = reader["ImageUrl"].ToString()
                    };
                }

                connection.Close();
            }

            return pet;
        }

        public static void UpdatePetStatus(int petId, string status)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "UPDATE Pet SET Status = @Status WHERE PetID = @PetID";
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@PetID", petId);

                connection.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void SavePet(Pet pet)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"
        INSERT INTO Pet 
        (PetName, Gender, [Location], BreedID, PetTypeID, [Weight], PetStory, ImageUrl, Age, [Status], UserID)
        VALUES 
        (@PetName, @Gender, @Location, @BreedID, @PetTypeID, @Weight, @PetStory, @ImageUrl, @Age, @Status, @UserID)";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    // Map parameters
                    cmd.Parameters.AddWithValue("@PetName", pet.PetName);
                    cmd.Parameters.AddWithValue("@Gender", pet.gender);
                    cmd.Parameters.AddWithValue("@Location", pet.location);
                    cmd.Parameters.AddWithValue("@BreedID", pet.BreedId);       
                    cmd.Parameters.AddWithValue("@PetTypeID", pet.PetTypeId);   
                    cmd.Parameters.AddWithValue("@Weight", pet.weight);
                    cmd.Parameters.AddWithValue("@PetStory", pet.PetStory ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@ImageUrl", pet.ImageUrl ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Age", pet.age.ToString());
                    cmd.Parameters.AddWithValue("@Status", pet.Status ?? "Available");
                    cmd.Parameters.AddWithValue("@UserID", pet.UserId);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static List<PetType> GetPetTypes()
        {
            var types = new List<PetType>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT PetTypeID, TypeName FROM PetType";
                SqlCommand cmd = new SqlCommand(query, connection);
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    types.Add(new PetType
                    {
                        PetTypeID = Convert.ToInt32(reader["PetTypeID"]),
                        TypeName = reader["TypeName"].ToString()
                    });
                }
            }
            return types;
        }

        public static List<string> DropDownPetTypes()
        {
            var types = new List<string>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT TypeName FROM PetType"; 
                SqlCommand cmd = new SqlCommand(query, connection);
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    types.Add(reader["TypeName"].ToString());
                }
            }
            return types;
        }



        public static List<string> GetBreedsByType(string petType)
        {
            var breeds = new Dictionary<string, List<string>>()
        {
            { "Dog", new List<string> { "Bull Dog", "Golden Retriever", "Labrador" } },
            { "Cat", new List<string> { "Siamese", "Persian", "Maine Coon" } },
            { "Bird", new List<string> { "Parrot", "Canary", "Finch" } }
        };

            return breeds.ContainsKey(petType) ? breeds[petType] : new List<string>();
        }

        public static List<Breed> GetBreeds()
        {
            List<Breed> Breeds = new List<Breed>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT BreedID, PetTypeID, BreedName FROM Breed";
                SqlCommand cmd = new SqlCommand(query, connection);
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Breeds.Add(new Breed
                    {
                        BreedId = Convert.ToInt32(reader["BreedID"]),
                        PetTypeID = Convert.ToInt32(reader["PetTypeID"]),
                        BreedName = reader["BreedName"].ToString()
                    });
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

        public static List<Pet> FilterByLocation(string location)
        {
            List<Pet> pets = new List<Pet>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT 
                p.PetID, p.PetName, p.Gender, p.Age, p.Weight, 
                p.PetTypeID, pt.TypeName, 
                p.BreedID, b.BreedName, 
                p.Location, p.PetStory, p.ImageUrl, p.UserID, 
                u.UserName, u.LastName FROM Pet p INNER JOIN [User] u ON p.UserID = u.UserID
                INNER JOIN PetType pt ON p.PetTypeID = pt.PetTypeID
                INNER JOIN Breed b ON b.BreedID = p.BreedID
                WHERE p.Location = @Location";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@Location", location);

                    connection.Open();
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
                                PetTypeId = Convert.ToInt32(reader["PetTypeID"]),
                                BreedId = Convert.ToInt32(reader["BreedID"]),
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
                }
            }

            return pets;
        }

        public static List<Pet> FilterByType(int petTypeId)
        {
            List<Pet> pets = new List<Pet>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT 
                p.PetID, p.PetName, p.Gender, p.Age, p.Weight, 
                p.PetTypeID, pt.TypeName, 
                p.BreedID, b.BreedName, 
                p.Location, p.PetStory, p.ImageUrl, p.UserID, 
                u.UserName, u.LastName FROM Pet p INNER JOIN [User] u ON p.UserID = u.UserID
                INNER JOIN PetType pt ON p.PetTypeID = pt.PetTypeID
                INNER JOIN Breed b ON b.BreedID = p.BreedID
                WHERE p.PetTypeID = @PetTypeId";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@PetTypeId", petTypeId);

                    connection.Open();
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
                                PetTypeId = Convert.ToInt32(reader["PetTypeID"]),
                                BreedId = Convert.ToInt32(reader["BreedID"]),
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
                }
            }

            return pets;
        }

        public static List<Pet> FilterByTypeAndBreed(int petTypeId, int breedId)
        {
            List<Pet> pets = new List<Pet>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT p.PetID, p.PetName, p.Gender, p.Age, p.Weight,
                   p.PetTypeID, pt.TypeName,
                   p.BreedID, b.BreedName,
                   p.Location, p.PetStory, p.ImageUrl, p.UserID,
                   u.UserName, u.LastName
            FROM Pet p
            INNER JOIN [User] u ON p.UserID = u.UserID
            INNER JOIN PetType pt ON p.PetTypeID = pt.PetTypeID
            INNER JOIN Breed b ON b.BreedID = p.BreedID
            WHERE p.PetTypeID = @PetTypeId AND p.BreedID = @BreedId";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@PetTypeId", petTypeId);
                    cmd.Parameters.AddWithValue("@BreedId", breedId);
                    connection.Open();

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
                                PetTypeId = Convert.ToInt32(reader["PetTypeID"]),
                                BreedId = Convert.ToInt32(reader["BreedID"]),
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
                }
            }

            return pets;
        }


        public static List<Pet> FilterByLocationAndType(string location, int petTypeId)
        {
            List<Pet> pets = new List<Pet>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT p.PetID, p.PetName, p.Gender, p.Age, p.Weight,
                   p.PetTypeID, pt.TypeName,
                   p.BreedID, b.BreedName,
                   p.Location, p.PetStory, p.ImageUrl, p.UserID,
                   u.UserName, u.LastName
            FROM Pet p
            INNER JOIN [User] u ON p.UserID = u.UserID
            INNER JOIN PetType pt ON p.PetTypeID = pt.PetTypeID
            INNER JOIN Breed b ON b.BreedID = p.BreedID
            WHERE p.Location = @Location AND p.PetTypeID = @PetTypeId";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@Location", location);
                    cmd.Parameters.AddWithValue("@PetTypeId", petTypeId);
                    connection.Open();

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
                                PetTypeId = Convert.ToInt32(reader["PetTypeID"]),
                                BreedId = Convert.ToInt32(reader["BreedID"]),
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
                }
            }

            return pets;
        }


        public static List<Pet> FilterByAll(string location, int petTypeId, int breedId)
        {
            List<Pet> pets = new List<Pet>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT p.PetID, p.PetName, p.Gender, p.Age, p.Weight,
                   p.PetTypeID, pt.TypeName,
                   p.BreedID, b.BreedName,
                   p.Location, p.PetStory, p.ImageUrl, p.UserID,
                   u.UserName, u.LastName
            FROM Pet p
            INNER JOIN [User] u ON p.UserID = u.UserID
            INNER JOIN PetType pt ON p.PetTypeID = pt.PetTypeID
            INNER JOIN Breed b ON b.BreedID = p.BreedID
            WHERE p.Location = @Location AND p.PetTypeID = @PetTypeId AND p.BreedID = @BreedId";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@Location", location);
                    cmd.Parameters.AddWithValue("@PetTypeId", petTypeId);
                    cmd.Parameters.AddWithValue("@BreedId", breedId);
                    connection.Open();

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
                                PetTypeId = Convert.ToInt32(reader["PetTypeID"]),
                                BreedId = Convert.ToInt32(reader["BreedID"]),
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
                }
            }

            return pets;
        }









    }
}