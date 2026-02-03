using SPAs.DAL.DAO;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Web;
using System.Web.Mvc;

namespace SPAs.Controllers
{
    public class EmployeeRouteScheduleController : Controller
    {
        EmployeeRouteScheduleDAO primaryDAO = new EmployeeRouteScheduleDAO();
        ExceptionHandler exceptionHandler = new ExceptionHandler();
        public ActionResult frmEmployeeRouteSchedule ()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.Title = "Employee Route Schedule";
                return View();
            }
            return RedirectToAction("Index", "LoginRegistration");          
        }

        [HttpPost]
        public ActionResult GetEmployee(string DistributorCode)
        {
            var data = primaryDAO.GetEmployee(DistributorCode);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult GetDistributor()
        {
            var data = primaryDAO.GetDistributor();
            return Json(data, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public ActionResult GetMarket(string DistributorCode)
        {
            var data = primaryDAO.GetMarket(DistributorCode);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult GetRoute(string MarketCode)
        {
            var data = primaryDAO.GetRoute(MarketCode);
            return Json(data, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public ActionResult GetBrand(string EmployeeCode)
        {
            var data = primaryDAO.GetBrand(EmployeeCode);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult GetCategory(string EmployeeCode, string BrandCode)
        {
            var data = primaryDAO.GetCategory(EmployeeCode, BrandCode);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult GetMarketStatus(string EmployeeCode, string MarketCode)
        {
            var data = primaryDAO.GetMarketStatus(EmployeeCode, MarketCode);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult GetDayName()
        {
            var data = primaryDAO.GetDayName();
            return Json(data, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public ActionResult DetailDataForSaveUpdate(EmployeeRouteScheduleModel master)
        {
            var data = primaryDAO.DetailDataForSaveUpdate(master);
            return Json(data, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public ActionResult GetPopupView()
        {

            var listData = primaryDAO.GetPopupView();
            var data = Json(listData, JsonRequestBehavior.AllowGet);
            data.MaxJsonLength = int.MaxValue;
            return data;

            //var data = primaryDAO.GetPopupView();
            //return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult OperationsMode(EmployeeRouteScheduleModel master)
        {
            try
            {
                if (primaryDAO.SaveUpdate(master))
                {
                    return Json(new { Status = "Yes" });
                }
                else
                    return View("frmEmployeeRouteSchedule");
            }
            catch (Exception e)
            {
                return Json(new { status = "! Error : Error Code:" + e.Message.Substring(0, 9) });//Other Wise Error Found               

            }
        }

        [HttpPost]
        public ActionResult Delete(EmployeeRouteScheduleModel modelDel)
        {
            try
            {
                if (primaryDAO.Delete(modelDel))
                {
                    return Json(new { Status = "Yes" });
                }
                else
                    return View("frmEmployeeRouteSchedule");
            }
            catch (Exception e)
            {
                return Json(new { status = "! Error : Error Code:" + e.Message.Substring(0, 9) });//Other Wise Error Found
            }
        }

        [HttpPost]
        public ActionResult DeleteRoute(EmployeeRouteScheduleModel modelDel)
        {
            try
            {
                if (primaryDAO.DeleteRoute(modelDel))
                {
                    return Json(new { Status = "Yes" });
                }
                else
                    return View("frmEmployeeRouteSchedule");
            }
            catch (Exception e)
            {
                return Json(new { status = "! Error : Error Code:" + e.Message.Substring(0, 9) });//Other Wise Error Found
            }
        }
 

	}
}