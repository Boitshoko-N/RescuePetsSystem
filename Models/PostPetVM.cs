using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RescuePets.Models
{
    public class PostPetVM
    {
        public int SelectedUserId { get; set; }
        public string SelectedPhoneNumber { get; set; }

        public List<User> Users { get; set; } = new List<User>();
        public List<string> PhoneNumbers { get; set; } = new List<string>();

        // Pet details
        public string PetName { get; set; }
        public string SelectedPetType { get; set; }
        public string SelectedBreed { get; set; }
        public string SelectedLocation { get; set; }
        public int Age { get; set; }
        public double Weight { get; set; }
        public string SelectedGender { get; set; }

        // Dropdown lists
        public List<string> PetTypes { get; set; } = new List<string>();
        public List<string> Breeds { get; set; } = new List<string>();
        public List<string> Locations { get; set; } = new List<string>();
        public List<string> Genders { get; set; } = new List<string> { "Male", "Female" };

        // Image
        public HttpPostedFileBase PetImage { get; set; }
    }
}