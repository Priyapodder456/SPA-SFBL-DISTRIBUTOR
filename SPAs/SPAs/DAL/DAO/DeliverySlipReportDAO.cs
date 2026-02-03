using SPAs.DAL.Gateway;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OracleClient;
using System.Linq;
using System.Web;

namespace SPAs.DAL.DAO
{
    public class DeliverySlipReportDAO
    {

        IDGenerated idGenerated = new IDGenerated();
        DBConnection dbCon = new DBConnection();
        DBHelper dbHelper = new DBHelper();

        public List<DeliverySlipReportModel> GetEmployee()
        {
            string distributorCode = "1407";
            string Qry = "";
           Qry ="select  distinct al.RETAILER_CODE,R.RETAILER_NAME from(Select dr.RETAILER_CODE  from ROUTE_RETAILER_MST mr,ROUTE_RETAILER_DTL dr where mr.ROUTE_RETAILER_MST_SLNO =dr.ROUTE_RETAILER_MST_SLNO and mr.ROUTE_CODE in (Select dk.ROUTE_CODE from MKT_ROUTE_MST mk,MKT_ROUTE_DTL dk where mk.MKT_ROUTE_MST_SLNO=dk.MKT_ROUTE_MST_SLNO and mk.MARKET_CODE in (select d.MARKET_CODE from CUSTOMER_MKT_MST m ,CUSTOMER_MKT_DTL d where m.CUST_MKT_MST_SLNO=d.CUST_MKT_MST_SLNO and m.CUSTOMER_CODE='"+ distributorCode +"'))) al, Retailer_Info r where al.RETAILER_CODE=r.RETAILER_CODE and  al.RETAILER_CODE in (select RETAILER_CODE from V_Retailer_Invoice )Order By R.RETAILER_NAME";
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<DeliverySlipReportModel> item;
            item = (from DataRow row in dt.Rows
                    select new DeliverySlipReportModel
                    {
                        RetailerCode = row["RETAILER_CODE"].ToString(),
                        RetailerName = row["RETAILER_NAME"].ToString()

                    }).ToList();

            return item;
        }



        public List<DeliverySlipReportModel> GetInviceNo(string retailerCode)
        {
            string Qry = "";
            //Qry = "select al.RETAILER_CODE,R.RETAILER_NAME from(Select dr.RETAILER_CODE  from ROUTE_RETAILER_MST mr,ROUTE_RETAILER_DTL dr where mr.ROUTE_RETAILER_MST_SLNO =dr.ROUTE_RETAILER_MST_SLNO and mr.ROUTE_CODE in (Select dk.ROUTE_CODE from MKT_ROUTE_MST mk,MKT_ROUTE_DTL dk where mk.MKT_ROUTE_MST_SLNO=dk.MKT_ROUTE_MST_SLNO and mk.MARKET_CODE=(select d.MARKET_CODE from CUSTOMER_MKT_MST m ,CUSTOMER_MKT_DTL d where m.CUST_MKT_MST_SLNO=d.CUST_MKT_MST_SLNO and m.CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'))) al, Retailer_Info r where al.RETAILER_CODE=r.RETAILER_CODE Order By R.RETAILER_NAME ";
            Qry = "Select INVOICE_NO From V_RETAILER_INVOICE ";
            //Qry = "SELECT BANK_INFO.BANK_NAME, BANK_INFO.BANK_CODE, BRANCH_INFO.BANK_CODE,BRANCH_INFO.BRANCH_CODE,BRANCH_INFO.BRANCH_NAME,BRANCH_INFO.ADDRESS,BRANCH_INFO.STATUS FROM BANK_INFO, BRANCH_INFO WHERE BANK_INFO.BANK_CODE = BRANCH_INFO.BANK_CODE ORDER BY BRANCH_INFO.BRANCH_CODE  ";
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<DeliverySlipReportModel> item;
            item = (from DataRow row in dt.Rows
                    select new DeliverySlipReportModel
                    {
                        FromInvoiceNo = row["INVOICE_NO"].ToString(),
                        ToInvoiceNo = row["INVOICE_NO"].ToString()
                        
                    }).ToList();

            return item;
        }

        public List<DeliverySlipReportModel> GetRetaileWiseInvoice(string retailerCode)
        {
            string Qry = "";
            Qry = "Select INVOICE_NO From V_RETAILER_INVOICE Where RETAILER_CODE = '" + retailerCode + "'";
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<DeliverySlipReportModel> item;
            item = (from DataRow row in dt.Rows
                    select new DeliverySlipReportModel
                    {
                        FromInvoiceNo = row["INVOICE_NO"].ToString(),
                        ToInvoiceNo = row["INVOICE_NO"].ToString()
                    }).ToList();
            return item;
        }
    }
}