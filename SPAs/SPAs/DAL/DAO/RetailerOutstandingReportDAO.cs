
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
    public class RetailerOutstandingReportDAO
    {
        DBConnection dbCon = new DBConnection();
        DBHelper dbHelper = new DBHelper();
        public List<RetailerInfoModel> GetRetailer(string retailerId)
        {
            string Qry = "select RETAILER_CODE,RETAILER_NAME||' | '||RETAILER_CODE RETAILER_NAME  from VW_CUST_SR_RET_RELATION " +
                       " Where CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "' order by RETAILER_NAME";

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<RetailerInfoModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new RetailerInfoModel
                    {
                        RETAILER_CODE = row["RETAILER_CODE"].ToString(),
                        RETAILER_NAME = row["RETAILER_NAME"].ToString()

                    }).ToList();
            return item; 
        }

        public DataTable GetOutstandingData(RetailerOutstandingReportModel model)
        {
            String Qry = "Select * from VR_RETAILER_OUTSTANDING";
            if (model.checkRetailer == 1 && model.Date == 2)
            {
                Qry += " WHERE RETAILER_CODE='" + model.RetailerCode + "' AND COLL_DATE BETWEEN'" + model.FromDate + "' AND '" + model.ToDate + "'";
            }
            else if (model.checkRetailer == 1)
            {
                Qry += " WHERE RETAILER_CODE='" + model.RetailerCode + "'";
            }
            else if (model.Date == 2)
            {
                Qry += " WHERE COLL_DATE BETWEEN'" + model.FromDate + "' AND '" + model.ToDate + "'";
            }
            else
            {
                Qry = Qry;
            }
            DataTable dt = dbHelper.GetDataTable(Qry);
            return dt;
        }

        public DataTable GetCollectionRegister()
        {
            string Qry = "SELECT * FROM VR_COLLECTIONREGISTER";
            DataTable dt = dbHelper.GetDataTable(Qry);
            return dt;
        }
    }
}

public class RetailerOutstandingReportModel
{
    public string RetailerCode { get; set; }
    public string ReportType { get; set; }
    public Int64 Date { get; set; }
    public string FromDate { get; set; }
    public string ToDate { get; set; }
    public Int64 checkRetailer { get; set; }
    public string ReportGroup { get; set; }
}