 using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

using CrystalDecisions.Shared;
using SPAs.DAL.DAO;
using SPAs.Models;
using SPAs.DAL.Common;
using System.Diagnostics;
using System.Threading;
using System.IO;
using System.Net;
using System.Security.Principal;
using System.Drawing.Printing;
using CompulsoryLimb.Thread;
using SPAs.DAL.Gateway;

namespace SPAs.Controllers
{
    public class InvoiceReportController : Controller
    {
        //
        // GET: /InvoiceReport/
        InvoiceReportProviderDAO invoiceReportProviderDAO = new InvoiceReportProviderDAO();
        InvoiceReportProviderModel model = new InvoiceReportProviderModel();
        ReportDataHeader reportDataHeader = new ReportDataHeader();

        string DesktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);  

        public ActionResult frmInvoiceReport()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.Title = "Invoice Report";                
                Session["InvoiceDate"] = DateTime.Now.ToString("dd/MM/yyyy");               
                model.InvoiceDate = Session["InvoiceDate"].ToString();               
                return View(model);
            }
            return RedirectToAction("Index", "LoginRegistration");      
        }

         [HttpPost]   
        public ActionResult TradeProgram()
        {
            List<TradeProgram> data = invoiceReportProviderDAO.TradeProgramList();         
            return Json(data, JsonRequestBehavior.AllowGet);
        }

         [HttpPost]
         public ActionResult TradeProgramListDateWise(string RouteDate)
         {
             List<TradeProgram> data = invoiceReportProviderDAO.TradeProgramListDateWise(RouteDate);
             return Json(data, JsonRequestBehavior.AllowGet);
         }

        [HttpPost]      
        public ActionResult RV(InvoiceReportProviderModel model)
        {
            try
            {
                string d = Session["DistributorCode"].ToString();
                ReportDocument rd = new ReportDocument();
                DataTable dt = new DataTable();
                string ReportPath = Server.MapPath("~/Reports");

                string day = DateTime.Now.Day.ToString().Length == 1 ? "0" + DateTime.Now.Day.ToString() : DateTime.Now.Day.ToString();
                string month = DateTime.Now.Month.ToString().Length == 1 ? "0" + DateTime.Now.Month.ToString() : DateTime.Now.Month.ToString();
                string rptName = day + month + DateTime.Now.Year.ToString() + "_" + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString();

                DesktopPath = DesktopPath + @"\" + Session["DistributorCode"].ToString() + "-" + rptName;
                string ServerDirPath = @"D:\" + Session["DistributorCode"].ToString() + "-" + rptName;
                model.InvoiceDate = model.InvoiceDate;

                if (model.rdbName == "Test")
                {
                    rptName = "Test" + rptName;
                    dt = invoiceReportProviderDAO.GetTest(model);
                    ReportPath = ReportPath + "/Test.rpt";

                    rd.Load(ReportPath);
                    rd.SetDataSource(dt);

                    DataTable subreportData = invoiceReportProviderDAO.GetTest2(model);

                    // Use the actual subreport name as defined in the Crystal Report Designer
                    rd.Subreports["Test3.rpt"].SetDataSource(subreportData);
                 
                }
                if (model.rdbName == "DateWiseInvoicePOS6x8")
                {
                    rptName = "InvoicePOS6x8" + rptName;
                    dt = invoiceReportProviderDAO.GetDateWiseInvoiceFN(model);
                    // ReportPath = ReportPath + "/rptDateWiseInvoiceForPOS6x8_New.rpt";
                    ReportPath = ReportPath + "/rptDateWiseInvoiceForPOS6x8_NewEng.rpt";

                    rd.Load(ReportPath);
                    rd.SetDataSource(dt);
                }
                if (model.rdbName == "DateWiseInvoicePOSIssueTp6x8")
                {
                    rptName = "DateWiseInvoicePOSIssueTp6x8" + rptName;
                    dt = invoiceReportProviderDAO.GetDateWiseInvoiceReportTPFN(model);

                    ReportPath = ReportPath + "/rptDateWiseInvoiceForPOS_TP6x8.rpt";


                    rd.Load(ReportPath);
                    rd.SetDataSource(dt);
                }
                if (model.rdbName == "DateWiseInvoicePOSIssueTpLQ6x8")
                {
                    rptName = "DateWiseInvoicePOSIssueTpLQ6x8" + rptName;
                    dt = invoiceReportProviderDAO.GetDateWiseInvoiceReportTPFN(model);
                    ReportPath = ReportPath + "/rptDateWiseInvoiceForPOS_TPLQ6x8.rpt";

                    rd.Load(ReportPath);
                    rd.SetDataSource(dt);
                }
                if (model.rdbName == "DateWiseInvoiceDS")
                {
                    rptName = "DateWiseInvoiceDS" + rptName;
                    dt = invoiceReportProviderDAO.GetDateWiseInvoiceFNForDS(model);
                    ReportPath = ReportPath + "/rptDateWiseInvoiceFrmDS_GroupBy.rpt";
                  //  ReportPath = ReportPath + "/rptDateWiseInvoiceFrmDS_Normal.rpt";
                    
                    rd.Load(ReportPath);
                    rd.SetDataSource(dt);
                }
                if (model.rdbName == "DateWiseInvoicePOSLQ6x8")
                {
                    rptName = "DateWiseInvoicePOS5" + rptName;
                    dt = invoiceReportProviderDAO.GetDateWiseInvoiceLQ(model);
                    ReportPath = ReportPath + "/rptDateWiseInvoiceForPOS6x8_NewLQ.rpt";
                    rd.Load(ReportPath);
                    rd.SetDataSource(dt);
                }
                if (model.rdbName == "DateWiseInvoicePOSLQ6x8_Normal")
                {
                    rptName = "DateWiseInvoicePOS5" + rptName;
                    dt = invoiceReportProviderDAO.GetDateWiseInvoiceLQ_Normal(model);
                   // ReportPath = ReportPath + "/rptDateWiseInvoiceForPOS6x8_NewLQ.rpt";
                    ReportPath = ReportPath + "/rptDateWiseInvoiceFrmDS_GroupBy.rpt";
                    rd.Load(ReportPath);
                    rd.SetDataSource(dt);
                }
                if (model.rdbName == "DateWiseInvoicePOSLQ6x8_Replacement")
                {
                    rptName = "DateWiseInvoicePOS5" + rptName;
                    dt = invoiceReportProviderDAO.GetDateWiseInvoiceLQ_ReplaceFN(model);
                    ReportPath = ReportPath + "/rptDateWiseInvoiceForPOS6x8_NewLQ_Replacement.rpt";
                    rd.Load(ReportPath);
                    rd.SetDataSource(dt);
                }

                if (model.rdbName == "TradeProgramWiseInvoice6x8")
                {

                    rptName = "InvoicePOS6x8" + rptName;
                    dt = invoiceReportProviderDAO.GetTradeProgramWiseInvoice(model);
                    ReportPath = ReportPath + "/rptDateWiseInvoiceForPOS6x8_New.rpt";

                    rd.Load(ReportPath);
                    rd.SetDataSource(dt);
                }

                if (model.rdbName == "TradeProgramWiseInvoiceLandscape")
                {

                    rptName = "InvoicePOS6x8" + rptName;
                    dt = invoiceReportProviderDAO.GetTradeProgramWiseInvoice(model);
                    ReportPath = ReportPath + "/rptDateWiseInvoiceForPOS6x8_NewLQ.rpt";
                    rd.Load(ReportPath);
                    rd.SetDataSource(dt);
                }



                if (model.rdbName == "DateWiseChallanSummary")
                {
                    rptName = "ChallanSummary" + rptName;
                    dt = invoiceReportProviderDAO.GetDateWiseInvoiceSummary(model);
                    ReportPath = ReportPath + "/rptDateWiseInvoiceChallanSummary.rpt";
                    rd.Load(ReportPath);
                    rd.SetDataSource(dt);

                    TextObject vGift;
                    vGift = (TextObject)rd.ReportDefinition.ReportObjects["txtGift"];
                    vGift.Text = invoiceReportProviderDAO.giftItem;


                    TextObject vInvAmt;
                    vInvAmt = (TextObject)rd.ReportDefinition.ReportObjects["txtInvAmt"];
                    vInvAmt.Text = invoiceReportProviderDAO.invAmt;
                }
                if (model.rdbName == "DateWiseChallanSummaryLandscape")
                {
                    rptName = "ChallanSummary" + rptName;
                    dt = invoiceReportProviderDAO.GetDateWiseInvoiceSummary(model);
                    ReportPath = ReportPath + "/rptDateWiseInvoiceChallanSummary_Test.rpt";
                    rd.Load(ReportPath);
                    rd.SetDataSource(dt);

                    TextObject vGift;
                    vGift = (TextObject)rd.ReportDefinition.ReportObjects["txtGift"];
                    vGift.Text = invoiceReportProviderDAO.giftItem;


                    TextObject vInvAmt;
                    vInvAmt = (TextObject)rd.ReportDefinition.ReportObjects["txtInvAmt"];
                    vInvAmt.Text = invoiceReportProviderDAO.invAmt;
                }


                if (model.rdbName == "InvoiceDeliverySummary")
                {
                    rptName = "InvoicePOS" + rptName;
                    dt = invoiceReportProviderDAO.GetInvoiceDeliverySummary(model);
                    ReportPath = ReportPath + "/rptInvoiceDeliverySummary.rpt";
                    rd.Load(ReportPath);
                    rd.SetDataSource(dt);

                    TextObject vGift;
                    vGift = (TextObject)rd.ReportDefinition.ReportObjects["txtGift"];
                    vGift.Text = invoiceReportProviderDAO.giftItem;


                    TextObject vInvAmt;
                    vInvAmt = (TextObject)rd.ReportDefinition.ReportObjects["txtInvAmt"];
                    vInvAmt.Text = invoiceReportProviderDAO.invAmt;
                }
               
                    TextObject vCompanyName;
                    vCompanyName = (TextObject)rd.ReportDefinition.ReportObjects["txtComName"];
                    vCompanyName.Text = reportDataHeader.ComName;

                    TextObject vAddress;
                    vAddress = (TextObject)rd.ReportDefinition.ReportObjects["txtComAddress"];
                    vAddress.Text = reportDataHeader.ComAddress;

                    TextObject vDevBy;
                    vDevBy = (TextObject)rd.ReportDefinition.ReportObjects["txtDevBy"];
                    vDevBy.Text = reportDataHeader.DevCompany;
                
                if (dt.Rows.Count > 0)
                {
                    if (model.ReportType == "PDF")
                    {
                     
                        rd.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, rptName);
                    }
                    if (model.ReportType == "EXCEL")
                    {
                        rd.ExportToHttpResponse(ExportFormatType.ExcelRecord, System.Web.HttpContext.Current.Response, false, rptName);
                    }
                    if (model.ReportType == "Text")
                    {
                        rd.ExportToHttpResponse(ExportFormatType.Text, System.Web.HttpContext.Current.Response, false, rptName);
                    }
                    rd.Close();
                    rd.Dispose();
                    return View();
                }
                else
                    rd.Close();
                rd.Dispose();
                return RedirectToAction("MRV", "MRV");
                //return View("MRV");
            }
            catch (Exception e)
            {
                return Json(new { status = "! Error : Error Code:" + e.Message.Substring(0, 100) });//Other Wise Error Found               

            }
        }
      public  string GetDefaultPrinter()
        {
            PrinterSettings settings = new PrinterSettings();
            foreach (string printer in PrinterSettings.InstalledPrinters)
            {
                settings.PrinterName = printer;
                if (settings.IsDefaultPrinter)
                    return printer;
            }
            return string.Empty;
        }

      

      [HttpPost]
      public ActionResult GetFromInvoiceNo(string InvoiceDate)
      {
          var fromInvoice = invoiceReportProviderDAO.GetFromInviceNo(InvoiceDate);
          return Json(fromInvoice, JsonRequestBehavior.AllowGet);
      }

      [HttpPost]
      public ActionResult GetToInvoiceNo(string InvoiceDate)
      {
          var fromInvoice = invoiceReportProviderDAO.GetToInviceNo(InvoiceDate);
          return Json(fromInvoice, JsonRequestBehavior.AllowGet);
      }

    }
}