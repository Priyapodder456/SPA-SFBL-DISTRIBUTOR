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
    public class ProductGroupController : Controller
    {

        ProductGroupDAO productGroupDAO = new ProductGroupDAO();
        ProductGroupModel productGroupModel = new ProductGroupModel();
        DBConnection dbConnection = new DBConnection();

        //
        // GET: /ProductGroup/
        public ActionResult frmProductGroup()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.Title = "Product Group Information";
                return View();
            }
            return RedirectToAction("Index", "LoginRegistration");     
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListData(string GroupCode)
        {
            var allData = productGroupDAO.GetDataList(GroupCode);
            return Json(allData, JsonRequestBehavior.AllowGet);

            //List<PackSizeInfoModel> list = packSizeInfoDAO.GetDataList( Code);
            //return Json(list, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Save(ProductGroupModel productGroupModel)
        {
            try
            {

                if (productGroupDAO.Save(productGroupModel) == 0)
                {
                    return Json(new { maxID = productGroupDAO.maxID, status = "Savesuccess" });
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
        public ActionResult GetGroupData()
        {
            var allData = productGroupDAO.GetAllUserData();
            return Json(allData, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult Delete(string GroupCode)
        {

            if (productGroupDAO.DeleteData(GroupCode) == 0)
            {
                return Json(new { status = "Deletesuccess" });
            }

            return View();
        }

	}
}