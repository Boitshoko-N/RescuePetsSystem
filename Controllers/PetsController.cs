using RescuePets.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Services;
using System.Configuration;
using System.Data.SqlClient;
using System.Data.Common;

namespace RescuePets.Controllers
{
    public class PetsController : Controller
    {
      
        public ActionResult PetsView(string petType = null, string breed = null, string location = null)
        {
            
            ViewBag.PetTypes = Pets.GetPetTypes();
            ViewBag.Locations = Pets.GetLocations();

            List<Pet> pets;
            if (string.IsNullOrEmpty(petType) && string.IsNullOrEmpty(breed) && string.IsNullOrEmpty(location))
            {
                pets = Pets.GetAllPets();
            }
            else
            {
                pets = Pets.GetFilteredPets(petType, breed, location);
            }

            return View(pets);
        }
        public ActionResult ClearFilters()
        {
            // Reset ViewBag data for dropdowns
            ViewBag.PetTypes = Pets.GetPetTypes();    
            ViewBag.Breeds = Pets.GetBreeds();
            ViewBag.Locations = Pets.GetLocations(); 

            // Get all pets
            var pets = Pets.GetAllPets(); 

            return View("PetsView", pets);
        }

        public ActionResult GetPhoneNumbersByUser(int userId)
        {
            var phoneNumbers = UsersRepo.GetAllUsers()
                .Where(u => u.UserId == userId)
                .Select(u => u.PhoneNumber)
                .ToList();

            return Content(string.Join(",", phoneNumbers), "text/plain");
        }




        public ActionResult AdoptView(int id)
        {
            Pets pet = new Pets();

            Pet clickedPet = pet.GetPetById(id);

            if (clickedPet == null) { 
                return HttpNotFound();
            }

            var users = UsersRepo.GetAllUserNames();
            var phoneNumbers = UsersRepo.GetPhoneNumbers();

            var model = new PetUserVM
            {
                Pet = clickedPet,
                Users = users,
                PhoneNumbers = phoneNumbers
            };

            return View(model);


        }
        [HttpPost]
        public ActionResult AdoptPet(PetUserVM model)
        {
            if (ModelState.IsValid)
            {
                // Save adoption to database
                AdoptionRepo.SaveAdoption(model.Pet.PetId, model.SelectedUserId, DateTime.Now);

                TempData["SuccessMessage"] = "Adoption successful! Thank you for giving this pet a new home.";

                // Redirect to success page or back to pets list
                return RedirectToAction("PetsView");
            }

            // If something failed, reload the view
            ViewBag.ErrorMessage = "Something went wrong. Please try again.";
            return View("AdoptView", model);
        }

        public ActionResult PostPetView()
        {
            var model = new PostPetVM
            {
                Users = UsersRepo.GetAllUsers(),
                PetTypes = Pets.GetPetTypes(),
                Breeds = new List<string>(),
                Locations = Pets.GetLocations(),
                PhoneNumbers = new List<string>(),
                Genders = new List<string> { "Male", "Female" }
            };

            return View(model);
        }
        public ActionResult GetBreedsByType(string petType)
        {
            var breeds = Pets.GetBreedsByType(petType); 
            return Content(string.Join(",", breeds), "text/plain");
        }



        // POST: Save Pet
        [HttpPost]
        public ActionResult PostPetView(PostPetVM model)
        {

            if (!ModelState.IsValid)
            {
                var errors = string.Join(", ", ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage));
                TempData["Error"] = "Validation failed: " + errors;
                return View(model);
            }

            // Reload dropdowns in case of validation failure
            model.Users = UsersRepo.GetAllUsers();
            model.PetTypes = Pets.GetPetTypes();
            model.Locations = Pets.GetLocations();
            model.Genders = new List<string> { "Male", "Female" };

            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please fill all required fields correctly.";
                return View(model);
            }

            string imageUrl = "";
            if (model.PetImage != null && model.PetImage.ContentLength > 0)
            {
                try
                {
                    string folderPath = Server.MapPath("~/Content/PetImages/");
                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    string fileName = Path.GetFileName(model.PetImage.FileName);
                    string fullPath = Path.Combine(folderPath, fileName);
                    model.PetImage.SaveAs(fullPath);

                    imageUrl = "/Content/PetImages/" + fileName; 
                }
                catch (Exception ex)
                {
                    TempData["Error"] = "Image upload failed: " + ex.Message;
                    return View(model);
                }
            }

            try
            {
                // Save pet to database
                Pets.SavePet(new Pet
                {
                    PetName = model.PetName,
                    gender = model.SelectedGender,
                    age = model.Age,
                    weight = model.Weight,
                    PetType = model.SelectedPetType,
                    Breed = model.SelectedBreed,
                    location = model.SelectedLocation,
                    PetStory = "Posted by user",
                    ImageUrl = imageUrl,
                    Status = "Available",
                    UserId = model.SelectedUserId
                });

                TempData["Success"] = "Pet posted successfully!";
                return RedirectToAction("PetsView");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Database error: " + ex.Message;
                return View(model);
            }
        }

        private string connectionString;
        private static decimal totalRaised = 0; 

        public PetsController()
        {
            // Read connection string from Web.config
            connectionString = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        }

        // GET: Donations page
        public ActionResult DonationsView()
        {
            decimal totalRaised = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Sum up all donation amounts from the database
                    string query = "SELECT ISNULL(SUM(Amount), 0) FROM Donation";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        totalRaised = Convert.ToDecimal(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Error retrieving donations: " + ex.Message;
            }

            var model = new DonationVM
            {
                Users = UsersRepo.GetAllUsers(),
                PhoneNumbers = new List<string>(),
                TotalRaised = totalRaised,
                Goal = 100000
            };

            // Show feedback if any
            if (TempData["Message"] != null)
            {
                ViewBag.Message = TempData["Message"];
            }

            return View(model);
        }

        // POST: Save donation
        [HttpPost]
        public ActionResult DoDonate(DonationVM model)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    
                    string firstName = "";
                    string surname = "";

                    using (SqlCommand userCmd = new SqlCommand(
                        "SELECT UserName, LastName FROM [User] WHERE UserID = @UserID",
                        connection))
                    {
                        userCmd.Parameters.AddWithValue("@UserID", model.SelectedUserId);
                        using (var reader = userCmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                firstName = reader["UserName"].ToString();
                                surname = reader["LastName"].ToString();
                            }
                        }
                    }

                    // Insert donation
                    string query = @"INSERT INTO Donation (UserID, UserName, UserSurname, Amount, DonationDate) 
                                 VALUES (@UserID, @UserName, @UserSurname, @Amount, @DonationDate)";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@UserID", model.SelectedUserId);
                        cmd.Parameters.AddWithValue("@UserName", firstName ?? "");
                        cmd.Parameters.AddWithValue("@UserSurname", surname ?? "");
                        cmd.Parameters.AddWithValue("@Amount", model.DonationAmount);
                        cmd.Parameters.AddWithValue("@DonationDate", DateTime.Now);

                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            totalRaised += model.DonationAmount; // update progress bar
                            TempData["Message"] = "Donation successful! Thank you for contributing to our cause🎉";
                        }
                        else
                        {
                            TempData["Message"] = "Could Not make donation, please try again!";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Message"] = "Error: " + ex.Message;
            }

            return RedirectToAction("DonationsView");
        }




    }
}