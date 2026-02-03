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
    public class ProductBrandInfoController : Controller
    {



        BrandInfoDAO brandInfoDAO = new BrandInfoDAO();
        BrandInfoModel brandInfoModel = new BrandInfoModel();
        DBConnection dbConnection = new DBConnection();

        ////
        //// GET: /BrandInfo/
        public ActionResult frmProductBrandInfo()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.Title = "Product Brand Information";
                return View();
            }
            return RedirectToAction("Index", "LoginRegistration");     
            
           
        }


        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListData(string BrandCode)
        {
            var allData = brandInfoDAO.GetDataList(BrandCode);
            return Json(allData, JsonRequestBehavior.AllowGet);

            //List<PackSizeInfoModel> list = packSizeInfoDAO.GetDataList( Code);
            //return Json(list, JsonRequestBehavior.AllowGet);
        }



        public ActionResult Save(BrandInfoModel brandInfoModel)
        {
            try
            {

                if (brandInfoDAO.Save(brandInfoModel) == 0)
                {
                    return Json(new { maxID = brandInfoDAO.maxID, status = "Savesuccess" });
                }

                else
                    return View("frmProductBrandInfo");
            }

            catch (Exception ex)
            {
                if (ex.Message.Substring(0, 9) == "ORA-01400")
                    return Json("ORA-01400");

                if (ex.Message.Substring(0, 9) == "ORA-00001")
                    return Json("ORA-00001");
            }

            return View("frmProductBrandInfo");
        }

        [HttpGet]
        public ActionResult GetBrandData()
        {
            var allData = brandInfoDAO.GetAllUserData();
            return Json(allData, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult Delete(string BrandCode)
        {

            if (brandInfoDAO.DeleteData(BrandCode) == 0)
            {
                return Json(new { status = "Deletesuccess" });
            }

            return View();
        }

	}
}