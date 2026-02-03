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
    public class RetailerRecommendByTSOController : Controller
    {
        
        ReportDataHeader reportDataHeader = new ReportDataHeader();
        RetailerRecommendByTSOModel model = new RetailerRecommendByTSOModel();
        RetailerRecommendByTSODAO retailerRecommendByTSODAO = new RetailerRecommendByTSODAO();
        IDGenerated IDGenerated = new IDGenerated();
        ////
        // GET: /RetailerRecommendByTSO/
        public ActionResult frmRetailerRecommendByTSO()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.formTiltle = "Retailer Recommend By TSO";
                return View();
            }
            return RedirectToAction("Index", "LoginRegistration");  
        }


        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult DistributorList(string TerritoryCode)
        {

            List<RetailerRecommendByTSOModel> list = retailerRecommendByTSODAO.GetDistributorList(TerritoryCode);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MarketList(string DistributorCode)
        {
            List<RetailerRecommendByTSOModel> list = retailerRecommendByTSODAO.GetMarketList(DistributorCode);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult RouteList(string MarketCode)
        {
            List<RetailerRecommendByTSOModel> list = retailerRecommendByTSODAO.GetRouteList(MarketCode);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult PendingList(string MarketCode, string DistributorCode, string TerritoryCode, string RouteCode)
        {
            List<RetailerRecommendByTSOModel> list = retailerRecommendByTSODAO.GetPendingList(MarketCode, DistributorCode, TerritoryCode, RouteCode);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult CancelList(string MarketCode, string DistributorCode, string TerritoryCode, string RouteCode)
        {
            List<RetailerRecommendByTSOModel> list = retailerRecommendByTSODAO.GetCancelList(MarketCode, DistributorCode, TerritoryCode, RouteCode);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult RecommendList(string MarketCode, string DistributorCode, string TerritoryCode, string RouteCode)
        {
            List<RetailerRecommendByTSOModel> list = retailerRecommendByTSODAO.GetRecommendList(MarketCode, DistributorCode, TerritoryCode, RouteCode);
            return Json(list, JsonRequestBehavior.AllowGet);
        }


        public ActionResult OperationsMode(RetailerRecommendByTSOModel master)
        {
            try
            {
                if (retailerRecommendByTSODAO.Save(master))
                {
                    return Json(new { maxID = retailerRecommendByTSODAO.maxID, status = "Savesuccess" });
                }
                else
                    return View("frmRetailerRecommendByTSO");
            }
            catch (Exception e)
            {
                return Json(new { status = "! Error : Error Code:" + e.Message.Substring(0, 9) });//Other Wise Error Found

            }
            return View("frmRetailerRecommendByTSO");
        }

        [HttpPost]
        public ActionResult frmRetailerRecommendByTSO(RetailerRecommendByTSOModel model)
        {
            Export export = new Export();
            ReportDocument rd = new ReportDocument();
            DataTable dt = new DataTable();
            string ReportPath = Server.MapPath("~/Reports");
            string day = DateTime.Now.Day.ToString().Length == 1 ? "0" + DateTime.Now.Day.ToString() : DateTime.Now.Day.ToString();
            string month = DateTime.Now.Month.ToString().Length == 1 ? "0" + DateTime.Now.Month.ToString() : DateTime.Now.Month.ToString();
            string rptName = day + month + DateTime.Now.Year.ToString() + "_" + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString();


            rptName = "Retailer_Recommend_By_TSO" + rptName;
            dt = retailerRecommendByTSODAO.AllRetailerExcel(model);

         

            export.CompanyName = reportDataHeader.ComName;
            export.ReportName = "Retailer Recommend By TSO";
            //export.FromDate = model.FromDate;
            //export.ToDate = model.ToDate;
            export.ExportToExcel(dt, rptName);
            return View();
        }
        

	}
}