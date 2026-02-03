using SPAs.DAL.DAO;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SPAs.Controllers
{
    public class OrderRetailerController : Controller
    {
        OrderGenerationModel model = new OrderGenerationModel();
        OrderGenerationDAO OrderGenerationDAO = new OrderGenerationDAO();
        //
        // GET: /OrderRetailer/
        public ActionResult frmOrderRetailer()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.formTiltle = "Order Generation for Retailer";
                return View(model);
            }
            return RedirectToAction("Index", "LoginRegistration");     
        }
        [HttpGet]
        public ActionResult CmbMarketList()
        {
            var allData = OrderGenerationDAO.GetCmbMarketList();
            return Json(allData, JsonRequestBehavior.AllowGet);
        }
         [HttpPost]
        public ActionResult CmbEmployeeList(string MarketCode)
        {
            var allData = OrderGenerationDAO.GetEmployeeList(MarketCode);
            return Json(allData, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult CmbRouteList(string EmployeeCode)
        {
            var allData = OrderGenerationDAO.GetRouteList(EmployeeCode);
            return Json(allData, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult CmbRetailerList(string RouteCode)
        {
            var allData = OrderGenerationDAO.GetRetailerList(RouteCode);
            return Json(allData, JsonRequestBehavior.AllowGet);
        }
        
        [HttpGet]
        public ActionResult GetProductList()
        {
            List<OrderGenerationDetails> list = OrderGenerationDAO.GetDataList();
            return Json(list, JsonRequestBehavior.AllowGet);
        }
             

        public ActionResult OperationsMode(OrderGenerationModel master)
        {
            try
            {
                if (OrderGenerationDAO.Save(master))
                {
                    return Json(new { maxID = OrderGenerationDAO.maxID, status = "Savesuccess" });
                }
                else
                    return View("frmOrderRetailer");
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
            return View("frmOrderRetailer");
        }

        //------------Uttam----------------
        [HttpGet]
        public JsonResult GetInvoiceType()
        {
            List<InvoiceTypeModel> allInvoiceTypes = OrderGenerationDAO.InvoiceList();
            return Json(allInvoiceTypes, JsonRequestBehavior.AllowGet);
        }
	}
}