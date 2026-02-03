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
    public class ProductCategoryInfoController : Controller
    {


        CategoryInfoDAO categoryInfoDAO = new CategoryInfoDAO();
        CategoryInfoModel categoryInfoModel = new CategoryInfoModel();
        DBConnection dbConnection = new DBConnection();
      
        //
        // GET: /CategoryInfo/
        public ActionResult frmProductCategoryInfo()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.Title = "Product Category Information";
                return View();
            }
            return RedirectToAction("Index", "LoginRegistration");     
          
        }


        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListData(string CategoryCode)
        {
            var allData = categoryInfoDAO.GetDataList(CategoryCode);
            return Json(allData, JsonRequestBehavior.AllowGet);

            //List<PackSizeInfoModel> list = packSizeInfoDAO.GetDataList( Code);
            //return Json(list, JsonRequestBehavior.AllowGet);
        }



        public ActionResult Save(CategoryInfoModel categoryInfoModel)
        {
            try
            {

                if (categoryInfoDAO.Save(categoryInfoModel) == 0)
                {
                    return Json(new { maxID = categoryInfoDAO.maxID, status = "Savesuccess" });
                }

                else
                    return View("frmCategoryInfo");
            }

            catch (Exception ex)
            {
                if (ex.Message.Substring(0, 9) == "ORA-01400")
                    return Json("ORA-01400");

                if (ex.Message.Substring(0, 9) == "ORA-00001")
                    return Json("ORA-00001");
            }

            return View("frmCategoryInfo");
        }

        [HttpGet]
        public ActionResult GetCategoryData()
        {
            var allData = categoryInfoDAO.GetAllUserData();
            return Json(allData, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult Delete(string CategoryCode)
        {

            if (categoryInfoDAO.DeleteData(CategoryCode) == 0)
            {
                return Json(new { status = "Deletesuccess" });
            }

            return View();
        }


	}
}