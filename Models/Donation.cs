using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RescuePets.Models
{
    public class Donation
    {
        public int DonationID { get; set; }
        public int UserID { get; set; }
        public string UserName { get; set; }
        public string UserSurname { get; set; }
        public decimal Amount { get; set; }
        public decimal TargetAmount { get; set; }
        public decimal Balance { get; set; }
        public DateTime DonationDate { get; set; } = DateTime.Now;
    }
}