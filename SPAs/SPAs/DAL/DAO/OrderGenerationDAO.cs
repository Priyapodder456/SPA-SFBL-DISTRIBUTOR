using SPAs.DAL.Gateway;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OracleClient;
using System.Globalization;
using System.Linq;
using System.Web;

namespace SPAs.DAL.DAO
{
    public class OrderGenerationDAO
    {
        IDGenerated idGenerated = new IDGenerated();
        DBHelper dbHelper = new DBHelper();
        DBConnection dbConnection = new DBConnection();
        public string maxID { get; set; }
        public  bool Save(OrderGenerationModel master)
        {
            string orderStr = "";
            bool isTrue = false;
            string Qry = "";
            string CntDateTime = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss", CultureInfo.CurrentCulture);
  
            string CntDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.CurrentCulture);

            string day=master.OrderDate.Substring(0,2);
          
            if ((master.SLNO == "") || (master.SLNO == null))
            { 
                //For Insert  
                master.SLNO = idGenerated.getMAXID("ORDER_NO", "ESO_ORDER_SERVER", "fm0000000000");
                maxID = master.SLNO;
                string InvType = master.TypeCode == "INV001" ? "N" : "R";
                    if (master.detailsList != null)
                    {
                        foreach (OrderGenerationDetails qtyModel in master.detailsList)
                        {
                            orderStr = orderStr +  qtyModel.ProductCode + "," + qtyModel.OrderQty+";";                           
                        }
                    }
                    string finalStr = "1 " + master.RetailerCode + "," + day + "," + "0,null,null," + CntDate + ",0|" + orderStr;

                   // Qry = "Insert Into ESO_ORDER_SERVER(ORDER_NO,EMP_ID,REG_SLNO,SAVE_DATETIME,ORDER_STRING,ORDER_STATUS,ORDER_TYPE,MARKET_CODE, ROUTE_CODE) Values('" + master.SLNO + "','" + master.EmployeeCode + "','1002',TO_Date('" + CntDateTime + "','dd/mm/yyyy HH24:MI:SS'),'" + finalStr + "','P','" + InvType + "','" + master.MarketCode + "','" + master.RouteCode + "')";

                    Qry = "Insert Into ESO_ORDER_SERVER(ORDER_NO,EMP_ID,REG_SLNO,SAVE_DATETIME,ORDER_STRING,ORDER_STATUS,ORDER_TYPE,MARKET_CODE, ROUTE_CODE) Values(ESO_ORDER_NO_SEQ.NEXTVAL,'" + master.EmployeeCode + "','1002',TO_Date('" + CntDateTime + "','dd/mm/yyyy HH24:MI:SS'),'" + finalStr + "','P','" + InvType + "','" + master.MarketCode + "','" + master.RouteCode + "')";


                    if (dbHelper.CmdExecute(Qry) > 0)
                    {
                        isTrue = true;
                    }
            }
            return isTrue;

        }


        public List<OrderGenerationModel> GetRetailerCmbDataList(string SRID)
        {
            string Qry = "SELECT distinct RETAILER_CODE,RETAILER_NAME||' | '||RETAILER_CODE RETAILER_NAME FROM VW_CUST_SR_RET_RELATION Where CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "' and EMP_CODE='" + SRID + "' ORDER BY RETAILER_NAME ";
            
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<OrderGenerationModel> item;
            item = (from DataRow row in dt.Rows
                    select new OrderGenerationModel
                    {
                        RetailerCode = row["RETAILER_CODE"].ToString(),
                        RetailerName = row["RETAILER_NAME"].ToString()

                    }).ToList();

            return item;
        }

