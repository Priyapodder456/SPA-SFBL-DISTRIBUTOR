using SPAs.DAL.DAO;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SPAs.Controllers
{
    public class InvoiceReturnFromRetailerController : Controller
    {
        InvoiceReturnFromRetailerModel model = new InvoiceReturnFromRetailerModel();
        InvoiceReturnFromRetailerDAO invoiceReturnFromRetailerDAO = new InvoiceReturnFromRetailerDAO();
        //
        // GET: /InvoiceReturnFromRetailer/
        public ActionResult frmInvoiceReturnFromRetailer()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.formTiltle = "Invoice Return From Retailer";
                return View();
            }
            return RedirectToAction("Index", "LoginRegistration"); 
           
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult RetailerList(string InvoiceNo)
        {
            List<InvoiceReturnFromRetailerModel> list = invoiceReturnFromRetailerDAO.GetRetailerList(InvoiceNo);
            return Json(list, JsonRequestBehavior.AllowGet);
        }
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ProductList(string InvoiceNo)
        {
            List<InvoiceReturnFromRetailerDTL> list = invoiceReturnFromRetailerDAO.GetProductList(InvoiceNo);
            return Json(list, JsonRequestBehavior.AllowGet);
        }
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ProductDetailsList(string ProductCode, string InvoiceNo)
        {
            InvoiceReturnFromRetailerDTL detailsModel = new InvoiceReturnFromRetailerDTL();
            List<InvoiceReturnFromRetailerDTL> list = invoiceReturnFromRetailerDAO.GetProductDetailsList(ProductCode, InvoiceNo);
            detailsModel = invoiceReturnFromRetailerDAO.GetProductDetailsObject(list);
            if (detailsModel != null)
            {
                detailsModel.dtListIssue = invoiceReturnFromRetailerDAO.GetListIssue(ProductCode, InvoiceNo);
                detailsModel.dtListBonus = invoiceReturnFromRetailerDAO.GetListBonus(ProductCode, InvoiceNo);
            }
            return Json(detailsModel, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult InvoiceList(string InvoiceNo, string Type)
        {
            List<InvoiceReturnFromRetailerModel> list = null;
            if (Type == "Inv")
            {
                list = invoiceReturnFromRetailerDAO.GetInvoiceList(InvoiceNo);
            }
            if (Type == "Return")
            {
                list = invoiceReturnFromRetailerDAO.GetInvoiceReutnList(InvoiceNo);
            }

            return Json(list, JsonRequestBehavior.AllowGet);
        }
        //InvoiceReturnFromRetailerModel master
        [HttpPost]
        public ActionResult InvoiceListDetails(InvoiceReturnFromRetailerModel model)
        {
            if (model.Type == "Inv")
            {
                List<InvoiceReturnFromRetailerModel> list = invoiceReturnFromRetailerDAO.GetInvoiceList(model.InvoiceNo);
                model = invoiceReturnFromRetailerDAO.GetProductMasterObject(list);
                if (model != null)
                {
                    model.dtListDTL = invoiceReturnFromRetailerDAO.GetListDTLFull(model.InvoiceNo);
                    model.dtListIssue = invoiceReturnFromRetailerDAO.GetListIssueFull(model.InvoiceNo);
                    model.dtListBonus = invoiceReturnFromRetailerDAO.GetListBonusFull(model.InvoiceNo);
                }
            }
            if (model.Type == "Return")
            {
                List<InvoiceReturnFromRetailerModel> list = invoiceReturnFromRetailerDAO.GetReturnList(model.InvoiceNo);
                model = invoiceReturnFromRetailerDAO.GetReturnObject(list);
                if (model != null)
                {
                    model.dtListDTL = invoiceReturnFromRetailerDAO.GetReturnListDTL(model.InvoiceNo);
                    model.dtListIssue = invoiceReturnFromRetailerDAO.GetReturnListIssue(model.InvoiceNo);
                    model.dtListBonus = invoiceReturnFromRetailerDAO.GetReturnListBonus(model.InvoiceNo);
                }
            }
           // return Json(model, JsonRequestBehavior.AllowGet);

            return Json(new { Status = invoiceReturnFromRetailerDAO.ReturnStatus,model=model });
        }
        public ActionResult OperationsMode(InvoiceReturnFromRetailerModel master)
        {
            try
            {
                if (invoiceReturnFromRetailerDAO.SaveReturnSingleSP(master))
                {
                    List<InvoiceReturnFromRetailerModel> list = invoiceReturnFromRetailerDAO.GetReturnList(invoiceReturnFromRetailerDAO.RefInvoiceNo);
                    model = invoiceReturnFromRetailerDAO.GetReturnObject(list);
                    if (model != null)
                    {
                        model.dtListDTL = invoiceReturnFromRetailerDAO.GetReturnListDTL(invoiceReturnFromRetailerDAO.RefInvoiceNo);
                        model.dtListIssue = invoiceReturnFromRetailerDAO.GetReturnListIssue(invoiceReturnFromRetailerDAO.RefInvoiceNo);
                        model.dtListBonus = invoiceReturnFromRetailerDAO.GetReturnListBonus(invoiceReturnFromRetailerDAO.RefInvoiceNo);
                    }
                    return Json(new { model, status = "Savesuccess", ReturnValue = invoiceReturnFromRetailerDAO.ReturnValue });                 
                }                
                
                else
                    return View("frmInvoiceReturnFromRetailer");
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
            return View("frmInvoiceReturnFromRetailer");
        }


        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult DeleteDetails(string ProductCode,string InvoiceNo)
        {
            if (invoiceReturnFromRetailerDAO.DeleteDetails(ProductCode, InvoiceNo))
            {
                return Json(new { status = "Deletesuccess" });
            }
            return Json(model, JsonRequestBehavior.AllowGet);
        }

    }
}