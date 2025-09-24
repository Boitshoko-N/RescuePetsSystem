using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RescuePets.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Lastname { get; set; }
        public string PhoneNumber { get; set; }

        public string FullName
        {
            get { return $"{Name} {Lastname}"; }
        }

        public User()
        {

        }
    }
}