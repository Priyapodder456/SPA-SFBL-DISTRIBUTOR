using SPAs.DAL.DAO;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SPAs.Controllers
{
    public class InvoiceReturnToFactoryController : Controller
    {
        InvoiceReturnToFactoryModel model=new InvoiceReturnToFactoryModel();
        InvoiceReturnToFactoryDAO invoiceReturnToFactoryDAO=new InvoiceReturnToFactoryDAO();
        //
        // GET: /InvoiceReturnToFactory/
        public ActionResult frmInvoiceReturnToFactory()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.formTiltle = "Requisition Return To Factory";
                return View(model);
            }
            return RedirectToAction("Index", "LoginRegistration");       
        }
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult CmbListData()
        {
            var allData = invoiceReturnToFactoryDAO.GetCmbDataList();
            return Json(allData, JsonRequestBehavior.AllowGet);
        }
         [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult RequisitionReceivedList(string InvoiceNo)
        {
            List<InvoiceReturnToFactoryModel> list = invoiceReturnToFactoryDAO.GetRequisitionReceivedList(InvoiceNo);
            return Json(list, JsonRequestBehavior.AllowGet);
        }
         [AcceptVerbs(HttpVerbs.Get)]
         public ActionResult ProductList(string InvoiceNo)
         {
             List<InvoiceReturnToFactoryDTL> list = invoiceReturnToFactoryDAO.GetProductList(InvoiceNo);
             return Json(list, JsonRequestBehavior.AllowGet);
         }
        [AcceptVerbs(HttpVerbs.Get)]
         public ActionResult InvoiceListDetails(string InvoiceNo, string Type)
         {           
            if (Type == "Inv")
            {
                List<InvoiceReturnToFactoryModel> list = invoiceReturnToFactoryDAO.GetRequisitionReceivedAllList(InvoiceNo);
                model = invoiceReturnToFactoryDAO.GetDetaultObjectRequisition(list);  
                model.detailsList = invoiceReturnToFactoryDAO.GetDetailsList(InvoiceNo);
            }
            if (Type == "Return")
            {
                List<InvoiceReturnToFactoryModel> list = invoiceReturnToFactoryDAO.GetReturnList(InvoiceNo);
                model = invoiceReturnToFactoryDAO.GetDetaultObjectReturn(list);
                model.detailsList = invoiceReturnToFactoryDAO.GetReturnDetailsList(InvoiceNo);
            }
            return Json(model, JsonRequestBehavior.AllowGet);
        }
        //[AcceptVerbs(HttpVerbs.Get)]
        //public ActionResult IssueBonusDetailsList(string ProductCode,string InvoiceNo)
        //{
        //    List<InvoiceReturnToFactoryModel> list = invoiceReturnToFactoryDAO.GetRequisitionReceivedAllList(InvoiceNo);
        //    model = invoiceReturnToFactoryDAO.GetDetaultObjectRequisition(list);

        //    model.issueList = invoiceReturnToFactoryDAO.GetIssueList(ProductCode,InvoiceNo);
        //    model.bonusList = invoiceReturnToFactoryDAO.GetBonusList(ProductCode,InvoiceNo);
        //    return Json(model, JsonRequestBehavior.AllowGet);
        //}
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult InvoiceList(string InvoiceNo, string Type)
        {
            string InvoiceDate = InvoiceNo;           
            List<InvoiceReturnToFactoryModel> list = invoiceReturnToFactoryDAO.GetDateWiseInvoiceList(InvoiceDate);
            return Json(list, JsonRequestBehavior.AllowGet);
        }
        // [AcceptVerbs(HttpVerbs.Get)]
        //public ActionResult IssueBonusReturnList(string ProductCode, string InvoiceNo)
        //{
        //    List<InvoiceReturnToFactoryModel> list = invoiceReturnToFactoryDAO.GetReturnList(InvoiceNo);
        //    model = invoiceReturnToFactoryDAO.GetDetaultObjectReturn(list);
        //    model.issueList = invoiceReturnToFactoryDAO.GetIssueReturnList(ProductCode, InvoiceNo);
        //    model.bonusList = invoiceReturnToFactoryDAO.GetBonusReturnList(ProductCode, InvoiceNo);
        //    return Json(model, JsonRequestBehavior.AllowGet);
        //}

         public ActionResult OperationsMode(InvoiceReturnToFactoryModel master)
         {
             try
             {
                 if (invoiceReturnToFactoryDAO.Save(master))
                 {
                     //List<InvoiceReturnToFactoryModel> list = invoiceReturnToFactoryDAO.GetReturnList(invoiceReturnToFactoryDAO.RefInvoiceNo);
                     //model = invoiceReturnToFactoryDAO.GetReturnObject(list);
                     //if (model != null)
                     //{
                     //    model.detailsList = invoiceReturnToFactoryDAO.GetReturnDetailsList(invoiceReturnToFactoryDAO.RefInvoiceNo);                        
                     //}
                    // return Json(new { maxID = invoiceReturnToFactoryDAO.maxID,  status = "Savesuccess" });
                     return Json(new { status = "Savesuccess" });
                   //  return Json(model, JsonRequestBehavior.AllowGet);
                 }
                 else
                     return View("frmInvoiceReturnToFactory");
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
                 return Json(new { status = "!Error:Error Code:" + e.Message.Substring(0, 9) });//Other Wise Error Found
             }
             return View("frmInvoiceReturnToFactory");
         }
        
	}
}