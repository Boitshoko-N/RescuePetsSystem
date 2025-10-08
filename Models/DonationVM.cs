using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace RescuePets.Models
{
    public class DonationVM
    {
        [Required(ErrorMessage = "Please select a username.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid user.")]
        public int SelectedUserId { get; set; }
        public List<User> Users { get; set; }
        [Required(ErrorMessage = "Please select a Phone Number.")]
        public string SelectedPhone { get; set; }
        public List<string> PhoneNumbers { get; set; }
        [Required(ErrorMessage = "Please enter amount.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please enter a valid amount greater than 0.")]
        public decimal DonationAmount { get; set; }
        public decimal TotalRaised { get; set; } 
        public decimal Goal { get; set; } = 100000; 
    }
}