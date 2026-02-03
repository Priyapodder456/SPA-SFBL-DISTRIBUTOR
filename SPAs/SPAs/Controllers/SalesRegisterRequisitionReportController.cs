using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using SPAs.DAL.Common;
using SPAs.DAL.DAO;
using SPAs.DAL.Gateway;
using SPAs.Models;
using CompulsoryLimb.Thread;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Text;

namespace SPAs.Controllers
{
    public class SalesRegisterRequisitionReportController : Controller
    {
        ReportDataHeader reportDataHeader = new ReportDataHeader();

        InvoiceReportProviderModel model = new InvoiceReportProviderModel();
        SalesRegisterRequisitionDAO salesRegister = new SalesRegisterRequisitionDAO();
        Export export = new Export();
        // GET: /DistributorMISReport/
        public ActionResult frmSalesRegisterRequisitionReport()
        {
            if (Session["UserId"] != null)
            {                
                return View();
            }
            return RedirectToAction("Index", "LoginRegistration");     
        }
        public void ExportToCSV(DataTable dt)
        {
            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment;filename=GridViewExport.csv");
            Response.Charset = "";
            Response.ContentType = "application/text";


            StringBuilder sb = new StringBuilder();
            for (int k = 0; k < dt.Columns.Count; k++)
            {
                //add separator
                sb.Append(dt.Columns[k].ColumnName + ',');
            }
            //append new line
            sb.Append("\r\n");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                for (int k = 0; k < dt.Columns.Count; k++)
                {
                    //add separator
                    sb.Append(dt.Rows[i][k].ToString().Replace(",", ";") + ',');
                }
                //append new line
                sb.Append("\r\n");
            }
            Response.Output.Write(sb.ToString());
            Response.Flush();
            Response.End();
        }


