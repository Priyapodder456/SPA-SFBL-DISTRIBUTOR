using CompulsoryLimb.Thread;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using SPAs.DAL.Common;
using SPAs.DAL.DAO;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SPAs.Controllers
{
    public class DSMSalesOrderReportController : Controller
    {
        ReportDataHeader reportDataHeader = new ReportDataHeader();

        InvoiceReportProviderModel model = new InvoiceReportProviderModel();
        DSMReportDAO dSMReportDAO = new DSMReportDAO();
        Export export = new Export();
        string CntDate = DateTime.Now.ToString("dd/MM/yyyy", CultureInfo.CurrentCulture);

        string CntDateLeftOne = DateTime.Now.AddDays(-1).ToString("dd/MM/yyyy", CultureInfo.CurrentCulture);
        public ActionResult frmDSMSalesOrderReport()
        {
            if (Session["UserId"] != null)
            {
            
                return View();
            }
            return RedirectToAction("Index", "LoginRegistration");     
        }


        [HttpPost]
        public JsonResult GetDivisionList(string UserCode)
        {
            List<DSMModel> allZone = dSMReportDAO.GetDivisionList(UserCode);
            return Json(allZone, JsonRequestBehavior.AllowGet);
        }

       
           [HttpPost]
         public JsonResult GetRegionList(string DSMCode)
        {
            List<DSMModel> allRegion = dSMReportDAO.GetRegionList(DSMCode);
            return Json(allRegion, JsonRequestBehavior.AllowGet);
        }

           [HttpPost]
           public JsonResult GetAreaList(string DSMCode)
           {
               List<DSMModel> allArea = dSMReportDAO.GetAreaList(DSMCode);
               return Json(allArea, JsonRequestBehavior.AllowGet);
           }

       [HttpPost]
        public JsonResult GetTerritoryList(string ASMCode)
        {
            List<DSMModel> allTerritory = dSMReportDAO.GetTerritoryList(ASMCode);
            return Json(allTerritory, JsonRequestBehavior.AllowGet);
        } 
        [HttpPost]
        public JsonResult GetCategoryList()
        {
            List<DSMModel> allTerritory = dSMReportDAO.GetCategoryList();
            return Json(allTerritory, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult RV(DSMModel model)
        {
            ReportDocument rd = new ReportDocument();
            DataTable dt = new DataTable();
            string ReportPath = Server.MapPath("~/Reports");
            string day = DateTime.Now.Day.ToString().Length == 1 ? "0" + DateTime.Now.Day.ToString() : DateTime.Now.Day.ToString();
            string month = DateTime.Now.Month.ToString().Length == 1 ? "0" + DateTime.Now.Month.ToString() : DateTime.Now.Month.ToString();
            string rptName = day + month + DateTime.Now.Year.ToString() + "_" + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString();

            string FirstDayOfMonth = "01/" + month +"/"+ DateTime.Now.Year;
            model.FromDate = (model.FromDate == null || model.FromDate == "") ? FirstDayOfMonth : model.FromDate;
            model.ToDate = (model.ToDate == null || model.ToDate == "") ? CntDateLeftOne : model.ToDate;  


            if (model.rdbName == "DSMSalesOrder")
            {
                rptName = "SalesOrder" + rptName;
                dt = dSMReportDAO.DSMSalesOrderFN(model);
                ReportPath = ReportPath + "/rptDSMSalesOrder2.rpt";
                rd.Load(ReportPath);
                rd.SetDataSource(dt);
            }
            if (model.rdbName == "DSMSales")
            {
                rptName = "Sales" + rptName;
                dt = dSMReportDAO.DSM_TsoSalesAchieveFN(model);
               // dt = dSMReportDAO.DSMSales(model);
                ReportPath = ReportPath + "/rptDSMSales.rpt";
                rd.Load(ReportPath);
                rd.SetDataSource(dt);
            }
            if (model.rdbName == "DSMSalesLastMonth")
            {
                rptName = "Sales" + rptName;
                dt = dSMReportDAO.DSM_TsoSalesAchieveFNLastMonth(model);
                // dt = dSMReportDAO.DSMSales(model);
                ReportPath = ReportPath + "/rptDSMSales.rpt";
                rd.Load(ReportPath);
                rd.SetDataSource(dt);
            }
            if (model.rdbName == "DSMtoPartyIMS")
            {
                rptName = "PartyIMS" + rptName;
                dt = dSMReportDAO.FNDSMPartyIMS(model);
               // dt = dSMReportDAO.DSMPartyIMS(model);
                ReportPath = ReportPath + "/rptDSMPartyIMS_New.rpt";
                rd.Load(ReportPath);
                rd.SetDataSource(dt);
            }
            

            if (model.rdbName == "DSMTSOSalesRegister")
            {
                rptName = "SalesRegister" + rptName;
                dt = dSMReportDAO.FNDSMSalesRegister(model);
               // dt = dSMReportDAO.DSMSalesRegister(model);
                ReportPath = ReportPath + "/rptDSMTSOSalesRegister.rpt";
                rd.Load(ReportPath);
                rd.SetDataSource(dt);
            }
            if (model.rdbName == "DSMTSOStockRegister")
            {
                rptName = "StockRegister" + rptName;
                dt = dSMReportDAO.DSMStockRegister(model);
                ReportPath = ReportPath + "/rptDSMTSOStockRegister.rpt";
                rd.Load(ReportPath);
                rd.SetDataSource(dt);
            }

            if (model.rdbName == "DSMTSOStockRegisterwithTarget")
            {
                rptName = "Stock_Register_with_Target" + rptName;
                dt = dSMReportDAO.DSMStoTSOStockRegisterwithTarget(model);
                export.CompanyName = reportDataHeader.ComName;
                export.ReportName = "Stock Register with Target";
                export.FromDate = model.FromDate;
                export.ToDate = model.ToDate;
                export.ExportToExcel(dt, rptName);
                return View();
            }

            if (model.rdbName == "DSMTSOReplacementStockRegister")
            {
                rptName = "Replacement_Stock_Register" + rptName;
                dt = dSMReportDAO.DSMTSOReplacementStockRegister(model);
                export.CompanyName = reportDataHeader.ComName;
                export.ReportName = "Replacement Stock Register";
                export.FromDate = model.FromDate;
                export.ToDate = model.ToDate;
                export.ExportToExcel(dt, rptName);
                return View();
            }
            
            if (model.rdbName == "DSMStoTSOProductBonus")
            {
                rptName = "Retailer_Wise_Bonus_Slab_Adjustment" + rptName;
                dt = dSMReportDAO.DSMStoTSOProductBonusSlabAdjustmentReport(model);
                export.CompanyName = reportDataHeader.ComName;
                export.ReportName = "Retailer wise Bonus Slab Adjustment";
                export.FromDate = model.FromDate;
                export.ToDate = model.ToDate;
                export.ExportToExcel(dt, rptName);
                return View();
            }
            if (model.rdbName == "DistributorProductBonusClaimReport")
            {
                rptName = "Distributor_Wise_Bonus_Slab_Adjustment" + rptName;
                dt = dSMReportDAO.DistributorProductBonusClaimReport(model);
                export.CompanyName = reportDataHeader.ComName;
                export.ReportName = "Distributor Wise Bonus Slab Adjustment";
                export.FromDate = model.FromDate;
                export.ToDate = model.ToDate;
                export.ExportToExcel(dt, rptName);
                return View();
            }
            if (model.rdbName == "CategoryBrandWiseProductBonusSlabAdjustment")
            {
                rptName = "Category_Brand_Wise_Bonus_Slab_Adjustment" + rptName;
                dt = dSMReportDAO.CategoryBrandWiseProductBonusSlabAdjustment(model);
                export.CompanyName = reportDataHeader.ComName;
                export.ReportName = "Category and Brand Wise Bonus Slab Adjustment";
                export.FromDate = model.FromDate;
                export.ToDate = model.ToDate;
                export.ExportToExcel(dt, rptName);
                return View();
            } 
            if (model.rdbName == "CategoryWiseOrderSalesAnalysis")
            {
                rptName = "Category_Wise_Order_Sales_Analysis" + rptName;
                dt = dSMReportDAO.CategoryWiseOrderSalesAnalysis(model);
                export.CompanyName = reportDataHeader.ComName;
                export.ReportName = "Category Wise Order Sales Analysis";
                export.FromDate = model.FromDate;
                export.ToDate = model.ToDate;
                export.ExportToExcel(dt, rptName);
                return View();
            }
            if (model.rdbName == "DivisionAndProductWiseLifting")
            {
                rptName = "Division_And_Product_Wise_Lifting" + rptName;
                dt = dSMReportDAO.DivisionAndProductWiseLiftingFN(model);
                if (model.TypeCode == "A")
                {
                    ReportPath = ReportPath + "/rptAreaLifting.rpt";
                }
                else if (model.TypeCode == "T")
                {
                    ReportPath = ReportPath + "/rptTsoLifting.rpt";
                }
                else
                {
                    ReportPath = ReportPath + "/LiftingReport.rpt";
                }

                rd.Load(ReportPath);
                rd.SetDataSource(dt);

            }
            if (model.rdbName == "DivisionAndProductWiseLiftingValue")
            {
                rptName = "Division_And_Product_Wise_Lifting" + rptName;
                dt = dSMReportDAO.DivisionAndProductWiseLiftingValueFN(model);
                if (model.TypeCode == "A")
                {
                    ReportPath = ReportPath + "/rptAreaLiftingValue.rpt";
                }
                else if (model.TypeCode == "T")
                {
                    ReportPath = ReportPath + "/rptTsoLiftingValue.rpt";
                }
                else
                {
                    ReportPath = ReportPath + "/LiftingReportValue.rpt";
                }

                rd.Load(ReportPath);
                rd.SetDataSource(dt);

            }
            if (model.rdbName == "DivisionToCustomerAndProductWiseLifting")
            {
                rptName = "Division_And_Product_Wise_Lifting" + rptName;
                dt = dSMReportDAO.DivisionToCustomerAndProductWiseLiftingFN(model);
                ReportPath = ReportPath + "/rptDivisionToCustomerProductLifting.rpt";
                rd.Load(ReportPath);
                rd.SetDataSource(dt);
            }
            if (model.rdbName == "DivisionToCustomerAndProductWiseLiftingValue")
            {
                rptName = "Division_And_Product_Wise_Lifting_Value" + rptName;
                dt = dSMReportDAO.DivisionToCustomerAndProductWiseLiftingValueFN(model);
                ReportPath = ReportPath + "/rptDivisionToCustomerProductLiftingValue.rpt";
                rd.Load(ReportPath);
                rd.SetDataSource(dt);
            }

            //New
            if (model.rdbName == "DivisionToCustomerAndProductWiseLiftingTon")
            {
                rptName = "Division_And_Product_Wise_Lifting_Ton" + rptName;
                dt = dSMReportDAO.DivisionToCustomerAndProductWiseLiftingTonFN(model);
                ReportPath = ReportPath + "/rptDivisionToCustomerProductLiftingTon.rpt";
                rd.Load(ReportPath);
                rd.SetDataSource(dt);
            }
            if (model.rdbName == "DivisionAndProductWiseLiftingTon")
            {
                rptName = "Division_And_Product_Wise_Lifting" + rptName;
                dt = dSMReportDAO.DivisionAndProductWiseLiftingTonFN(model);
                if (model.TypeCode == "A")
                {
                    ReportPath = ReportPath + "/rptAreaLiftingTon.rpt";
                }
                else if (model.TypeCode == "T")
                {
                    ReportPath = ReportPath + "/rptTsoLiftingTon.rpt";
                }
                else
                {
                    ReportPath = ReportPath + "/LiftingReportTon.rpt";
                }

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

            TextObject vFromDate;
            vFromDate = (TextObject)rd.ReportDefinition.ReportObjects["txtFromDate"];
            vFromDate.Text = "Date: " + model.FromDate +" To "+ model.ToDate;



            if (dt.Rows.Count > 0)
            {
                if (model.ReportType == "PDF")
                    rd.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, rptName);
                else if (model.ReportType == "EXCEL")
                    rd.ExportToHttpResponse(ExportFormatType.ExcelRecord, System.Web.HttpContext.Current.Response, false, rptName);
                else if (model.ReportType == "Text")
                    rd.ExportToHttpResponse(ExportFormatType.Text, System.Web.HttpContext.Current.Response, false, rptName);
                else
                    export.ExportToExcel(dt);

              
                
                rd.Close();
                rd.Dispose();
                return View();
            }
            else
            {
                rd.Close();
                rd.Dispose();
                return RedirectToAction("MRV", "MRV");
            }
        }

	}
}