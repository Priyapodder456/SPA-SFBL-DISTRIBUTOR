using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using SPAs.DAL.Common;
using SPAs.DAL.DAO;
using SPAs.Models;
using CompulsoryLimb.Thread;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SPAs.Controllers
{
    public class OrderReportController : Controller
    {
        OrderReportProviderDAO orderReportProviderDAO = new OrderReportProviderDAO();
        OrderReportProviderModel model = new OrderReportProviderModel();
        ReportDataHeader reportDataHeader = new ReportDataHeader();

        Export export = new Export();

        //
        // GET: /OrderReport/
        public ActionResult frmOrderReport()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.Title = "Order Retailer Report";
                Session["OrderDate"] = DateTime.Now.ToString("dd/MM/yyyy");
                 model.OrderFromDate = Session["OrderDate"].ToString();
                return View(model);
            }
            return RedirectToAction("Index", "LoginRegistration");     
        }
        [HttpPost]
        public ActionResult RV(OrderReportProviderModel model)
        {
            ReportDocument rd = new ReportDocument();
            DataTable dt = new DataTable();
            string ReportPath = Server.MapPath("~/Reports");
            string day = DateTime.Now.Day.ToString().Length == 1 ? "0" + DateTime.Now.Day.ToString() : DateTime.Now.Day.ToString();
            string month = DateTime.Now.Month.ToString().Length == 1 ? "0" + DateTime.Now.Month.ToString() : DateTime.Now.Month.ToString();
            string rptName = day + month + DateTime.Now.Year.ToString() + "_" + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString();

            model.OrderFromDate = model.OrderFromDate;
            model.OrderToDate = model.OrderToDate;
            if (model.rdbName == "DateWiseOrder")
            {
                rptName = "DateWiseOrder" + rptName;
               dt = orderReportProviderDAO.GetDateWiseOrder(model);
                ReportPath = ReportPath + "/rptDateWiseOrder.rpt";
                rd.Load(ReportPath);
                rd.SetDataSource(dt);
            }

            if (model.rdbName == "DateWiseOrderVsSales")
            {
                rptName = "DateWiseOrderVsSales" + rptName;
               dt = orderReportProviderDAO.GetDateWiseOrderVsSales(model);
                ReportPath = ReportPath + "/rptDateWiseOrderVsSales.rpt";
                rd.Load(ReportPath);
                rd.SetDataSource(dt);
            }

            if (model.rdbName == "InvoiceWiseReturnProduct")
            {
                rptName = "InvoiceWiseReturnProduct" + rptName;
                 dt = orderReportProviderDAO.GetInvoicewiseReturnProduct(model);
                ReportPath = ReportPath + "/rptRetailerReturnProduct.rpt";
                rd.Load(ReportPath);
                rd.SetDataSource(dt);
            }
            if (model.rdbName == "ReplacementReceiveFromRetailer")
            {
                rptName = "ReplacementReceiveFromRetailer" + rptName;
                dt = orderReportProviderDAO.GetReplacementReceiveFromRetailer(model);
                ReportPath = ReportPath + "/rptReplacementReceiveFromRetailer.rpt";
                rd.Load(ReportPath);
                rd.SetDataSource(dt);

                TextObject vGift;
                vGift = (TextObject)rd.ReportDefinition.ReportObjects["txtTotal"];
                vGift.Text = orderReportProviderDAO.OrderAmt+" ,      "+orderReportProviderDAO.CollectionAmt;
            }

            TextObject vCompanyName;
            vCompanyName = (TextObject)rd.ReportDefinition.ReportObjects["txtComName"];
            vCompanyName.Text = reportDataHeader.ComName;

            TextObject vAddress;
            vAddress = (TextObject)rd.ReportDefinition.ReportObjects["txtComAddress"];
            vAddress.Text = reportDataHeader.ComAddress;


            TextObject vDateBetween;
            vDateBetween = (TextObject)rd.ReportDefinition.ReportObjects["txtDateBetween"];
            vDateBetween.Text = "Date Between: " + model.OrderFromDate + " To: " + model.OrderToDate; 


            TextObject vDevBy;
            vDevBy = (TextObject)rd.ReportDefinition.ReportObjects["txtDevBy"];
            vDevBy.Text = reportDataHeader.DevCompany;          

            if(dt.Rows.Count>0)
            {
            if (model.ReportType == "PDF")
            {
                rd.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, rptName);

            }
            if (model.ReportType == "EXCEL")
            {
                rd.ExportToHttpResponse(ExportFormatType.ExcelRecord, System.Web.HttpContext.Current.Response, false, rptName);

                // rd.ExportToDisk(ExportFormatType.Text, ServerDirPath + ".xls");
            }
            if (model.ReportType == "Text")
            {
                rd.ExportToHttpResponse(ExportFormatType.Text, System.Web.HttpContext.Current.Response, false, rptName);            

            }
            if (model.ReportType == "RAWEXCEL")
            {
                if (model.rdbName == "ReplacementReceiveFromRetailer")
                {
                    dt = orderReportProviderDAO.GetReplacementReceiveFromRetailerForRawExcel(model);
                    export.ExportToExcel(dt);
                }
                else
                {
                    export.ExportToExcel(dt);
                }
            }
            rd.Close();
            rd.Dispose();
            return View();
        }
        else
         rd.Close();
         rd.Dispose();
          return RedirectToAction("MRV", "MRV");    
        }
        [HttpPost]
        public ActionResult CmbListDataForSR()
        {
            var fromInvoice = orderReportProviderDAO.GetCmbDataListForSR();
            return Json(fromInvoice, JsonRequestBehavior.AllowGet);
        }

      
        

	}
}