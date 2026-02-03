using SPAs.DAL.DAO;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SPAs.Controllers
{
    public class ProductReceiveController : Controller
    {
        ProductReceiveModel model = new ProductReceiveModel();
        ProductReceiveDAO productReceiveDAO = new ProductReceiveDAO();
        IDGenerated IDGenerated = new IDGenerated();
        public ActionResult frmProductReceive()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.formTiltle = "Manual Product Receive";
                return View(model);
            }
            return RedirectToAction("Index", "LoginRegistration");     
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ReceiveList(string ReceiveDate)
        {
            List<ProductReceiveModel> list = productReceiveDAO.GetReceiveList(ReceiveDate);
            return Json(list, JsonRequestBehavior.AllowGet);
        }
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ReceiveListDetails(string ReceiveNo)
        {
            List<ProductReceiveModel> list = productReceiveDAO.GetReceiveMasterList(ReceiveNo);
            model = productReceiveDAO.GetReceiveObject(list);

            model.dtDetailsList = productReceiveDAO.GetReceiveListDetails(ReceiveNo);
            return Json(model, JsonRequestBehavior.AllowGet);
        }
        //Get All Received Products Items -Ashiq
        [HttpGet]
        public ActionResult GetAllProductReceiveList()
        {
            var model = productReceiveDAO.GetAllProductReceiveList();
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        //


        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult CmbListData()
        {
            var allData = productReceiveDAO.GetCmbDataList();
            return Json(allData, JsonRequestBehavior.AllowGet);
        }
        public ActionResult OperationsMode(ProductReceiveModel master)
        {
            try
            {
                if (productReceiveDAO.Save(master))
                {
                    return Json(new { maxID = productReceiveDAO.maxID, ReqNo = productReceiveDAO.ReceiveNo, status = "Savesuccess" });
                }
                else
                    return View("frmProductReceive");
            }
            catch (Exception e)
            {
                return Json(new { status = "! Error : Error Code:" + e.Message.Substring(0, 9) });//Other Wise Error Found

            }
         
        }
	}
}