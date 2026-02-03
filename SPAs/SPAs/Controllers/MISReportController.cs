using CompulsoryLimb.Thread;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using SPAs.DAL.Common;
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
    public class MISReportController : Controller
    {
        ReportDataHeader reportDataHeader = new ReportDataHeader();
        MISReportDAO misReportDAO = new MISReportDAO();
        Export export = new Export();
        public ActionResult frmMISReport()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.Title = "MIS Report.";
                return View();
            }
            return RedirectToAction("Index", "LoginRegistration");     
        }


        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult GetDistributorList()
        {
            var allData = misReportDAO.GetDistributorList();
            return Json(allData, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult GetDistributorWiseSR(string DistributorCode)
        {
            var allData = misReportDAO.GetDistributorWiseSR(DistributorCode);
            return Json(allData, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult RV(MISReportModel model)
        {

            ReportDocument rd = new ReportDocument();
            DataTable dt = new DataTable();
            string ReportPath = Server.MapPath("~/Reports");

            string day = DateTime.Now.Day.ToString().Length == 1 ? "0" + DateTime.Now.Day.ToString() : DateTime.Now.Day.ToString();
            string month = DateTime.Now.Month.ToString().Length == 1 ? "0" + DateTime.Now.Month.ToString() : DateTime.Now.Month.ToString();
            string rptName = day + month + DateTime.Now.Year.ToString() + "_" + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString();

     
            if (model.ReportName == "SalesRegister")
            {
                rptName = "SalesRegister" + rptName;
                dt = misReportDAO.SalesRegister(model);
                ReportPath = ReportPath + "/rptDateWiseSalesRegister.rpt";
                rd.Load(ReportPath);
                rd.SetDataSource(dt);
            }

            if (model.ReportName == "DistributorSalesReport")
            {
                rptName = "DistributorSalesReport" + rptName;
                dt = misReportDAO.GetDistributorSalesData(model);              
                ReportPath = ReportPath + "/rptDistributorWiseSalesSummaryIMS.rpt";
                rd.Load(ReportPath);
                rd.SetDataSource(dt);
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
            if (model.ReportName == "StockRegister")
            {
                TextObject vFromDate;
                vFromDate = (TextObject)rd.ReportDefinition.ReportObjects["txtFromDate"];
                if (model.FromDate != null)
                {
                    vFromDate.Text = model.FromDate;
                }

                TextObject vToDate;
                vToDate = (TextObject)rd.ReportDefinition.ReportObjects["txtToDate"];
                if (model.ToDate != null)
                {
                    vToDate.Text = model.ToDate;
                }

                TextObject vDistributorName;
                vDistributorName = (TextObject)rd.ReportDefinition.ReportObjects["txtDistributorName"];
                vDistributorName.Text = Session["DistributorName"].ToString();
            }
            if (model.ReportName == "SalesRegister")
            {
                if (model.chkDateBetween == "chkTrue")
                {
                    TextObject vFromDate;
                    vFromDate = (TextObject)rd.ReportDefinition.ReportObjects["txtDateBetween"];
                    vFromDate.Text = "Date Between:" + model.FromDate + " To " + model.ToDate;
                }
                else
                {

                    string dDate = day + "/" + month + "/" + DateTime.Now.Year.ToString();
                    TextObject vFromDate;
                    vFromDate = (TextObject)rd.ReportDefinition.ReportObjects["txtDateBetween"];
                    vFromDate.Text = "Date :" + dDate;

                }

            }
           
            
            if (model.ReportName == "DistributorSalesReport")
            {
                TextObject vFromDate;
                vFromDate = (TextObject)rd.ReportDefinition.ReportObjects["txtFromDate"];
                if (model.FromDate != null)
                {
                    vFromDate.Text = model.FromDate;
                }

                TextObject vToDate;
                vToDate = (TextObject)rd.ReportDefinition.ReportObjects["txtToDate"];
                if (model.ToDate != null)
                {
                    vToDate.Text = model.ToDate;
                }

                TextObject vDistributorName;
                vDistributorName = (TextObject)rd.ReportDefinition.ReportObjects["txtDistributorName"];
                vDistributorName.Text = model.DistributorName;

                TextObject vDistributorCode;
                vDistributorCode = (TextObject)rd.ReportDefinition.ReportObjects["txtDistributorCode"];
                vDistributorCode.Text = model.DistributorCode;
            }

            if (dt.Rows.Count > 0)
            {
                if (model.ReportType == "PDF")
                    rd.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, rptName);
                else if (model.ReportType == "EXCEL")
                    rd.ExportToHttpResponse(ExportFormatType.ExcelRecord, System.Web.HttpContext.Current.Response, false, rptName);
                     
                else
                    export.ExportToExcel(dt);
                


                rd.Close();
                rd.Dispose();
                return View();

            }
            else
                rd.Close();
            rd.Dispose();
            return RedirectToAction("MRV", "MRV");


        }
	}
}