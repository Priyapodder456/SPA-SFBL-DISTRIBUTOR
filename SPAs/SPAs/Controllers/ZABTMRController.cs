using SPAs.DAL.DAO;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SPAs.Controllers
{
    public class ZABTMRController : Controller
    {
        ZABTMRModel zabtmrModel = new ZABTMRModel();
        ZABTMRDAO zabtmrDAO = new ZABTMRDAO();       
        
        // GET: /ZABTMR/
        public ActionResult frmZABTMR()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.formTitle = "Locations Information";
                return View();
            }
            return RedirectToAction("Index", "Login");
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListData(string Mode,string Code)
        {
            List<Master> list = zabtmrDAO.GetZoneList(Mode,Code);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

     
        public ActionResult OperationsMode(Master master)
        {
            try
            {
                if (zabtmrDAO.Save(master))
                {
                    return Json(new { maxID =zabtmrDAO.maxID, status = "Savesuccess" });
                    // return Json(master, JsonRequestBehavior.AllowGet);
                }
                else
                    return View("frmZABTMR");
            }
            catch (Exception e)
            {
                if (e.Message.Substring(0, 9) == "ORA-00001")
                    return Json(new { status = "Error:ORA-00001,Data already exists!" });//Unique Identifier.
                else if (e.Message.Substring(0, 9) == "ORA-02292")
                    return Json(new { status = "Error:ORA-02292,Data already exists!" });//Child Record Found.
                else if (e.Message.Substring(0, 9) == "ORA-12899")
                    return Json(new { status = "Error:ORA-12899,Data Value Too Large!" });//Value Too Large.
                else
                return Json(new { status = "! Error : Error Code:" + e.Message.Substring(0, 9) });//Other Wise Error Found
                 
            }
            return View("frmZABTMR");
        }

	}
}