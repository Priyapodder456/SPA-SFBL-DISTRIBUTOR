using SPAs.DAL.DAO;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SPAs.Controllers
{
    public class InvoiceDisplayController : Controller
    {
        InvoiceDisplayModel model = new InvoiceDisplayModel();
        InvoiceDisplayDAO invoiceDisplayDAO = new InvoiceDisplayDAO();
       
        //
        // GET: /InvoiceDisplay/
        public ActionResult frmInvoiceDisplay()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.formTiltle = "Invoice Retailer Display";
                return View(model);
            }
            return RedirectToAction("Index", "LoginRegistration");          
        }
        
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult GetMasterGridData(string Date)
        {
            Session["dDate"] = Date;
            model.dtLlist = invoiceDisplayDAO.GetDetailsList(Date);
            return Json(model, JsonRequestBehavior.AllowGet);
        }
       
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult GetSubDeatilsByInvoiceNo(string mstSLNO)
        {           
         model.dtSubDetailsList = invoiceDisplayDAO.GetSubDetailsList(mstSLNO);         
        return Json(model, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult GetIssueDetails(string pCode)
        {
            model.DeliveryDate = Session["dDate"].ToString();
            string[] pCodeInv = pCode.Split('|');
            pCode = pCodeInv[0].ToString();
            string pInvNo = pCodeInv[1].ToString();
            model.dtSubDetailsList3 = invoiceDisplayDAO.GetSubDetailsList3(pCode, pInvNo);         
            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetBonusDetails(string pCode)
        {
                model.DeliveryDate = Session["dDate"].ToString();
                string[] pCodeInv = pCode.Split('|');
                pCode = pCodeInv[0].ToString();
                string pInvNo = pCodeInv[1].ToString();         
                model.dtSubDetailsList4 = invoiceDisplayDAO.GetSubDetailsList4(pCode, pInvNo);
          
            return Json(model, JsonRequestBehavior.AllowGet);
        }
       
	}
}