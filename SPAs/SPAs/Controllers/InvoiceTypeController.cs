using SPAs.DAL.DAO;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SPAs.Controllers
{
    public class InvoiceTypeController : Controller
    {
        InvoiceTypeModel invoiceTypeModel = new InvoiceTypeModel();
        InvoiceTypeDAO invoiceTypeDAO = new InvoiceTypeDAO();
       
        //
        // GET: /InvoiceType/
        public ActionResult frmInvoiceType()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.Title = "Invoice Type Info";
                return View();
            }
            return RedirectToAction("Index", "LoginRegistration"); 
           
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListData(string TypeCode)
        {
            var allData = invoiceTypeDAO.GetDataList(TypeCode);
            return Json(allData, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult Save(InvoiceTypeModel invoiceTypeModel)
        {
            try
            {
                if (invoiceTypeDAO.Save(invoiceTypeModel) == 0)
                {
                    return Json(new { maxID = invoiceTypeDAO.maxID, status = "Savesuccess" });
                }
                else
                    return View("frmInvoiceType");
            }

            catch (Exception ex)
            {
                if (ex.Message.Substring(0, 9) == "ORA-01400")
                    return Json("ORA-01400");

                if (ex.Message.Substring(0, 9) == "ORA-00001")
                    return Json("ORA-00001");
            }

            return View("frmInvoiceType");
        }


        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult Delete(string TypeCode)
        {
            if (invoiceTypeDAO.DeleteRow(TypeCode) == 0)
            {
                return Json(new { status = "Deletesuccess" });
            }

            return View();
        }

	}
}