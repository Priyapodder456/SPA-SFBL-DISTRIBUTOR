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
    public class SalesRegisterRequisitionDAO
    {
        DateFormate dateFormate = new DateFormate();
        DBHelper dbHelper = new DBHelper();
        DBConnection dbConnection = new DBConnection();


        public DataTable GetStockRegisterData(SalesRegisterReportModel model)
        {
            DataTable dt = new DataTable();
            OracleConnection oracleConnection = new OracleConnection(dbConnection.StringRead());

            if (model.chkDateBetween == "chkTrue")
            {
               string FromDate = dateFormate.StringDateDdMonYYYY(model.FromDate);
               string ToDate = dateFormate.StringDateDdMonYYYY(model.ToDate);

                OracleCommand oracleCommand = new OracleCommand();
                oracleCommand.Connection = oracleConnection;
                oracleCommand.CommandText = "PRC_SALES_REGISTER";
                oracleCommand.CommandType = CommandType.StoredProcedure;
                oracleCommand.Parameters.Add("pCUSTOMER_CODE", OracleType.VarChar).Value = model.Distributor;
                oracleCommand.Parameters.Add("pFROM_DATE", OracleType.DateTime).Value = FromDate;
                oracleCommand.Parameters.Add("pTO_DATE", OracleType.DateTime).Value =ToDate;
                oracleConnection.Open();

                if (oracleCommand.ExecuteNonQuery() > 0)
                {
                    string query = "SELECT * FROM TR_SALES_REGISTER WHERE CUSTOMER_CODE='" + model.Distributor + "' ORDER BY PRODUCT_CODE";
                    dt = dbHelper.GetDataTable(query);
                }
            }
            oracleConnection.Close();
            return dt;
        }

        public DataTable GetStockRegisterReplacementData(SalesRegisterReportModel model)
        {
            DataTable dt = new DataTable();
            OracleConnection oracleConnection = new OracleConnection(dbConnection.StringRead());

            if (model.chkDateBetween == "chkTrue")
            {
                string FromDate = dateFormate.StringDateDdMonYYYY(model.FromDate);
                string ToDate = dateFormate.StringDateDdMonYYYY(model.ToDate);

                OracleCommand oracleCommand = new OracleCommand();
                oracleCommand.Connection = oracleConnection;
                oracleCommand.CommandText = "PRC_SALES_REGISTER";
                oracleCommand.CommandType = CommandType.StoredProcedure;
                oracleCommand.Parameters.Add("pCUSTOMER_CODE", OracleType.VarChar).Value = model.Distributor;
                oracleCommand.Parameters.Add("pFROM_DATE", OracleType.DateTime).Value = FromDate;
                oracleCommand.Parameters.Add("pTO_DATE", OracleType.DateTime).Value = ToDate;
                oracleConnection.Open();

                if (oracleCommand.ExecuteNonQuery() > 0)
                {
                    string query = "SELECT * FROM TR_SALES_REGISTER WHERE CUSTOMER_CODE='" + model.Distributor + "' order by PRODUCT_CODE";
                    dt = dbHelper.GetDataTable(query);
                }
            }
            oracleConnection.Close();
            return dt;
        }

        public DataTable GetStockRegisterwithTargetData(SalesRegisterReportModel model)
        {
            DataTable dt = new DataTable();
            OracleConnection oracleConnection = new OracleConnection(dbConnection.StringRead());
            model.Distributor = HttpContext.Current.Session["DistributorCode"].ToString();
            model.UserID = HttpContext.Current.Session["UserID"].ToString();

            //if (model.chkDateBetween == "chkTrue")
            //{
            //    string FromDate = dateFormate.StringDateDdMonYYYY(model.FromDate);
            //    string ToDate = dateFormate.StringDateDdMonYYYY(model.ToDate);

            //    OracleCommand oracleCommand = new OracleCommand();
            //    oracleCommand.Connection = oracleConnection;
            //    oracleCommand.CommandText = "PRC_DIST_STK_SAL_TAR";
            //    oracleCommand.CommandType = CommandType.StoredProcedure;
            //    oracleCommand.Parameters.Add("pUSER_ID", OracleType.VarChar).Value = model.UserID;
            //    oracleCommand.Parameters.Add("pFROM_DATE", OracleType.DateTime).Value = FromDate;
            //    oracleCommand.Parameters.Add("pTO_DATE", OracleType.DateTime).Value = ToDate;

            //    oracleCommand.Parameters.Add("pDIVISION_CODE", OracleType.VarChar).Value = "ALL";
            //    oracleCommand.Parameters.Add("pREGION_CODE", OracleType.VarChar).Value = "ALL";
            //    oracleCommand.Parameters.Add("pAREA_CODE", OracleType.VarChar).Value = "ALL";
            //    oracleCommand.Parameters.Add("pTERRITORY_CODE", OracleType.VarChar).Value = "ALL";
            //    oracleCommand.Parameters.Add("pCUSTOMER_CODE", OracleType.VarChar).Value = model.Distributor;
            //    oracleConnection.Open();

            //    if (oracleCommand.ExecuteNonQuery() > 0)
            //    {
            //        string query = "SELECT * FROM TEMP_DIST_STK_SAL_TAR WHERE CUSTOMER_CODE='" + model.Distributor + "' AND USER_ID ='"+ model.UserID +"' order by PRODUCT_CODE";
            //        dt = dbHelper.GetDataTable(query);
            //    }
            //}
            string query = " SELECT     DIVISION_CODE, DIVISION_NAME,REGION_CODE,REGION_NAME,AREA_CODE,AREA_NAME,TERRITORY_CODE,TERRITORY_NAME,DB_LOCATION,CUSTOMER_CODE,CUSTOMER_NAME,ADDRESS,PRODUCT_CODE, " +
                                " PRODUCT_NAME,PACK_SIZE,UNIT_TP,OPENING_STOCK_QTY, RECEIVE_QTY, REPLACE_RECEIVE_QTY, PREVIOUS_RETURN_RECEIVE_QTY, RETURN_RECEIVE_QTY,PREV_REPLACE_RET_RECEIVE_QTY, " +
                                " REPLACE_RET_RECEIVE_QTY,GAIN_QTY,TOTAL_IN_QTY, ISSUED_QTY, REPLACE_ISSUED_QTY, DISPATCH_QTY, BONUS_QTY,DISPLAY_BONUS_QTY,TRADE_BONUS_QTY, COMBO_BONUS_QTY,LOSS_QTY, " +
                                " REQUI_RETURN_QTY,TRANSFER_ISSUED_QTY, TOTAL_OUT_QTY, CLOSING_QTY,(CLOSING_QTY*UNIT_TP)CLOSING_VALUE, CUST_PROD_WISE_TARGET_QTY" +
                                " FROM MV_DIST_STK_SAL_TAR " +
                                " WHERE   (CUSTOMER_CODE = '"+model.Distributor+"') "+
                                //" AND  (DIVISION_CODE ='ALL')" +
                                //" AND  (REGION_CODE   ='ALL')" +
                                //" AND  (AREA_CODE     ='ALL')" +
                                //"AND  (TERRITORY_CODE='ALL')" +
                                " ORDER BY DIVISION_CODE, REGION_CODE,AREA_CODE,TERRITORY_CODE,CUSTOMER_CODE,PRODUCT_CODE ";

            dt = dbHelper.GetDataTable(query);
            //oracleConnection.Close();
            return dt;
        }

        public DataTable GetReplacementStockRegisterData(SalesRegisterReportModel model)
        {
            DataTable dt = new DataTable();
            OracleConnection oracleConnection = new OracleConnection(dbConnection.StringRead());
            model.Distributor = HttpContext.Current.Session["DistributorCode"].ToString();
            model.UserID = HttpContext.Current.Session["UserID"].ToString();

            //if (model.chkDateBetween == "chkTrue")
            //{
            //    string FromDate = dateFormate.StringDateDdMonYYYY(model.FromDate);
            //    string ToDate = dateFormate.StringDateDdMonYYYY(model.ToDate);

            //    OracleCommand oracleCommand = new OracleCommand();
            //    oracleCommand.Connection = oracleConnection;
            //    oracleCommand.CommandText = "PRC_DIST_REPLACE_STK_TRANS";
            //    oracleCommand.CommandType = CommandType.StoredProcedure;
            //    oracleCommand.Parameters.Add("pUSER_ID", OracleType.VarChar).Value = model.UserID;
            //    oracleCommand.Parameters.Add("pFROM_DATE", OracleType.DateTime).Value = FromDate;
            //    oracleCommand.Parameters.Add("pTO_DATE", OracleType.DateTime).Value = ToDate;
            //    oracleCommand.Parameters.Add("pDIVISION_CODE", OracleType.VarChar).Value = "ALL";
            //    oracleCommand.Parameters.Add("pREGION_CODE", OracleType.VarChar).Value = "ALL";
            //    oracleCommand.Parameters.Add("pAREA_CODE", OracleType.VarChar).Value = "ALL";
            //    oracleCommand.Parameters.Add("pTERRITORY_CODE", OracleType.VarChar).Value = "ALL";
            //    oracleCommand.Parameters.Add("pCUSTOMER_CODE", OracleType.VarChar).Value = model.Distributor;
            //    oracleConnection.Open();

            //    if (oracleCommand.ExecuteNonQuery() > 0)
            //    {
            //        string query = "SELECT * FROM TEMP_DIST_REPLACE_STK_TRANS WHERE CUSTOMER_CODE='" + model.Distributor + "' AND USER_ID ='" + model.UserID + "' order by PRODUCT_CODE";
            //        dt = dbHelper.GetDataTable(query);
            //    }
            //}

            string query = " SELECT   DIVISION_CODE,DIVISION_NAME,REGION_CODE,REGION_NAME,AREA_CODE,AREA_NAME,TERRITORY_CODE,TERRITORY_NAME,DB_LOCATION,CUSTOMER_CODE,CUSTOMER_NAME,ADDRESS,PRODUCT_CODE, "+
                           " PRODUCT_NAME,PACK_SIZE,UNIT_TP,OPENING_REPLACE_QTY, REPLACE_RECV_RET_QTY, TRANSFER_ISSUED_QTY,TOTAL_QTY,REPLACE_RETURN_QTY,REPLACE_FACTORY_QTY,TOTAL_DEDUCT_QTY,CLOSING_REPLACE_QTY,(CLOSING_REPLACE_QTY*UNIT_TP) CLOSING_REPLACE_VALUE "+
                           " FROM    MV_DIST_REPLACE_STK_TRANS "+
                 " WHERE   (CUSTOMER_CODE ='" + model.Distributor + "') " +  
                 //" AND  (DIVISION_CODE ='ALL') "+
                 //" AND  (REGION_CODE  ='ALL') "+
                 //" AND  (AREA_CODE ='ALL') "+
                 //" AND  (TERRITORY_CODE='ALL') "+
                 " ORDER BY DIVISION_CODE,REGION_CODE ,AREA_CODE, TERRITORY_CODE,CUSTOMER_CODE,PRODUCT_CODE";
            dt = dbHelper.GetDataTable(query);
            //oracleConnection.Close();
            return dt;
        }

        public DataTable GetRequisitionReceivedData(SalesRegisterReportModel model)
        {
            string query = "SELECT * FROM VR_DIS_CHALLAN_RECEIVED WHERE CUSTOMER_CODE='" + model.Distributor + "' ";
            DataTable dt = new DataTable();
            if (model.chkDateBetween == "chkTrue")
            {
                string FromDate = dateFormate.StringDateDdMonYYYY(model.FromDate);
                string ToDate = dateFormate.StringDateDdMonYYYY(model.ToDate);
                query =query +"   and To_Date(REQUISITION_DATE,'dd-mon-rrrr') between '" + FromDate + "' and '" + ToDate + "'";
            }
            query = query + " ORDER BY PRODUCT_CODE ";
            dt = dbHelper.GetDataTable(query);
            return dt;
        }


        public List<RouteRetailerMappingModel> GetRoutes()
        {

            string query = "Select Distinct ROUTE_CODE,ROUTE_NAME from VW_RETAILER_TRADE_OFFER WHERE DISTRIBUTOR_CODE ='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";
            List<RouteRetailerMappingModel> routeList = new List<RouteRetailerMappingModel>();

            using (OracleConnection con = new OracleConnection(dbConnection.StringRead()))
            {
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                OracleDataReader rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    RouteRetailerMappingModel model = new RouteRetailerMappingModel();
                    model.RouteCode = rdr["ROUTE_CODE"].ToString();
                    model.RouteName = rdr["ROUTE_NAME"].ToString();
                    routeList.Add(model);
                }
                con.Close();
                return routeList;
            }
        }

        public List<RouteRetailerMappingModel> GetRoutes2()
        {
            string query = "Select a.ROUTE_CODE,a.ROUTE_NAME from " +
                      " (Select 'All' ROUTE_CODE,'All' ROUTE_NAME from Dual Union Select Distinct ROUTE_CODE,ROUTE_NAME from VW_RETAILER_TRADE_OFFER WHERE DISTRIBUTOR_CODE ='" + HttpContext.Current.Session["DistributorCode"].ToString() + "') A ORDER BY CASE WHEN a.ROUTE_CODE = 'All' THEN 1 ELSE 2 END, A.ROUTE_CODE ";
            List<RouteRetailerMappingModel> routeList = new List<RouteRetailerMappingModel>();

            using (OracleConnection con = new OracleConnection(dbConnection.StringRead()))
            {
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                OracleDataReader rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    RouteRetailerMappingModel model = new RouteRetailerMappingModel();
                    model.RouteCode = rdr["ROUTE_CODE"].ToString();
                    model.RouteName = rdr["ROUTE_NAME"].ToString();
                    routeList.Add(model);
                }
                con.Close();
                return routeList;
            }
        }
        public DataTable GetRetailerTraderOffer(SalesRegisterReportModel model)
        {
            string query = "SELECT RETAILER_CODE,RETAILER_NAME,ROUTE_CODE,ROUTE_NAME,MARKET_CODE,MARKET_NAME,TRADE_PROGRAM_NO,PROGRAM_NAME,TRADE_POLICY_NO,SLAB_TARGET_VAL,RET_ACHIEVE_VALUE,NO_OF_INV,DISCOUNT_AMT,DISCOUNT_PERCENTAGE,GIFT FROM VW_RETAILER_TRADE_OFFER Where DISTRIBUTOR_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";
            model.RouteName = model.RouteName == null ? "All" : model.RouteName;
            if (model.chkRoute == "chkTrue")
            {              
                if (model.Route !=null)
                {
                    if(model.Route!="All")
                    {
                     query += " AND ROUTE_CODE='" + model.Route + "'";
                    }
                }               
            }
            if (model.chkTradeProgram == "chkTrue")
            {
                if (model.ProgramNo != null)
                {
                    query += " AND TRADE_PROGRAM_NO='" + model.ProgramNo + "'";
                }
            }
            if (model.chkRouteDate == "chkTrue")
            {
                query += "AND '" + dateFormate.StringDateDdMonYYYY(model.RouteDate) + "' BETWEEN TO_DATE(Effect_From_Date,'DD-MON-RRRR') And TO_DATE(Effect_To_Date,'DD-MON-RRRR') Order By Route_Code";
            }
            DataTable dt = new DataTable();
            dt = dbHelper.GetDataTable(query);
            return dt;
        }

        public DataTable GetStockWithPipelineData(SalesRegisterReportModel model)
        {
            DataTable dt = new DataTable();
            string query = "SELECT * FROM VR_REQ_PIPELINE_PRODUCT WHERE CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "' ";
            if (model.chkDateBetween == "chkTrue")
            {
                string FromDate = dateFormate.StringDateDdMonYYYY(model.FromDate);
                string ToDate = dateFormate.StringDateDdMonYYYY(model.ToDate);
                query = query + " AND To_Date(REQUISITION_DATE,'dd-mon-rrrr') BETWEEN '" + FromDate + "' AND '" + ToDate + "'";
            }

            query = query + "Order By PRODUCT_CODE";

            dt = dbHelper.GetDataTable(query);
            return dt;
        }

        public DataTable GetProductListData(SalesRegisterReportModel model)
        {
            DataTable dt = new DataTable();  
            string Qry = "Select * FROM VW_CUST_WISE_PRODUCT_PRICE Where CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "' Order by PRODUCT_CODE";
            dt = dbHelper.GetDataTable(Qry);
            return dt;
        }

        public DataTable GetDateWiseProductBonus(SalesRegisterReportModel model)
        {
            DataTable dt = new DataTable();
            string query = "SELECT * FROM VR_PRODUCT_BONUS  ";
            if (model.chkDateBetween == "chkTrue")
            {
                string FromDate = dateFormate.StringDateDdMonYYYY(model.FromDate);
                string ToDate = dateFormate.StringDateDdMonYYYY(model.ToDate);
                query = query + " Where BONUS_EFFECT_FROM  >= '" + FromDate + "' AND BONUS_EFFECT_TO <= '" + ToDate + "' order by PRODUCT_NAME";
            }

            dt = dbHelper.GetDataTable(query);
            return dt;
        }

        public DataTable GetDateWiseProductBonusDis(SalesRegisterReportModel model)
        {

            DataTable dt = new DataTable();
            string query = "SELECT * FROM VR_PRODUCT_BONUS_DIS  ";
            if (model.chkDateBetween == "chkTrue")
            {
                string FromDate = dateFormate.StringDateDdMonYYYY(model.FromDate);
                string ToDate = dateFormate.StringDateDdMonYYYY(model.ToDate);
                query = query + " Where BONUS_EFFECT_FROM  >= '" + FromDate + "' AND BONUS_EFFECT_TO <= '" + ToDate + "' order by PRODUCT_NAME";
            }

            dt = dbHelper.GetDataTable(query);
            return dt;
        }

        public DataTable SalesRegister(SalesRegisterReportModel model)
        {        

            string day = DateTime.Now.Day.ToString().Length == 1 ? "0" + DateTime.Now.Day.ToString() : DateTime.Now.Day.ToString();
            string month = DateTime.Now.Month.ToString().Length == 1 ? "0" + DateTime.Now.Month.ToString() : DateTime.Now.Month.ToString();
            string dDate = day + "/" + month + "/" + DateTime.Now.Year.ToString();

            DataTable dt = new DataTable();
            string query = "SELECT * FROM VR_DAILY_SALES_REGISTER Where CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";

            if (model.chkDateBetween == "chkTrue")
            {
                string FromDate = dateFormate.StringDateDdMonYYYY(model.FromDate);
                string ToDate = dateFormate.StringDateDdMonYYYY(model.ToDate);
                query = query + " And To_Date(INVOICE_DATE,'dd-mon-rrrr')  Between '" + FromDate + "' AND '" + ToDate + "' ";
            }
            if (model.chkSR == "chkTrue")
            {                
                query = query + " And EMPLOYEE_CODE= '" + model.EMPLOYEE_CODE + "' ";
            }
        
             query = query + " order by INVOICE_NO";

            dt = dbHelper.GetDataTable(query);

          
            return dt;
        }
        private Tuple<Boolean, string> MappingStr(DataTable dt)
        {
            string strID = "";
            string strName = "";
            string strIDForQry = "";

            if (dt.Rows.Count > 0)
            {
                if (dt.Rows.Count > 1)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        if (i == dt.Rows.Count - 1)
                        {
                            strID = strID + dt.Rows[i][0].ToString();
                            strName = strName + dt.Rows[i][1].ToString();
                            strIDForQry = strIDForQry + dt.Rows[i][0].ToString() + "'";
                        }
                        else
                        {
                            strID = strID + dt.Rows[i][0].ToString() + ",";
                            strName = strName + dt.Rows[i][1].ToString() + ",";
                            strIDForQry = strIDForQry + "'" + dt.Rows[i][0].ToString() + "','";
                        }
                    }
                }
                if (dt.Rows.Count == 1)
                {
                    strID = strID + dt.Rows[0][0].ToString();
                    strName = strName + dt.Rows[0][1].ToString();
                    strIDForQry = strIDForQry + "'" + dt.Rows[0][0].ToString() + "'";
                }
            }
            if (strID != "" && strID != null)
            {
                strID = strID;
                strIDForQry = strIDForQry.Replace("''", "'");
            }
            return Tuple.Create(true, strIDForQry);
        }

    //Ashiq created
        private Tuple<Boolean, string> MappingStr2(DataTable dt)
        {
            string strID = "";
            string strName = "";
            string strIDForQry = "";
            string strIDForQry2 = "";

            if (dt.Rows.Count > 0)
            {
                if (dt.Rows.Count > 1)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        if (i == dt.Rows.Count - 1)
                        {
                            strID = strID + dt.Rows[i][0].ToString();
                            strName = strName + dt.Rows[i][1].ToString();
                           // strIDForQry = strIDForQry + dt.Rows[i][0].ToString() + "'";
                            strIDForQry2 = strIDForQry2 + dt.Rows[i][0].ToString() + "'" + dt.Rows[i][1].ToString() + "'";
                        }
                        else
                        {
                            strID = strID + dt.Rows[i][0].ToString() + ",";
                            strName = strName + dt.Rows[i][1].ToString() + ",";
                           // strIDForQry = strIDForQry + "'" + dt.Rows[i][0].ToString() + "','";
                            strIDForQry2 = strIDForQry2 + "'" + dt.Rows[i][0].ToString() + "'" + dt.Rows[i][1].ToString() + "', '";
                        }
                    }
                }
                if (dt.Rows.Count == 1)
                {
                    strID = strID + dt.Rows[0][0].ToString();
                    strName = strName + dt.Rows[0][1].ToString();
                    //strIDForQry = strIDForQry + "'" + dt.Rows[0][0].ToString() + "'";
                    strIDForQry2 = strIDForQry2 + "'" + dt.Rows[0][0].ToString() + "' " + dt.Rows[0][1].ToString() + "' ";
                }
            }
            if (strID != "" && strID != null)
            {
                strID = strID;
                strIDForQry = strIDForQry.Replace("''", "'");
            }
            return Tuple.Create(true, strIDForQry2);
        }

        public DataTable GetDistributorSalesData(SalesRegisterReportModel model)
        {
            string FromDate = dateFormate.StringDateDdMonYYYY(model.FromDate);
            string ToDate = dateFormate.StringDateDdMonYYYY(model.ToDate);

            //string QryTotalAdjustment = " Select Sum(TOTAL_SLAB_ADJUST) TOTAL_SLAB_ADJUST from CUST_WISE_SLAB_ADJUST_SUMM" +
           //                            " Where CUSTOMER_CODE='" + model.Distributor + "' and Trunc(INVOICE_DATE) between '" + FromDate + "' and '" + ToDate + "'";

            string QryTotalAdjustment = " Select   (EMPLOYEE_NAME||': '||SUM(TOTAL_SLAB_ADJUST)) TOTAL_SLAB_ADJUST,'[ Slab Adjust: '||SUM(INV_TOTAL_SLAB_ADJUST) ||' - '|| 'Return Slab Adjust: '||SUM(RETURN_SLAB_ADJUST)||' ]' SLAB_ADJUST_DTL,CUSTOMER_CODE,EMPLOYEE_CODE" +
                                        " FROM CUST_WISE_SLAB_ADJUST_SUMM " +
                                        " Where CUSTOMER_CODE='" + model.Distributor + "' and Trunc(INVOICE_DATE) between '" + FromDate + "' and '" + ToDate + "' and TOTAL_SLAB_ADJUST > =0";

            if (model.chkSR == "chkTrue")
            {
                QryTotalAdjustment = QryTotalAdjustment + " AND EMPLOYEE_CODE='" + model.EMPLOYEE_CODE + "'";
            }
            QryTotalAdjustment = QryTotalAdjustment + " GROUP BY CUSTOMER_CODE,EMPLOYEE_CODE,EMPLOYEE_NAME";

            DataTable dtAdj = new DataTable();
            dtAdj = dbHelper.GetDataTable(QryTotalAdjustment);

            var tuple = MappingStr2(dtAdj);
            if (tuple.Item1)
            {
                HttpContext.Current.Session["TotalAdjustment"] = tuple.Item2.Replace("'","");
            }
        
            //HttpContext.Current.Session["TotalAdjustment"] = dbHelper.GetValue(QryTotalAdjustment);

            DataTable dt = new DataTable();
            OracleConnection oracleConnection = new OracleConnection(dbConnection.StringRead());

            if (model.chkDateBetween == "chkTrue")
            {              

                OracleCommand oracleCommand = new OracleCommand();
                oracleCommand.Connection = oracleConnection;
                oracleCommand.CommandText = "PRC_CUST_SR_SALES_SUMMARY";
                oracleCommand.CommandType = CommandType.StoredProcedure;
                oracleCommand.Parameters.Add("P_FROM_DATE", OracleType.DateTime).Value = FromDate;
                oracleCommand.Parameters.Add("P_TO_DATE", OracleType.DateTime).Value = ToDate;
                oracleCommand.Parameters.Add("P_CUSTOMER_CODE", OracleType.VarChar).Value = model.Distributor;

                if (model.chkSR == "chkTrue")
                {
                    oracleCommand.Parameters.Add("P_EMPLOYEE_CODE", OracleType.VarChar).Value = model.EMPLOYEE_CODE;
                }
                else
                {
                    oracleCommand.Parameters.Add("P_EMPLOYEE_CODE", OracleType.VarChar).Value = "ALL";
                }
               
                oracleConnection.Open();

                if (oracleCommand.ExecuteNonQuery() > 0)
                {
                    string query = "SELECT * FROM CUST_SALES_SUMMARY WHERE CUSTOMER_CODE='" + model.Distributor + "' ";
                    if (model.chkSR == "chkTrue")
                    {
                        query = query + " and EMPLOYEE_CODE='" + model.EMPLOYEE_CODE + "'";
                    }
                    query = query + "order by PRODUCT_CODE";
                    dt = dbHelper.GetDataTable(query);
                }
            }
            oracleConnection.Close();
            return dt;
        }

        public DataTable GetDistributorSalesData2(SalesRegisterReportModel model)
        {
            string FromDate = dateFormate.StringDateDdMonYYYY(model.FromDate);
            string ToDate = dateFormate.StringDateDdMonYYYY(model.ToDate);



            string QryTotalAdjustment = " Select (EMPLOYEE_NAME||': '||SUM(TOTAL_SLAB_ADJUST)) TOTAL_SLAB_ADJUST,'[ Slab Adjust: '||SUM(INV_TOTAL_SLAB_ADJUST) ||' - '|| 'Return Slab Adjust: '||SUM(RETURN_SLAB_ADJUST)||' , '|| 'Display Disc Amt: '||SUM(DISPLAY_DISC_AMT)||' ]' SLAB_ADJUST_DTL, CUSTOMER_CODE,EMPLOYEE_CODE" +
                                        " FROM VW_SR_WISE_SLAB_ADJUST_DTL  " +
                                        " Where CUSTOMER_CODE='" + model.Distributor + "' and Trunc(INVOICE_DATE) between '" + FromDate + "' and '" + ToDate + "' and TOTAL_SLAB_ADJUST >= 0";

            if (model.chkSR == "chkTrue")
            {
                QryTotalAdjustment = QryTotalAdjustment + " AND EMPLOYEE_CODE='" + model.EMPLOYEE_CODE + "'";
            }
            QryTotalAdjustment = QryTotalAdjustment + " GROUP BY CUSTOMER_CODE,EMPLOYEE_CODE,EMPLOYEE_NAME";

            DataTable dtAdj = new DataTable();
            dtAdj = dbHelper.GetDataTable(QryTotalAdjustment);

            var tuple = MappingStr2(dtAdj);
            if (tuple.Item1)
            {
                HttpContext.Current.Session["TotalAdjustment"] = tuple.Item2.Replace("'", "");
            }

        

            DataTable dt = new DataTable();
            OracleConnection oracleConnection = new OracleConnection(dbConnection.StringRead());

            if (model.chkDateBetween == "chkTrue")
            {

                OracleCommand oracleCommand = new OracleCommand();
                oracleCommand.Connection = oracleConnection;
                oracleCommand.CommandText = "PRC_CUST_SR_SALES_SUMMARY_NEW";//PRC_CUST_SR_SALES_SUMMARY2 
                oracleCommand.CommandType = CommandType.StoredProcedure;
                oracleCommand.Parameters.Add("P_FROM_DATE", OracleType.DateTime).Value = FromDate;
                oracleCommand.Parameters.Add("P_TO_DATE", OracleType.DateTime).Value = ToDate;
                oracleCommand.Parameters.Add("P_CUSTOMER_CODE", OracleType.VarChar).Value = model.Distributor;

                if (model.chkSR == "chkTrue")
                {
                    oracleCommand.Parameters.Add("P_EMPLOYEE_CODE", OracleType.VarChar).Value = model.EMPLOYEE_CODE;
                }
                else
                {
                    oracleCommand.Parameters.Add("P_EMPLOYEE_CODE", OracleType.VarChar).Value = "ALL";
                }

                oracleConnection.Open();

                if (oracleCommand.ExecuteNonQuery() > 0)
                {
                  
                  string query = "SELECT CUSTOMER_CODE, CUSTOMER_NAME, EMPLOYEE_CODE, EMPLOYEE_NAME, PRODUCT_CODE, PRODUCT_NAME, PACK_SIZE, PRODUCT_PRICE,"+
                                  " INVOICE_QTY, INV_BNS_QTY, BONUS_DISC,INVOICE_AMT,"+
                                   " RETURN_QTY, RET_BNS_QTY, BNS_DISC_RET,RETURN_VAL,NET_RETURN_VAL,"+
                                   " IMS_SALES_QTY, IMS_BNS_QTY,IMS_BNS_VAL,"+
                                   " NET_IMS,ROUND(IMS_BNS_VAL+(IMS_BNS_QTY*PRODUCT_PRICE),2) NET_IMS_BNS_VAL,"+
                                   " ROUND((IMS_BNS_VAL+ (IMS_BNS_QTY*PRODUCT_PRICE))*100/DECODE(NVL(NET_IMS,0),0,1,NET_IMS),2) PER_OF_BNS,DISPLAY_BONUS_QTY,TRADE_BONUS_QTY  "+
                                   " from CUST_SALES_SUMMARY WHERE CUSTOMER_CODE='" + model.Distributor + "'";

  
                    if (model.chkSR == "chkTrue")
                    {
                        query = query + " and EMPLOYEE_CODE='" + model.EMPLOYEE_CODE + "'";
                    }
                    query = query + "order by PRODUCT_CODE";
                    dt = dbHelper.GetDataTable(query);
                }
            }
            oracleConnection.Close();
            return dt;
        }

        public DataTable GetSRWiseRoutePlan(SalesRegisterReportModel model)
        {
            string day = DateTime.Now.Day.ToString().Length == 1 ? "0" + DateTime.Now.Day.ToString() : DateTime.Now.Day.ToString();
            string month = DateTime.Now.Month.ToString().Length == 1 ? "0" + DateTime.Now.Month.ToString() : DateTime.Now.Month.ToString();
            string dDate = day + "/" + month + "/" + DateTime.Now.Year.ToString();

            DataTable dt = new DataTable();
            string query = "SELECT * FROM VR_EMP_ROUTE_PLAN Where CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";           
            if (model.chkSR == "chkTrue")
            {
                query = query + " And EMPLOYEE_CODE= '" + model.EMPLOYEE_CODE + "' ";
            }           
            query = query + " order by EMPLOYEE_CODE";
            dt = dbHelper.GetDataTable(query);
            return dt;
        }



        public DataTable GetRouteRetailerList(SalesRegisterReportModel model)
        {
            string query = "SELECT * FROM VW_MAR_ROUTE_RET_SR Where CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";
            if (model.chkSR == "chkTrue")
            {
                query = query + " And EMPLOYEE_CODE= '" + model.EMPLOYEE_CODE + "' ";
            }
            if (model.chkRoute == "chkTrue")
            {
                if (model.Route != "All" && model.Route != "")
                {
                    query += " AND ROUTE_CODE='" + model.Route + "'";
                }
            }
            DataTable dt = new DataTable();
            dt = dbHelper.GetDataTable(query);
            return dt;
        }

        //Ashiq Created
        public DataTable DSMStoTSOProductBonusSlabAdjustmentReport(SalesRegisterReportModel model)
        {

            DataTable dt = new DataTable();
            string Qry = "SELECT DIVISION_CODE, DIVISION_NAME, REGION_CODE, REGION_NAME, AREA_CODE, AREA_NAME, TERRITORY_CODE, TERRITORY_NAME, DB_LOCATION_NAME, CUSTOMER_CODE, CUSTOMER_NAME, " +
                " MARKET_CODE, MARKET_NAME, ROUTE_CODE, ROUTE_NAME, RETAILER_CODE, RETAILER_NAME,CATEGORY_CODE, CATEGORY_NAME,  PRODUCT_CODE, PRODUCT_NAME, PACK_SIZE, UNIT_TP, BONUS_SLAB_TYPE, NORMAL_DEC_SLAB, " +
                " PREV_TOTAL_IMS_QTY, ISSUED_QTY, RETURN_QTY, TOTAL_IMS_QTY, NORMAL_IMS_QTY, IMS_NORMAL_BNS_QTY, SLAB_IMS_QTY, IMS_SLAB_BNS_QTY, BONUS_RATIO, ADJUSTABLE_SLAB FROM TB_DIV_TO_RET_PROD_SLAB_RPT " + 
                " WHERE USER_ID='" + HttpContext.Current.Session["UserID"].ToString() + "' ";
            
            Qry = Qry + " And CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";

            if (SPCommandExecuteNew(model, "PRC_DIV_TO_RET_PROD_SLAB_RPT"))
            {
                dt = dbHelper.GetDataTable(Qry);

            }


            return dt;
        }

        public DataTable DistributorProductBonusClaimReport(SalesRegisterReportModel model)
        {

            DataTable dt = new DataTable();
            string Qry= "SELECT DIVISION_CODE, DIVISION_NAME, REGION_CODE, REGION_NAME, AREA_CODE, AREA_NAME, TERRITORY_CODE, TERRITORY_NAME, DB_LOCATION_NAME, CUSTOMER_CODE, CUSTOMER_NAME, CATEGORY_CODE, " +
                "CATEGORY_NAME, PRODUCT_CODE, PRODUCT_NAME, PACK_SIZE, UNIT_TP, BONUS_SLAB_TYPE, NORMAL_DEC_SLAB, SUM(NVL(PREV_TOTAL_IMS_QTY, 0))PREV_TOTAL_IMS_QTY, SUM(NVL(ISSUED_QTY, 0))ISSUED_QTY, SUM(NVL(RETURN_QTY, 0))RETURN_QTY, " +
                "SUM(NVL(TOTAL_IMS_QTY, 0))TOTAL_IMS_QTY, SUM(NVL(NORMAL_IMS_QTY, 0))NORMAL_IMS_QTY, SUM(NVL(IMS_NORMAL_BNS_QTY, 0))IMS_NORMAL_BNS_QTY, SUM(NVL(SLAB_IMS_QTY, 0))SLAB_IMS_QTY, SUM(NVL(IMS_SLAB_BNS_QTY, 0))IMS_SLAB_BNS_QTY ,SUM(NVL(BONUS_RATIO, 0))BONUS_RATIO,SUM(NVL(ADJUSTABLE_SLAB, 0))ADJUSTABLE_SLAB FROM TB_DIV_TO_RET_PROD_SLAB_RPT " +
                " WHERE USER_ID='" + HttpContext.Current.Session["UserID"].ToString() + "'" +
                " And CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";

            Qry = Qry + " GROUP BY DIVISION_CODE, DIVISION_NAME, REGION_CODE, REGION_NAME, AREA_CODE, AREA_NAME, TERRITORY_CODE, TERRITORY_NAME, DB_LOCATION_NAME, CUSTOMER_CODE, CUSTOMER_NAME, PRODUCT_CODE, PRODUCT_NAME, PACK_SIZE, UNIT_TP, CATEGORY_CODE, CATEGORY_NAME, BONUS_SLAB_TYPE, NORMAL_DEC_SLAB ";

            if (SPCommandExecuteNew(model, "PRC_DIV_TO_RET_PROD_SLAB_RPT"))
            {
                dt = dbHelper.GetDataTable(Qry);

            }

            return dt;
        }
        public DataTable CategoryBrandWiseProductBonusSlabAdjustment(SalesRegisterReportModel model)
        {

            DataTable dt = new DataTable();
            string Qry= "SELECT  M.DB_LOCATION_NAME, M.CUSTOMER_CODE, M.CUSTOMER_NAME,P.BRAND_CODE, B.BRAND_NAME, M.CATEGORY_CODE, M.CATEGORY_NAME,  M.PRODUCT_CODE, M.PRODUCT_NAME, M.PACK_SIZE, M.UNIT_TP, M.BONUS_SLAB_TYPE, M.NORMAL_DEC_SLAB, " +
                "SUM(NVL(M.PREV_TOTAL_IMS_QTY, 0))PREV_TOTAL_IMS_QTY,SUM(NVL(M.ISSUED_QTY, 0))ISSUED_QTY, SUM(NVL(M.RETURN_QTY, 0))RETURN_QTY,  SUM(NVL(M.TOTAL_IMS_QTY, 0))TOTAL_IMS_QTY, SUM(NVL(M.NORMAL_IMS_QTY, 0))NORMAL_IMS_QTY, SUM(NVL(M.IMS_NORMAL_BNS_QTY, 0))IMS_NORMAL_BNS_QTY, SUM(NVL(M.SLAB_IMS_QTY, 0))SLAB_IMS_QTY, SUM(NVL(M.IMS_SLAB_BNS_QTY, 0))IMS_SLAB_BNS_QTY , SUM(NVL(M.BONUS_RATIO, 0))BONUS_RATIO,SUM(NVL(M.ADJUSTABLE_SLAB, 0))ADJUSTABLE_SLAB " +
                " FROM TB_DIV_TO_RET_PROD_SLAB_RPT M, PRODUCT_INFO P, BRAND_INFO B " +
                " WHERE M.USER_ID='" + HttpContext.Current.Session["UserID"].ToString() + "'" +
                " And M.CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'" +
                 " AND  M.PRODUCT_CODE = P.PRODUCT_CODE AND P.BRAND_CODE = B.BRAND_CODE ";

            Qry = Qry + " GROUP BY  M.DB_LOCATION_NAME, M.CUSTOMER_CODE, M.CUSTOMER_NAME, M.PRODUCT_CODE, M.PRODUCT_NAME, M.PACK_SIZE, M.UNIT_TP,P.BRAND_CODE,B.BRAND_NAME, M.CATEGORY_CODE, M.CATEGORY_NAME, M.BONUS_SLAB_TYPE, M.NORMAL_DEC_SLAB ";

            if (SPCommandExecuteNew(model, "PRC_DIV_TO_RET_PROD_SLAB_RPT"))
            {
                dt = dbHelper.GetDataTable(Qry);

            }

            return dt;
        }
        
        public bool SPCommandExecuteNew(SalesRegisterReportModel model, string SPName)
        {
            bool isTrue = false;
            using (OracleConnection oracleConnection = new OracleConnection(dbConnection.StringRead()))
            {
                string FromDate = dateFormate.StringDateDdMonYYYY(model.FromDate);
                string ToDate = dateFormate.StringDateDdMonYYYY(model.ToDate);

                model.Distributor = HttpContext.Current.Session["DistributorCode"].ToString();

                string Qry2 = "Exec " + SPName + " ('" + FromDate + "','" + ToDate + "','" + HttpContext.Current.Session["UserID"].ToString() + "','','','','','" + HttpContext.Current.Session["DistributorCode"].ToString() + "') ";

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
                oracleCommand.Parameters.Add("pDSM_CODE", OracleType.VarChar).Value ="";
                oracleCommand.Parameters.Add("pRSM_CODE", OracleType.VarChar).Value ="";
                oracleCommand.Parameters.Add("pASM_CODE", OracleType.VarChar).Value ="";
                oracleCommand.Parameters.Add("pTSO_CODE", OracleType.VarChar).Value ="";
                oracleCommand.Parameters.Add("pCUST_CODE", OracleType.VarChar).Value = model.Distributor ?? "";
                oracleConnection.Open();
                if (oracleCommand.ExecuteNonQuery() > 0)
                {
                    isTrue = true;
                }
            }
            return isTrue;
        }

        public DataTable DSMStoTSOProductBonusSlabAdjustmentReportSlab(SalesRegisterReportModel model)
        {

            DataTable dt = new DataTable();
            string Qry = " SELECT  DIVISION_CODE, DIVISION_NAME, REGION_CODE, REGION_NAME, AREA_CODE, AREA_NAME, TERRITORY_CODE, TERRITORY_NAME, " +
                         "   DB_LOCATION_CODE, DB_LOCATION_NAME, CUSTOMER_CODE, CUSTOMER_NAME, MARKET_CODE, MARKET_NAME, " +
                         "   ROUTE_CODE, ROUTE_NAME, RETAILER_CODE, RETAILER_NAME, ORDER_NO, ORDER_DATE, ORDER_ACTUAL_DATETIME, " +
                         "   INVOICE_NO, INVOICE_DATE, DELIVERY_DATE, RETURN_DATE, ISSUE_PRODUCT_CODE, ISSUE_PRODUCT_NAME, PACK_SIZE, PRODUCT_PRICE, " +
                         "   BONUS_TYPE, BONUS_PRODUCT_CODE, BONUS_PRODUCT_NAME, " +
                         "   PROGRAM_SALES_QTY, PROGRAM_RETURN_QTY, PROGRAM_IMS_QTY, " +
                         "   PROGRAM_SALES_VALUE, PROGRAM_RETURN_VALUE, PROGRAM_IMS_VALUE, SLAB_BONUS_QTY, RET_SLAB_BONUS_QTY, IMS_SLAB_BONUS_QTY, " +
                         "   SLAB_BONUS_VALUE, RET_SLAB_BONUS_VALUE, IMS_SLAB_BONUS_VAL, " +
                         "  SLAB_BNS_PRICE_DISCOUNT, RET_SLAB_BNS_PRICE_DISCOUNT, NET_SLAB_BNS_PRICE_DISCOUNT " +
                //"   SLAB_PRICE_DISCOUNT,RET_SLAB_PRICE_DISCOUNT, NET_SLAB_PRICE_DISCOUNT " +
                         "   FROM VW_DIV_TO_RET_SLAB_BNS_RPT " +
                         "   WHERE 1=1 ";


            if (model.chkDateBetween == "chkTrue")
            {
                string FromDate = dateFormate.StringDateDdMonYYYY(model.FromDate);
                string ToDate = dateFormate.StringDateDdMonYYYY(model.ToDate);
                Qry = Qry + " And To_Date(TRUNC(INVOICE_DATE),'dd-mon-rrrr')  Between '" + FromDate + "' AND '" + ToDate + "' ";
            }
            Qry = Qry + " AND    (CUSTOMER_CODE  ='" + HttpContext.Current.Session["DistributorCode"].ToString() + "' OR NVL('" + HttpContext.Current.Session["DistributorCode"].ToString() + "','ALL')='ALL')";

            dt = dbHelper.GetDataTable(Qry);
            return dt;
        }



        public DataTable DistributorProductBonusClaimReportSlab(SalesRegisterReportModel model)
        {

            DataTable dt = new DataTable();
            //string Qry = "SELECT DIVISION_CODE, DIVISION_NAME, REGION_CODE, REGION_NAME, AREA_CODE, AREA_NAME, TERRITORY_CODE, TERRITORY_NAME, DB_LOCATION_NAME, CUSTOMER_CODE, CUSTOMER_NAME, CATEGORY_CODE, " +
            //    "CATEGORY_NAME, PRODUCT_CODE, PRODUCT_NAME, PACK_SIZE, UNIT_TP, BONUS_SLAB_TYPE, NORMAL_DEC_SLAB, SUM(NVL(PREV_TOTAL_IMS_QTY, 0))PREV_TOTAL_IMS_QTY, SUM(NVL(ISSUED_QTY, 0))ISSUED_QTY, SUM(NVL(RETURN_QTY, 0))RETURN_QTY, " +
            //    "SUM(NVL(TOTAL_IMS_QTY, 0))TOTAL_IMS_QTY, SUM(NVL(NORMAL_IMS_QTY, 0))NORMAL_IMS_QTY, SUM(NVL(IMS_NORMAL_BNS_QTY, 0))IMS_NORMAL_BNS_QTY, SUM(NVL(SLAB_IMS_QTY, 0))SLAB_IMS_QTY, SUM(NVL(IMS_SLAB_BNS_QTY, 0))IMS_SLAB_BNS_QTY ,SUM(NVL(BONUS_RATIO, 0))BONUS_RATIO,SUM(NVL(ADJUSTABLE_SLAB, 0))ADJUSTABLE_SLAB FROM TB_DIV_TO_RET_PROD_SLAB_RPT " +
            //    " WHERE USER_ID='" + HttpContext.Current.Session["UserID"].ToString() + "'" +
            //    " And CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";

            //Qry = Qry + " GROUP BY DIVISION_CODE, DIVISION_NAME, REGION_CODE, REGION_NAME, AREA_CODE, AREA_NAME, TERRITORY_CODE, TERRITORY_NAME, DB_LOCATION_NAME, CUSTOMER_CODE, CUSTOMER_NAME, PRODUCT_CODE, PRODUCT_NAME, PACK_SIZE, UNIT_TP, CATEGORY_CODE, CATEGORY_NAME, BONUS_SLAB_TYPE, NORMAL_DEC_SLAB ";

            //if (SPCommandExecuteNew(model, "PRC_DIV_TO_RET_PROD_SLAB_RPT"))
            //{
            //    dt = dbHelper.GetDataTable(Qry);

            //}
            string Qry = " SELECT  DIVISION_CODE, DIVISION_NAME, REGION_CODE, REGION_NAME, AREA_CODE, AREA_NAME, TERRITORY_CODE, TERRITORY_NAME, " +
                         "   DB_LOCATION_CODE, DB_LOCATION_NAME, CUSTOMER_CODE, CUSTOMER_NAME, " +
                         "   ISSUE_PRODUCT_CODE, ISSUE_PRODUCT_NAME, PACK_SIZE, PRODUCT_PRICE, " +
                         "   BONUS_TYPE, BONUS_PRODUCT_CODE, BONUS_PRODUCT_NAME, " +
                         "   SUM(PROGRAM_SALES_QTY)PROGRAM_SALES_QTY, SUM(PROGRAM_RETURN_QTY)PROGRAM_RETURN_QTY, SUM(PROGRAM_IMS_QTY)PROGRAM_IMS_QTY, " +
                         "   SUM(PROGRAM_SALES_VALUE)PROGRAM_SALES_VALUE, SUM(PROGRAM_RETURN_VALUE)PROGRAM_RETURN_VALUE, SUM(PROGRAM_IMS_VALUE)PROGRAM_IMS_VALUE, " +
                         "   SUM(SLAB_BONUS_QTY)SLAB_BONUS_QTY, SUM(RET_SLAB_BONUS_QTY)RET_SLAB_BONUS_QTY, SUM(IMS_SLAB_BONUS_QTY)IMS_SLAB_BONUS_QTY, " +
                         "   SUM(SLAB_BONUS_VALUE)SLAB_BONUS_VALUE, SUM(RET_SLAB_BONUS_VALUE)RET_SLAB_BONUS_VALUE, SUM(IMS_SLAB_BONUS_VAL)IMS_SLAB_BONUS_VAL, " +
                         "   SUM(SLAB_BNS_PRICE_DISCOUNT)SLAB_BNS_PRICE_DISCOUNT, SUM(RET_SLAB_BNS_PRICE_DISCOUNT)RET_SLAB_BNS_PRICE_DISCOUNT, SUM(NET_SLAB_BNS_PRICE_DISCOUNT)NET_SLAB_BNS_PRICE_DISCOUNT " +
                //"   SUM(SLAB_PRICE_DISCOUNT)SLAB_PRICE_DISCOUNT, SUM(RET_SLAB_PRICE_DISCOUNT)RET_SLAB_PRICE_DISCOUNT, SUM(NET_SLAB_PRICE_DISCOUNT)NET_SLAB_PRICE_DISCOUNT "+
                         "   FROM VW_DIV_TO_RET_SLAB_BNS_RPT Where 1 = 1 ";
            if (model.chkDateBetween == "chkTrue")
            {
                string FromDate = dateFormate.StringDateDdMonYYYY(model.FromDate);
                string ToDate = dateFormate.StringDateDdMonYYYY(model.ToDate);
                Qry = Qry + " And To_Date(TRUNC(INVOICE_DATE),'dd-mon-rrrr')  Between '" + FromDate + "' AND '" + ToDate + "' ";
            }
            //"       WHERE TRUNC(INVOICE_DATE) BETWEEN :pFROM_DATE AND :pTO_DATE "+
            //"       AND    (CUSTOMER_CODE  =:pCUST_CODE OR NVL(:pCUST_CODE,'ALL')='ALL') "+

            Qry = Qry + " AND    (CUSTOMER_CODE  ='" + HttpContext.Current.Session["DistributorCode"].ToString() + "' OR NVL('" + HttpContext.Current.Session["DistributorCode"].ToString() + "','ALL')='ALL')";
            Qry = Qry + " GROUP BY DIVISION_CODE, DIVISION_NAME, REGION_CODE, REGION_NAME, AREA_CODE, AREA_NAME, TERRITORY_CODE, TERRITORY_NAME, " +
            " DB_LOCATION_CODE, DB_LOCATION_NAME, CUSTOMER_CODE, CUSTOMER_NAME, " +
            " RETURN_DATE, ISSUE_PRODUCT_CODE, ISSUE_PRODUCT_NAME, PACK_SIZE, PRODUCT_PRICE, " +
            " BONUS_TYPE, BONUS_PRODUCT_CODE, BONUS_PRODUCT_NAME ";

            dt = dbHelper.GetDataTable(Qry);
            return dt;
        }

    }
}