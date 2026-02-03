using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SPAs.Controllers
{
    public class SettingController : Controller
    {
        //
        // GET: /Setting/
        public ActionResult frmSetting()
        {
            if (Session["UserId"] != null)
            {
                
                return View();
            }
            return RedirectToAction("Index", "LoginRegistration");  
        }
	}
}