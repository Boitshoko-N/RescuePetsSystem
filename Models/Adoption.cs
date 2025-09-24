using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RescuePets.Models
{
    public class Adoption
    {
        public int AdoptionID {  get; set; }
        public int PetId { get; set; }
        public string Petname { get; set; }
        public string Gender { get; set; }
        public string Location { get; set; }
        public double Weight { get; set; }
        public string ImageUrl { get; set; }
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Lastname { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime AdoptionDate { get; set; }

        public Adoption() { }

    }
}