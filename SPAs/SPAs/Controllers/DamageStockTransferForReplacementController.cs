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
    public class DamageStockTransferForReplacementController : Controller
    {
        ReportDataHeader reportDataHeader = new ReportDataHeader();
        DamageStockTransferForReplacementModel model = new DamageStockTransferForReplacementModel();
        DamageStockTransferForReplacementDAO damageStockTransferForReplacementDAO = new DamageStockTransferForReplacementDAO();
        IDGenerated IDGenerated = new IDGenerated();
        //
        // GET: /ReplacementSummarySheet/
        public ActionResult frmDamageStockTransferForReplacement()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.formTiltle = "Damage Stock Transfer For Replacement";
                return View(model);
            }

            return RedirectToAction("Index", "LoginRegistration");
            // return View();
        }



          [HttpGet]
        public ActionResult ProductList(string MarketCode)
        {
            List<DamageStockTransferForReplacementModel> list = damageStockTransferForReplacementDAO.GetProductList(MarketCode);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult RemarkList()
        {
            List<DamageStockTransferForReplacementDtlModel> list = damageStockTransferForReplacementDAO.GetRemarkList();
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult MRPList(string ProductCode)
        {
            List<DamageStockTransferForReplacementModel> list = damageStockTransferForReplacementDAO.GetMRPList(ProductCode);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public ActionResult OperationsMode(DamageStockTransferForReplacementModel master)
        {
            try
            {
                if (damageStockTransferForReplacementDAO.Save(master))
                {
                    return Json(new { maxID = damageStockTransferForReplacementDAO.maxID, TransferNo = damageStockTransferForReplacementDAO.TransferNo, status = "Savesuccess" });
                }
                else
                    return View("frmDamageStockTransferForReplacement");
            }
            catch (Exception e)
            {
                return Json(new { status = "! Error : Error Code:" + e.Message.Substring(0, 9) });//Other Wise Error Found

            }
            
        }

        [HttpPost]
        public ActionResult Delete(string ProductCode, string DtlSLNO)
        {
            if (damageStockTransferForReplacementDAO.DeleteDamageStockTransferForReplacementById(ProductCode, DtlSLNO))
            {
                return Json(new { status = "Deletesuccess" });
            }
            return View();
        }

          [HttpGet]
        public ActionResult TransferList()
        {
            List<DamageStockTransferForReplacementModel> list = damageStockTransferForReplacementDAO.GetTransferList();
            return Json(list, JsonRequestBehavior.AllowGet);
        }



        [HttpPost]
        public ActionResult DetailList(string SLNO)
        {
            List<DamageStockTransferForReplacementDtlModel> list = damageStockTransferForReplacementDAO.GetDetailList(SLNO);
            return Json(list, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public ActionResult Report(DamageStockTransferForReplacementReportModel model)
        {
            DataTable dt;
            ReportDocument reportDocument = new ReportDocument();
            dt = damageStockTransferForReplacementDAO.DamageStockTransferForReplacementReport(model);


            if (dt.Rows.Count > 0)
            {
                string ReportPath = Server.MapPath("~/Reports");
                ReportPath = ReportPath + "/rptDamageStockTransferForReplacement.rpt";
                reportDocument.Load(ReportPath);
                reportDocument.SetDataSource(dt);
                reportDocument.Refresh();

                TextObject vCompanyName;
                vCompanyName = (TextObject)reportDocument.ReportDefinition.ReportObjects["txtComName"];
                vCompanyName.Text = reportDataHeader.ComName;

                TextObject vAddress;
                vAddress = (TextObject)reportDocument.ReportDefinition.ReportObjects["txtComAddress"];
                vAddress.Text = reportDataHeader.ComAddress;               


                string downFileName = "Damage_Stock_Transfer_For_Replacement";
                reportDocument.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, downFileName);
                //reportDocument.ExportToHttpResponse(model.ReportType == "PDF" ? ExportFormatType.PortableDocFormat : ExportFormatType.ExcelWorkbook, System.Web.HttpContext.Current.Response, false, downFileName);
                reportDocument.Close();
                reportDocument.Dispose();
                GC.Collect();
                return View();
            }
            else
                reportDocument.Close();
            reportDocument.Dispose();
            return RedirectToAction("MRV", "MRV");    
        }

        [HttpPost]
        public ActionResult TopNewReport(DamageStockTransferForReplacementReportModel model)
        {

            Boolean isTrue = true;// damageStockTransferForReplacementDAO.ChkEntryForm(model);
            if (isTrue)
            {
                DataTable dt;
                ReportDocument reportDocument = new ReportDocument();
                dt = damageStockTransferForReplacementDAO.DamageStockTransferForReplacementTopSheet(model);


                if (dt.Rows.Count > 0)
                {
                    string ReportPath = Server.MapPath("~/Reports");
                    ReportPath = ReportPath + "/rptDamageStockTransferForReplacement2.rpt";
                    reportDocument.Load(ReportPath);
                    reportDocument.SetDataSource(dt);
                    reportDocument.Refresh();

                    TextObject vCompanyName;
                    vCompanyName = (TextObject)reportDocument.ReportDefinition.ReportObjects["txtComName"];
                    vCompanyName.Text = reportDataHeader.ComName;

                    TextObject vAddress;
                    vAddress = (TextObject)reportDocument.ReportDefinition.ReportObjects["txtComAddress"];
                    vAddress.Text = reportDataHeader.ComAddress;


                    string downFileName = "Damage_Stock_Transfer_For_Replacement_Top_Sheet";
                    reportDocument.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, downFileName);
                    //reportDocument.ExportToHttpResponse(model.ReportType == "PDF" ? ExportFormatType.PortableDocFormat : ExportFormatType.ExcelWorkbook, System.Web.HttpContext.Current.Response, false, downFileName);
                    reportDocument.Close();
                    reportDocument.Dispose();
                    GC.Collect();
                    return View();
                }
                else
                    reportDocument.Close();
                reportDocument.Dispose();
                return RedirectToAction("MRV", "MRV");    
            }
            else
            {
                return RedirectToAction("frmTopSheetFinalizeFromDamage", "TopSheetFinalizeFromDamage", new { DistributorCode = Session["DistributorCode"].ToString(), CauseTypeCode = model.CauseTypeCode, ChallanDate = model.TransferDate });
            }
        }


	}
}