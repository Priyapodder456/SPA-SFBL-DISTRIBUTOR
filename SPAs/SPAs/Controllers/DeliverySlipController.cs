using SPAs.DAL.DAO;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SPAs.Controllers
{
    public class DeliverySlipController : Controller
    {
        DeliverySlipReportDAO deliverySlipReportDAO = new DeliverySlipReportDAO();
        //
        // GET: /DeliverySlip/
        public ActionResult frmDeliverySlip()
        {
            return View();
        }

        [HttpPost]
        public ActionResult GetEmployeeInfo()
        {
            var distributorInfo = deliverySlipReportDAO.GetEmployee();
            return Json(distributorInfo, JsonRequestBehavior.AllowGet);
        } 

        [HttpPost]
        public ActionResult GetRetailerInfo(string retailerCode) 
        {
            var retailerInfo = deliverySlipReportDAO.GetRetaileWiseInvoice(retailerCode);
            return Json(retailerInfo, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult InvoiceNo(string retailerCode) 
        {
            var fromInvoice = deliverySlipReportDAO.GetInviceNo(retailerCode);
            return Json(fromInvoice, JsonRequestBehavior.AllowGet);
        }

       

       
	}
}