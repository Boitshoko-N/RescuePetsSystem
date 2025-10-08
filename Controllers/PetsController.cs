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

        public ActionResult PetsView(int petTypeId = 0, int breedId = 0, string location = null)
        {
            ViewBag.PetTypes = Pets.GetPetTypes();
            ViewBag.Locations = Pets.GetLocations();

            List<Pet> filteredPets;

            bool hasType = petTypeId != 0;
            bool hasBreed = breedId != 0;
            bool hasLocation = !string.IsNullOrEmpty(location);

            

            
            if (hasType && hasBreed && hasLocation)
                filteredPets = Pets.FilterByAll(location, petTypeId, breedId);
            else if (hasType && hasBreed)
                filteredPets = Pets.FilterByTypeAndBreed(petTypeId, breedId);
            else if (hasType && hasLocation)
                filteredPets = Pets.FilterByLocationAndType(location, petTypeId);
            else if (hasType)
                filteredPets = Pets.FilterByType(petTypeId);
            else if (hasLocation)
                filteredPets = Pets.FilterByLocation(location);
            else
                filteredPets = Pets.GetAllPets(); 

            return View(filteredPets);
        }


        public ActionResult ClearFilters()
        {
            
            ViewBag.PetTypes = Pets.GetPetTypes();
            ViewBag.Locations = Pets.GetLocations();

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
                
                AdoptionRepo.SaveAdoption(model.Pet.PetId, model.SelectedUserId, DateTime.Now);

                Pets.UpdatePetStatus(model.Pet.PetId, "Unavailable");

                TempData["SuccessMessage"] = "Adoption successful! Thank you for giving this pet a new home.";

                
                return RedirectToAction("PetsView");
            }
            else
            {
                model.Users = UsersRepo.GetAllUserNames();
                model.PhoneNumbers = UsersRepo.GetPhoneNumbers();

                model.Pet = new Pets().GetPetById(model.Pet.PetId);
               
                ViewBag.ErrorMessage = "Something went wrong. Please try again.";
            }

            return View("AdoptView", model);
        }

        public ActionResult PostPetView()
        {
            var model = new PostPetVM
            {
                Users = UsersRepo.GetAllUsers(),
                PetTypes = Pets.GetPetTypes(),
                Breeds = new List<Breed>(),
                Locations = Pets.GetLocations(),
                PhoneNumbers = new List<string>(),
                Genders = new List<string> { "Male", "Female" }
            };

            return View(model);
        }
        public ActionResult GetBreedsByType(int petTypeId)
        {
            var breeds = Pets.GetBreeds()
                .Where(b => b.PetTypeID == petTypeId)
                .Select(b => new { b.BreedId, b.BreedName });

            var breedNames = new List<string>();
            var breedIds = new List<int>();

            foreach (var breed in breeds)
            {
                breedNames.Add(breed.BreedName);
                breedIds.Add(breed.BreedId);
            }

            return Content(
                string.Format("{0};{1}", string.Join(",", breedNames), string.Join(",", breedIds)),
                "text/plain"
            );
        }




        
        [HttpPost]
        public ActionResult PostPetView(PostPetVM model)
        {

            if (!ModelState.IsValid)
            {
                
                model.Users = UsersRepo.GetAllUsers();
                model.PetTypes = Pets.GetPetTypes();
                model.Locations = Pets.GetLocations();
                model.Genders = new List<string> { "Male", "Female" };
                TempData["Error"] = "Please make sure that all fields are filled! ";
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
                
                Pets.SavePet(new Pet
                {
                    PetName = model.PetName,
                    gender = model.SelectedGender,
                    age = model.Age,
                    weight = model.Weight,
                    PetTypeId = model.SelectedPetTypeId,
                    BreedId = model.SelectedBreedId,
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
            
            connectionString = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        }

        public ActionResult DonationsView()
        {
            decimal totalRaised = 0;

            

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    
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

           

            if (!ModelState.IsValid)
            {
                model.Users = UsersRepo.GetAllUsers();
                model.PhoneNumbers = new List<string>();
                model.TotalRaised = totalRaised;
                model.Goal = 100000;
                TempData["Error"] = "Please make sure that all fields are filled! ";
                return View(model);
            }

            
            if (TempData["Message"] != null)
            {
                ViewBag.Message = TempData["Message"];
            }

            return View(model);
        }

        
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
                            totalRaised += model.DonationAmount; 
                            TempData["Message"] = "Donation successful! Thank you for contributing to our cause!!";
                        }
                        else
                        {
                            TempData["Message"] = "Could Not make donation, please try again!";
                        }
                    }
                }
            }
            catch (Exception)
            {
                TempData["Message"] = "Error: Please make sure you chose both a username and a phone number. ";
            }

            return RedirectToAction("DonationsView");
        }




    }
}