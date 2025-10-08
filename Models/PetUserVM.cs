using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace RescuePets.Models
{
    public class PetUserVM
    {
        // Pet Information
        public int PetId { get; set; }
        public string PetName { get; set; }
        public string Gender { get; set; }
        public string Location { get; set; }
        public double Weight { get; set; }
        public string PetStory { get; set; }
        public string PetType { get; set; }
        public string Breed { get; set; }
        public string ImageUrl { get; set; }
        public int age { get; set; }

        // User Information
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Lastname { get; set; }
        public string PhoneNumber { get; set; }

        public Pet Pet { get; set; }
        public List<User> Users { get; set; }
        public List<Pet> Pets { get; set; }

        public List<string> PhoneNumbers { get; set; }

        [Required(ErrorMessage = "Please select a username.")]
        public int SelectedUserId { get; set; }

        [Required(ErrorMessage = "Please select a Phone Number.")]
        public string SelectedPhoneNumber { get; set; }
    }

}