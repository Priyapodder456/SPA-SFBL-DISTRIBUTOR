using SPAs.DAL.DAO;
using SPAs.DAL.Gateway;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SPAs.Controllers
{
    public class PackSizeInfoController : Controller
    {
        PackSizeInfoDAO packSizeInfoDAO = new PackSizeInfoDAO();
        PackSizeInfoModel packSizeInfoModel = new PackSizeInfoModel();
        DBConnection dbConnection = new DBConnection();
        //
        // GET: /PackSizeInfo/
        public ActionResult frmPackSizeInfo()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.Title = "Pack Size Information";
                return View();
            }
            return RedirectToAction("Index", "LoginRegistration");     
           
        }



        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListData(string PackCode)
        {
            var allData = packSizeInfoDAO.GetDataList(PackCode);
            return Json(allData, JsonRequestBehavior.AllowGet);
           
            //List<PackSizeInfoModel> list = packSizeInfoDAO.GetDataList( Code);
            //return Json(list, JsonRequestBehavior.AllowGet);
        }


    
        public ActionResult Save(PackSizeInfoModel packModel) 
        {
            try
            {

                if (packSizeInfoDAO.Save(packModel) == 0)
                    {
                        return Json(new { maxID = packSizeInfoDAO.maxID, status = "Savesuccess" });
                    }

                else
                    return View("frmPackSizeInfo");
            }

            catch(Exception ex)
            {
                if (ex.Message.Substring(0, 9) == "ORA-01400")
                    return Json("ORA-01400");

                if (ex.Message.Substring(0, 9) == "ORA-00001")
                    return Json("ORA-00001");
            }

            return View("frmPackSizeInfo");
        }

        [HttpGet]
        public ActionResult GetPackData() 
        {
            var allData = packSizeInfoDAO.GetAllUserData();
            return Json(allData, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult Delete(string packCode) 
        {

             if (packSizeInfoDAO.DeleteData(packCode) ==  0)
                    {
                        return Json(new { status = "Deletesuccess" });
                    }

             return View();
        }
	}
}