using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RescuePets.Models
{
    public class Breed
    {
        public int BreedId { get; set; }
        public string BreedName { get; set; }
        public int PetTypeID { get; set; }
    }
}