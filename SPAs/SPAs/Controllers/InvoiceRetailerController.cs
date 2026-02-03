using SPAs.DAL.DAO;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SPAs.Controllers
{
    public class InvoiceRetailerController : Controller
    {
        InvoicePreparationModel model= new InvoicePreparationModel();     
        InvoicePreparationDAO invoicePreparationDAO = new InvoicePreparationDAO();
        //
        // GET: /InvoicePreparation/
        public ActionResult frmInvoiceRetailer()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.formTiltle = "Invoice Generation for Retailer";
                return View(model);
            }
            return RedirectToAction("Index", "LoginRegistration");
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult GetMasterGridData(string DeliveryDate, string EmpCode)
        {
            model.dtLlist = invoicePreparationDAO.GetDetailsList(DeliveryDate, EmpCode);                    
            return Json(model, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult CmbEmployeeList()
        {
            var allData = invoicePreparationDAO.GetEmployeeList();
            return Json(allData, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetSubGridData(string mstSLNO)
        {
          model.dtSubDetailsList = invoicePreparationDAO.GetSubDetailsList(mstSLNO);       
          return Json(model, JsonRequestBehavior.AllowGet);
         }

           [HttpPost]
        public ActionResult OperationsMode(InvoicePreparationModel master)
        {
            try
            {

            var tuple = invoicePreparationDAO.Save(master);
            if (tuple.Item1)
            {
                return Json(new { Mode = invoicePreparationDAO.StockHistory, Status = "Yes" });                    
            }             
            else
                return Json(new { Mode = "Data Not Saved", Status = "No" });
              
             }
            catch (Exception e)
            {
                if (e.Message.Substring(0, 9) == "ORA-00001")
                    return Json(new { Status = "Error:ORA-00001,Data already exists!" });//Unique Identifier.
                else if (e.Message.Substring(0, 9) == "ORA-02292")
                    return Json(new { Status = "Error:ORA-02292,Data already exists!" });//Child Record Found.
                else if (e.Message.Substring(0, 9) == "ORA-12899")
                    return Json(new { Status = "Error:ORA-12899,Data Value Too Large!" });//Value Too Large.
                else
                    return Json(new { Status = "! Error : Error Code:" + e.Message.Substring(0, 9) });//Other Wise Error Found

            }
        
        }
         
        public ActionResult AllPosting(InvoicePreparationModel master)
        {
            try
            {
                if (invoicePreparationDAO.AllPosting(master))
                {
                    return Json(new { status = "Savesuccess" });
                }
                else
                    return Json(new { status = invoicePreparationDAO.StockHistory });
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
            return View("frmInvoiceRetailer");
        }
        public ActionResult OrderCancel(InvoicePreparationModel master)
        {
            try
            {
            string OrderNo = master.DeliveryDate;
            if (invoicePreparationDAO.OrderCancel(OrderNo))
            {
               return Json(new { status = "Savesuccess" });           
            }             
            else
                return Json(new { status = "Error" });
               // return View("frmInvoiceRetailer");
             }
            catch (Exception e)
            {
                //if (e.Message.Substring(0, 9) == "ORA-00001")
                //    return Json("ORA-00001");//Unique Identifier.
                //else if (e.Message.Substring(0, 9) == "ORA-02292")
                //    return Json("ORA-02292");//Child Record Found.
                //else if (e.Message.Substring(0, 9) == "ORA-12899")
                //    return Json("ORA-12899");//Value Too Large.
                //else
                    return Json(new { status = "! Error : Error Code:" + e.Message.Substring(0, 9) });//Other Wise Error Found

            }
            return View("frmInvoiceRetailer");
        }


        public ActionResult StockListData(string OrderSL, string OrderDate)
        {
            //if (invoicePreparationDAO.SpForStockData(OrderSL, OrderDate))
            //{
           // model.dtStockRevised = invoicePreparationDAO.GetStockListData(OrderSL, OrderDate);
            //    return Json(model, JsonRequestBehavior.AllowGet);             
            //}   

            model.dtStockRevised = invoicePreparationDAO.GetStockListDataAfterCheck(OrderSL, OrderDate);

            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public ActionResult OrderRevised(InvoicePreparationModel stockMaster)
        {
            try
            {              
                if (invoicePreparationDAO.StockRevised(stockMaster))
                {
                    return Json(new { status = "Savesuccess" });
                }
                else
                    return Json(new { status = invoicePreparationDAO.StockHistory });
                // return View("frmInvoiceRetailer");
            }
            catch (Exception e)
            {
                //if (e.Message.Substring(0, 9) == "ORA-00001")
                //    return Json("ORA-00001");//Unique Identifier.
                //else if (e.Message.Substring(0, 9) == "ORA-02292")
                //    return Json("ORA-02292");//Child Record Found.
                //else if (e.Message.Substring(0, 9) == "ORA-12899")
                //    return Json("ORA-12899");//Value Too Large.
                //else
                return Json(new { status = "! Error : Error Code:" + e.Message.Substring(0, 9) });//Other Wise Error Found

            }
            return View("frmInvoiceRetailer");
        }
	}
}