using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using SPAs.DAL.Common;
using SPAs.DAL.DAO;
using SPAs.DAL.Gateway;
using CompulsoryLimb.Thread;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SPAs.Controllers
{
    public class RetailerOutstandingReportController : Controller
    {
        RetailerOutstandingReportDAO retailer = new RetailerOutstandingReportDAO();
        ReportDataHeader reportDataHeader = new ReportDataHeader();


        // GET: /RetailerOutstandingReport/
        public ActionResult frmRetailerOutstandingReport()
        {
            if (Session["UserId"] != null)
            {             
             
                return View();
            }
            return RedirectToAction("Index", "LoginRegistration");     
          
        }

        [HttpPost]
        public ActionResult GetRetailerInfo(string retailerCode)
        {
            var retailerInfo = retailer.GetRetailer(retailerCode);
            return Json(retailerInfo, JsonRequestBehavior.AllowGet);
        }

        //Get Report Data
        [HttpPost]
        public ActionResult OutstandingReportData(RetailerOutstandingReportModel model)
        {
            DataTable dt;
            ReportDocument rd = new ReportDocument();
            string ReportPath = Server.MapPath("~/Reports");
            switch (model.ReportGroup)
            {
                case "Outstanding":
                    dt = retailer.GetOutstandingData(model);
                    ReportPath = ReportPath + "/rptRetailerOutstandingInfo.rpt";
                    break;
                default:
                    dt = retailer.GetCollectionRegister();
                    ReportPath = ReportPath + "/rptCollectionRegister.rpt";
                    break;
            }

            rd.Load(ReportPath);
            rd.SetDataSource(dt);
            rd.Refresh();

         

            TextObject vCompanyName;
            vCompanyName = (TextObject)rd.ReportDefinition.ReportObjects["txtComName"];
            vCompanyName.Text = reportDataHeader.ComName;

            TextObject vAddress;
            vAddress = (TextObject)rd.ReportDefinition.ReportObjects["txtComAddress"];
            vAddress.Text = reportDataHeader.ComAddress;

            TextObject vDevBy;
            vDevBy = (TextObject)rd.ReportDefinition.ReportObjects["txtDevBy"];
            vDevBy.Text = reportDataHeader.DevCompany;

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

            if (dt.Rows.Count > 0)
            {
                if (model.ReportGroup == "Outstanding")
                {
                    if (model.ReportType == "PDF")
                        rd.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "Retailer_Outstanding_Report");
                    else
                        rd.ExportToHttpResponse(ExportFormatType.ExcelRecord, System.Web.HttpContext.Current.Response, false, "Retailer_Outstanding_Report");
                }
                else
                {
                    if (model.ReportType == "PDF")
                        rd.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "Collection_Register_Report");
                    else
                        rd.ExportToHttpResponse(ExportFormatType.ExcelRecord, System.Web.HttpContext.Current.Response, false, "Collection_Register_Report");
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
	}
}