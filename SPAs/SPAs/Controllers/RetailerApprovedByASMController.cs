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
    public class RetailerApprovedByASMController : Controller
    {
        ReportDataHeader reportDataHeader = new ReportDataHeader();
        RetailerApprovedByASMModel model = new RetailerApprovedByASMModel();
        RetailerApprovedByASMDAO retailerApprovedByASMDAO = new RetailerApprovedByASMDAO();
        IDGenerated IDGenerated = new IDGenerated();
        //
        // GET: /RetailerApprovedByASM/
        public ActionResult frmRetailerApprovedByASM()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.formTiltle = "Retailer Approved By ASM";
                return View();
            }
            return RedirectToAction("Index", "LoginRegistration"); 
        }

       

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult DistributorList(string TerritoryCode)
        {

            List<RetailerApprovedByASMModel> list = retailerApprovedByASMDAO.GetDistributorList(TerritoryCode);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MarketList(string DistributorCode)
        {
            List<RetailerApprovedByASMModel> list = retailerApprovedByASMDAO.GetMarketList(DistributorCode);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult RouteList(string MarketCode)
        {
            List<RetailerApprovedByASMModel> list = retailerApprovedByASMDAO.GetRouteList(MarketCode);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult PendingList(string AreaCode, string MarketCode, string DistributorCode, string TerritoryCode, string RouteCode)
        {
            List<RetailerApprovedByASMModel> list = retailerApprovedByASMDAO.GetPendingList(AreaCode, MarketCode, DistributorCode, TerritoryCode, RouteCode);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult CancelList(string AreaCode, string MarketCode, string DistributorCode, string TerritoryCode, string RouteCode)
        {
            List<RetailerApprovedByASMModel> list = retailerApprovedByASMDAO.GetCancelList(AreaCode, MarketCode, DistributorCode, TerritoryCode, RouteCode);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult RecommendList(string AreaCode, string MarketCode, string DistributorCode, string TerritoryCode, string RouteCode)
        {
            List<RetailerApprovedByASMModel> list = retailerApprovedByASMDAO.GetRecommendList(AreaCode, MarketCode, DistributorCode, TerritoryCode, RouteCode);
            return Json(list, JsonRequestBehavior.AllowGet);
        }


        public ActionResult OperationsMode(RetailerApprovedByASMModel master)
        {
            try
            {
                if (retailerApprovedByASMDAO.Save(master))
                {
                    return Json(new { maxID = retailerApprovedByASMDAO.maxID, status = "Savesuccess" });
                }
                else
                    return View("frmRetailerApprovedByASM");
            }
            catch (Exception e)
            {
                return Json(new { status = "! Error : Error Code:" + e.Message.Substring(0, 9) });//Other Wise Error Found

            }
            return View("frmRetailerApprovedByASM");
        }

        [HttpPost]
        public ActionResult frmRetailerApprovedByASM(RetailerApprovedByASMModel model)
        {
            Export export = new Export();
            ReportDocument rd = new ReportDocument();
            DataTable dt = new DataTable();
            string ReportPath = Server.MapPath("~/Reports");
            string day = DateTime.Now.Day.ToString().Length == 1 ? "0" + DateTime.Now.Day.ToString() : DateTime.Now.Day.ToString();
            string month = DateTime.Now.Month.ToString().Length == 1 ? "0" + DateTime.Now.Month.ToString() : DateTime.Now.Month.ToString();
            string rptName = day + month + DateTime.Now.Year.ToString() + "_" + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString();


            rptName = "Retailer_Approved_By_ASM" + rptName;
            dt = retailerApprovedByASMDAO.AllRetailerExcel(model);

            ExtensionMethod.ChangeColumnDataType(dt, "RETAILER_CODE", typeof(string));
      

            export.CompanyName = reportDataHeader.ComName;
            export.ReportName = "Retailer Approved By ASM";
            //export.FromDate = model.FromDate;
            //export.ToDate = model.ToDate;
            export.ExportToExcel(dt, rptName);
            return View();
        }
	}
}