        public List<OrderGenerationDetails> GetDataList()
        {
            string Qry =" SELECT A.PRODUCT_CODE,A.PRODUCT_NAME, A.PACK_SIZE, NVL(B.PASSED_QTY,0) STOCK_QTY FROM(SELECT PRODUCT_CODE,PRODUCT_NAME, PACK_SIZE FROM PRODUCT_INFO WHERE  STATUS='A' )A, "+
                        " (SELECT CUSTOMER_CODE, PRODUCT_CODE, SUM(PASSED_QTY) PASSED_QTY FROM BATCH_WISE_STOCK WHERE CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "' GROUP BY CUSTOMER_CODE, PRODUCT_CODE)B WHERE A.PRODUCT_CODE=B.PRODUCT_CODE(+) ORDER BY A.PRODUCT_NAME";
       
           
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<OrderGenerationDetails> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new OrderGenerationDetails
                    {
                        ProductCode = row["PRODUCT_CODE"].ToString(),
                        ProductName = row["PRODUCT_NAME"].ToString(),
                        PackSize = row["PACK_SIZE"].ToString(),
                        StockQty = row["STOCK_QTY"].ToString()
                    }).ToList();

            return item;
        }
        public List<OrderCmbListModel> GetCmbMarketList()
        {
            string Qry = @"SELECT distinct MARKET_CODE,MARKET_NAME||' | '||MARKET_CODE MARKET_NAME 
            FROM VW_EMP_RETAILER_RELATION Where DB_HOUSE_SALES = 'Yes' And CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "' ORDER BY MARKET_CODE ";

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<OrderCmbListModel> item;
            item = (from DataRow row in dt.Rows
                    select new OrderCmbListModel
                    {
                        MarketCode = row["MARKET_CODE"].ToString(),
                        MarketName = row["MARKET_NAME"].ToString()
                    }).ToList();

            return item;
        }
        public List<OrderCmbListModel> GetEmployeeList(string MarketCode)
        {
            string Qry = @"SELECT distinct EMPLOYEE_CODE,EMPLOYEE_NAME||' | '||EMPLOYEE_CODE EMPLOYEE_NAME 
            FROM VW_EMP_RETAILER_RELATION Where DB_HOUSE_SALES = 'Yes' And MARKET_CODE='" + MarketCode + "' AND CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'  ";



            DataTable dt = dbHelper.GetDataTable(Qry);
            List<OrderCmbListModel> item;
            item = (from DataRow row in dt.Rows
                    select new OrderCmbListModel
                    {
                        EmployeeCode = row["EMPLOYEE_CODE"].ToString(),
                        EmployeeName = row["EMPLOYEE_NAME"].ToString()
                    }).ToList();

            return item;
        }
        public List<OrderCmbListModel> GetRouteList(string EmployeeCode)
        {
            string Qry = @"SELECT distinct ROUTE_CODE,ROUTE_NAME||' | '||ROUTE_CODE ROUTE_NAME 
                      FROM VW_EMP_RETAILER_RELATION Where DB_HOUSE_SALES = 'Yes' And EMPLOYEE_CODE='" + EmployeeCode + "' AND CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'  ";

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<OrderCmbListModel> item;
            item = (from DataRow row in dt.Rows
                    select new OrderCmbListModel
                    {
                        RouteCode = row["ROUTE_CODE"].ToString(),
                        RouteName = row["ROUTE_NAME"].ToString()
                    }).ToList();

            return item;
        }
        public List<OrderCmbListModel> GetRetailerList(string RouteCode)
        {
            string Qry = "SELECT distinct RETAILER_CODE,RETAILER_NAME||' | '||RETAILER_CODE RETAILER_NAME FROM VW_EMP_RETAILER_RELATION Where ROUTE_CODE='" + RouteCode + "' AND CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'  ";

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<OrderCmbListModel> item;
            item = (from DataRow row in dt.Rows
                    select new OrderCmbListModel
                    {
                        RetailerCode = row["RETAILER_CODE"].ToString(),
                        RetailerName = row["RETAILER_NAME"].ToString()
                    }).ToList();

            return item;
        }
        //--------------------------uttam--------------------------------
        public List<InvoiceTypeModel> InvoiceList()
        {
            string query = "SELECT TYPE_CODE,TYPE_NAME FROM INVOICE_TYPE ORDER BY TYPE_NAME";
            DataTable dt = dbHelper.GetDataTable(query);
            List<InvoiceTypeModel> item;
            item = (from DataRow row in dt.Rows
                    select new InvoiceTypeModel
                    {
                        TypeCode = row["TYPE_CODE"].ToString(),
                        TypeName = row["TYPE_NAME"].ToString()

                    }).ToList();

            return item;
        }
    }
}