        [HttpPost]
        public ActionResult RV(SalesRegisterReportModel model)
        {
           
            ReportDocument rd = new ReportDocument();
            DataTable dt = new DataTable();
            string ReportPath = Server.MapPath("~/Reports");

            string day = DateTime.Now.Day.ToString().Length == 1 ? "0" + DateTime.Now.Day.ToString() : DateTime.Now.Day.ToString();
            string month = DateTime.Now.Month.ToString().Length == 1 ? "0" + DateTime.Now.Month.ToString() : DateTime.Now.Month.ToString();
            string rptName = day + month + DateTime.Now.Year.ToString() + "_" + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString();

            model.Distributor = Session["CustomerCode"].ToString();
            if (model.ReportName == "SalesRegister")
            {
                rptName = "SalesRegister" + rptName;
                 dt = salesRegister.SalesRegister(model);
                ReportPath = ReportPath + "/rptDateWiseSalesRegister.rpt";
                rd.Load(ReportPath);
                rd.SetDataSource(dt);
            }

            if (model.ReportName == "StockRegister")
            {
                rptName = "StockRegister" + rptName;
                dt = salesRegister.GetStockRegisterData(model);
                ReportPath = ReportPath + "/rptDateWiseStockRegister.rpt";         
                rd.Load(ReportPath);
                rd.SetDataSource(dt);
            }
            if (model.ReportName == "StockRegisterReplacement")
            {
                rptName = "StockRegisterReplacement" + rptName;
                dt = salesRegister.GetStockRegisterReplacementData(model);
                ReportPath = ReportPath + "/rptDateWiseStockRegisterReplacement.rpt";         
                rd.Load(ReportPath);
                rd.SetDataSource(dt);
            }

            if (model.ReportName == "StockRegisterwithTarget")
            {
                rptName = "Stock_Register_with_Target" + rptName;
                dt = salesRegister.GetStockRegisterwithTargetData(model);
                export.CompanyName = reportDataHeader.ComName;
                export.ReportName = "Stock Register with Target";
                export.FromDate = model.FromDate;
                export.ToDate = model.ToDate;
                export.ExportToExcel(dt, rptName);
                return View();
            }

            if (model.ReportName == "ReplacementStockRegister")
            {

                rptName = "Replacement_Stock_Register" + rptName;
                dt = salesRegister.GetReplacementStockRegisterData(model);
                export.CompanyName = reportDataHeader.ComName;
                export.ReportName = "Replacement Stock Register";
                export.FromDate = model.FromDate;
                export.ToDate = model.ToDate;
                export.ExportToExcel(dt, rptName);
                return View();
            }

            if (model.ReportName == "RequisitionReceived")
            {
                rptName = "RequisitionReceived" + rptName;
                 dt = salesRegister.GetRequisitionReceivedData(model);
                ReportPath = ReportPath + "/rptDateWiseRequisitionReceived.rpt";
                rd.Load(ReportPath);
                rd.SetDataSource(dt);
            }

            if (model.ReportName == "StockWithPipeline")
            {
                rptName = "StockWithPipeline" + rptName;
                dt = salesRegister.GetStockWithPipelineData(model);
                ReportPath = ReportPath + "/rptDateWiseStockWithPipeline.rpt";
                rd.Load(ReportPath);
                rd.SetDataSource(dt);
            }

            if (model.ReportName == "ProductList")
            {
                rptName = "ProductList" + rptName;
                dt = salesRegister.GetProductListData(model);
      
                ReportPath = ReportPath + "/rptProductPriceList.rpt";
                rd.Load(ReportPath);
                rd.SetDataSource(dt);
            }
            if (model.ReportName == "DateWiseProductBonusList")
            {
                string subReport = ReportPath;
                rptName = " DateWiseProductBonus" + rptName;
                dt = salesRegister.GetDateWiseProductBonus(model);
                DataTable dt2 = salesRegister.GetDateWiseProductBonusDis(model);
                ReportPath = ReportPath + "/rptDateWiseProductBonusList.rpt";             
                rd.Load(ReportPath);
                rd.SetDataSource(dt);
                rd.OpenSubreport("rptDateWiseProductBonusDis.rpt").SetDataSource(dt2);  
            }

            if (model.ReportName == "DistributorSales")
            {
                rptName = "DistributorSales" + rptName;
                dt = salesRegister.GetDistributorSalesData(model);
                ReportPath = ReportPath + "/rptDistributorWiseSalesSummaryIMS.rpt";            
                rd.Load(ReportPath);
                rd.SetDataSource(dt);
            }

            if(model.ReportName == "DistributorSales2")
            {
                rptName = "DistributorSales" + rptName;
                 dt = salesRegister.GetDistributorSalesData2(model);
        
                ReportPath = ReportPath + "/rptDistributorWiseSalesSummaryIMS2.rpt";
                rd.Load(ReportPath);
                rd.SetDataSource(dt);
            }

            if (model.ReportName == "TradeOfferParticipation")
            {
                rptName = "TradeOfferParticipation" + rptName;
                dt = salesRegister.GetRetailerTraderOffer(model);
                ReportPath = ReportPath + "/rptTradeOfferParticipation.rpt";
                rd.Load(ReportPath);
                rd.SetDataSource(dt);
            }
            if (model.ReportName == "SRWiseRoutePlan")
            {
                rptName = "SRWiseRoutePlan" + rptName;
                dt = salesRegister.GetSRWiseRoutePlan(model);
                ReportPath = ReportPath + "/rptSRWiseRoutePlan.rpt";
                rd.Load(ReportPath);
                rd.SetDataSource(dt);
            }
            if (model.ReportName == "RouteRetailerList")
            {
                rptName = "RouteRetailerList" + rptName;
                dt = salesRegister.GetRouteRetailerList(model);
                ReportPath = ReportPath + "/rptRouteRetailerList.rpt";
                rd.Load(ReportPath);
                rd.SetDataSource(dt);
            }
            if (model.ReportName == "DSMStoTSOProductBonus")
            {
                rptName = "Retailer_Wise_Bonus_Slab_Adjustment" + rptName;
                dt = salesRegister.DSMStoTSOProductBonusSlabAdjustmentReport(model);
                export.CompanyName = reportDataHeader.ComName;
                export.ReportName = "Retailer Wise Bonus Slab Adjustment";
                export.FromDate = model.FromDate;
                export.ToDate = model.ToDate;
                export.ExportToExcel(dt, rptName);
                return View();
            }
            if (model.ReportName == "DistributorProductBonusClaimReport")
            {
                rptName = "Distributor_Wise_Bonus_Slab_Adjustment" + rptName;
                dt = salesRegister.DistributorProductBonusClaimReport(model);
                export.CompanyName = reportDataHeader.ComName;
                export.ReportName = "Distributor Wise Bonus Slab Adjustment";
                export.FromDate = model.FromDate;
                export.ToDate = model.ToDate;
                export.ExportToExcel(dt, rptName);
                return View();
            }
            if (model.ReportName == "CategoryBrandWiseProductBonusSlabAdjustment")
            {
                rptName = "Category_Brand_Wise_Bonus_Slab_Adjustment" + rptName;
                dt = salesRegister.CategoryBrandWiseProductBonusSlabAdjustment(model);
                export.CompanyName = reportDataHeader.ComName;
                export.ReportName = "Category and Brand Wise Bonus Slab Adjustment";
                export.FromDate = model.FromDate;
                export.ToDate = model.ToDate;
                export.ExportToExcel(dt, rptName);
                return View();
            }

            if ((model.ReportType == "PDF") || (model.ReportType == "EXCEL"))
            {
                TextObject vCompanyName;
                vCompanyName = (TextObject)rd.ReportDefinition.ReportObjects["txtComName"];
                vCompanyName.Text = reportDataHeader.ComName;

                TextObject vAddress;
                vAddress = (TextObject)rd.ReportDefinition.ReportObjects["txtComAddress"];
                vAddress.Text = reportDataHeader.ComAddress;

                TextObject vDevBy;
                vDevBy = (TextObject)rd.ReportDefinition.ReportObjects["txtDevBy"];
                vDevBy.Text = reportDataHeader.DevCompany;
            }


            if (model.ReportName == "StockRegister")
            {
                TextObject vFromDate;
                vFromDate = (TextObject)rd.ReportDefinition.ReportObjects["txtDateBetween"];
                vFromDate.Text = "Date Between:" + model.FromDate + " To " + model.ToDate;
               

                TextObject vDistributorName;
                vDistributorName = (TextObject)rd.ReportDefinition.ReportObjects["txtDistributorName"];
                vDistributorName.Text =  Session["DistributorName"].ToString();
            }
            if (model.ReportName == "StockRegisterReplacement")
            {
                TextObject vFromDate;
                vFromDate = (TextObject)rd.ReportDefinition.ReportObjects["txtDateBetween"];
                vFromDate.Text = "Date Between:" + model.FromDate + " To " + model.ToDate;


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
            if (model.ReportName == "DateWiseProductBonusList")
            {
                TextObject vDateBetween;
                vDateBetween = (TextObject)rd.ReportDefinition.ReportObjects["txtDateBetween"];
                vDateBetween.Text = "Date Between:"+model.FromDate + " To " + model.ToDate;
            }
            if (model.ReportName == "TradeOfferParticipation")
            {
                TextObject vDistributorName;
                vDistributorName = (TextObject)rd.ReportDefinition.ReportObjects["txtDistributorName"];
                vDistributorName.Text = "Distributor:" + Session["DistributorCode"].ToString() + "," + Session["DistributorName"].ToString();

                TextObject vRouteDate;
                vRouteDate = (TextObject)rd.ReportDefinition.ReportObjects["txtRouteDate"];
                if (model.chkRouteDate == "chkTrue")
                {
                    vRouteDate.Text = model.RouteDate;
                }

                TextObject vRoute;
                vRoute = (TextObject)rd.ReportDefinition.ReportObjects["txtRoute"];
                vRoute.Text = model.RouteName;               
            }

            if (model.ReportName == "DistributorSales")
            {
                TextObject vFromDate;
                vFromDate = (TextObject)rd.ReportDefinition.ReportObjects["txtDateBetween"];
                vFromDate.Text = "Date Between: " + model.FromDate + " To " + model.ToDate;              

                TextObject vDistributorName;
                vDistributorName = (TextObject)rd.ReportDefinition.ReportObjects["txtDistributorName"];
                vDistributorName.Text = "Distributor: " + Session["DistributorCode"].ToString() + " , " + Session["DistributorName"].ToString();


                TextObject vTotalAdjustment;
                vTotalAdjustment = (TextObject)rd.ReportDefinition.ReportObjects["txtTotalAdjustment"];
                vTotalAdjustment.Text ="[Distributor Wise Sales: Net IMS Value + Ret Bonus Disc - Total Slab Adjustment]  Total Slab Adjustment: "+ Session["TotalAdjustment"].ToString();
            }
            if (model.ReportName == "DistributorSales2")
            {
                TextObject vFromDate;
                vFromDate = (TextObject)rd.ReportDefinition.ReportObjects["txtDateBetween"];
                vFromDate.Text = "Date Between: " + model.FromDate + " To " + model.ToDate;

                TextObject vDistributorName;
                vDistributorName = (TextObject)rd.ReportDefinition.ReportObjects["txtDistributorName"];
                vDistributorName.Text = "Distributor: " + Session["DistributorCode"].ToString() + " , " + Session["DistributorName"].ToString();

                TextObject vTotalAdjustment;
                vTotalAdjustment = (TextObject)rd.ReportDefinition.ReportObjects["txtTotalAdjustment"];
                vTotalAdjustment.Text = "[Distributor Wise Sales: Net IMS Value - Total Slab Adjustment]  Total Slab Adjustment: " + Session["TotalAdjustment"].ToString();
            }
            if (model.ReportName == "DSMStoTSOProductBonusSlab")
            {
                rptName = "Retailer_Wise_Bonus_Slab_Adjustment" + rptName;
                dt = salesRegister.DSMStoTSOProductBonusSlabAdjustmentReportSlab(model);
                export.CompanyName = reportDataHeader.ComName;
                export.ReportName = "Retailer Wise Bonus Slab Adjustment";
                export.FromDate = model.FromDate;
                export.ToDate = model.ToDate;
                export.ExportToExcel(dt, rptName);
                return View();
            }
            if (model.ReportName == "DistributorProductBonusClaimReportSlab")
            {
                rptName = "Distributor_Wise_Bonus_Slab_Adjustment" + rptName;
                dt = salesRegister.DistributorProductBonusClaimReportSlab(model);
                export.CompanyName = reportDataHeader.ComName;
                export.ReportName = "Distributor Wise Bonus Slab Adjustment";
                export.FromDate = model.FromDate;
                export.ToDate = model.ToDate;
                export.ExportToExcel(dt, rptName);
                return View();
            }
            if (dt.Rows.Count > 0)
            {
                if (model.ReportType == "PDF")
                    rd.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, rptName);
                else if (model.ReportType == "EXCEL")
                    rd.ExportToHttpResponse(ExportFormatType.ExcelRecord, System.Web.HttpContext.Current.Response, true, rptName);
                else
                    export.ExportToExcel(dt);
                    //export.ExportToExcelMethod2(dt);
                    //ExportToCSV(dt);             


                rd.Close();
                rd.Dispose();
                return View();

            }
            else 
            rd.Close();
            rd.Dispose();
            return RedirectToAction("MRV", "MRV");  
           
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult GetRouteList()
        {
            List<RouteRetailerMappingModel> list = salesRegister.GetRoutes2();
            return Json(list, JsonRequestBehavior.AllowGet);
        }

       
	}
}