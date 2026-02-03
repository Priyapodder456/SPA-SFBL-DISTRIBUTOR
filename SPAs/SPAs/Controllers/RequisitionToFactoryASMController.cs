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
    public class RequisitionToFactoryASMController : Controller
    {
        ReportDataHeader reportDataHeader = new ReportDataHeader();
        RequisitionToFactoryModel model = new RequisitionToFactoryModel();
        RequisitionToFactoryDAO requisitionToFactoryDAO = new RequisitionToFactoryDAO();
        IDGenerated IDGenerated = new IDGenerated();
        Export export = new Export();
        public ActionResult frmRequisitionToFactoryASM()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.formTiltle = "Requisition To Factory";
                return View(model);
            }

            return RedirectToAction("Index", "LoginRegistration");
        }
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListData(string ItemName, string Destination)
        {
            List<RequisitionToFactoryDTL> list = requisitionToFactoryDAO.GetDataList(ItemName, Destination);
            return Json(list, JsonRequestBehavior.AllowGet);
        }


        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ProductListWithStock(string DistributorCode, string Destination)
        {
            List<RequisitionToFactoryDTL> list = requisitionToFactoryDAO.ProductListWithStock(DistributorCode, Destination);
            return Json(list, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public ActionResult WaitingRequisitionList(RequisitionToFactoryModel model)
        {
            var listData = requisitionToFactoryDAO.GetAsmWaitingRequisitionList(model);
            var data = Json(listData, JsonRequestBehavior.AllowGet);
            data.MaxJsonLength = int.MaxValue;
            return data;  
        }
        [HttpPost]
        public ActionResult ApproveRequisitionList(RequisitionToFactoryModel model)
        {
            var listData = requisitionToFactoryDAO.GetAsmApproveRequisitionList(model);
            var data = Json(listData, JsonRequestBehavior.AllowGet);
            data.MaxJsonLength = int.MaxValue;
            return data;
        }
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult GetProductList(string RequisitionNo, string Destination)
        {
            List<RequisitionToFactoryDTL> list;
            if (!string.IsNullOrEmpty(RequisitionNo))
            {
                list = requisitionToFactoryDAO.GetDataListWithoutAlreadyRequistion(RequisitionNo, Destination);
            }
            else
            {
                list = requisitionToFactoryDAO.GetDataList(Destination);

            }
            return Json(list, JsonRequestBehavior.AllowGet);
        }
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult RequisitionListDetails(string RequisitionNo)
        {
            List<RequisitionToFactoryModel> list = requisitionToFactoryDAO.GetAsmRequisitionMasterList(RequisitionNo);
            model = requisitionToFactoryDAO.GetRequisitionObject(list);

            model.dtDetailsList = requisitionToFactoryDAO.GetAsmRequisitionListDetails(RequisitionNo);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult DeletedGridData(string DetailCode)
        {
            try
            {
                if (requisitionToFactoryDAO.DetailsDeleteData(DetailCode))
                {
                    return Json(new { status = "Deletesuccess" });
                }
                else return View("frmRequisitionToFactory");
            }
            catch (Exception e)
            {
                if (e.Message.Substring(0, 9) == "ORA-00001")
                    return Json(new { status = "Error:ORA-00001,Data already exists!" });//Unique Identifier.
                else if (e.Message.Substring(0, 9) == "ORA-02292")
                    return Json(new { status = "Error:ORA-02292,Data already exists!" });//Child Record Found.
                else if (e.Message.Substring(0, 9) == "ORA-12899")
                    return Json(new { status = "Error:ORA-12899,Data Value Too Large!" });//Value Too Large.
                else
                    return Json(new { status = "! Error : Error Code:" + e.Message.Substring(0, 9) });//Other Wise Error Found

            }

            return View("frmRequisitionToFactory");
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult CmbListData()
        {
            var allData = requisitionToFactoryDAO.GetCmbDataList();
            return Json(allData, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult CustomerCommissionPctData()
        {
            var data = requisitionToFactoryDAO.GetCustomerCommissionPct();
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult GetCustomerOutstanding()
        {
            var data = requisitionToFactoryDAO.GetCustomerOutstanding();
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        public ActionResult OperationsMode(RequisitionToFactoryModel master)
        {
            try
            {
                if (requisitionToFactoryDAO.SaveASM(master))
                {
                    return Json(new { maxID = requisitionToFactoryDAO.maxID, ReqNo = requisitionToFactoryDAO.RequisitionNo, status = "Savesuccess" });
                }
                else
                    return View("frmRequisitionToFactory");
            }
            catch (Exception e)
            {
                return Json(new { status = "! Error : Error Code:" + e.Message.Substring(0, 9) });//Other Wise Error Found

            }
            return View("frmRequisitionToFactory");
        }

        [HttpPost]
        public ActionResult RV(RequisitionToFactoryReportModel model)
        {
            ReportDocument rd = new ReportDocument();
            DataTable dt = new DataTable();
            string ReportPath = Server.MapPath("~/Reports");

            string day = DateTime.Now.Day.ToString().Length == 1 ? "0" + DateTime.Now.Day.ToString() : DateTime.Now.Day.ToString();
            string month = DateTime.Now.Month.ToString().Length == 1 ? "0" + DateTime.Now.Month.ToString() : DateTime.Now.Month.ToString();
            string rptName = day + month + DateTime.Now.Year.ToString() + "_" + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString();

            model.Distributor = Session["CustomerCode"].ToString();

            rptName = "RequisitionToFactory" + rptName;
            dt = requisitionToFactoryDAO.RequisitionToFactoryAsmReport(model);
            ReportPath = ReportPath + "/rptRequisitionToFactory.rpt";
            rd.Load(ReportPath);
            rd.SetDataSource(dt);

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
                rd.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, rptName);

                rd.Close();
                rd.Dispose();
                return View();

            }
            else
                rd.Close();
            rd.Dispose();
            return RedirectToAction("MRV", "MRV");
        }


        [HttpPost]
        public ActionResult ExcelDistributorWise(RequisitionToFactoryReportModel model)
        {

            ReportDocument reportDocument = new ReportDocument();
            DataTable dt = requisitionToFactoryDAO.ExcelDistributorWise(model);

            if (dt.Rows.Count > 0)
            {
                string rptName = "Distributor_Wise_Requisition_to_factory";
         
                export.CompanyName = reportDataHeader.ComName;
                export.ReportName = "Distributor Wise Requisition To Factory";
                export.FromDate = model.RequisitionDate;
                export.ToDate = model.RequisitionDate;
                export.ExportToExcel(dt, rptName);
              
            }
            else
                reportDocument.Close();
            reportDocument.Dispose();
            return RedirectToAction("MRV", "MRV");
        }
        [HttpPost]
        public ActionResult ExcelAreaWise(RequisitionToFactoryReportModel model)
        {

            ReportDocument reportDocument = new ReportDocument();
            DataTable dt = requisitionToFactoryDAO.ExcelAreaWise(model);

            if (dt.Rows.Count > 0)
            {
                string rptName = "Area_Wise_Requisition_to_factory";
        
                export.CompanyName = reportDataHeader.ComName;
                export.ReportName = "Area Wise Requisition To Factory";
                export.FromDate = model.RequisitionDate;
                export.ToDate = model.RequisitionDate;
                export.ExportToExcel(dt, rptName);
                
            }
            else
                reportDocument.Close();
            reportDocument.Dispose();
            return RedirectToAction("MRV", "MRV");
        }

        [HttpPost]
        public ActionResult ExcelProductWise(RequisitionToFactoryReportModel model)
        {

            ReportDocument reportDocument = new ReportDocument();
            DataTable dt = requisitionToFactoryDAO.ExcelProductWise(model);

            if (dt.Rows.Count > 0)
            {
                string rptName = "Product_Wise_Requisition_to_factory";
           
                export.CompanyName = reportDataHeader.ComName;
                export.ReportName = "Product Wise Requisition To Factory";
                export.FromDate = model.RequisitionDate;
                export.ToDate = model.RequisitionDate;
                export.ExportToExcel(dt, rptName);
                
            }
            else
                reportDocument.Close();
            reportDocument.Dispose();
            return RedirectToAction("MRV", "MRV");
        }
	}
}