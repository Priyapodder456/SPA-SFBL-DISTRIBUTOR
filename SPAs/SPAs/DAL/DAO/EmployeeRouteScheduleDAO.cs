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
    public class EmployeeRouteScheduleDAO
    {
        IDGenerated idGenerated = new IDGenerated();
        DBHelper dbHelper = new DBHelper();
        DBConnection dbConnection = new DBConnection();
        public List<EmployeeRouteScheduleModel> GetEmployee(string DistributorCode)
        {
           
            //string Qry = " SELECT DISTINCT  B.EMPLOYEE_CODE,  FN_EMPLOYEE_NAME (B.EMPLOYEE_CODE) EMPLOYEE_NAME FROM VW_LOCATION_RELATION M, CUSTOMER_EMP_MST A, CUSTOMER_EMP_DTL B" +
            //           " WHERE M.CUSTOMER_CODE= A.CUSTOMER_CODE AND  A.CUST_EMP_MST_SLNO = B.CUST_EMP_MST_SLNO AND  M.CUSTOMER_CODE = '" + DistributorCode + "'";

            string Qry = @"SELECT X.EMPLOYEE_CODE, X.EMPLOYEE_NAME ,Y.MARKET_CODE,Y.MARKET_NAME FROM  (SELECT DISTINCT  B.EMPLOYEE_CODE,  EI.EMPLOYEE_NAME FROM VW_LOCATION_RELATION M, CUSTOMER_EMP_MST A, CUSTOMER_EMP_DTL B , EMPLOYEE_INFO EI
                            WHERE M.CUSTOMER_CODE= A.CUSTOMER_CODE AND  A.CUST_EMP_MST_SLNO = B.CUST_EMP_MST_SLNO AND  B.EMPLOYEE_CODE=EI.EMPLOYEE_CODE  AND  M.CUSTOMER_CODE = '" + DistributorCode + "' )X,(SELECT D.EMPLOYEE_CODE, D.STATUS,M.MARKET_CODE,MI.MARKET_NAME FROM MARKET_EMPLOYEE_MST M, MARKET_EMPLOYEE_DTL D, MARKET_INFO MI WHERE M.MARKET_EMPLOYEE_MST_SLNO = D.MARKET_EMPLOYEE_MST_SLNO AND   M.MARKET_CODE = MI.MARKET_CODE AND  STATUS ='A' )Y WHERE X.EMPLOYEE_CODE = Y.EMPLOYEE_CODE(+) ";


            DataTable dt = dbHelper.GetDataTable(Qry);
            List<EmployeeRouteScheduleModel> item;

            item = (from DataRow row in dt.Rows
                    select new EmployeeRouteScheduleModel
                    {
                        EmployeeCode = row["EMPLOYEE_CODE"].ToString(),
                        EmployeeName = row["EMPLOYEE_NAME"].ToString(),
                        MarketCode = row["MARKET_CODE"].ToString(),
                        MarketName = row["MARKET_NAME"].ToString(),
                       
                       
                    }).ToList();
            return item;
        }

        public List<EmployeeRouteScheduleModel> GetDistributor()
        {
            //string Qry = " SELECT distinct CUSTOMER_CODE,customer_NAME from  vw_location_relation";

            string parameter = "";
            string type = HttpContext.Current.Session["TypeCode"].ToString();
            if (HttpContext.Current.Session["TypeCode"].ToString() == "Z")
            {
                parameter = " Where DIVISION_CODE = '" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";
            }
            if (HttpContext.Current.Session["TypeCode"].ToString() == "R")
            {
                parameter = " Where REGION_CODE = '" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";
            }
            if (HttpContext.Current.Session["TypeCode"].ToString() == "A")
            {
                parameter = " Where BELT_CODE = '" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";
            }
            if (HttpContext.Current.Session["TypeCode"].ToString() == "T")
            {
                parameter = " Where TERRITORY_CODE = '" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";
            }
            if (HttpContext.Current.Session["TypeCode"].ToString() == "D")
            {
                parameter = " Where CUSTOMER_CODE = '" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";
            }
            
            string Qry = " SELECT DISTINCT CUSTOMER_CODE, CUSTOMER_NAME  FROM VW_LOCATION_RELATION " + parameter;
           

            DataTable dt = dbHelper.GetDataTable( Qry);
            List<EmployeeRouteScheduleModel> item;

            item = (from DataRow row in dt.Rows
                    select new EmployeeRouteScheduleModel
                    {
                        DistributorCode = row["CUSTOMER_CODE"].ToString(),
                        DistributorName = row["customer_NAME"].ToString(),
                        
                    }).ToList();
            return item;
        }

        public List<EmployeeRouteScheduleModel> GetMarket(string DistributorCode)
        {
            string Qry = " SELECT distinct MARKET_CODE,MARKET_NAME from VW_LOCATION_RELATION Where CUSTOMER_CODE = '" + DistributorCode + "'";     

            DataTable dt = dbHelper.GetDataTable( Qry);
            List<EmployeeRouteScheduleModel> item;

            item = (from DataRow row in dt.Rows
                    select new EmployeeRouteScheduleModel
                    {
                        MarketCode = row["MARKET_CODE"].ToString(),
                        MarketName = row["MARKET_NAME"].ToString(),
                       
                    }).ToList();
            return item;
        }

       public List<EmployeeRouteScheduleModel> GetRoute(string MarketCode)
        {
            string Qry = " SELECT distinct ROUTE_CODE,ROUTE_NAME from VW_ALL_LOCATION_RELATION where market_CODE = '" + MarketCode + "'";          
            DataTable dt = dbHelper.GetDataTable( Qry);
            List<EmployeeRouteScheduleModel> item;

            item = (from DataRow row in dt.Rows
                    select new EmployeeRouteScheduleModel
                    {
                        RouteCode = row["ROUTE_CODE"].ToString(),
                        RouteName = row["ROUTE_NAME"].ToString(),
                       
                    }).ToList();
            return item;
        }
       public List<EmployeeRouteScheduleDTL> GetBrand(string EmployeeCode)
       {


           OracleParameter[] parameterList = new OracleParameter[] 
            {                     
                 new OracleParameter() { ParameterName= "pEMPLOYEE_CODE", OracleType = OracleType.VarChar, Value=EmployeeCode},
                 new OracleParameter() {ParameterName = "return_value",OracleType = OracleType.Cursor, Direction = ParameterDirection.ReturnValue},               
            };
           DataTable dt = dbHelper.GetDataTableFrmCursor("FNC_EMP_BRAND_LIST", parameterList);
       




           //string Qry = " Select a.EMP_CODE,b.BRAND_CODE,c.BRAND_NAME from EMP_PROD_BRAND_MST a,EMP_PROD_BRAND_DTL b,BRAND_INFO c "+
           //            " Where A.EMP_PROD_BRAND_MST_SLNO=B.EMP_PROD_BRAND_MST_SLNO AND b.BRAND_CODE=C.BRAND_CODE AND a.EMP_CODE='" + EmployeeCode + "'";
           //DataTable dt = dbHelper.GetDataTable(Qry);
           List<EmployeeRouteScheduleDTL> item;

           item = (from DataRow row in dt.Rows
                   select new EmployeeRouteScheduleDTL
                   {
                       BrandCode = row["BRAND_CODE"].ToString(),
                       BrandName = row["BRAND_NAME"].ToString(),

                   }).ToList();
           return item;
       }
       public List<EmployeeRouteScheduleDTL> GetCategory(string EmployeeCode,string BrandCode)
       {
           OracleParameter[] parameterList = new OracleParameter[] 
            {           
                 new OracleParameter() { ParameterName= "pEMPLOYEE_CODE", OracleType = OracleType.VarChar, Value=EmployeeCode},               
                 new OracleParameter() { ParameterName= "pBRAND_CODE", OracleType = OracleType.VarChar, Value=BrandCode},           
                 new OracleParameter() {ParameterName = "return_value",OracleType = OracleType.Cursor, Direction = ParameterDirection.ReturnValue},               
            };
           DataTable dt = dbHelper.GetDataTableFrmCursor("FNC_BRAND_CATEGORY_LIST", parameterList);

           //string Qry = "Select CATEGORY_CODE, CATEGORY_NAME from CATEGORY_INFO";
         //  DataTable dt = dbHelper.GetDataTable(Qry);
           List<EmployeeRouteScheduleDTL> item;

           item = (from DataRow row in dt.Rows
                   select new EmployeeRouteScheduleDTL
                   {
                       CategoryCode = row["CATEGORY_CODE"].ToString(),
                       CategoryName = row["CATEGORY_NAME"].ToString(),

                   }).ToList();
           return item;
       }
       public string GetMarketStatus(string EmployeeCode, string MarketCode)
       {
           string Qry = "SELECT FNC_EMP_MKT_ASSIGN_CHECK ('" + EmployeeCode + "','" + MarketCode + "') FROM DUAL";
           string strVaule = "";
           DataTable dt = dbHelper.GetDataTable(Qry);
           if (dt.Rows.Count>0)
           {
               strVaule = dt.Rows[0][0].ToString() == "" ? "1" : dt.Rows[0][0].ToString();
           }
           else
           {
           strVaule="1";
           }
           return strVaule;
       }
       public List<EmployeeRouteScheduleModel> GetDayName()
       {

           string Qry = " SELECT  DAY_NAME FROM   DAY_LIST ORDER BY SLNO";
           DataTable dt = dbHelper.GetDataTable(Qry);
           List<EmployeeRouteScheduleModel> item;

           item = (from DataRow row in dt.Rows
                   select new EmployeeRouteScheduleModel
                   {
                       DayName = row["DAY_NAME"].ToString(),
                       

                   }).ToList();
           return item;
       }

       public bool SaveUpdate(EmployeeRouteScheduleModel master)
       {
           bool isTrue = false;
           string QryMaster = "";

           string QryDetail = "";

           string QryIsExistsMST = "Select EMPLOYEE_SCHEDULE_MST_SLNO from EMPLOYEE_SCHEDULE_MST "+
               " Where  EMPLOYEE_CODE='" + master.EmployeeCode + "' AND CUSTOMER_CODE='" + master.DistributorCode + "'  and MARKET_CODE='" + master.MarketCode + "' AND ROUTE_CODE='" + master.RouteCode + "' and DAY='" + master.DayName + "'";
           var tuple1 = dbHelper.IsExistsWithGetValue(QryIsExistsMST);
           if (tuple1.Item1)
           {
               master.MasterSL = tuple1.Item2;
               //MaxID = MasterSL;
               //IUMode = "U";
               QryMaster = "Update EMPLOYEE_SCHEDULE_MST Set  ORDER_STATUS='" + master.OrderStatus + "' Where  EMPLOYEE_SCHEDULE_MST_SLNO="+master.MasterSL+"  ";
               isTrue = true;
               dbHelper.CmdExecute(QryMaster);
           }
           else
           {
               //IUMode = "I";
               master.MasterSL = idGenerated.getMAXSL("EMPLOYEE_SCHEDULE_MST_SLNO", "EMPLOYEE_SCHEDULE_MST").ToString();
               QryMaster = "Insert Into EMPLOYEE_SCHEDULE_MST(EMPLOYEE_SCHEDULE_MST_SLNO, EMPLOYEE_CODE, CUSTOMER_CODE, MARKET_CODE,ROUTE_CODE,DAY,ORDER_STATUS) Values(" + master.MasterSL + ",'" + master.EmployeeCode + "','" + master.DistributorCode + "','" + master.MarketCode + "','" + master.RouteCode + "','" + master.DayName + "','" + master.OrderStatus + "') ";
               isTrue = true;
               dbHelper.CmdExecute(QryMaster);
           }

           string QryDel2 = "Delete from EMPLOYEE_SCHEDULE_DTL Where EMPLOYEE_SCHEDULE_MST_SLNO=" + master.MasterSL + "";   
          // string QryDel1 = "Delete from EMPLOYEE_SCHEDULE_MST_MID Where EMP_ROUTE_SCH_MST_SLNO='" + master.MasterSL + "'";

           //dbHelper.CmdExecute(QryDel1);
           dbHelper.CmdExecute(QryDel2);
           if (master.DetailList!=null)
           {
               foreach (EmployeeRouteScheduleDTL detail in master.DetailList)
               {
                   //string QryMid = "";
                   //string QryIsExistsMstMid = "Select EMPLOYEE_SCHEDULE_MST_SLNO from EMPLOYEE_SCHEDULE_MST_MID Where  EMPLOYEE_SCHEDULE_MST_SLNO=" + master.MasterSL + " AND DAY='" + detail.DayName + "'";
                   //var tupleMid = dbHelper.IsExistsWithGetValue(QryIsExistsMstMid);
                   //if (tupleMid.Item1)
                   //{
                   //    master.MasterSL = tupleMid.Item2;

                   //    QryMid = "Update EMPLOYEE_SCHEDULE_MST_MID Set  ORDER_STATUS='" + detail.DayName + "' Where EMPLOYEE_SCHEDULE_MST_SLNO=" + master.MasterSL + " AND DAY='" + detail.DayName + "' ";
                   //    dbHelper.CmdExecute(QryMid);
                   //}
                   //else
                   //{
                   //    QryMid = "Insert Into EMPLOYEE_SCHEDULE_MST_MID(EMPLOYEE_SCHEDULE_MST_SLNO,DAY,ORDER_STATUS) Values('" + master.MasterSL + "','" + detail.DayName + "','" + detail.OrderStatus + "') ";

                   //    dbHelper.CmdExecute(QryMid);
                   //}

                   if (detail.BrandCode != null && detail.BrandCode != "" && detail.CategoryCode != null && detail.CategoryCode != "")
                   {

                       detail.DetailSL = idGenerated.getMAXSL("EMPLOYEE_SCHEDULE_DTL_SLNO", " EMPLOYEE_SCHEDULE_DTL").ToString();
                       QryDetail = "Insert Into EMPLOYEE_SCHEDULE_DTL(EMPLOYEE_SCHEDULE_DTL_SLNO, EMPLOYEE_SCHEDULE_MST_SLNO, EMPLOYEE_CODE,  ROUTE_CODE,DAY, BRAND_CODE, CATEGORY_CODE, STATUS) Values(" + detail.DetailSL + "," + master.MasterSL + ",'" + master.EmployeeCode + "','" + master.RouteCode + "','" + master.DayName + "','" + detail.BrandCode + "','" + detail.CategoryCode + "','" + detail.Status + "') ";

                       if (dbHelper.CmdExecute(QryDetail) > 0)
                       {
                           isTrue = true;
                       }
                   }
               }
           }
           return isTrue;
       }

       public List<EmployeeRouteScheduleDTL> DetailDataForSaveUpdate(EmployeeRouteScheduleModel master)
       {
           string Qry = " SELECT D.BRAND_CODE,D.CATEGORY_CODE,D.STATUS,B.BRAND_NAME,C.CATEGORY_NAME " +
                        " FROM EMPLOYEE_SCHEDULE_MST M, EMPLOYEE_SCHEDULE_DTL D,CATEGORY_INFO C,BRAND_INFO B  " +
                        " WHERE M.EMPLOYEE_SCHEDULE_MST_SLNO=D.EMPLOYEE_SCHEDULE_MST_SLNO AND D.CATEGORY_CODE=C.CATEGORY_CODE(+) AND D.BRAND_CODE=B.BRAND_CODE(+)" +
                        " AND M.EMPLOYEE_CODE='" + master.EmployeeCode + "' AND M.CUSTOMER_CODE='" + master.DistributorCode + "'  and M.MARKET_CODE='" + master.MarketCode + "' AND M.ROUTE_CODE='" + master.RouteCode + "' and M.DAY='" + master.DayName + "'";
                      
              


           DataTable dt = dbHelper.GetDataTable(Qry);
           List<EmployeeRouteScheduleDTL> item;

           item = (from DataRow row in dt.Rows
                   select new EmployeeRouteScheduleDTL
                   {
                       BrandCode = row["BRAND_CODE"].ToString(),
                       BrandName = row["BRAND_NAME"].ToString() == "" ? row["BRAND_CODE"].ToString() : row["BRAND_NAME"].ToString(),
                       CategoryCode = row["CATEGORY_CODE"].ToString(),
                       CategoryName = row["CATEGORY_NAME"].ToString() == "" ? row["CATEGORY_CODE"].ToString() : row["CATEGORY_NAME"].ToString(),

                       Status = row["STATUS"].ToString(),

                   }).ToList();
           return item;
       }

       public List<EmployeeRouteScheduleModel> GetPopupView()
       {
           string Qry = "";
         string tt=  HttpContext.Current.Session["TypeCode"].ToString();
           if (HttpContext.Current.Session["TypeCode"].ToString() == "Z")
           {
               Qry = " SELECT DISTINCT  M.MARKET_CODE,FN_MARKET_NAME(M.MARKET_CODE) MARKET_NAME,M.ROUTE_CODE,M.ORDER_STATUS,M.DAY, FN_ROUTE_NAME(M.ROUTE_CODE) ROUTE_NAME,M.EMPLOYEE_CODE,FN_EMPLOYEE_NAME(M.EMPLOYEE_CODE) EMPLOYEE_NAME,C.CUSTOMER_CODE,C.CUSTOMER_NAME " +
                      " FROM EMPLOYEE_SCHEDULE_MST M,  VW_LOCATION_RELATION C  " +
                      " WHERE  M.MARKET_CODE=C.MARKET_CODE " +
                     " AND C.DIVISION_CODE = '" + HttpContext.Current.Session["DistributorCode"].ToString() + "'  " +
                     " ORDER BY C.CUSTOMER_CODE,M.EMPLOYEE_CODE";
           }
         else if (HttpContext.Current.Session["TypeCode"].ToString() == "R")
           {
               Qry = " SELECT DISTINCT  M.MARKET_CODE,FN_MARKET_NAME(M.MARKET_CODE) MARKET_NAME,M.ROUTE_CODE,M.ORDER_STATUS,M.DAY, FN_ROUTE_NAME(M.ROUTE_CODE) ROUTE_NAME,M.EMPLOYEE_CODE,FN_EMPLOYEE_NAME(M.EMPLOYEE_CODE) EMPLOYEE_NAME,C.CUSTOMER_CODE,C.CUSTOMER_NAME " +
                      " FROM EMPLOYEE_SCHEDULE_MST M, VW_LOCATION_RELATION C  " +
                      " WHERE  M.MARKET_CODE=C.MARKET_CODE " +
                     " AND C.REGION_CODE = '" + HttpContext.Current.Session["DistributorCode"].ToString() + "'  " +
                     " ORDER BY C.CUSTOMER_CODE,M.EMPLOYEE_CODE";
           }
           else if (HttpContext.Current.Session["TypeCode"].ToString() == "A")
           {
               Qry = " SELECT DISTINCT  M.MARKET_CODE,FN_MARKET_NAME(M.MARKET_CODE) MARKET_NAME,M.ROUTE_CODE,M.ORDER_STATUS,M.DAY, FN_ROUTE_NAME(M.ROUTE_CODE) ROUTE_NAME,M.EMPLOYEE_CODE,FN_EMPLOYEE_NAME(M.EMPLOYEE_CODE) EMPLOYEE_NAME,C.CUSTOMER_CODE,C.CUSTOMER_NAME " +
                      " FROM EMPLOYEE_SCHEDULE_MST M, VW_LOCATION_RELATION C  " +
                      " WHERE  M.MARKET_CODE=C.MARKET_CODE " +
                     " AND C.BELT_CODE = '" + HttpContext.Current.Session["DistributorCode"].ToString() + "'  " +
                     " ORDER BY C.CUSTOMER_CODE,M.EMPLOYEE_CODE";
           }
           else if (HttpContext.Current.Session["TypeCode"].ToString() == "T")
           {
                 Qry = " SELECT DISTINCT  M.MARKET_CODE,FN_MARKET_NAME(M.MARKET_CODE) MARKET_NAME,M.ROUTE_CODE,M.ORDER_STATUS,M.DAY, FN_ROUTE_NAME(M.ROUTE_CODE) ROUTE_NAME,M.EMPLOYEE_CODE,FN_EMPLOYEE_NAME(M.EMPLOYEE_CODE) EMPLOYEE_NAME,C.CUSTOMER_CODE,C.CUSTOMER_NAME " +
                        " FROM EMPLOYEE_SCHEDULE_MST M,  VW_LOCATION_RELATION C  " +
                        " WHERE  M.MARKET_CODE=C.MARKET_CODE " +                                       
                       " AND C.TERRITORY_CODE = '" + HttpContext.Current.Session["DistributorCode"].ToString() + "'  " +                      
                       " ORDER BY C.CUSTOMER_CODE,M.EMPLOYEE_CODE";
           }
           else if (HttpContext.Current.Session["TypeCode"].ToString() == "D")
           {
               Qry = " SELECT DISTINCT  M.MARKET_CODE,FN_MARKET_NAME(M.MARKET_CODE) MARKET_NAME,M.ROUTE_CODE,M.ORDER_STATUS,M.DAY, FN_ROUTE_NAME(M.ROUTE_CODE) ROUTE_NAME,M.EMPLOYEE_CODE,FN_EMPLOYEE_NAME(M.EMPLOYEE_CODE) EMPLOYEE_NAME,C.CUSTOMER_CODE,C.CUSTOMER_NAME " +
                      " FROM EMPLOYEE_SCHEDULE_MST M, VW_LOCATION_RELATION C  " +
                      " WHERE  M.MARKET_CODE=C.MARKET_CODE " +
                     " AND C.CUSTOMER_CODE = '" + HttpContext.Current.Session["DistributorCode"].ToString() + "'  " +
                     " ORDER BY C.CUSTOMER_CODE,M.EMPLOYEE_CODE";
           }
           else if (HttpContext.Current.Session["TypeCode"].ToString() == "UA")
           {
               Qry = " SELECT DISTINCT  M.MARKET_CODE,FN_MARKET_NAME(M.MARKET_CODE) MARKET_NAME,M.ROUTE_CODE,M.ORDER_STATUS,M.DAY, FN_ROUTE_NAME(M.ROUTE_CODE) ROUTE_NAME,M.EMPLOYEE_CODE,FN_EMPLOYEE_NAME(M.EMPLOYEE_CODE) EMPLOYEE_NAME,C.CUSTOMER_CODE,C.CUSTOMER_NAME " +
                      " FROM EMPLOYEE_SCHEDULE_MST M, VW_LOCATION_RELATION C  " +
                      " WHERE  M.MARKET_CODE=C.MARKET_CODE " +
                     " ORDER BY C.CUSTOMER_CODE,M.EMPLOYEE_CODE";
           }
           else
           {
               Qry = " SELECT  DISTINCT M.MARKET_CODE,FN_MARKET_NAME(M.MARKET_CODE) MARKET_NAME,M.ROUTE_CODE,M.ORDER_STATUS,M.DAY, FN_ROUTE_NAME(M.ROUTE_CODE) ROUTE_NAME,M.EMPLOYEE_CODE,FN_EMPLOYEE_NAME(M.EMPLOYEE_CODE) EMPLOYEE_NAME,C.CUSTOMER_CODE,C.CUSTOMER_NAME " +
                        " FROM EMPLOYEE_SCHEDULE_MST M, VW_LOCATION_RELATION C  "+
                        " WHERE  M.MARKET_CODE=C.MARKET_CODE"+
                          "  AND (C.ZONE_CODE = '" + HttpContext.Current.Session["DistributorCode"].ToString() + "' " +
                          " OR C.AREA_CODE = '" + HttpContext.Current.Session["DistributorCode"].ToString() + "' " +
                          " OR C.BELT_CODE = '" + HttpContext.Current.Session["DistributorCode"].ToString() + "'  " +
                          " OR C.TERRITORY_CODE ='" + HttpContext.Current.Session["DistributorCode"].ToString() + "') " +
                          " ORDER BY C.CUSTOMER_CODE,M.EMPLOYEE_CODE";
           }
          



           DataTable dt = dbHelper.GetDataTable(Qry);
           List<EmployeeRouteScheduleModel> item;

           item = (from DataRow row in dt.Rows
                   select new EmployeeRouteScheduleModel
                   {
                       EmployeeCode = row["EMPLOYEE_CODE"].ToString(),
                       EmployeeName = row["EMPLOYEE_NAME"].ToString(),
                       DistributorCode = row["CUSTOMER_CODE"].ToString(),
                       DistributorName = row["CUSTOMER_NAME"].ToString(),
                       MarketCode = row["MARKET_CODE"].ToString(),
                       MarketName = row["MARKET_NAME"].ToString(),
                       RouteCode = row["ROUTE_CODE"].ToString(),
                       RouteName = row["ROUTE_NAME"].ToString(),
                       DayName = row["DAY"].ToString(),
                       OrderStatus = row["ORDER_STATUS"].ToString(),
                   }).ToList();
           return item;
       }

       public bool Delete(EmployeeRouteScheduleModel master)
       {
           bool isTrue = false;

           using (OracleConnection oracleConnection = new OracleConnection(dbConnection.StringRead()))
           {
               OracleCommand oracleCommand = new OracleCommand();
               oracleCommand.Connection = oracleConnection;
               oracleCommand.CommandText = "PRC_EMP_ROUTE_SCH_DEL";
               oracleCommand.CommandType = CommandType.StoredProcedure;
               oracleCommand.Parameters.Add("pEMPLOYEE_CODE", OracleType.VarChar).Value = master.EmployeeCode;
               oracleCommand.Parameters.Add("pROUTE_CODE", OracleType.VarChar).Value ="";
               oracleCommand.Parameters.Add("pDAY", OracleType.VarChar).Value ="";

               oracleConnection.Open();
               oracleCommand.ExecuteNonQuery();


               isTrue = true;
           }
           return isTrue;
       }
       public bool DeleteRoute(EmployeeRouteScheduleModel master)
       {
           bool isTrue = false;
           using (OracleConnection oracleConnection = new OracleConnection(dbConnection.StringRead()))
           {
               OracleCommand oracleCommand = new OracleCommand();
               oracleCommand.Connection = oracleConnection;
               oracleCommand.CommandText = "PRC_EMP_ROUTE_SCH_DEL";
               oracleCommand.CommandType = CommandType.StoredProcedure;
               oracleCommand.Parameters.Add("pEMPLOYEE_CODE", OracleType.VarChar).Value = master.EmployeeCode;
               oracleCommand.Parameters.Add("pROUTE_CODE", OracleType.VarChar).Value = master.RouteCode;
               oracleCommand.Parameters.Add("pDAY", OracleType.VarChar).Value = master.DayName;
               oracleConnection.Open();
               oracleCommand.ExecuteNonQuery();
               isTrue = true;
           }
           return isTrue;       
       }

      
    }
}