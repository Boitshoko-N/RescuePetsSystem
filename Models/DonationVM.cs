using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RescuePets.Models
{
    public class DonationVM
    {
        public int SelectedUserId { get; set; }
        public List<User> Users { get; set; }  
        public int SelectedPhone { get; set; }
        public List<string> PhoneNumbers { get; set; } 
        public decimal DonationAmount { get; set; }
        public decimal TotalRaised { get; set; } 
        public decimal Goal { get; set; } = 100000; 
    }
}