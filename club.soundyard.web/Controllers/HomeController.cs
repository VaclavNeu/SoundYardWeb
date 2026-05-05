using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace club.soundyard.web.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }
        [Authorize]
        public ActionResult Administrace()
        {
            ViewBag.Message = "Zde nic není";

            return View();
        }
        [Authorize]
        public ActionResult Report()
        {
            ViewBag.Message = "Report stranka";

            return View();
        }
    }
}