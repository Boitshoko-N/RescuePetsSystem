using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace RescuePets.Models
{
    public class PostPetVM
    {
        [Required(ErrorMessage = "Please select a username.")]
        public int SelectedUserId { get; set; }
        [Required(ErrorMessage = "Please select a Phone Number.")]
        public string SelectedPhoneNumber { get; set; }

        public List<User> Users { get; set; } = new List<User>();
        public List<string> PhoneNumbers { get; set; } = new List<string>();

        // Pet details
        [Required(ErrorMessage = "Please enter a Pet name.")]
        public string PetName { get; set; }
        [Required(ErrorMessage = "Please select a Pet type.")]
        public string SelectedPetType { get; set; }
        [Required(ErrorMessage = "Please select a breed.")]
        public string SelectedBreed { get; set; }
        
        public int SelectedPetTypeId { get; set; }  
        public int SelectedBreedId { get; set; }
        [Required(ErrorMessage = "Please select a Location.")]
        public string SelectedLocation { get; set; }
        [Required(ErrorMessage = "Please enter age.")]
        public int Age { get; set; }
        [Required(ErrorMessage = "Please enter weight.")]
        public double Weight { get; set; }
        [Required(ErrorMessage = "Please select a gender.")]
        public string SelectedGender { get; set; }

        // Dropdown lists
        public List<PetType> PetTypes { get; set; } = new List<PetType>(); 
        public List<Breed> Breeds { get; set; } = new List<Breed>();
        public List<string> Locations { get; set; } = new List<string>();
        public List<string> Genders { get; set; } = new List<string> { "Male", "Female" };

        // Image
        [Required(ErrorMessage = "Please upload an image of the pet.")]
        public HttpPostedFileBase PetImage { get; set; }
    }
}