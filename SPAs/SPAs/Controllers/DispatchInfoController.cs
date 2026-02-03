using SPAs.DAL.DAO;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SPAs.Controllers
{
    public class DispatchInfoController : Controller
    {
        DispatchDAO dispatchDao = new DispatchDAO();
        // GET: /SR/
        public ActionResult frmDispatchInfo()
        {
            if (Session["UserId"] != null)
            {
                return View();
            }
            return RedirectToAction("Index", "LoginRegistration");     
        }

        [HttpPost]
        public ActionResult Insert(DispatchMstModel model)
        {
            if (model.DispatchMstSlNo==null)
            {
                if (dispatchDao.Save(model))
                {
                    return Json(new { status = "Savesuccess" });
                }
               // return Json(new { status = "Savesuccess" });
            }
            
            else
            {
                if (dispatchDao.Edit(model))
                {
                    return Json(new { status = "Updatesuccess" });
                }
            }
            return View(model);
        }
        [HttpPost]
        public JsonResult GetDispatchInfo(string DispatchDate,string SRCode)
        {
            var dispatchData = dispatchDao.GetCustomerDatewiseDispatchData(DispatchDate, SRCode);
            return Json(dispatchData,JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult Delete(string ProductCode,string mstID)
        {
            if (dispatchDao.DeleteDispatchById(ProductCode, mstID))
            {
                return Json(new { status = "Deletesuccess" });
            }
            return View();
        }


        [HttpGet]
        public ActionResult GetProductList()
        {
            var model = dispatchDao.GetProductList();
            return Json(model, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public JsonResult GetSR()
        {
            List<EmployeeInfoModel> allSR = dispatchDao.GetAllSR();
            return Json(allSR, JsonRequestBehavior.AllowGet);
        }


        //GetRoute(string EmployeeCode, string DispatchDate)
        [HttpPost]
        public JsonResult GetRoute(string EmployeeCode, string DispatchDate)
        {
            List<EmployeeInfoModel> allSR = dispatchDao.GetRoute(EmployeeCode, DispatchDate);
            return Json(allSR, JsonRequestBehavior.AllowGet);
        }


	}
}