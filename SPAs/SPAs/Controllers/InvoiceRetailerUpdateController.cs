using SPAs.DAL.DAO;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SPAs.Controllers
{
    public class InvoiceRetailerUpdateController : Controller
    {
        InvoiceRetailerUpdateDAO invoiceUpdate = new InvoiceRetailerUpdateDAO();
        // GET: /InvoiceRetailerUpdate/
        public ActionResult frmInvoiceRetailerUpdate()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.formTiltle = "Invoice Retailer Display";
                return View();
            }
            return RedirectToAction("Index", "LoginRegistration");
         
        }

        public JsonResult LoadInvoiceType()
        {
            List<InvoiceType> invoiceTypes = invoiceUpdate.GetInvoiceType();
            return Json(invoiceTypes, JsonRequestBehavior.AllowGet);
        }
        public JsonResult LoadRetailer()
        {
            List<RetailerInfoModel> retailers = invoiceUpdate.GetRetailer();
            return Json(retailers, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult AutoComplete(string invoiceno)
        {
            List<string> allInvoiceNo = invoiceUpdate.GetInvoiceNo(invoiceno);
            return Json(allInvoiceNo, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult GetRetailerIssueData(string invoiceno)
        {
            List<IssueModel> issueData = invoiceUpdate.GetIssueInfo(invoiceno);
            return Json(issueData, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult GetRetailerBonuseData(string invoiceno)
        {
            List<BonusModel> bonusData = invoiceUpdate.GetBonusInfo(invoiceno);
            return Json(bonusData, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult GetRetailerDetailsData(string invoiceno)
        {
            List<RetailerInvoiceModel> detailsData = invoiceUpdate.GetDetailsInfo(invoiceno);
            return Json(detailsData, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult GetMasterData(string invoiceno)
        {
            var detailsData = invoiceUpdate.GetMstData(invoiceno);
            return Json(detailsData, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult Update(List<RetailerInvoiceModel> productQty)
        {
            if(invoiceUpdate.Update(productQty))
            {
                return Json(new { status = "Updatesuccess" });
            }
            return View();
        }
	}
}