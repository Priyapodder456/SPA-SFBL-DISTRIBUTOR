using SPAs.DAL.Common;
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
    public class DSMReportDAO
    {
        IDGenerated idGenerated = new IDGenerated();
        DBHelper dbHelper = new DBHelper();
        DBConnection dbCon = new DBConnection();
        DateFormate dateFormate = new DateFormate();
        string CntDate = DateTime.Now.ToString("dd/MM/yyyy", CultureInfo.CurrentCulture);
        DBConnection dbConnection = new DBConnection();
        public List<DSMModel> GetDivisionList(string UserCode)
        {
            UserCode = (UserCode == "" || UserCode == null) ? HttpContext.Current.Session["DistributorCode"].ToString() : UserCode;
            //string Qry = "SELECT distinct ZONE_CODE,ZONE_NAME||' | '||ZONE_CODE ZONE_NAME FROM ZONE_INFO Where ZONE_CODE='" + UserCode + "' ";
            string Qry = "Select distinct LOC_CODE,LOC_NAME||' | '|| LOC_CODE LOC_NAME from ALL_LOCATION_INFO Where LOC_CODE='" + UserCode + "' ";
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<DSMModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new DSMModel
                    {
                        DivisionCode = row["LOC_CODE"].ToString(),
                        DivisionName = row["LOC_NAME"].ToString()

                    }).ToList();
            return item;
        }

        public List<DSMModel> GetRegionList(string DSMCode)
        {
            string Qry = "";
            if (HttpContext.Current.Session["TypeCode"].ToString() == "R")
            {

                Qry = "SELECT distinct AREA_CODE,AREA_NAME||' | '||AREA_CODE AREA_NAME FROM VW_LOCATION_RELATION Where AREA_Code='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";
            }
            else
            {
                if (DSMCode == "" || DSMCode == null)
                {
                    DSMCode = (DSMCode == "" || DSMCode == null) ? HttpContext.Current.Session["TypeCode"].ToString() : DSMCode;

                    Qry = "Select distinct LOC_CODE AREA_CODE,LOC_NAME||' | '|| LOC_CODE AREA_NAME from ALL_LOCATION_INFO Where Type='" + DSMCode + "' ";
                }

                else
                {
                    Qry = "SELECT distinct AREA_CODE,AREA_NAME||' | '||AREA_CODE AREA_NAME FROM VW_LOCATION_RELATION Where Zone_Code='" + DSMCode + "'";

                }
            }

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<DSMModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new DSMModel
                    {
                        RegionCode = row["AREA_CODE"].ToString(),
                        RegionName = row["AREA_NAME"].ToString()

                    }).ToList();
            return item;
        }

        public List<DSMModel> GetCategoryList()
        {
            string Qry = "SELECT SL_NO, CATEGORY_CODE, CATEGORY_NAME " +
                " FROM(SELECT 2 SL_NO, CATEGORY_CODE, CATEGORY_NAME FROM CATEGORY_INFO UNION SELECT 1 SL_NO, 'ALL' CATEGORY_CODE, 'ALL' CATEGORY_NAME FROM DUAL) " +
                " ORDER BY SL_NO, CATEGORY_NAME ";
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<DSMModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new DSMModel
                    {
                        CategoryCode = row["CATEGORY_CODE"].ToString(),
                        CategoryName = row["CATEGORY_NAME"].ToString()

                    }).ToList();
            return item;
        }

        public List<DSMModel> GetAreaList(string DSMCode)
        {
            string Qry = "";
            if (HttpContext.Current.Session["TypeCode"].ToString() == "A")
            {
                Qry = "SELECT distinct BELT_CODE,BELT_NAME||' | '||BELT_CODE BELT_NAME FROM VW_LOCATION_RELATION Where BELT_Code='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";
            }
            else
            {
                if (DSMCode == "" || DSMCode == null)
                {
                    DSMCode = (DSMCode == "" || DSMCode == null) ? HttpContext.Current.Session["TypeCode"].ToString() : DSMCode;
                    Qry = "Select distinct LOC_CODE BELT_CODE,LOC_NAME||' | '|| LOC_CODE BELT_NAME from ALL_LOCATION_INFO Where Type='" + DSMCode + "' ";
                }
                else if (HttpContext.Current.Session["TypeCode"].ToString() == "R")
                {
                    Qry = "SELECT distinct BELT_CODE,BELT_NAME||' | '||BELT_CODE BELT_NAME FROM VW_LOCATION_RELATION Where AREA_Code='" + DSMCode + "'";
                }
                else
                {
                    Qry = "SELECT distinct BELT_CODE,BELT_NAME||' | '||BELT_CODE BELT_NAME FROM VW_LOCATION_RELATION Where Zone_Code='" + DSMCode + "'";
                }
            }

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<DSMModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new DSMModel
                    {
                        AreaCode = row["BELT_CODE"].ToString(),
                        AreaName = row["BELT_NAME"].ToString()

                    }).ToList();
            return item;


        }
        public List<DSMModel> GetTerritoryList(string ASMCode)
        {

            string Qry = "";
            if (HttpContext.Current.Session["TypeCode"].ToString() == "T")
            {
                Qry = "SELECT distinct TERRITORY_CODE,TERRITORY_NAME||' | '||TERRITORY_CODE TERRITORY_NAME FROM VW_LOCATION_RELATION Where TERRITORY_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";
            }
            else
            {
                if (ASMCode == "" || ASMCode == null)
                {
                    ASMCode = (ASMCode == "" || ASMCode == null) ? HttpContext.Current.Session["DistributorCode"].ToString() : ASMCode;
                    if (HttpContext.Current.Session["TypeCode"].ToString() == "Z")
                    {
                        Qry = "SELECT distinct TERRITORY_CODE,TERRITORY_NAME||' | '||TERRITORY_CODE TERRITORY_NAME FROM VW_LOCATION_RELATION Where ZONE_Code='" + ASMCode + "'";
                    }
                    if (HttpContext.Current.Session["TypeCode"].ToString() == "R")
                    {
                        Qry = "SELECT distinct TERRITORY_CODE,TERRITORY_NAME||' | '||TERRITORY_CODE TERRITORY_NAME FROM VW_LOCATION_RELATION Where AREA_Code='" + ASMCode + "'";
                    }
                    if (HttpContext.Current.Session["TypeCode"].ToString() == "A")
                    {
                        Qry = "SELECT distinct TERRITORY_CODE,TERRITORY_NAME||' | '||TERRITORY_CODE TERRITORY_NAME FROM VW_LOCATION_RELATION Where BELT_Code='" + ASMCode + "'";
                    }

                }
                else
                {
                    Qry = "SELECT distinct TERRITORY_CODE,TERRITORY_NAME||' | '||TERRITORY_CODE TERRITORY_NAME FROM VW_LOCATION_RELATION Where BELT_CODE='" + ASMCode + "'";
                }
            }
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<DSMModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new DSMModel
                    {
                        TerritoryCode = row["TERRITORY_CODE"].ToString(),
                        TerritoryName = row["TERRITORY_NAME"].ToString()

                    }).ToList();
            return item;

        }

        public DataTable DSMSalesOrder(DSMModel model)
        {
            //String Qry = "Select DIVISION_CODE,DIVISION_NAME,REGION_CODE,REGION_NAME,AREA_CODE,AREA_NAME,TERRITORY_CODE,TERRITORY_NAME,CUSTOMER_CODE,CUSTOMER_NAME,"+
            //    "    ROUTE_CODE,ROUTE_NAME,EMPLOYEE_CODE,EMPLOYEE_NAME,ORDER_DATE,NO_OF_ORDERING_OUTLET,NO_OF_ORDERING_SKU,ORDER_VALUE,NO_OF_RETAILER,PROD_CALL,LPC "+
            //    " from VW_TSO_WISE_ORDER_SUMMARY " +
            //    " --Where TO_DATE(ORDER_DATE,'DD/MM/RRRR') Between TO_DATE('" + dateFormate.StringDateDdMonYYYY(model.FromDate) + "') AND TO_DATE ('" + dateFormate.StringDateDdMonYYYY(model.ToDate) + "') ";


            string Qry = "Select * from VW_TSO_WISE_ORDER_SUMMARY Where TO_DATE(ORDER_DATE,'DD/MM/RRRR') Between TO_DATE('" + dateFormate.StringDateDdMonYYYY(model.FromDate) + "') AND TO_DATE ('" + dateFormate.StringDateDdMonYYYY(model.ToDate) + "') ";

            if (HttpContext.Current.Session["TypeCode"].ToString() == "Z")
            {
                Qry = Qry + " And DIVISION_CODE='" + model.UserCode + "'";

                if (model.chkRSM == "chkTrue")
                {
                    Qry = Qry + " and REGION_CODE='" + model.RegionCode + "'";
                }
                if (model.chkASM == "chkTrue")
                {
                    Qry = Qry + " and AREA_CODE='" + model.AreaCode + "'";
                }
                if (model.chkTSO == "chkTrue")
                {
                    Qry = Qry + " And TERRITORY_CODE=" + model.TerritoryCode;
                }
            }
            if (HttpContext.Current.Session["TypeCode"].ToString() == "R")
            {
                Qry = Qry + " And REGION_CODE='" + model.UserCode + "'";

                if (model.chkASM == "chkTrue")
                {
                    Qry = Qry + " and AREA_CODE='" + model.AreaCode + "'";
                }
                if (model.chkTSO == "chkTrue")
                {
                    Qry = Qry + " And TERRITORY_CODE=" + model.TerritoryCode;
                }
            }
            if (HttpContext.Current.Session["TypeCode"].ToString() == "A")
            {
                Qry = Qry + " And AREA_CODE='" + model.UserCode + "' ";
                if (model.chkTSO == "chkTrue")
                {
                    Qry = Qry + " And TERRITORY_CODE=" + model.TerritoryCode;
                }

            }
            if (HttpContext.Current.Session["TypeCode"].ToString() == "T")
            {
                Qry = Qry + " And TERRITORY_CODE=" + model.UserCode;
            }

            Qry = Qry + " Order By  TO_DATE(ORDER_DATE,'DD/MM/RRRR')";
            DataTable dt;
            dt = dbHelper.GetDataTable(Qry);
            return dt;
        }

        //
        public DataTable DSMSalesOrderFN(DSMModel model)
        {
            try
            {
                if (HttpContext.Current.Session["TypeCode"].ToString() == "Z")
                {
                    model.DivisionCode = model.UserCode;
                    if (model.chkRSM != "chkTrue")
                    {
                         model.RegionCode=null;
                    }
                    if (model.chkASM != "chkTrue")
                    {
                        model.AreaCode = null;
                    }
                    if (model.chkTSO != "chkTrue")
                    {
                        model.TerritoryCode = null;
                    }
                }
                if (HttpContext.Current.Session["TypeCode"].ToString() == "R")
                {
                    model.RegionCode = model.UserCode;
                    if (model.chkASM != "chkTrue")
                    {
                        model.AreaCode = null;
                    }
                    if (model.chkTSO != "chkTrue")
                    {
                        model.TerritoryCode = null;
                    }
                }
                if (HttpContext.Current.Session["TypeCode"].ToString() == "A")
                {
                    model.AreaCode = model.UserCode;
                    if (model.chkTSO != "chkTrue")
                    {
                        model.TerritoryCode = null;
                    }
                }
                if (HttpContext.Current.Session["TypeCode"].ToString() == "T")
                {
                    model.TerritoryCode = model.UserCode;
                }
               

                //OracleConnection objConn = new OracleConnection(dbConnection.StringRead());
                //OracleCommand objCmd = new OracleCommand();
                //objCmd.Connection = objConn;
                //objCmd.CommandText = "FN_TSO_WISE_ORDER_SUMMARY";//"";

                //string d = HttpContext.Current.Session["DistributorCode"].ToString();
                //objCmd.CommandType = CommandType.StoredProcedure;
                //objCmd.Parameters.Add("P_START_DATE", OracleType.VarChar).Value = model.FromDate;
                //objCmd.Parameters.Add("P_END_DATE", OracleType.VarChar).Value = model.ToDate;
                //objCmd.Parameters.Add("P_DSM_CODE", OracleType.VarChar).Value = model.DivisionCode;
                //objCmd.Parameters.Add("P_RSM_CODE", OracleType.VarChar).Value = model.RegionCode;
                //objCmd.Parameters.Add("P_ASM_CODE", OracleType.VarChar).Value = model.AreaCode;
                //objCmd.Parameters.Add("P_TSO_CODE", OracleType.VarChar).Value = model.TerritoryCode;
                //objCmd.Parameters.Add("return_value", OracleType.Cursor).Direction = ParameterDirection.ReturnValue;
                //objConn.Open();
                //objCmd.ExecuteNonQuery();
                //OracleDataReader rdr = objCmd.ExecuteReader();
                //DataTable dt = new DataTable();


                //if (rdr.HasRows)
                //{
                //    dt.Load(rdr);

                //}
                //return dt;
                using (OracleConnection objConn = new OracleConnection(dbConnection.StringRead()))
                {
                    using (OracleCommand objCmd = new OracleCommand())
                    {
                        objCmd.Connection = objConn;
                        objCmd.CommandText = "FN_TSO_WISE_ORDER_SUMMARY";
                        objCmd.CommandType = CommandType.StoredProcedure;
                        objCmd.Parameters.Add("P_START_DATE", OracleType.VarChar).Value = model.FromDate;
                        objCmd.Parameters.Add("P_END_DATE", OracleType.VarChar).Value = model.ToDate;
                        objCmd.Parameters.Add("P_DSM_CODE", OracleType.VarChar).Value = model.DivisionCode ?? "ALL";
                        objCmd.Parameters.Add("P_RSM_CODE", OracleType.VarChar).Value = model.RegionCode == null ? "ALL" : model.RegionCode;
                        objCmd.Parameters.Add("P_ASM_CODE", OracleType.VarChar).Value = model.AreaCode == null ? "ALL" : model.AreaCode;
                        objCmd.Parameters.Add("P_TSO_CODE", OracleType.VarChar).Value = model.TerritoryCode == null ? "ALL" : model.TerritoryCode;
                        objCmd.Parameters.Add("return_value", OracleType.Cursor).Direction =
                        ParameterDirection.ReturnValue;

                        objConn.Open();
                        objCmd.ExecuteNonQuery();
                        OracleDataReader rdr = objCmd.ExecuteReader();
                        DataTable dt = new DataTable();
                        if (rdr.HasRows)
                        {
                            dt.Load(rdr);
                        }
                        return dt;
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

        }
        //
        //Ashiq created
        public DataTable DSM_TsoSalesAchieveFN(DSMModel model)
        {
            try
            {
                if (HttpContext.Current.Session["TypeCode"].ToString() == "Z")
                {
                    model.DivisionCode = model.UserCode;
                    if (model.chkRSM != "chkTrue")
                    {
                        model.RegionCode = null;
                    }
                    if (model.chkASM != "chkTrue")
                    {
                        model.AreaCode = null;
                    }
                    if (model.chkTSO != "chkTrue")
                    {
                        model.TerritoryCode = null;
                    }
                }
                if (HttpContext.Current.Session["TypeCode"].ToString() == "R")
                {
                    model.RegionCode = model.UserCode;
                    if (model.chkASM != "chkTrue")
                    {
                        model.AreaCode = null;
                    }
                    if (model.chkTSO != "chkTrue")
                    {
                        model.TerritoryCode = null;
                    }
                }
                if (HttpContext.Current.Session["TypeCode"].ToString() == "A")
                {
                    model.AreaCode = model.UserCode;
                    if (model.chkTSO != "chkTrue")
                    {
                        model.TerritoryCode = null;
                    }
                }
                if (HttpContext.Current.Session["TypeCode"].ToString() == "T")
                {
                    model.TerritoryCode = model.UserCode;
                }

                using (OracleConnection objConn = new OracleConnection(dbConnection.StringRead()))
                {
                    using (OracleCommand objCmd = new OracleCommand())
                    {
                        objCmd.Connection = objConn;
                        objCmd.CommandText = "FNC_DSM_TSO_SALES_ACHIV";
                        objCmd.CommandType = CommandType.StoredProcedure;
                        objCmd.Parameters.Add("vFROM_DATE", OracleType.VarChar).Value = model.FromDate;
                        objCmd.Parameters.Add("vTO_DATE", OracleType.VarChar).Value = model.ToDate;
                        objCmd.Parameters.Add("P_DIVISION_CODE", OracleType.VarChar).Value = model.DivisionCode ?? "ALL";
                        objCmd.Parameters.Add("P_REGION_CODE", OracleType.VarChar).Value = model.RegionCode == null ? "ALL" : model.RegionCode;
                        objCmd.Parameters.Add("P_AREA_CODE", OracleType.VarChar).Value = model.AreaCode == null ? "ALL" : model.AreaCode;
                        objCmd.Parameters.Add("P_TERRITORY_CODE", OracleType.VarChar).Value = model.TerritoryCode == null ? "ALL" : model.TerritoryCode;
                        objCmd.Parameters.Add("return_value", OracleType.Cursor).Direction =ParameterDirection.ReturnValue;
                        objConn.Open();
                        objCmd.ExecuteNonQuery();
                        OracleDataReader rdr = objCmd.ExecuteReader();
                        DataTable dt = new DataTable();
                        if (rdr.HasRows)
                        {
                            dt.Load(rdr);
                        }
                        return dt;
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

        }
        public DataTable DSM_TsoSalesAchieveFNLastMonth(DSMModel model)
        {
            try
            {
                if (HttpContext.Current.Session["TypeCode"].ToString() == "Z")
                {
                    model.DivisionCode = model.UserCode;
                    if (model.chkRSM != "chkTrue")
                    {
                        model.RegionCode = null;
                    }
                    if (model.chkASM != "chkTrue")
                    {
                        model.AreaCode = null;
                    }
                    if (model.chkTSO != "chkTrue")
                    {
                        model.TerritoryCode = null;
                    }
                }
                if (HttpContext.Current.Session["TypeCode"].ToString() == "R")
                {
                    model.RegionCode = model.UserCode;
                    if (model.chkASM != "chkTrue")
                    {
                        model.AreaCode = null;
                    }
                    if (model.chkTSO != "chkTrue")
                    {
                        model.TerritoryCode = null;
                    }
                }
                if (HttpContext.Current.Session["TypeCode"].ToString() == "A")
                {
                    model.AreaCode = model.UserCode;
                    if (model.chkTSO != "chkTrue")
                    {
                        model.TerritoryCode = null;
                    }
                }
                if (HttpContext.Current.Session["TypeCode"].ToString() == "T")
                {
                    model.TerritoryCode = model.UserCode;
                }

                using (OracleConnection objConn = new OracleConnection(dbConnection.StringRead()))
                {
                    using (OracleCommand objCmd = new OracleCommand())
                    {
                        objCmd.Connection = objConn;
                        objCmd.CommandText = "FN_DT_WISE_DSMTSO_SAL_ACH_PREV";
                        objCmd.CommandType = CommandType.StoredProcedure;
                        objCmd.Parameters.Add("vFROM_DATE", OracleType.VarChar).Value = model.FromDate;
                        objCmd.Parameters.Add("vTO_DATE", OracleType.VarChar).Value = model.ToDate;
                        objCmd.Parameters.Add("P_DIVISION_CODE", OracleType.VarChar).Value = model.DivisionCode ?? "ALL";
                        objCmd.Parameters.Add("P_REGION_CODE", OracleType.VarChar).Value = model.RegionCode == null ? "ALL" : model.RegionCode;
                        objCmd.Parameters.Add("P_AREA_CODE", OracleType.VarChar).Value = model.AreaCode == null ? "ALL" : model.AreaCode;
                        objCmd.Parameters.Add("P_TERRITORY_CODE", OracleType.VarChar).Value = model.TerritoryCode == null ? "ALL" : model.TerritoryCode;
                        objCmd.Parameters.Add("return_value", OracleType.Cursor).Direction = ParameterDirection.ReturnValue;
                        objConn.Open();
                        objCmd.ExecuteNonQuery();
                        OracleDataReader rdr = objCmd.ExecuteReader();
                        DataTable dt = new DataTable();
                        if (rdr.HasRows)
                        {
                            dt.Load(rdr);
                        }
                        return dt;
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

        }
        public DataTable DSMSales(DSMModel model)
        {

            string Qry = "Select DIVISION_CODE,DIVISION_NAME,REGION_CODE,REGION_NAME,AREA_CODE,AREA_NAME,TERRITORY_CODE,TERRITORY_NAME,DB_LOCATION,DB_LOCATION_DESC," +
                " CUSTOMER_CODE,CUSTOMER_NAME,EMPLOYEE_CODE,EMPLOYEE_NAME,PRODUCT_CODE,PRODUCT_NAME,PACK_SIZE,PRODUCT_PRICE, " +
                " Sum(INVOICE_QTY) INVOICE_QTY,Sum(INV_BONUS_QTY)INV_BONUS_QTY,Round(Sum(BONUS_PRICE_DISCOUNT),2)BONUS_PRICE_DISCOUNT,Sum(IMS_SALES_QTY) IMS_SALES_QTY, " +
                " Sum(IMS_BNS_QTY) IMS_BNS_QTY, Round(Sum(INVOICE_AMT),2)INVOICE_AMT, Sum(RETURN_SALES_QTY)RETURN_SALES_QTY, Sum(RETURN_BNS_QTY)RETURN_BNS_QTY," +
                " Round(Sum(RETURN_VALUE),2)RETURN_VALUE,Round(Sum(BNS_DISC_RET),2)BNS_DISC_RET, Round(Sum(IMS_SALES_VAL),2)IMS_SALES_VAL,Round(Sum(IMS_BNS_VAL),2)IMS_BNS_VAL," +
                " ROUND(Sum(NET_IMS),2)NET_IMS,Sum(TARGET_QTY)TARGET_QTY,Round(Sum(TARGET_VAL),2)TARGET_VAL,ROUND(Sum(IMS_SALES_QTY)*100/DECODE(Sum(TARGET_QTY),0,1,Sum(TARGET_QTY)) ,2)ACHIEVEMENT" +
                " from VW_CUSTOMER_WISE_SALES_ACHIV Where TO_DATE(INVOICE_DATE,'DD/MM/RRRR') Between TO_DATE('" + dateFormate.StringDateDdMonYYYY(model.FromDate) + "') AND TO_DATE ('" + dateFormate.StringDateDdMonYYYY(model.ToDate) + "') ";


            if (HttpContext.Current.Session["TypeCode"].ToString() == "Z")
            {
                Qry = Qry + " And DIVISION_CODE='" + model.UserCode + "'";

                if (model.chkRSM == "chkTrue")
                {
                    Qry = Qry + " and REGION_CODE='" + model.RegionCode + "'";
                }
                if (model.chkASM == "chkTrue")
                {
                    Qry = Qry + " and AREA_CODE='" + model.AreaCode + "'";
                }
                if (model.chkTSO == "chkTrue")
                {
                    Qry = Qry + " And TERRITORY_CODE=" + model.TerritoryCode;
                }
            }
            if (HttpContext.Current.Session["TypeCode"].ToString() == "R")
            {
                Qry = Qry + " And REGION_CODE=" + model.UserCode + "";

                if (model.chkASM == "chkTrue")
                {
                    Qry = Qry + " and AREA_CODE='" + model.AreaCode + "'";
                }
                if (model.chkTSO == "chkTrue")
                {
                    Qry = Qry + " And TERRITORY_CODE=" + model.TerritoryCode;
                }
            }
            if (HttpContext.Current.Session["TypeCode"].ToString() == "A")
            {
                Qry = Qry + " And AREA_CODE=" + model.UserCode + " ";
                if (model.chkTSO == "chkTrue")
                {
                    Qry = Qry + " And TERRITORY_CODE=" + model.TerritoryCode;
                }
            }
            if (HttpContext.Current.Session["TypeCode"].ToString() == "T")
            {
                Qry = Qry + " And TERRITORY_CODE=" + model.UserCode;
            }


            Qry = Qry + " Group by DIVISION_CODE,DIVISION_NAME,REGION_CODE,REGION_NAME,AREA_CODE,AREA_NAME,TERRITORY_CODE,TERRITORY_NAME,DB_LOCATION,DB_LOCATION_DESC, " +
               " CUSTOMER_CODE,CUSTOMER_NAME,EMPLOYEE_CODE,EMPLOYEE_NAME,PRODUCT_CODE,PRODUCT_NAME,PACK_SIZE,PRODUCT_PRICE";

            DataTable dt;
            dt = dbHelper.GetDataTable(Qry);
            return dt;
        }

        //-Ashiq-new datasource start
        public DataTable FNDSMPartyIMS(DSMModel model)
        {
            try
            {
                if (HttpContext.Current.Session["TypeCode"].ToString() == "Z")
                {
                    model.DivisionCode = model.UserCode;
                    if (model.chkRSM != "chkTrue")
                    {
                        model.RegionCode = null;
                    }
                    if (model.chkASM != "chkTrue")
                    {
                        model.AreaCode = null;
                    }
                    if (model.chkTSO != "chkTrue")
                    {
                        model.TerritoryCode = null;
                    }
                }
                if (HttpContext.Current.Session["TypeCode"].ToString() == "R")
                {
                    model.RegionCode = model.UserCode;
                    if (model.chkASM != "chkTrue")
                    {
                        model.AreaCode = null;
                    }
                    if (model.chkTSO != "chkTrue")
                    {
                        model.TerritoryCode = null;
                    }
                }
                if (HttpContext.Current.Session["TypeCode"].ToString() == "A")
                {
                    model.AreaCode = model.UserCode;
                    if (model.chkTSO != "chkTrue")
                    {
                        model.TerritoryCode = null;
                    }
                }
                if (HttpContext.Current.Session["TypeCode"].ToString() == "T")
                {
                    model.TerritoryCode = model.UserCode;
                }

                using (OracleConnection objConn = new OracleConnection(dbConnection.StringRead()))
                {
                    using (OracleCommand objCmd = new OracleCommand())
                    {
                        objCmd.Connection = objConn;
                        objCmd.CommandText = "FNC_DSM_TO_TSO_IMS_REPORT";
                        objCmd.CommandType = CommandType.StoredProcedure;
                        objCmd.Parameters.Add("vFROM_DATE", OracleType.VarChar).Value = model.FromDate;
                        objCmd.Parameters.Add("vTO_DATE", OracleType.VarChar).Value = model.ToDate;
                        objCmd.Parameters.Add("pUSER_ID", OracleType.VarChar).Value = model.UserCode ?? "ALL";
                        objCmd.Parameters.Add("pDSM_CODE", OracleType.VarChar).Value = model.DivisionCode ?? "ALL";
                        objCmd.Parameters.Add("pRSM_CODE", OracleType.VarChar).Value = model.RegionCode == null ? "ALL" : model.RegionCode;
                        objCmd.Parameters.Add("pASM_CODE", OracleType.VarChar).Value = model.AreaCode == null ? "ALL" : model.AreaCode;
                        objCmd.Parameters.Add("pTSO_CODE", OracleType.VarChar).Value = model.TerritoryCode == null ? "ALL" : model.TerritoryCode;
                        objCmd.Parameters.Add("return_value", OracleType.Cursor).Direction = ParameterDirection.ReturnValue;
                        objConn.Open();
                        objCmd.ExecuteNonQuery();
                        OracleDataReader rdr = objCmd.ExecuteReader();
                        DataTable dt = new DataTable();
                        if (rdr.HasRows)
                        {
                            dt.Load(rdr);
                        }
                        return dt;
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }
            //old start
            public DataTable DSMPartyIMS(DSMModel model)
        {

            DataTable dt = new DataTable();

            string Qry = " SELECT DIVISION_CODE,DIVISION_NAME,REGION_CODE,REGION_NAME,AREA_CODE,AREA_NAME,TERRITORY_CODE,TERRITORY_NAME,CUSTOMER_CODE,CUSTOMER_NAME," +
                " DB_LOCATION,DB_LOCATION_DESC,ROUTE_CODE,ROUTE_NAME,RETAILER_CODE,RETAILER_NAME,PRODUCT_CODE,PRODUCT_NAME,PACK_SIZE,UNIT_TP,TARGET_QTY,SALES_QTY,SALES_BONUS_QTY," +
                " BONUS_PRICE_DISCOUNT,REPLACE_QTY,RETURN_SALES_QTY,RETURN_BNS_QTY,IMS_SALES_QTY,IMS_BNS_QTY,INVOICE_AMT,RETURN_VALUE,BNS_DISC_RET,DISCOUNT_VAL,NET_IMS " +
                " FROM TB_DSM_TO_TSO_IMS_SALES " +
                " WHERE USER_ID='" + HttpContext.Current.Session["UserID"].ToString() + "' ";
            if (HttpContext.Current.Session["TypeCode"].ToString() == "Z")
            {
                model.DivisionCode = model.UserCode;
                model.chkDSM = "chkTrue";
                Qry = Qry + " And DIVISION_CODE='" + model.UserCode + "'";

                if (model.chkRSM == "chkTrue")
                {
                    Qry = Qry + " and REGION_CODE='" + model.RegionCode + "'";
                }
                if (model.chkASM == "chkTrue")
                {
                    Qry = Qry + " and AREA_CODE='" + model.AreaCode + "'";
                }
                if (model.chkTSO == "chkTrue")
                {
                    Qry = Qry + " And TERRITORY_CODE=" + model.TerritoryCode;
                }
            }
            if (HttpContext.Current.Session["TypeCode"].ToString() == "R")
            {
                model.RegionCode = model.UserCode;
                model.chkRSM = "chkTrue";
                Qry = Qry + " And REGION_CODE=" + model.UserCode + "";

                if (model.chkASM == "chkTrue")
                {
                    Qry = Qry + " and AREA_CODE='" + model.AreaCode + "'";
                }
                if (model.chkTSO == "chkTrue")
                {
                    Qry = Qry + " And TERRITORY_CODE=" + model.TerritoryCode;
                }
            }
            if (HttpContext.Current.Session["TypeCode"].ToString() == "A")
            {
                model.AreaCode = model.UserCode;
                model.chkASM = "chkTrue";
                Qry = Qry + " And AREA_CODE=" + model.UserCode + " ";
                if (model.chkTSO == "chkTrue")
                {
                    Qry = Qry + " And TERRITORY_CODE=" + model.TerritoryCode;
                }
            }
            if (HttpContext.Current.Session["TypeCode"].ToString() == "T")
            {
                model.TerritoryCode = model.UserCode;
                model.chkTSO = "chkTrue";
                Qry = Qry + " And TERRITORY_CODE=" + model.UserCode;
            }

            if (SPCommandExecute(model, "PRC_DSM_TO_TSO_IMS_REPORT"))
            {
                dt = dbHelper.GetDataTable(Qry);

            }
            return dt;
        }
        //old- end
        //-Ashiq-new datasource start-salesRegister
        public DataTable FNDSMSalesRegister(DSMModel model)
        {
            try
            {
                if (HttpContext.Current.Session["TypeCode"].ToString() == "Z")
                {
                    model.DivisionCode = model.UserCode;
                    if (model.chkRSM != "chkTrue")
                    {
                        model.RegionCode = null;
                    }
                    if (model.chkASM != "chkTrue")
                    {
                        model.AreaCode = null;
                    }
                    if (model.chkTSO != "chkTrue")
                    {
                        model.TerritoryCode = null;
                    }
                }
                if (HttpContext.Current.Session["TypeCode"].ToString() == "R")
                {
                    model.RegionCode = model.UserCode;
                    if (model.chkASM != "chkTrue")
                    {
                        model.AreaCode = null;
                    }
                    if (model.chkTSO != "chkTrue")
                    {
                        model.TerritoryCode = null;
                    }
                }
                if (HttpContext.Current.Session["TypeCode"].ToString() == "A")
                {
                    model.AreaCode = model.UserCode;
                    if (model.chkTSO != "chkTrue")
                    {
                        model.TerritoryCode = null;
                    }
                }
                if (HttpContext.Current.Session["TypeCode"].ToString() == "T")
                {
                    model.TerritoryCode = model.UserCode;
                }

                using (OracleConnection objConn = new OracleConnection(dbConnection.StringRead()))
                {
                    using (OracleCommand objCmd = new OracleCommand())
                    {
                        objCmd.Connection = objConn;
                        objCmd.CommandText = "FNC_DSM_TSO_WISE_SALES_REGISTR";
                        objCmd.CommandType = CommandType.StoredProcedure;
                        objCmd.Parameters.Add("vFROM_DATE", OracleType.VarChar).Value = model.FromDate;
                        objCmd.Parameters.Add("vTO_DATE", OracleType.VarChar).Value = model.ToDate;
                        objCmd.Parameters.Add("pDSM_CODE", OracleType.VarChar).Value = model.DivisionCode ?? "ALL";
                        objCmd.Parameters.Add("pRSM_CODE", OracleType.VarChar).Value = model.RegionCode == null ? "ALL" : model.RegionCode;
                        objCmd.Parameters.Add("pASM_CODE", OracleType.VarChar).Value = model.AreaCode == null ? "ALL" : model.AreaCode;
                        objCmd.Parameters.Add("pTSO_CODE", OracleType.VarChar).Value = model.TerritoryCode == null ? "ALL" : model.TerritoryCode;
                        objCmd.Parameters.Add("return_value", OracleType.Cursor).Direction = ParameterDirection.ReturnValue;
                        objConn.Open();
                        objCmd.ExecuteNonQuery();
                        OracleDataReader rdr = objCmd.ExecuteReader();
                        DataTable dt = new DataTable();
                        if (rdr.HasRows)
                        {
                            dt.Load(rdr);
                        }
                        return dt;
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }
        //old- start-SalesRegister
        public DataTable DSMSalesRegister(DSMModel model)
        {

            string Qry = "Select DIVISION_CODE,DIVISION_NAME,REGION_CODE,REGION_NAME,AREA_CODE,AREA_NAME,TERRITORY_CODE,TERRITORY_NAME," +
                   " CUSTOMER_CODE,CUSTOMER_NAME,MARKET_CODE,MARKET_NAME,Route_CODE,Route_NAME, " +
                   " Sum(INVOICE_AMOUNT) INVOICE_AMOUNT,Sum(RETURN_AMOUNT)RETURN_AMOUNT,Sum(NET_IMS) NET_IMS, " +
                   "      ROUND ( (Sum(NO_OF_ORDERING_OUTLET) / Sum(NO_OF_RETAILER)) * 100, 2) PROD_CALL,ROUND (Sum(NO_OF_ORDERING_SKU) / Sum(NO_OF_ORDERING_OUTLET), 2) LPC " +
                   " from VW_DSM_TSO_WISE_SALES_REGISTER Where TO_DATE(INVOICE_DATE,'DD/MM/RRRR') Between TO_DATE('" + dateFormate.StringDateDdMonYYYY(model.FromDate) + "') AND TO_DATE ('" + dateFormate.StringDateDdMonYYYY(model.ToDate) + "') ";


            if (HttpContext.Current.Session["TypeCode"].ToString() == "Z")
            {
                Qry = Qry + " And DIVISION_CODE='" + model.UserCode + "'";

                if (model.chkRSM == "chkTrue")
                {
                    Qry = Qry + " and REGION_CODE='" + model.RegionCode + "'";
                }
                if (model.chkASM == "chkTrue")
                {
                    Qry = Qry + " and AREA_CODE='" + model.AreaCode + "'";
                }
                if (model.chkTSO == "chkTrue")
                {
                    Qry = Qry + " And TERRITORY_CODE=" + model.TerritoryCode;
                }
            }
            if (HttpContext.Current.Session["TypeCode"].ToString() == "R")
            {
                Qry = Qry + " And REGION_CODE=" + model.UserCode + "";

                if (model.chkASM == "chkTrue")
                {
                    Qry = Qry + " and AREA_CODE='" + model.AreaCode + "'";
                }
                if (model.chkTSO == "chkTrue")
                {
                    Qry = Qry + " And TERRITORY_CODE=" + model.TerritoryCode;
                }
            }
            if (HttpContext.Current.Session["TypeCode"].ToString() == "A")
            {
                Qry = Qry + " And AREA_CODE=" + model.UserCode + " ";
                if (model.chkTSO == "chkTrue")
                {
                    Qry = Qry + " And TERRITORY_CODE=" + model.TerritoryCode;
                }
            }
            if (HttpContext.Current.Session["TypeCode"].ToString() == "T")
            {
                Qry = Qry + " And TERRITORY_CODE=" + model.UserCode;
            }


            Qry = Qry + " Group by  DIVISION_CODE,DIVISION_NAME,REGION_CODE,REGION_NAME,AREA_CODE,AREA_NAME,TERRITORY_CODE,TERRITORY_NAME,CUSTOMER_CODE,CUSTOMER_NAME,MARKET_CODE,MARKET_NAME,Route_CODE,Route_NAME";

            DataTable dt;
            dt = dbHelper.GetDataTable(Qry);
            return dt;
        }
        //old- end-SalesRegister

        public bool SPCommandExecute(DSMModel model, string SPName)
        {
            bool isTrue = false;
            using (OracleConnection oracleConnection = new OracleConnection(dbConnection.StringRead()))
            {
                string FromDate = dateFormate.StringDateDdMonYYYY(model.FromDate);
                string ToDate = dateFormate.StringDateDdMonYYYY(model.ToDate);

                //string dsm=model.DivisionCode??"";                
                //string rsm = model.RegionCode ?? "";
                //string asm = model.AreaCode ?? "";
                //string tso = model.TerritoryCode ?? "";

                //model.DivisionCode = model.chkDSM == "chkTrue" ? model.DivisionCode : "";
                //model.RegionCode = model.chkRSM == "chkTrue" ? model.RegionCode : "";
                //model.AreaCode = model.chkASM == "chkTrue" ? model.AreaCode : "";
                //model.TerritoryCode = model.chkTSO == "chkTrue" ? model.TerritoryCode : "";
                if (HttpContext.Current.Session["TypeCode"].ToString() == "Z")
                {
                    model.DivisionCode = model.UserCode;
                    if (model.chkRSM != "chkTrue")
                    {
                        model.RegionCode = null;
                    }
                    if (model.chkASM != "chkTrue")
                    {
                        model.AreaCode = null;
                    }
                    if (model.chkTSO != "chkTrue")
                    {
                        model.TerritoryCode = null;
                    }
                }
                if (HttpContext.Current.Session["TypeCode"].ToString() == "R")
                {
                    model.RegionCode = model.UserCode;
                    if (model.chkASM != "chkTrue")
                    {
                        model.AreaCode = null;
                    }
                    if (model.chkTSO != "chkTrue")
                    {
                        model.TerritoryCode = null;
                    }
                }
                if (HttpContext.Current.Session["TypeCode"].ToString() == "A")
                {
                    model.AreaCode = model.UserCode;
                    if (model.chkTSO != "chkTrue")
                    {
                        model.TerritoryCode = null;
                    }
                }
                if (HttpContext.Current.Session["TypeCode"].ToString() == "T")
                {
                    model.TerritoryCode = model.UserCode;
                }

                string Qry2 = "Exec " + SPName + " ('" + FromDate + "','" + ToDate + "','" + HttpContext.Current.Session["UserID"].ToString() + "','" + model.DivisionCode + "','" + model.RegionCode + "','" + model.AreaCode + "','" + model.TerritoryCode + "') ";

                OracleCommand oracleCommand = new OracleCommand();
                oracleCommand.Connection = oracleConnection;
                oracleCommand.CommandText = SPName;
                oracleCommand.CommandType = CommandType.StoredProcedure;
                oracleCommand.Parameters.Add("pFROM_DATE", OracleType.DateTime).Value = FromDate;
                oracleCommand.Parameters.Add("pTO_DATE", OracleType.DateTime).Value = ToDate;
                oracleCommand.Parameters.Add("pUSER_ID", OracleType.VarChar).Value = HttpContext.Current.Session["UserID"].ToString();
                oracleCommand.Parameters.Add("pDSM_CODE", OracleType.VarChar).Value = model.DivisionCode == null ? "ALL" : model.DivisionCode;
                oracleCommand.Parameters.Add("pRSM_CODE", OracleType.VarChar).Value = model.RegionCode == null ? "ALL" : model.RegionCode;
                oracleCommand.Parameters.Add("pASM_CODE", OracleType.VarChar).Value = model.AreaCode == null ? "ALL" : model.AreaCode;
                oracleCommand.Parameters.Add("pTSO_CODE", OracleType.VarChar).Value = model.TerritoryCode == null ? "ALL" : model.TerritoryCode;
                oracleConnection.Open();
                if (oracleCommand.ExecuteNonQuery() > 0)
                {
                    isTrue = true;
                }
            }
            return isTrue;
        }
        public DataTable DSMStockRegister(DSMModel model)
        {

            DataTable dt = new DataTable();
            string Qry = "SELECT * FROM TB_DSM_TO_TSO_STOCK_REGISTER WHERE USER_ID='" + HttpContext.Current.Session["UserID"].ToString() + "' ";
            if (HttpContext.Current.Session["TypeCode"].ToString() == "Z")
            {
                model.DivisionCode = model.UserCode;
                model.chkDSM = "chkTrue";
                Qry = Qry + " And DIVISION_CODE='" + model.UserCode + "'";

                if (model.chkRSM == "chkTrue")
                {
                    Qry = Qry + " and REGION_CODE='" + model.RegionCode + "'";
                }
                if (model.chkASM == "chkTrue")
                {
                    Qry = Qry + " and AREA_CODE='" + model.AreaCode + "'";
                }
                if (model.chkTSO == "chkTrue")
                {
                    Qry = Qry + " And TERRITORY_CODE=" + model.TerritoryCode;
                }
            }
            if (HttpContext.Current.Session["TypeCode"].ToString() == "R")
            {
                model.RegionCode = model.UserCode;
                model.chkRSM = "chkTrue";

                Qry = Qry + " And REGION_CODE=" + model.UserCode + "";

                if (model.chkASM == "chkTrue")
                {
                    Qry = Qry + " and AREA_CODE='" + model.AreaCode + "'";
                }
                if (model.chkTSO == "chkTrue")
                {
                    Qry = Qry + " And TERRITORY_CODE=" + model.TerritoryCode;
                }
            }
            if (HttpContext.Current.Session["TypeCode"].ToString() == "A")
            {
                model.AreaCode = model.UserCode;
                model.chkASM = "chkTrue";
                Qry = Qry + " And AREA_CODE=" + model.UserCode + " ";
                if (model.chkTSO == "chkTrue")
                {
                    Qry = Qry + " And TERRITORY_CODE=" + model.TerritoryCode;
                }
            }
            if (HttpContext.Current.Session["TypeCode"].ToString() == "T")
            {
                model.chkTSO = "chkTrue";
                model.TerritoryCode = model.UserCode;
                Qry = Qry + " And TERRITORY_CODE=" + model.UserCode;
            }

            if (SPCommandExecute(model, "PRC_DSM_TO_TSO_STOCK_REGISTER"))
            {
                dt = dbHelper.GetDataTable(Qry);

            }


            return dt;
        }

        public DataTable DSMStoTSOStockRegisterwithTarget(DSMModel model)
        {

            DataTable dt = new DataTable();

            string Qry = " SELECT DIVISION_CODE, DIVISION_NAME,REGION_CODE,REGION_NAME,AREA_CODE,AREA_NAME,TERRITORY_CODE,TERRITORY_NAME,DB_LOCATION,CUSTOMER_CODE,CUSTOMER_NAME,ADDRESS,PRODUCT_CODE, " +
                         " PRODUCT_NAME,PACK_SIZE,UNIT_TP,OPENING_STOCK_QTY, RECEIVE_QTY, REPLACE_RECEIVE_QTY, PREVIOUS_RETURN_RECEIVE_QTY, RETURN_RECEIVE_QTY,PREV_REPLACE_RET_RECEIVE_QTY, " +
                         " REPLACE_RET_RECEIVE_QTY,GAIN_QTY,TOTAL_IN_QTY, ISSUED_QTY, REPLACE_ISSUED_QTY, DISPATCH_QTY, BONUS_QTY, TRADE_BONUS_QTY, COMBO_BONUS_QTY,LOSS_QTY,  " +
                         " REQUI_RETURN_QTY,TRANSFER_ISSUED_QTY, TOTAL_OUT_QTY, CLOSING_QTY,(CLOSING_QTY*UNIT_TP)CLOSING_VALUE, CUST_PROD_WISE_TARGET_QTY " +
                         " FROM MV_DIST_STK_SAL_TAR Where 1=1 ";
               //"  WHERE   ";
               //(CUSTOMER_CODE='ALL')
               //      AND  (DIVISION_CODE =:DIVISION_CODE OR :DIVISION_CODE='ALL')
               //      AND  (REGION_CODE   =:REGION_CODE OR :REGION_CODE='ALL')
               //      AND  (AREA_CODE     =:AREA_CODE OR :AREA_CODE='ALL')
               //      AND  (TERRITORY_CODE=:TERRITORY_CODE OR :TERRITORY_CODE='ALL')
               //      ORDER BY DIVISION_CODE, REGION_CODE,AREA_CODE,TERRITORY_CODE,CUSTOMER_CODE,PRODUCT_CODE;

            if (HttpContext.Current.Session["TypeCode"].ToString() == "Z")
            {
                //model.DivisionCode = model.UserCode;
                
                if(model.chkDSM == "chkTrue"){
                    Qry = Qry + " AND DIVISION_CODE='" + model.UserCode + "'";
                }

                if (model.chkRSM == "chkTrue")
                {
                    Qry = Qry + " and REGION_CODE='" + model.RegionCode + "'";
                }
       
                if (model.chkASM == "chkTrue")
                {
                    Qry = Qry + " and AREA_CODE='" + model.AreaCode + "'";
                }
                if (model.chkTSO == "chkTrue")
                {
                    Qry = Qry + " And TERRITORY_CODE='" + model.TerritoryCode + "'";
                }
            } 
            if (HttpContext.Current.Session["TypeCode"].ToString() == "R")
            {
                model.RegionCode = model.UserCode;
                model.chkRSM = "chkTrue";

                Qry = Qry + " And REGION_CODE=" + model.UserCode + "";

                if (model.chkASM == "chkTrue")
                {
                    Qry = Qry + " and AREA_CODE='" + model.AreaCode + "'";
                }
                if (model.chkTSO == "chkTrue")
                {
                    Qry = Qry + " And TERRITORY_CODE=" + model.TerritoryCode;
                }
            }
            if (HttpContext.Current.Session["TypeCode"].ToString() == "A")
            {
                model.AreaCode = model.UserCode;
                model.chkASM = "chkTrue";
                Qry = Qry + " And AREA_CODE=" + model.UserCode + " ";
                if (model.chkTSO == "chkTrue")
                {
                    Qry = Qry + " And TERRITORY_CODE=" + model.TerritoryCode;
                }
            }
            if (HttpContext.Current.Session["TypeCode"].ToString() == "T")
            {
                model.chkTSO = "chkTrue";
                model.TerritoryCode = model.UserCode;
                Qry = Qry + " And TERRITORY_CODE=" + model.UserCode;
            }
            Qry = Qry + " ORDER BY DIVISION_CODE, REGION_CODE,AREA_CODE,TERRITORY_CODE,CUSTOMER_CODE,PRODUCT_CODE ";

            dt = dbHelper.GetDataTable(Qry);
            return dt;


        }

        public DataTable DSMTSOReplacementStockRegister(DSMModel model)
        {

            DataTable dt = new DataTable();

            string Qry = " SELECT  DIVISION_CODE,DIVISION_NAME,REGION_CODE,REGION_NAME,AREA_CODE,AREA_NAME,TERRITORY_CODE,TERRITORY_NAME,DB_LOCATION,CUSTOMER_CODE,CUSTOMER_NAME,ADDRESS,PRODUCT_CODE, " +
                         " PRODUCT_NAME,PACK_SIZE,UNIT_TP,OPENING_REPLACE_QTY, REPLACE_RECV_RET_QTY, TRANSFER_ISSUED_QTY,TOTAL_QTY,REPLACE_RETURN_QTY,REPLACE_FACTORY_QTY,TOTAL_DEDUCT_QTY,CLOSING_REPLACE_QTY,(CLOSING_REPLACE_QTY*UNIT_TP) CLOSING_REPLACE_VALUE " +
                         " FROM  MV_DIST_REPLACE_STK_TRANS Where 1=1 "; 
                         

            if (HttpContext.Current.Session["TypeCode"].ToString() == "Z")
            {
                //model.DivisionCode = model.UserCode;

                if (model.chkDSM == "chkTrue")
                {
                    Qry = Qry + " AND DIVISION_CODE='" + model.UserCode + "'";
                }

                if (model.chkRSM == "chkTrue")
                {
                    Qry = Qry + " and REGION_CODE='" + model.RegionCode + "'";
                }

                if (model.chkASM == "chkTrue")
                {
                    Qry = Qry + " and AREA_CODE='" + model.AreaCode + "'";
                }

                if (model.chkTSO == "chkTrue")
                {
                    Qry = Qry + " And TERRITORY_CODE='" + model.TerritoryCode + "'";
                }

            }
            if (HttpContext.Current.Session["TypeCode"].ToString() == "R")
            {
                model.RegionCode = model.UserCode;
                model.chkRSM = "chkTrue";

                Qry = Qry + " And REGION_CODE=" + model.UserCode + "";

                if (model.chkASM == "chkTrue")
                {
                    Qry = Qry + " and AREA_CODE='" + model.AreaCode + "'";
                }
                if (model.chkTSO == "chkTrue")
                {
                    Qry = Qry + " And TERRITORY_CODE=" + model.TerritoryCode;
                }
            }
            if (HttpContext.Current.Session["TypeCode"].ToString() == "A")
            {
                model.AreaCode = model.UserCode;
                model.chkASM = "chkTrue";
                Qry = Qry + " And AREA_CODE=" + model.UserCode + " ";
                if (model.chkTSO == "chkTrue")
                {
                    Qry = Qry + " And TERRITORY_CODE=" + model.TerritoryCode;
                }
            }
            if (HttpContext.Current.Session["TypeCode"].ToString() == "T")
            {
                model.chkTSO = "chkTrue";
                model.TerritoryCode = model.UserCode;
                Qry = Qry + " And TERRITORY_CODE=" + model.UserCode;
            }

            Qry = Qry + " ORDER BY DIVISION_CODE,REGION_CODE ,AREA_CODE, TERRITORY_CODE,CUSTOMER_CODE,PRODUCT_CODE ";

            dt = dbHelper.GetDataTable(Qry);
            return dt;


        }

        //Ashiq Created
        public DataTable DSMStoTSOProductBonusSlabAdjustmentReport(DSMModel model)
        {

            DataTable dt = new DataTable();
            string Qry = "SELECT DIVISION_CODE, DIVISION_NAME, REGION_CODE, REGION_NAME, AREA_CODE, AREA_NAME, TERRITORY_CODE, TERRITORY_NAME, DB_LOCATION_NAME, CUSTOMER_CODE, CUSTOMER_NAME, " +
                "MARKET_CODE, MARKET_NAME, ROUTE_CODE, ROUTE_NAME, RETAILER_CODE, RETAILER_NAME,CATEGORY_CODE, CATEGORY_NAME,  PRODUCT_CODE, PRODUCT_NAME, PACK_SIZE, UNIT_TP, BONUS_SLAB_TYPE, NORMAL_DEC_SLAB, " +
                "PREV_TOTAL_IMS_QTY, ISSUED_QTY, RETURN_QTY, TOTAL_IMS_QTY, NORMAL_IMS_QTY, IMS_NORMAL_BNS_QTY, SLAB_IMS_QTY, IMS_SLAB_BNS_QTY, BONUS_RATIO, ADJUSTABLE_SLAB FROM TB_DIV_TO_RET_PROD_SLAB_RPT " +
                " WHERE USER_ID='" + HttpContext.Current.Session["UserID"].ToString() + "' ";
            if (HttpContext.Current.Session["TypeCode"].ToString() == "Z")
            {
                model.DivisionCode = model.UserCode;
                model.chkDSM = "chkTrue";
                Qry = Qry + " And DIVISION_CODE='" + model.UserCode + "'";

                if (model.chkRSM == "chkTrue")
                {
                    Qry = Qry + " and REGION_CODE='" + model.RegionCode + "'";
                }
                if (model.chkASM == "chkTrue")
                {
                    Qry = Qry + " and AREA_CODE='" + model.AreaCode + "'";
                }
                if (model.chkTSO == "chkTrue")
                {
                    Qry = Qry + " And TERRITORY_CODE=" + model.TerritoryCode;
                }
            }
            if (HttpContext.Current.Session["TypeCode"].ToString() == "R")
            {
                model.RegionCode = model.UserCode;
                model.chkRSM = "chkTrue";

                Qry = Qry + " And REGION_CODE=" + model.UserCode + "";

                if (model.chkASM == "chkTrue")
                {
                    Qry = Qry + " and AREA_CODE='" + model.AreaCode + "'";
                }
                if (model.chkTSO == "chkTrue")
                {
                    Qry = Qry + " And TERRITORY_CODE=" + model.TerritoryCode;
                }
            }
            if (HttpContext.Current.Session["TypeCode"].ToString() == "A")
            {
                model.AreaCode = model.UserCode;
                model.chkASM = "chkTrue";
                Qry = Qry + " And AREA_CODE=" + model.UserCode + " ";
                if (model.chkTSO == "chkTrue")
                {
                    Qry = Qry + " And TERRITORY_CODE=" + model.TerritoryCode;
                }
            }
            if (HttpContext.Current.Session["TypeCode"].ToString() == "T")
            {
                model.chkTSO = "chkTrue";
                model.TerritoryCode = model.UserCode;
                Qry = Qry + " And TERRITORY_CODE=" + model.UserCode;
            }

            if (SPCommandExecuteNew(model, "PRC_DIV_TO_RET_PROD_SLAB_RPT"))
            {
                dt = dbHelper.GetDataTable(Qry);

            }


            return dt;
        }
        public DataTable DistributorProductBonusClaimReport(DSMModel model)
        {

            DataTable dt = new DataTable();
            string Qry = "SELECT  DIVISION_CODE, DIVISION_NAME, REGION_CODE, REGION_NAME, AREA_CODE, AREA_NAME, TERRITORY_CODE, TERRITORY_NAME, DB_LOCATION_NAME, CUSTOMER_CODE, CUSTOMER_NAME, CATEGORY_CODE, " +
                "CATEGORY_NAME, PRODUCT_CODE, PRODUCT_NAME, PACK_SIZE, UNIT_TP, BONUS_SLAB_TYPE, NORMAL_DEC_SLAB, SUM(NVL(PREV_TOTAL_IMS_QTY, 0))PREV_TOTAL_IMS_QTY, SUM(NVL(ISSUED_QTY, 0))ISSUED_QTY, SUM(NVL(RETURN_QTY, 0))RETURN_QTY, " +
                "SUM(NVL(TOTAL_IMS_QTY, 0))TOTAL_IMS_QTY, SUM(NVL(NORMAL_IMS_QTY, 0))NORMAL_IMS_QTY, SUM(NVL(IMS_NORMAL_BNS_QTY, 0))IMS_NORMAL_BNS_QTY, SUM(NVL(SLAB_IMS_QTY, 0))SLAB_IMS_QTY, SUM(NVL(IMS_SLAB_BNS_QTY, 0))IMS_SLAB_BNS_QTY ,SUM(NVL(BONUS_RATIO, 0))BONUS_RATIO,SUM(NVL(ADJUSTABLE_SLAB, 0))ADJUSTABLE_SLAB FROM TB_DIV_TO_RET_PROD_SLAB_RPT " +
                " WHERE USER_ID='" + HttpContext.Current.Session["UserID"].ToString() + "'" +
                " And TERRITORY_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";

            Qry = Qry + " GROUP BY DIVISION_CODE, DIVISION_NAME, REGION_CODE, REGION_NAME, AREA_CODE, AREA_NAME, TERRITORY_CODE, TERRITORY_NAME, DB_LOCATION_NAME, CUSTOMER_CODE, CUSTOMER_NAME, PRODUCT_CODE, PRODUCT_NAME, PACK_SIZE, UNIT_TP, CATEGORY_CODE, CATEGORY_NAME, BONUS_SLAB_TYPE, NORMAL_DEC_SLAB ";

            if (SPCommandExecuteNew(model, "PRC_DIV_TO_RET_PROD_SLAB_RPT"))
            {
                dt = dbHelper.GetDataTable(Qry);

            }

            return dt;
        }
        public DataTable CategoryBrandWiseProductBonusSlabAdjustment(DSMModel model)
        {

            DataTable dt = new DataTable();
            string Qry = "SELECT  M.DB_LOCATION_NAME, M.CUSTOMER_CODE, M.CUSTOMER_NAME,P.BRAND_CODE, B.BRAND_NAME, M.CATEGORY_CODE, M.CATEGORY_NAME,  M.PRODUCT_CODE, M.PRODUCT_NAME, M.PACK_SIZE, M.UNIT_TP, M.BONUS_SLAB_TYPE, M.NORMAL_DEC_SLAB, " +
                "SUM(NVL(M.PREV_TOTAL_IMS_QTY, 0))PREV_TOTAL_IMS_QTY,SUM(NVL(M.ISSUED_QTY, 0))ISSUED_QTY, SUM(NVL(M.RETURN_QTY, 0))RETURN_QTY,  SUM(NVL(M.TOTAL_IMS_QTY, 0))TOTAL_IMS_QTY, SUM(NVL(M.NORMAL_IMS_QTY, 0))NORMAL_IMS_QTY, SUM(NVL(M.IMS_NORMAL_BNS_QTY, 0))IMS_NORMAL_BNS_QTY, SUM(NVL(M.SLAB_IMS_QTY, 0))SLAB_IMS_QTY, SUM(NVL(M.IMS_SLAB_BNS_QTY, 0))IMS_SLAB_BNS_QTY , SUM(NVL(M.BONUS_RATIO, 0))BONUS_RATIO,SUM(NVL(M.ADJUSTABLE_SLAB, 0))ADJUSTABLE_SLAB " +
                " FROM TB_DIV_TO_RET_PROD_SLAB_RPT M, PRODUCT_INFO P, BRAND_INFO B " +
                " WHERE M.USER_ID='" + HttpContext.Current.Session["UserID"].ToString() + "'" +
               // " And M.TERRITORY_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'" +
                " AND  M.PRODUCT_CODE = P.PRODUCT_CODE AND P.BRAND_CODE = B.BRAND_CODE ";

            Qry = Qry + " GROUP BY  M.DB_LOCATION_NAME, M.CUSTOMER_CODE, M.CUSTOMER_NAME, M.PRODUCT_CODE, M.PRODUCT_NAME, M.PACK_SIZE, M.UNIT_TP,P.BRAND_CODE,B.BRAND_NAME, M.CATEGORY_CODE, M.CATEGORY_NAME, M.BONUS_SLAB_TYPE, M.NORMAL_DEC_SLAB ";

            if (SPCommandExecuteNew(model, "PRC_DIV_TO_RET_PROD_SLAB_RPT"))
            {
                dt = dbHelper.GetDataTable(Qry);

            }

            return dt;
        }
        public DataTable CategoryWiseOrderSalesAnalysis(DSMModel model)
        {

            DataTable dt = new DataTable();
            string Qry = "SELECT  DIVISION_CODE, DIVISION_NAME, REGION_CODE, REGION_NAME, AREA_CODE, AREA_NAME, TERRITORY_CODE, TERRITORY_NAME, DB_LOCATION_CODE,DB_LOCATION_DESC, CUSTOMER_CODE, CUSTOMER_NAME, " +
               "MARKET_CODE,MARKET_NAME, TOT_RETAILER,PRODUCT_CATEGORY,PRODUCT_CATEGORY_NAME, PRODUCT_CODE, PRODUCT_NAME, PACK_SIZE,NUMERIC_DIST,AVG_SOAP_ORDER_QTY,AVG_SALES_QTY_PER_INV,RET_AVG_SALES_PER_MONTH " +
               " FROM CAT_WISE_ORD_SALE_ANA_DSM_TSO " +
               " WHERE USER_ID='" + HttpContext.Current.Session["UserID"].ToString() + "'";
              // " And TERRITORY_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";

            Qry = Qry + " GROUP BY DIVISION_CODE, DIVISION_NAME, REGION_CODE, REGION_NAME, AREA_CODE, AREA_NAME, TERRITORY_CODE, TERRITORY_NAME,DB_LOCATION_CODE, DB_LOCATION_DESC, CUSTOMER_CODE, CUSTOMER_NAME,MARKET_CODE,MARKET_NAME,TOT_RETAILER,PRODUCT_CATEGORY,PRODUCT_CATEGORY_NAME, PRODUCT_CODE, PRODUCT_NAME, PACK_SIZE, NUMERIC_DIST, AVG_SOAP_ORDER_QTY, AVG_SALES_QTY_PER_INV, RET_AVG_SALES_PER_MONTH ";

            if (SPCommandExecuteCategoryWiseOrderSalesAnalysis(model, "PRC_CAT_WISE_ORD_SALE_DSM_TSO"))
            {
                dt = dbHelper.GetDataTable(Qry);

            }

            return dt;
        }
        public DataTable DivisionAndProductWiseLiftingFN(DSMModel model)
        {
            try
            {
                if (HttpContext.Current.Session["TypeCode"].ToString() == "Z")
                {
                    model.DivisionCode = model.UserCode;
                    if (model.chkRSM != "chkTrue")
                    {
                        model.RegionCode = null;
                    }
                    if (model.chkASM != "chkTrue")
                    {
                        model.AreaCode = null;
                    }
                    if (model.chkTSO != "chkTrue")
                    {
                        model.TerritoryCode = null;
                    }
                }
                if (HttpContext.Current.Session["TypeCode"].ToString() == "R")
                {
                    model.RegionCode = model.UserCode;
                    if (model.chkASM != "chkTrue")
                    {
                        model.AreaCode = null;
                    }
                    if (model.chkTSO != "chkTrue")
                    {
                        model.TerritoryCode = null;
                    }
                }
                if (HttpContext.Current.Session["TypeCode"].ToString() == "A")
                {
                    model.AreaCode = model.UserCode;
                    if (model.chkTSO != "chkTrue")
                    {
                        model.TerritoryCode = null;
                    }
                }
                if (HttpContext.Current.Session["TypeCode"].ToString() == "T")
                {
                    model.TerritoryCode = model.UserCode;
                }

                using (OracleConnection objConn = new OracleConnection(dbConnection.StringRead()))
                {
                    using (OracleCommand objCmd = new OracleCommand())
                    {
                        objCmd.Connection = objConn;
                        if (HttpContext.Current.Session["TypeCode"].ToString() == "A")
                        {
                            objCmd.CommandText = "FNC_AREA_PROD_WISE_LIFTING_QTY";
                        }
                        else if (HttpContext.Current.Session["TypeCode"].ToString() == "T")
                        {
                            objCmd.CommandText = "FNC_TERR_PROD_WISE_LIFTING_QTY";
                        }
                        else
                        {
                            objCmd.CommandText = "FNC_DIV_PROD_WISE_LIFTING_QTY";
                        }

                        objCmd.CommandType = CommandType.StoredProcedure;
                        objCmd.Parameters.Add("vP_FROM_DATE", OracleType.VarChar).Value = model.FromDate;
                        objCmd.Parameters.Add("vP_TO_DATE", OracleType.VarChar).Value = model.ToDate;
                        objCmd.Parameters.Add("P_DIVISION_CODE", OracleType.VarChar).Value = model.DivisionCode ?? "ALL";
                        objCmd.Parameters.Add("P_REGION_CODE", OracleType.VarChar).Value = model.RegionCode == null ? "ALL" : model.RegionCode;
                        objCmd.Parameters.Add("P_AREA_CODE", OracleType.VarChar).Value = model.AreaCode == null ? "ALL" : model.AreaCode;
                        objCmd.Parameters.Add("P_TERRITORY_CODE", OracleType.VarChar).Value = model.TerritoryCode == null ? "ALL" : model.TerritoryCode;
                        objCmd.Parameters.Add("P_CATEGORY_CODE", OracleType.VarChar).Value = model.CategoryCode == null ? "" : model.CategoryCode;
                        objCmd.Parameters.Add("return_value", OracleType.Cursor).Direction = ParameterDirection.ReturnValue;
                        objConn.Open();
                        objCmd.ExecuteNonQuery();
                        OracleDataReader rdr = objCmd.ExecuteReader();
                        DataTable dt = new DataTable();
                        if (rdr.HasRows)
                        {
                            dt.Load(rdr);
                        }
                        return dt;
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

        }

        public DataTable DivisionAndProductWiseLiftingValueFN(DSMModel model)
        {
            try
            {
              

         

                if (HttpContext.Current.Session["TypeCode"].ToString() == "Z")
                {
                    model.DivisionCode = model.UserCode;
                    if (model.chkRSM != "chkTrue")
                    {
                        model.RegionCode = null;
                    }
                    if (model.chkASM != "chkTrue")
                    {
                        model.AreaCode = null;
                    }
                    if (model.chkTSO != "chkTrue")
                    {
                        model.TerritoryCode = null;
                    }
                }
                if (HttpContext.Current.Session["TypeCode"].ToString() == "R")
                {
                    model.RegionCode = model.UserCode;
                    if (model.chkASM != "chkTrue")
                    {
                        model.AreaCode = null;
                    }
                    if (model.chkTSO != "chkTrue")
                    {
                        model.TerritoryCode = null;
                    }
                }
                if (HttpContext.Current.Session["TypeCode"].ToString() == "A")
                {
                    model.AreaCode = model.UserCode;
                    if (model.chkTSO != "chkTrue")
                    {
                        model.TerritoryCode = null;
                    }
                }
                if (HttpContext.Current.Session["TypeCode"].ToString() == "T")
                {
                    model.TerritoryCode = model.UserCode;
                }

                using (OracleConnection objConn = new OracleConnection(dbConnection.StringRead()))
                {
                    using (OracleCommand objCmd = new OracleCommand())
                    {
                        objCmd.Connection = objConn;
                        if (HttpContext.Current.Session["TypeCode"].ToString() == "A")
                        {
                            objCmd.CommandText = "FNC_AREA_PROD_WISE_LIFTING_VAL";
                        }
                        else if (HttpContext.Current.Session["TypeCode"].ToString() == "T")
                        {
                            objCmd.CommandText = "FNC_TERR_PROD_WISE_LIFTING_VAL";
                        }
                        else
                        {
                            objCmd.CommandText = "FNC_DIV_PROD_WISE_LIFTING_VAL";
                        }

                        objCmd.CommandType = CommandType.StoredProcedure;
                        objCmd.Parameters.Add("vP_FROM_DATE", OracleType.Char).Value =  model.FromDate;
                        objCmd.Parameters.Add("vP_TO_DATE", OracleType.VarChar).Value =  model.ToDate;
                        objCmd.Parameters.Add("P_DIVISION_CODE", OracleType.VarChar).Value = model.DivisionCode==null ? "ALL":model.DivisionCode;
                        objCmd.Parameters.Add("P_REGION_CODE", OracleType.VarChar).Value = model.RegionCode == null ? "ALL" : model.RegionCode;
                        objCmd.Parameters.Add("P_AREA_CODE", OracleType.VarChar).Value = model.AreaCode == null ? "ALL" : model.AreaCode;
                        objCmd.Parameters.Add("P_TERRITORY_CODE", OracleType.VarChar).Value = model.TerritoryCode == null ? "ALL" : model.TerritoryCode;
                        objCmd.Parameters.Add("P_CATEGORY_CODE", OracleType.VarChar).Value = model.CategoryCode == null ? "" : model.CategoryCode;
                        objCmd.Parameters.Add("return_value", OracleType.Cursor).Direction = ParameterDirection.ReturnValue;
                        objConn.Open();
                        objCmd.ExecuteNonQuery();
                        OracleDataReader rdr = objCmd.ExecuteReader();
                        DataTable dt = new DataTable();
                        if (rdr.HasRows)
                        {
                            dt.Load(rdr);
                        }
                        return dt;
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

        }
        public DataTable DivisionToCustomerAndProductWiseLiftingFN(DSMModel model)
        {
            try
            {
                if (HttpContext.Current.Session["TypeCode"].ToString() == "Z")
                {
                    model.DivisionCode = model.UserCode;
                    if (model.chkRSM != "chkTrue")
                    {
                        model.RegionCode = null;
                    }
                    if (model.chkASM != "chkTrue")
                    {
                        model.AreaCode = null;
                    }
                    if (model.chkTSO != "chkTrue")
                    {
                        model.TerritoryCode = null;
                    }
                }
                if (HttpContext.Current.Session["TypeCode"].ToString() == "R")
                {
                    model.RegionCode = model.UserCode;
                    if (model.chkASM != "chkTrue")
                    {
                        model.AreaCode = null;
                    }
                    if (model.chkTSO != "chkTrue")
                    {
                        model.TerritoryCode = null;
                    }
                }
                if (HttpContext.Current.Session["TypeCode"].ToString() == "A")
                {
                    model.AreaCode = model.UserCode;
                    if (model.chkTSO != "chkTrue")
                    {
                        model.TerritoryCode = null;
                    }
                }
                if (HttpContext.Current.Session["TypeCode"].ToString() == "T")
                {
                    model.TerritoryCode = model.UserCode;
                }

                using (OracleConnection objConn = new OracleConnection(dbConnection.StringRead()))
                {
                    using (OracleCommand objCmd = new OracleCommand())
                    {
                        objCmd.Connection = objConn;

                        objCmd.CommandText = "FNC_DIV_PROD_WISE_LIFT_DTL_QTY";
                        objCmd.CommandType = CommandType.StoredProcedure;
                        objCmd.Parameters.Add("vP_FROM_DATE", OracleType.VarChar).Value = model.FromDate;
                        objCmd.Parameters.Add("vP_TO_DATE", OracleType.VarChar).Value = model.ToDate;
                        objCmd.Parameters.Add("P_DIVISION_CODE", OracleType.VarChar).Value = model.DivisionCode ?? "ALL";
                        objCmd.Parameters.Add("P_REGION_CODE", OracleType.VarChar).Value = model.RegionCode == null ? "ALL" : model.RegionCode;
                        objCmd.Parameters.Add("P_AREA_CODE", OracleType.VarChar).Value = model.AreaCode == null ? "ALL" : model.AreaCode;
                        objCmd.Parameters.Add("P_TERRITORY_CODE", OracleType.VarChar).Value = model.TerritoryCode == null ? "ALL" : model.TerritoryCode;
                        objCmd.Parameters.Add("P_CATEGORY_CODE", OracleType.VarChar).Value = model.CategoryCode == null ? "" : model.CategoryCode;
                        objCmd.Parameters.Add("return_value", OracleType.Cursor).Direction = ParameterDirection.ReturnValue;
                        objConn.Open();
                        objCmd.ExecuteNonQuery();
                        OracleDataReader rdr = objCmd.ExecuteReader();
                        DataTable dt = new DataTable();
                        if (rdr.HasRows)
                        {
                            dt.Load(rdr);
                        }
                        return dt;
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

        }

        public DataTable DivisionToCustomerAndProductWiseLiftingValueFN(DSMModel model)
        {
            try
            {
                if (HttpContext.Current.Session["TypeCode"].ToString() == "Z")
                {
                    model.DivisionCode = model.UserCode;
                    if (model.chkRSM != "chkTrue")
                    {
                        model.RegionCode = null;
                    }
                    if (model.chkASM != "chkTrue")
                    {
                        model.AreaCode = null;
                    }
                    if (model.chkTSO != "chkTrue")
                    {
                        model.TerritoryCode = null;
                    }
                }
                if (HttpContext.Current.Session["TypeCode"].ToString() == "R")
                {
                    model.RegionCode = model.UserCode;
                    if (model.chkASM != "chkTrue")
                    {
                        model.AreaCode = null;
                    }
                    if (model.chkTSO != "chkTrue")
                    {
                        model.TerritoryCode = null;
                    }
                }
                if (HttpContext.Current.Session["TypeCode"].ToString() == "A")
                {
                    model.AreaCode = model.UserCode;
                    if (model.chkTSO != "chkTrue")
                    {
                        model.TerritoryCode = null;
                    }
                }
                if (HttpContext.Current.Session["TypeCode"].ToString() == "T")
                {
                    model.TerritoryCode = model.UserCode;
                }

                using (OracleConnection objConn = new OracleConnection(dbConnection.StringRead()))
                {
                    using (OracleCommand objCmd = new OracleCommand())
                    {
                        objCmd.Connection = objConn;

                        objCmd.CommandText = "FNC_DIV_PROD_WISE_LIFT_DTL_VAL";
                        objCmd.CommandType = CommandType.StoredProcedure;
                        objCmd.Parameters.Add("vP_FROM_DATE", OracleType.VarChar).Value = model.FromDate;
                        objCmd.Parameters.Add("vP_TO_DATE", OracleType.VarChar).Value = model.ToDate;
                        objCmd.Parameters.Add("P_DIVISION_CODE", OracleType.VarChar).Value = model.DivisionCode ?? "ALL";
                        objCmd.Parameters.Add("P_REGION_CODE", OracleType.VarChar).Value = model.RegionCode == null ? "ALL" : model.RegionCode;
                        objCmd.Parameters.Add("P_AREA_CODE", OracleType.VarChar).Value = model.AreaCode == null ? "ALL" : model.AreaCode;
                        objCmd.Parameters.Add("P_TERRITORY_CODE", OracleType.VarChar).Value = model.TerritoryCode == null ? "ALL" : model.TerritoryCode;
                        objCmd.Parameters.Add("P_CATEGORY_CODE", OracleType.VarChar).Value = model.CategoryCode == null ? "" : model.CategoryCode;
                        objCmd.Parameters.Add("return_value", OracleType.Cursor).Direction = ParameterDirection.ReturnValue;
                        objConn.Open();
                        objCmd.ExecuteNonQuery();
                        OracleDataReader rdr = objCmd.ExecuteReader();
                        DataTable dt = new DataTable();
                        if (rdr.HasRows)
                        {
                            dt.Load(rdr);
                        }
                        return dt;
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

        }
        //public DataTable DivisionToCustomerAndProductWiseLiftingValueFN(DSMModel model)
        //{
        //    try
        //    {
        //        if (HttpContext.Current.Session["TypeCode"].ToString() == "Z")
        //        {
        //            model.DivisionCode = model.UserCode;
        //            if (model.chkRSM != "chkTrue")
        //            {
        //                model.RegionCode = null;
        //            }
        //            if (model.chkASM != "chkTrue")
        //            {
        //                model.AreaCode = null;
        //            }
        //            if (model.chkTSO != "chkTrue")
        //            {
        //                model.TerritoryCode = null;
        //            }
        //        }
        //        if (HttpContext.Current.Session["TypeCode"].ToString() == "R")
        //        {
        //            model.RegionCode = model.UserCode;
        //            if (model.chkASM != "chkTrue")
        //            {
        //                model.AreaCode = null;
        //            }
        //            if (model.chkTSO != "chkTrue")
        //            {
        //                model.TerritoryCode = null;
        //            }
        //        }
        //        if (HttpContext.Current.Session["TypeCode"].ToString() == "A")
        //        {
        //            model.AreaCode = model.UserCode;
        //            if (model.chkTSO != "chkTrue")
        //            {
        //                model.TerritoryCode = null;
        //            }
        //        }
        //        if (HttpContext.Current.Session["TypeCode"].ToString() == "T")
        //        {
        //            model.TerritoryCode = model.UserCode;
        //        }

        //        using (OracleConnection objConn = new OracleConnection(dbConnection.StringRead()))
        //        {
        //            using (OracleCommand objCmd = new OracleCommand())
        //            {
        //                objCmd.Connection = objConn;

        //                objCmd.CommandText = "FNC_DIV_PROD_WISE_LIFT_DTL_VAL";
        //                objCmd.CommandType = CommandType.StoredProcedure;
        //                objCmd.Parameters.Add("vP_FROM_DATE", OracleType.VarChar).Value = model.FromDate;
        //                objCmd.Parameters.Add("vP_TO_DATE", OracleType.VarChar).Value = model.ToDate;
        //                objCmd.Parameters.Add("P_DIVISION_CODE", OracleType.VarChar).Value = model.DivisionCode ?? "ALL";
        //                objCmd.Parameters.Add("P_REGION_CODE", OracleType.VarChar).Value = model.RegionCode == null ? "ALL" : model.RegionCode;
        //                objCmd.Parameters.Add("P_AREA_CODE", OracleType.VarChar).Value = model.AreaCode == null ? "ALL" : model.AreaCode;
        //                objCmd.Parameters.Add("P_TERRITORY_CODE", OracleType.VarChar).Value = model.TerritoryCode == null ? "ALL" : model.TerritoryCode;
        //                objCmd.Parameters.Add("P_CATEGORY_CODE", OracleType.VarChar).Value = model.CategoryCode == null ? "" : model.CategoryCode;
        //                objCmd.Parameters.Add("return_value", OracleType.Cursor).Direction = ParameterDirection.ReturnValue;
        //                objConn.Open();
        //                objCmd.ExecuteNonQuery();
        //                OracleDataReader rdr = objCmd.ExecuteReader();
        //                DataTable dt = new DataTable();
        //                if (rdr.HasRows)
        //                {
        //                    dt.Load(rdr);
        //                }
        //                return dt;
        //            }
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        Console.WriteLine(e);
        //        throw;
        //    }

        //}

        public DataTable DivisionToCustomerAndProductWiseLiftingTonFN(DSMModel model)
        {
            try
            {
                if (HttpContext.Current.Session["TypeCode"].ToString() == "Z")
                {
                    model.DivisionCode = model.UserCode;
                    if (model.chkRSM != "chkTrue")
                    {
                        model.RegionCode = null;
                    }
                    if (model.chkASM != "chkTrue")
                    {
                        model.AreaCode = null;
                    }
                    if (model.chkTSO != "chkTrue")
                    {
                        model.TerritoryCode = null;
                    }
                }
                if (HttpContext.Current.Session["TypeCode"].ToString() == "R")
                {
                    model.RegionCode = model.UserCode;
                    if (model.chkASM != "chkTrue")
                    {
                        model.AreaCode = null;
                    }
                    if (model.chkTSO != "chkTrue")
                    {
                        model.TerritoryCode = null;
                    }
                }
                if (HttpContext.Current.Session["TypeCode"].ToString() == "A")
                {
                    model.AreaCode = model.UserCode;
                    if (model.chkTSO != "chkTrue")
                    {
                        model.TerritoryCode = null;
                    }
                }
                if (HttpContext.Current.Session["TypeCode"].ToString() == "T")
                {
                    model.TerritoryCode = model.UserCode;
                }

                using (OracleConnection objConn = new OracleConnection(dbConnection.StringRead()))
                {
                    using (OracleCommand objCmd = new OracleCommand())
                    {
                        objCmd.Connection = objConn;

                        objCmd.CommandText = "FNC_DIV_PROD_WISE_LIFT_DTL_TON";
                        objCmd.CommandType = CommandType.StoredProcedure;
                        objCmd.Parameters.Add("vP_FROM_DATE", OracleType.VarChar).Value = model.FromDate;
                        objCmd.Parameters.Add("vP_TO_DATE", OracleType.VarChar).Value = model.ToDate;
                        objCmd.Parameters.Add("P_DIVISION_CODE", OracleType.VarChar).Value = model.DivisionCode ?? "ALL";
                        objCmd.Parameters.Add("P_REGION_CODE", OracleType.VarChar).Value = model.RegionCode == null ? "ALL" : model.RegionCode;
                        objCmd.Parameters.Add("P_AREA_CODE", OracleType.VarChar).Value = model.AreaCode == null ? "ALL" : model.AreaCode;
                        objCmd.Parameters.Add("P_TERRITORY_CODE", OracleType.VarChar).Value = model.TerritoryCode == null ? "ALL" : model.TerritoryCode;
                        objCmd.Parameters.Add("P_CATEGORY_CODE", OracleType.VarChar).Value = model.CategoryCode == null ? "" : model.CategoryCode;
                        objCmd.Parameters.Add("return_value", OracleType.Cursor).Direction = ParameterDirection.ReturnValue;
                        objConn.Open();
                        objCmd.ExecuteNonQuery();
                        OracleDataReader rdr = objCmd.ExecuteReader();
                        DataTable dt = new DataTable();
                        if (rdr.HasRows)
                        {
                            dt.Load(rdr);
                        }
                        return dt;
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

        }
        public DataTable DivisionAndProductWiseLiftingTonFN(DSMModel model)
        {
            try
            {
                if (HttpContext.Current.Session["TypeCode"].ToString() == "Z")
                {
                    model.DivisionCode = model.UserCode;
                    if (model.chkRSM != "chkTrue")
                    {
                        model.RegionCode = null;
                    }
                    if (model.chkASM != "chkTrue")
                    {
                        model.AreaCode = null;
                    }
                    if (model.chkTSO != "chkTrue")
                    {
                        model.TerritoryCode = null;
                    }
                }
                if (HttpContext.Current.Session["TypeCode"].ToString() == "R")
                {
                    model.RegionCode = model.UserCode;
                    if (model.chkASM != "chkTrue")
                    {
                        model.AreaCode = null;
                    }
                    if (model.chkTSO != "chkTrue")
                    {
                        model.TerritoryCode = null;
                    }
                }
                if (HttpContext.Current.Session["TypeCode"].ToString() == "A")
                {
                    model.AreaCode = model.UserCode;
                    if (model.chkTSO != "chkTrue")
                    {
                        model.TerritoryCode = null;
                    }
                }
                if (HttpContext.Current.Session["TypeCode"].ToString() == "T")
                {
                    model.TerritoryCode = model.UserCode;
                }

                using (OracleConnection objConn = new OracleConnection(dbConnection.StringRead()))
                {
                    using (OracleCommand objCmd = new OracleCommand())
                    {
                        objCmd.Connection = objConn;
                        if (HttpContext.Current.Session["TypeCode"].ToString() == "A")
                        {
                            objCmd.CommandText = "FNC_AREA_PROD_WISE_LIFTING_TON";
                        }
                        else if (HttpContext.Current.Session["TypeCode"].ToString() == "T")
                        {
                            objCmd.CommandText = "FNC_TERR_PROD_WISE_LIFTING_TON";
                        }
                        else
                        {
                            objCmd.CommandText = "FNC_DIV_PROD_WISE_LIFTING_TON";
                        }

                        objCmd.CommandType = CommandType.StoredProcedure;
                        objCmd.Parameters.Add("vP_FROM_DATE", OracleType.VarChar).Value = model.FromDate;
                        objCmd.Parameters.Add("vP_TO_DATE", OracleType.VarChar).Value = model.ToDate;
                        objCmd.Parameters.Add("P_DIVISION_CODE", OracleType.VarChar).Value = model.DivisionCode ?? "ALL";
                        objCmd.Parameters.Add("P_REGION_CODE", OracleType.VarChar).Value = model.RegionCode == null ? "ALL" : model.RegionCode;
                        objCmd.Parameters.Add("P_AREA_CODE", OracleType.VarChar).Value = model.AreaCode == null ? "ALL" : model.AreaCode;
                        objCmd.Parameters.Add("P_TERRITORY_CODE", OracleType.VarChar).Value = model.TerritoryCode == null ? "ALL" : model.TerritoryCode;
                        objCmd.Parameters.Add("P_CATEGORY_CODE", OracleType.VarChar).Value = model.CategoryCode == null ? "" : model.CategoryCode;
                        objCmd.Parameters.Add("return_value", OracleType.Cursor).Direction = ParameterDirection.ReturnValue;
                        objConn.Open();
                        objCmd.ExecuteNonQuery();
                        OracleDataReader rdr = objCmd.ExecuteReader();
                        DataTable dt = new DataTable();
                        if (rdr.HasRows)
                        {
                            dt.Load(rdr);
                        }
                        return dt;
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

        }
        public bool SPCommandExecuteNew(DSMModel model, string SPName)
        {
            bool isTrue = false;
            using (OracleConnection oracleConnection = new OracleConnection(dbConnection.StringRead()))
            {
                string FromDate = dateFormate.StringDateDdMonYYYY(model.FromDate);
                string ToDate = dateFormate.StringDateDdMonYYYY(model.ToDate);

                //model.DivisionCode = model.chkDSM == "chkTrue" ? model.DivisionCode : "";
                //model.RegionCode = model.chkRSM == "chkTrue" ? model.RegionCode : "";
                //model.AreaCode = model.chkASM == "chkTrue" ? model.AreaCode : "";
                //model.TerritoryCode = model.chkTSO == "chkTrue" ? model.TerritoryCode : "";
                if (HttpContext.Current.Session["TypeCode"].ToString() == "Z")
                {
                    model.DivisionCode = model.UserCode;
                    if (model.chkRSM != "chkTrue")
                    {
                        model.RegionCode = "ALL";
                    }
                    if (model.chkASM != "chkTrue")
                    {
                        model.AreaCode = "ALL";
                    }
                    if (model.chkTSO != "chkTrue")
                    {
                        model.TerritoryCode = "ALL";
                    }
                }
                if (HttpContext.Current.Session["TypeCode"].ToString() == "R")
                {
                    model.RegionCode = model.UserCode;
                    if (model.chkASM != "chkTrue")
                    {
                        model.AreaCode = "ALL";
                    }
                    if (model.chkTSO != "chkTrue")
                    {
                        model.TerritoryCode = "ALL";
                    }
                }
                if (HttpContext.Current.Session["TypeCode"].ToString() == "A")
                {
                    model.AreaCode = model.UserCode;
                    if (model.chkTSO != "chkTrue")
                    {
                        model.TerritoryCode = "ALL";
                    }
                }
                if (HttpContext.Current.Session["TypeCode"].ToString() == "T")
                {
                    model.TerritoryCode = model.UserCode;
                }

                string Qry2 = "Exec " + SPName + " ('" + FromDate + "','" + ToDate + "','" + HttpContext.Current.Session["UserID"].ToString() + "','" + model.DivisionCode + "','" + model.RegionCode + "','" + model.AreaCode + "','" + model.TerritoryCode + "','ALL') ";

                OracleCommand oracleCommand = new OracleCommand();
                oracleCommand.Connection = oracleConnection;
                oracleCommand.CommandText = SPName;
                oracleCommand.CommandType = CommandType.StoredProcedure;
                /*
                  pFROM_DATE date, 
                  pTO_DATE    date, 
                  pDSM_CODE   VARCHAR2,
                  pRSM_CODE   VARCHAR2,
                  pASM_CODE   VARCHAR2,
                  pTSO_CODE   VARCHAR2,
                  pCUST_CODE  VARCHAR2
                 */
                oracleCommand.Parameters.Add("pFROM_DATE", OracleType.DateTime).Value = FromDate;
                oracleCommand.Parameters.Add("pTO_DATE", OracleType.DateTime).Value = ToDate;
                oracleCommand.Parameters.Add("pUSER_ID", OracleType.VarChar).Value = HttpContext.Current.Session["UserID"].ToString();
                oracleCommand.Parameters.Add("pDSM_CODE", OracleType.VarChar).Value = model.DivisionCode == null ? "ALL" : model.DivisionCode;
                oracleCommand.Parameters.Add("pRSM_CODE", OracleType.VarChar).Value = model.RegionCode == null ? "ALL" : model.RegionCode;
                oracleCommand.Parameters.Add("pASM_CODE", OracleType.VarChar).Value = model.AreaCode == null ? "ALL" : model.AreaCode;
                oracleCommand.Parameters.Add("pTSO_CODE", OracleType.VarChar).Value = model.TerritoryCode == null ? "ALL" : model.TerritoryCode;
                oracleCommand.Parameters.Add("pCUST_CODE", OracleType.VarChar).Value = "ALL";
                oracleConnection.Open();
                if (oracleCommand.ExecuteNonQuery() > 0)
                {
                    isTrue = true;
                }
            }
            return isTrue;
        }
        public bool SPCommandExecuteCategoryWiseOrderSalesAnalysis(DSMModel model, string SPName)
        {
            bool isTrue = false;
            using (OracleConnection oracleConnection = new OracleConnection(dbConnection.StringRead()))
            {
                string FromDate = dateFormate.StringDateDdMonYYYY(model.FromDate);
                string ToDate = dateFormate.StringDateDdMonYYYY(model.ToDate);

                //model.DivisionCode = model.chkDSM == "chkTrue" ? model.DivisionCode : "";
                //model.RegionCode = model.chkRSM == "chkTrue" ? model.RegionCode : "";
                //model.AreaCode = model.chkASM == "chkTrue" ? model.AreaCode : "";
                //model.TerritoryCode = model.chkTSO == "chkTrue" ? model.TerritoryCode : "";
                if (HttpContext.Current.Session["TypeCode"].ToString() == "Z")
                {
                    model.DivisionCode = model.UserCode;
                    if (model.chkRSM != "chkTrue")
                    {
                        model.RegionCode = "ALL";
                    }
                    if (model.chkASM != "chkTrue")
                    {
                        model.AreaCode = "ALL";
                    }
                    if (model.chkTSO != "chkTrue")
                    {
                        model.TerritoryCode = "ALL";
                    }
                }
                if (HttpContext.Current.Session["TypeCode"].ToString() == "R")
                {
                    model.RegionCode = model.UserCode;
                    if (model.chkASM != "chkTrue")
                    {
                        model.AreaCode = "ALL";
                    }
                    if (model.chkTSO != "chkTrue")
                    {
                        model.TerritoryCode = "ALL";
                    }
                }
                if (HttpContext.Current.Session["TypeCode"].ToString() == "A")
                {
                    model.AreaCode = model.UserCode;
                    if (model.chkTSO != "chkTrue")
                    {
                        model.TerritoryCode = "ALL";
                    }
                }
                if (HttpContext.Current.Session["TypeCode"].ToString() == "T")
                {
                    model.TerritoryCode = model.UserCode;
                }
                model.CategoryCode = model.chkCategory == "chkTrue" ? model.CategoryCode : "";

                string Qry2 = "Exec " + SPName + " ('" + FromDate + "','" + ToDate + "','" + model.DivisionCode + "','" + model.RegionCode + "','" + model.AreaCode + "','" + model.TerritoryCode + "','ALL','" + model.CategoryCode + "','" + HttpContext.Current.Session["UserID"].ToString() + "') ";

                OracleCommand oracleCommand = new OracleCommand();
                oracleCommand.Connection = oracleConnection;
                oracleCommand.CommandText = SPName;
                oracleCommand.CommandType = CommandType.StoredProcedure;
               
                oracleCommand.Parameters.Add("P_FROM_DATE", OracleType.DateTime).Value = FromDate;
                oracleCommand.Parameters.Add("P_TO_DATE", OracleType.DateTime).Value = ToDate;
                oracleCommand.Parameters.Add("P_DSM_CODE", OracleType.VarChar).Value = model.DivisionCode == null ?  "ALL" : model.DivisionCode;
                oracleCommand.Parameters.Add("P_RSM_CODE", OracleType.VarChar).Value = model.RegionCode == null ? "ALL" : model.RegionCode;
                oracleCommand.Parameters.Add("P_ASM_CODE", OracleType.VarChar).Value = model.AreaCode == null ? "ALL" : model.AreaCode;
                oracleCommand.Parameters.Add("P_TSO_CODE", OracleType.VarChar).Value = model.TerritoryCode == null ? "ALL" : model.TerritoryCode;
                oracleCommand.Parameters.Add("P_CUST_CODE", OracleType.VarChar).Value = "ALL";
                oracleCommand.Parameters.Add("P_CATEGORY_CODE", OracleType.VarChar).Value = model.CategoryCode == null ? "ALL" : model.CategoryCode ?? "";
                oracleCommand.Parameters.Add("P_USER_ID", OracleType.VarChar).Value = HttpContext.Current.Session["UserID"].ToString();

                oracleConnection.Open();
                if (oracleCommand.ExecuteNonQuery() > 0)
                {
                    isTrue = true;
                }
            }
            return isTrue;
        }



    }
}