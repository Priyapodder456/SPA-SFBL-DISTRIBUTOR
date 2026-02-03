using CompulsoryLimb.Thread;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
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
    public class ReplacementSummarySheetController : Controller
    {
        ReportDataHeader reportDataHeader = new ReportDataHeader();
        ReplacementSummarySheetModel model = new ReplacementSummarySheetModel();
        ReplacementSummarySheetDAO replacementSummarySheetDAO = new ReplacementSummarySheetDAO();
        IDGenerated IDGenerated = new IDGenerated();

        public ActionResult frmReplacementSummarySheet()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.formTiltle = "Replacement Summary Sheet";
                return View(model);
            }

            return RedirectToAction("Index", "LoginRegistration");
           // return View();
        }


        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult DistrbutorList()
        {
            List<ReplacementSummarySheetModel> list = replacementSummarySheetDAO.GetDataList();
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MarketList(string DistributorCode)
        {
            List<ReplacementSummarySheetModel> list = replacementSummarySheetDAO.GeMarketList(DistributorCode);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ReplacementCauseList()
        {
            List<ReplacementSummarySheetModel> list = replacementSummarySheetDAO.GetReplacementCauseList();
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ProductList(string MarketCode, string CauseType)
        {
            List<ReplacementSummarySheetModel> list = replacementSummarySheetDAO.GetProductList(MarketCode, CauseType);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public ActionResult OperationsModeBulk(ReplacementSummarySheetModel master)
        {
            try
            {
                if (replacementSummarySheetDAO.SaveBulk(master))
                {
                    return Json(new { maxID = replacementSummarySheetDAO.maxID, ChalNo = replacementSummarySheetDAO.ChallanNo, status = "Savesuccess" });
                }
                else
                    return View("frmReplacementSummarySheet");
            }
            catch (Exception e)
            {
                return Json(new { status = "! Error : Error Code:" + e.Message.Substring(0, 100) });//Other Wise Error Found

            }
            
        }
        public ActionResult OperationsModeSingle(ReplacementSummarySheetModel master)
        {
            try
            {
                if (replacementSummarySheetDAO.SaveSingle(master))
                {
                    return Json(new { maxID = replacementSummarySheetDAO.maxID, ChalNo = replacementSummarySheetDAO.ChallanNo, status = "Savesuccess" });
                }
                else
                    return View("frmReplacementSummarySheet");
            }
            catch (Exception e)
            {
                return Json(new { status = "! Error : Error Code:" + e.Message.Substring(0, 100) });//Other Wise Error Found

            }

        }
        [HttpPost]
        public ActionResult Delete(string ProductCode, string DtlSLNO)
        {
            if (replacementSummarySheetDAO.DeleteReplacementRequisitionById(ProductCode, DtlSLNO))
            {
                return Json(new { status = "Deletesuccess" });
            }
            return View();
        }

        [HttpPost]
        public ActionResult ChallanList(string SetDate)
        {

            var data = replacementSummarySheetDAO.GetChallanList(SetDate);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult DetailList(string SLNO)
        {
            List<ReplacementSummarySheetDtlModel> list = replacementSummarySheetDAO.GetDetailList(SLNO);
            return Json(list, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult FieldForcesRegularPolicy(ReplacementSummarySheetReportModel model)
        {
            DataTable dt;
            ReportDocument reportDocument = new ReportDocument();
            dt = replacementSummarySheetDAO.ReplacementSummarySheetReport(model);
            string ReportPath = Server.MapPath("~/Reports");           
            ReportPath = ReportPath + "/rptReplacementSummarySheetNew.rpt";          
            reportDocument.Load(ReportPath);
            reportDocument.SetDataSource(dt);
            reportDocument.Refresh();

            string txtISO = "07-00-SAL00-17";
            string Revision = "00";
            string RevisionDate = "15.12.16";
            reportDocument.SetParameterValue("txtISO", txtISO);
            reportDocument.SetParameterValue("Revision", Revision);
            reportDocument.SetParameterValue("Revision Date", RevisionDate);
            TextObject vCompanyName;
            vCompanyName = (TextObject)reportDocument.ReportDefinition.ReportObjects["txtComName"];
            vCompanyName.Text = reportDataHeader.ComName;

            TextObject vAddress;
            vAddress = (TextObject)reportDocument.ReportDefinition.ReportObjects["txtComAddress"];
            vAddress.Text = reportDataHeader.ComAddress;    

            if (dt.Rows.Count > 0)
            {
                string downFileName = "Replacement_Summary_Sheet";
                reportDocument.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, downFileName);
                //reportDocument.ExportToHttpResponse(model.ReportType == "PDF" ? ExportFormatType.PortableDocFormat : ExportFormatType.ExcelWorkbook, System.Web.HttpContext.Current.Response, false, downFileName);
                reportDocument.Close();
                reportDocument.Dispose();
                GC.Collect();
                return View();
            }
            else
            {
                reportDocument.Close();
                reportDocument.Dispose();
                return RedirectToAction("MRV", "MRV");
            }

        }
        [HttpPost]
        public ActionResult FieldForcesOutofpolicy(ReplacementSummarySheetReportModel model)
        {
         

                DataTable dt;
                ReportDocument reportDocument = new ReportDocument();
                dt = replacementSummarySheetDAO.ReplacementSummarySheetReport(model);
                string ReportPath = Server.MapPath("~/Reports");
                ReportPath = ReportPath + "/rptReplacementSummarySheetNewOutofPolicy.rpt";                

                reportDocument.Load(ReportPath);
                reportDocument.SetDataSource(dt);
                reportDocument.Refresh();
                string txtISO = "07-00-SAL00-17";
                string Revision = "00";
                string RevisionDate = "15.12.16";
                reportDocument.SetParameterValue("txtISO", txtISO);
                reportDocument.SetParameterValue("Revision", Revision);
                reportDocument.SetParameterValue("Revision Date", RevisionDate);
                TextObject vCompanyName;
                vCompanyName = (TextObject)reportDocument.ReportDefinition.ReportObjects["txtComName"];
                vCompanyName.Text = reportDataHeader.ComName;

                TextObject vAddress;
                vAddress = (TextObject)reportDocument.ReportDefinition.ReportObjects["txtComAddress"];
                vAddress.Text = reportDataHeader.ComAddress;

                if (dt.Rows.Count > 0)
                {
                    string downFileName = "Customer_wise_Replacement_Summary";
                    reportDocument.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, downFileName);
                    //reportDocument.ExportToHttpResponse(model.ReportType == "PDF" ? ExportFormatType.PortableDocFormat : ExportFormatType.ExcelWorkbook, System.Web.HttpContext.Current.Response, false, downFileName);
                    reportDocument.Close();
                    reportDocument.Dispose();
                    GC.Collect();
                    return View();
                }
                else
                {
                    reportDocument.Close();
                    reportDocument.Dispose();
                    return RedirectToAction("MRV", "MRV");
                }
           
        }
        [HttpPost]
        public ActionResult TopSheetRegularPolicy(ReplacementSummarySheetReportModel model)
        {
            Boolean isTrue = true;// replacementSummarySheetDAO.ChkEntryForm(model);
            if (isTrue)
            {

                DataTable dt;
                ReportDocument reportDocument1 = new ReportDocument();
                dt = replacementSummarySheetDAO.DatewiseSummarySheetReport(model);
                string ReportPath1 = Server.MapPath("~/Reports");
                ReportPath1 = ReportPath1 + "/rptCustomerwiseReplacementSummaryReport.rpt";               
                reportDocument1.Load(ReportPath1);
                reportDocument1.SetDataSource(dt);
                reportDocument1.Refresh();
                TextObject vCompanyName;
                vCompanyName = (TextObject)reportDocument1.ReportDefinition.ReportObjects["txtComName"];
                vCompanyName.Text = reportDataHeader.ComName;

                TextObject vAddress;
                vAddress = (TextObject)reportDocument1.ReportDefinition.ReportObjects["txtComAddress"];
                vAddress.Text = reportDataHeader.ComAddress;

                if (dt.Rows.Count > 0)
                {
                    string downFileName = "Customer_wise_Replacement_Summary";
                    //reportDocument1.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, downFileName);
                    reportDocument1.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, downFileName);
                    reportDocument1.Close();
                    reportDocument1.Dispose();
                    GC.Collect();
                    return View();
                }
                else
                {
                    reportDocument1.Close();
                    reportDocument1.Dispose();
                    return RedirectToAction("MRV", "MRV");
                }
            }
            else
            {
                return RedirectToAction("frmTopSheetFinalize", "TopSheetFinalize", new { DistributorCode = Session["DistributorCode"].ToString(), CauseTypeCode = model.CauseType2, ChallanDate = model.ChallanDateHide });
            }
        }
        
        [HttpPost]
        public ActionResult TopSheetOutofpolicy(ReplacementSummarySheetReportModel model)
        {
            Boolean isTrue = true;// replacementSummarySheetDAO.ChkEntryForm(model);
            if (isTrue)
            {

                DataTable dt;
                ReportDocument reportDocument1 = new ReportDocument();
                dt = replacementSummarySheetDAO.DatewiseSummarySheetReport(model);
                string ReportPath1 = Server.MapPath("~/Reports");
                ReportPath1 = ReportPath1 + "/rptCustomerwiseReplacementSummaryOutofPolicyReport.rpt";               
                reportDocument1.Load(ReportPath1);
                reportDocument1.SetDataSource(dt);
                reportDocument1.Refresh();
                TextObject vCompanyName;
                vCompanyName = (TextObject)reportDocument1.ReportDefinition.ReportObjects["txtComName"];
                vCompanyName.Text = reportDataHeader.ComName;

                TextObject vAddress;
                vAddress = (TextObject)reportDocument1.ReportDefinition.ReportObjects["txtComAddress"];
                vAddress.Text = reportDataHeader.ComAddress;

                if (dt.Rows.Count > 0)
                {
                    string downFileName = "Replacement_Summary_Sheet";               
                    reportDocument1.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, downFileName);
                    reportDocument1.Close();
                    reportDocument1.Dispose();
                    GC.Collect();
                    return View();
                }
                else
                {
                    reportDocument1.Close();
                    reportDocument1.Dispose();
                    return RedirectToAction("MRV", "MRV");
                }
            }
            else
            {
                return RedirectToAction("frmTopSheetFinalize", "TopSheetFinalize", new { DistributorCode = Session["DistributorCode"].ToString(), CauseTypeCode = model.CauseType2, ChallanDate = model.ChallanDateHide });
            }
        }
         [HttpPost]
        public ActionResult frmReplacementSummarySheet(ReplacementSummarySheetReportModel model)
        {
            DataTable dt;
            ReportDocument reportDocument = new ReportDocument();
            dt = replacementSummarySheetDAO.ReplacementSummarySheetReport(model);
            string ReportPath = Server.MapPath("~/Reports");
            if (model.ReportName == "ReplacementSummarySheetNew")
            {
                ReportPath = ReportPath + "/rptReplacementSummarySheetNew.rpt";
            }
            else
            {
                ReportPath = ReportPath + "/rptReplacementSummarySheetNewOutofPolicy.rpt";
            }

            reportDocument.Load(ReportPath);
            reportDocument.SetDataSource(dt);
            reportDocument.Refresh();

            string txtISO = "07-00-SAL00-17";
            string Revision = "00";
            string RevisionDate = "15.12.16";
            reportDocument.SetParameterValue("txtISO", txtISO);
            reportDocument.SetParameterValue("Revision", Revision);
            reportDocument.SetParameterValue("Revision Date", RevisionDate);
            TextObject vCompanyName;
            vCompanyName = (TextObject)reportDocument.ReportDefinition.ReportObjects["txtComName"];
            vCompanyName.Text = reportDataHeader.ComName;

            TextObject vAddress;
            vAddress = (TextObject)reportDocument.ReportDefinition.ReportObjects["txtComAddress"];
            vAddress.Text = reportDataHeader.ComAddress;

            if (dt.Rows.Count > 0)
            {
                string downFileName = "Customer_wise_Replacement_Summary";
                reportDocument.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, downFileName);
                //reportDocument.ExportToHttpResponse(model.ReportType == "PDF" ? ExportFormatType.PortableDocFormat : ExportFormatType.ExcelWorkbook, System.Web.HttpContext.Current.Response, false, downFileName);
                reportDocument.Close();
                reportDocument.Dispose();
                GC.Collect();
                return View();
            }
            else
            {
                reportDocument.Close();
                reportDocument.Dispose();
                return RedirectToAction("MRV", "MRV");
            }

        }

         [HttpPost]
         public ActionResult frmCustomerwiseReplacementSummarySheet(ReplacementSummarySheetReportModel model)
         {

             Boolean isTrue = true;// replacementSummarySheetDAO.ChkEntryForm(model);
             if (isTrue)
             {

                 DataTable dt;
                 ReportDocument reportDocument1 = new ReportDocument();
                 dt = replacementSummarySheetDAO.DatewiseSummarySheetReport(model);
                 string ReportPath1 = Server.MapPath("~/Reports");
                 if (model.ReportName == "CustomerwiseReplacementSummary")
                 {
                     ReportPath1 = ReportPath1 + "/rptCustomerwiseReplacementSummaryReport.rpt";
                 }
                 else
                 {
                     ReportPath1 = ReportPath1 + "/rptCustomerwiseReplacementSummaryOutofPolicyReport.rpt";
                 }
                 reportDocument1.Load(ReportPath1);
                 reportDocument1.SetDataSource(dt);
                 reportDocument1.Refresh();
                 TextObject vCompanyName;
                 vCompanyName = (TextObject)reportDocument1.ReportDefinition.ReportObjects["txtComName"];
                 vCompanyName.Text = reportDataHeader.ComName;

                 TextObject vAddress;
                 vAddress = (TextObject)reportDocument1.ReportDefinition.ReportObjects["txtComAddress"];
                 vAddress.Text = reportDataHeader.ComAddress;

                 if (dt.Rows.Count > 0)
                 {
                     string downFileName = "Customer_wise_Replacement_Summary";
                     //reportDocument1.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, downFileName);
                     reportDocument1.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, downFileName);
                     reportDocument1.Close();
                     reportDocument1.Dispose();
                     GC.Collect();
                     return View();
                 }
                 else
                 {
                     reportDocument1.Close();
                     reportDocument1.Dispose();
                     return RedirectToAction("MRV", "MRV");
                 }
             }
             else
             {
                 return RedirectToAction("frmTopSheetFinalize", "TopSheetFinalize", new { DistributorCode = Session["DistributorCode"].ToString(), CauseTypeCode = model.CauseType2, ChallanDate = model.ChallanDateHide });
             }
         }

	}
}