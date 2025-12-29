using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PowerstationsCountryWise.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.Title = "Home Page";

            return View();
        }

        public ActionResult Map()
        {
            ViewBag.Title = "Map";

            return View();
        }

        public ActionResult FinReports()
        {
            return View("Power Ministry Financial Management Dashboard");
        }

        public ActionResult HrReports()
        {
            return View("Power Ministry HR Management Dashboard");
        }

        public ActionResult HrReportsLive()
        {
            return View("Power Ministry HR Management Dashboard Live");
        }
    }
}
