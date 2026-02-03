using CompulsoryLimb.Thread;
using CrystalDecisions.CrystalReports.Engine;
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
    public class RetailerDisplayProgramParticipationController : Controller
    {
        //ReportDataHeader reportDataHeader = new ReportDataHeader();
        RetailerDisplayProgramParticipationModel model = new RetailerDisplayProgramParticipationModel();
        RetailerDisplayProgramParticipationDAO retailerDisplayProgramParticipationDAO = new RetailerDisplayProgramParticipationDAO();
        IDGenerated IDGenerated = new IDGenerated();
        Export export = new Export();
        ReportDataHeader reportDataHeader = new ReportDataHeader();

        //
        // GET: /RetailerDisplayProgramParticipation/
        public ActionResult frmRetailerDisplayProgramParticipation()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.formTiltle = "Retailer Display Program Participation";
                ViewBag.CurrentDate = DateTime.Now.ToString("dd/MM/yyyy");
                //return View(model);
                return View();
            }
            return RedirectToAction("Index", "LoginRegistration");
        }


   
        public ActionResult ProgramList(int RetailerCode)
        {
            var listData = retailerDisplayProgramParticipationDAO.GetProgramList(RetailerCode);
            var data = Json(listData, JsonRequestBehavior.AllowGet);
            data.MaxJsonLength = int.MaxValue;
            return data;


            //List<RetailerDisplayProgramParticipationModel> list = retailerDisplayProgramParticipationDAO.GetProgramList();
            //return Json(list, JsonRequestBehavior.AllowGet);
        }
        public ActionResult AllProgramList()
        {
            var listData = retailerDisplayProgramParticipationDAO.GetAllProgramList();
            var data = Json(listData, JsonRequestBehavior.AllowGet);
            data.MaxJsonLength = int.MaxValue;
            return data;
            //List<RetailerDisplayProgramParticipationModel> list = retailerDisplayProgramParticipationDAO.GetProgramList();
            //return Json(list, JsonRequestBehavior.AllowGet);
        }
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult RetailerList()
        {
            var listData = retailerDisplayProgramParticipationDAO.GetRetailerList();
            var data = Json(listData, JsonRequestBehavior.AllowGet);
            data.MaxJsonLength = int.MaxValue;
            return data;


            //List<RetailerDisplayProgramParticipationModel> list = retailerDisplayProgramParticipationDAO.GetRetailerList();
            //return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult MonthList(int ProgramNo)
        {
            List<RetailerDisplayProgramParticipationModel> list = retailerDisplayProgramParticipationDAO.GetMonthList(ProgramNo);
            return Json(list, JsonRequestBehavior.AllowGet);
        }
        public ActionResult ParticipateLimitCheck(string RetailerCode, string DisplayProgramCode, string ForMonth, string ParticipationLimit, string NoOfParticipate)
        {
            ParticipateCheckModel result = retailerDisplayProgramParticipationDAO.GetParticipationCheck(RetailerCode, DisplayProgramCode, ForMonth, ParticipationLimit, NoOfParticipate);
            return Json(new { result = result.IsEqual});
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult InvoiceList(string fromDate, string toDate, string retailerCode,string programNo)
        {
            List<RetailerDisplayProgramParticipationModel> list = retailerDisplayProgramParticipationDAO.GetInvoiceList(fromDate, toDate, retailerCode, programNo);
            return Json(list, JsonRequestBehavior.AllowGet);
        }
        public ActionResult OperationsMode(RetailerDisplayProgramParticipationModel displayProgramModel)
        {
            try
            {
                if (retailerDisplayProgramParticipationDAO.Save(displayProgramModel))
                {
                    return Json(new { maxID = retailerDisplayProgramParticipationDAO.maxID, status = "Savesuccess" });
                }
                else
                    return View("frmRetailerDisplayProgramParticipation");
            }
            catch (Exception e)
            {
                return Json(new { status = "! Error : Error Code:" + e.Message.Substring(0, 9) });//Other Wise Error Found

            }
            return View("frmRetailerDisplayProgramParticipation");
        }


        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult SearchList(string programNo)
        {


            var listData = retailerDisplayProgramParticipationDAO.GetSearchList(programNo);
            var data = Json(listData, JsonRequestBehavior.AllowGet);
            data.MaxJsonLength = int.MaxValue;
            return data;

            //List<RetailerDisplayProgramParticipationModel> list = retailerDisplayProgramParticipationDAO.GetSearchList(programNo);
            //return Json(list, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public ActionResult frmRetailerDisplayProgramParticipation(RetailerDisplayProgramParticipationModel model)
        {
            DataTable dt;
            ReportDocument reportDocument = new ReportDocument();
            if(model != null && model.DisplayProgramCodeForReport != "" && model.DisplayProgramNameForReport != "")
            {
                model.DisplayProgramCode = model.DisplayProgramCodeForReport;
                model.DisplayProgramName = model.DisplayProgramNameForReport;
            }
            dt = retailerDisplayProgramParticipationDAO.RetailerDisplayProgramParticipationReport(model);

            if (dt.Rows.Count > 0)
            {
                string rptName = "Retailer_Display_Program_Participation" ;
                //dt = retailerDisplayProgramParticipationDAO.GetStockRegisterwithTargetData(model);
                export.CompanyName = reportDataHeader.ComName;
                export.ReportName = "Retailer Display Program Participation";
                export.FromDate = model.FromDate;
                export.ToDate = model.ToDate;
                export.ExportToExcel(dt, rptName);
                ////return View();
                //reportDocument.Close();
                //reportDocument.Dispose();
                //GC.Collect();
                //return View();
            }
            else
            reportDocument.Close();
            reportDocument.Dispose();
            return RedirectToAction("MRV", "MRV");
        }


	}
}