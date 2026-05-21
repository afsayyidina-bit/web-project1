using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.Mvc;

namespace Belajar1.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.Message = "Not just who I am — but how I got here.";

            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Not just who I am — but how I got here.";

            return View();
        }

        public ActionResult Contact()
        {
           ViewBag.Message = "We'd love to hear from you — whether it's a question, a collaboration, or simply a hello..";
           
            return View();
        }
    }
}