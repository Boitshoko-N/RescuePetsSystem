using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RescuePets.Models
{
    public class Pet
    {
        public int PetId {  get; set; }
        public string PetName { get; set; }
        public string gender { get; set; }
        public string location {  get; set; }
        public double weight {  get; set; }
        public string PetStory { get; set; }
        public string PetType { get; set; }
        public string Breed { get; set; }
        public string ImageUrl {  get; set; }
        public string Status { get; set; }
        public int age { get; set; }
        public int UserId { get; set; }
        public int BreedId { get; set; }
        public int PetTypeId { get; set; }
        public User User { get; set; }
        public Pet() { }
    }
    
}