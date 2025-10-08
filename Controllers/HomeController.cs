using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Configuration;
using System.Data.SqlClient;
using RescuePets.Models;

namespace RescuePets.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            int totalAdoptions = AdoptionRepo.GetAdoptionCount();
            List<Adoption> adoptions = AdoptionRepo.GetAllAdoptions();
            ViewBag.TotalAdoptions = totalAdoptions;
            ViewBag.Adoptions = adoptions;
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}