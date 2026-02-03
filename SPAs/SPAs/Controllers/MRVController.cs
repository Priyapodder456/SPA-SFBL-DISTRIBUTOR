using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SPAs.Controllers
{
    public class MRVController : Controller
    {
        //
        // GET: /MRV/
        public ActionResult MRV()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.Title = "MRV";
                return View();
            }
            return RedirectToAction("Index", "LoginRegistration");     
          
        }
	}
}