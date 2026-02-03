using SPAs.DAL.Common;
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
    public class MISReportDAO
    {
        DateFormate dateFormate = new DateFormate();
        DBHelper dbHelper = new DBHelper();
        DBConnection dbConnection = new DBConnection();
        public List<Distributor> GetDistributorList()
        {
            string Qry = "select CUSTOMER_CODE,CUSTOMER_NAME,CUSTOMER_ADDRESS from customer_info Where CUSTOMER_STATUS='A' Order by CUSTOMER_NAME ";

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<Distributor> item;
            item = (from DataRow row in dt.Rows
                    select new Distributor
                    {
                        DistributorCode = row["CUSTOMER_CODE"].ToString(),
                        DistributorName = row["CUSTOMER_NAME"].ToString()

                    }).ToList();

            return item;
        }

        public List<SR> GetDistributorWiseSR(string DistributorCode)
        {
            //VW_CUST_SR_RET_RELATION
            string Qry = "SELECT distinct EMPLOYEE_CODE,EMPLOYEE_NAME, MARKET_CODE,MARKET_NAME from VW_MAR_ROUTE_RET_SR Where CUSTOMER_CODE='" + DistributorCode + "' ORDER BY EMPLOYEE_NAME ";

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<SR> item;
            item = (from DataRow row in dt.Rows
                    select new SR
                    {
                        SRCode = row["EMPLOYEE_CODE"].ToString(),
                        SRName = row["EMPLOYEE_NAME"].ToString(),
                        MarketCode = row["MARKET_CODE"].ToString(),
                        MarketName = row["MARKET_NAME"].ToString()
                    }).ToList();

            return item;
        }



        public DataTable SalesRegister(MISReportModel model)
        {
            string day = DateTime.Now.Day.ToString().Length == 1 ? "0" + DateTime.Now.Day.ToString() : DateTime.Now.Day.ToString();
            string month = DateTime.Now.Month.ToString().Length == 1 ? "0" + DateTime.Now.Month.ToString() : DateTime.Now.Month.ToString();
            string dDate = day + "/" + month + "/" + DateTime.Now.Year.ToString();

            DataTable dt = new DataTable();
            string query = "SELECT * FROM VR_DAILY_SALES_REGISTER Where CUSTOMER_CODE='" + model.DistributorCode + "'";
            if (model.chkDateBetween == "chkTrue")
            {
                string FromDate = dateFormate.StringDateDdMonYYYY(model.FromDate);
                string ToDate = dateFormate.StringDateDdMonYYYY(model.ToDate);
                query = query + " And To_Date(INVOICE_DATE,'dd-mon-rrrr')  Between '" + FromDate + "' AND '" + ToDate + "' ";
            }
            if (model.chkSRCode == "chkTrue")
            {
                query = query + " And EMPLOYEE_CODE= '" + model.SRCode + "' ";
            }
            //if (model.chkDateBetween =="chkTrue")
            //{
            //    query = query + " And f_INVOICE_DATE='" + dDate + "'  ";
            //}
            query = query + " order by INVOICE_NO";

            dt = dbHelper.GetDataTable(query);
            return dt;
        }

        public DataTable GetDistributorSalesData(MISReportModel model)
        {
            DataTable dt = new DataTable();
            OracleConnection oracleConnection = new OracleConnection(dbConnection.StringRead());

            if (model.chkDateBetween == "chkTrue")
            {
                string FromDate = dateFormate.StringDateDdMonYYYY(model.FromDate);
                string ToDate = dateFormate.StringDateDdMonYYYY(model.ToDate);

                OracleCommand oracleCommand = new OracleCommand();
                oracleCommand.Connection = oracleConnection;
                oracleCommand.CommandText = "PRC_CUST_SR_SALES_SUMMARY";
                oracleCommand.CommandType = CommandType.StoredProcedure;
                oracleCommand.Parameters.Add("P_FROM_DATE", OracleType.DateTime).Value = FromDate;
                oracleCommand.Parameters.Add("P_TO_DATE", OracleType.DateTime).Value = ToDate;
                oracleCommand.Parameters.Add("P_CUSTOMER_CODE", OracleType.VarChar).Value = model.DistributorCode;
                if (model.SRCode == null)
                {
                    oracleCommand.Parameters.Add("P_EMPLOYEE_CODE", OracleType.VarChar).Value = "ALL";
                }
                else
                {
                    oracleCommand.Parameters.Add("P_EMPLOYEE_CODE", OracleType.VarChar).Value = model.SRCode;
                }
                oracleConnection.Open();

                if (oracleCommand.ExecuteNonQuery() > 0)
                {
                    string query = "SELECT * FROM CUST_SALES_SUMMARY WHERE CUSTOMER_CODE='" + model.DistributorCode + "' order by PRODUCT_CODE";
                    dt = dbHelper.GetDataTable(query);
                }
            }
            oracleConnection.Close();
            return dt;
        }
    }
}