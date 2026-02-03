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
    public  class InvoiceReportProviderDAO
    {
        DBConnection dbConnection = new DBConnection();
        DBHelper dbHelper = new DBHelper();
        DateFormate dateFormate = new DateFormate();
        public string giftItem { get; set; }
        public string invAmt { get; set; }    
        public DataTable GetDateWiseInvoice(InvoiceReportProviderModel model)
        {
            string Qry = " Select * from VR_RETAILER_INVOICE Where CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "' ";

            if (model.chkInvoiceDate == "chkTrue")
            {
                Qry = Qry + " and INVOICE_DATE='" + model.InvoiceDate + "'";
            }
            if (model.chkInvoiceNo == "chkTrue")
            {
                Qry = Qry + " and INVOICE_NO='" + model.InvoiceNo + "'";
            }
            if (model.chkFromInvoice == "chkTrue")
            {
                Qry = Qry + " and INVOICE_NO Between '" + model.FromInvoiceNo + "' and '" + model.ToInvoiceNo + "'";
            }
            if (model.ChkSR == "chkTrue")
            {
                Qry = Qry + " And EMPLOYEE_CODE= '" + model.EMPLOYEE_CODE + "' ";
            }

            Qry = Qry + " Order by ORDER_NO,PRODUCT_CODE";

            DataTable dt = dbHelper.GetDataTable(Qry);

            ExtensionMethod.ChangeColumnDataType(dt, "Invoice_Date", typeof(string));
            ExtensionMethod.ChangeColumnDataType(dt, "Delivery_Date", typeof(string));

            return dt;
        }
        public DataTable GetTest(InvoiceReportProviderModel model)
        {
            string Qry = "Select * from AREA_INFO";
            DataTable dt = dbHelper.GetDataTable(Qry);
           
            return dt;
        }
        public DataTable GetTest2(InvoiceReportProviderModel model)
        {
            string Qry = "Select * from Test_AREA_INFO";
            DataTable dt = dbHelper.GetDataTable(Qry);

            return dt;
        }
        public DataTable GetDateWiseInvoiceFN(InvoiceReportProviderModel model)
        {
            try
            {
                if (model.chkInvoiceDate != "chkTrue")
                {
                    model.InvoiceDate = "";
                }
                if (model.chkInvoiceNo != "chkTrue")
                {
                    model.InvoiceNo = "";
                }
                if (model.chkFromInvoice != "chkTrue")
                {
                    model.FromInvoiceNo = "";
                    model.ToInvoiceNo = "";
                }
                if (model.ChkSR != "chkTrue")
                {
                    model.EMPLOYEE_CODE = "";
                }

                OracleConnection objConn = new OracleConnection(dbConnection.StringRead());
                OracleCommand objCmd = new OracleCommand();
                objCmd.Connection = objConn;
                objCmd.CommandText = "FNC_INVOICE_REPORT";//"";             

                string d = HttpContext.Current.Session["DistributorCode"].ToString();
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.Add("vP_DATE", OracleType.VarChar).Value = model.InvoiceDate;
                objCmd.Parameters.Add("P_CUSTOMER_CODE", OracleType.VarChar).Value = HttpContext.Current.Session["DistributorCode"].ToString();
                objCmd.Parameters.Add("P_EMP_CODE", OracleType.VarChar).Value = model.EMPLOYEE_CODE;
                objCmd.Parameters.Add("P_INVOICE_NO", OracleType.VarChar).Value = model.InvoiceNo;
                objCmd.Parameters.Add("P_S_NO", OracleType.VarChar).Value = model.FromInvoiceNo;
                objCmd.Parameters.Add("P_E_NO", OracleType.VarChar).Value = model.ToInvoiceNo;
                objCmd.Parameters.Add("return_value", OracleType.Cursor).Direction = ParameterDirection.ReturnValue;
                objConn.Open();
                objCmd.ExecuteNonQuery();
                OracleDataReader rdr = objCmd.ExecuteReader();
                DataTable dt = new DataTable();


                if (rdr.HasRows)
                {
                    dt.Load(rdr);

                }
                ExtensionMethod.ChangeColumnDataType(dt, "Invoice_Date", typeof(string));
                ExtensionMethod.ChangeColumnDataType(dt, "Delivery_Date", typeof(string));

                return dt;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

        }
        public  DataTable GetDateWiseInvoiceLQ(InvoiceReportProviderModel model)
        {
            try
            {
                if (model.chkInvoiceDate != "chkTrue")
                {
                    model.InvoiceDate = "";
                }
                if (model.chkInvoiceNo != "chkTrue")
                {
                    model.InvoiceNo =  "";
                }
                if (model.chkFromInvoice != "chkTrue")
                {
                    model.FromInvoiceNo =  "";
                    model.ToInvoiceNo =  "";
                }
                if (model.ChkSR != "chkTrue")
                {
                    model.EMPLOYEE_CODE =  "";
                }
                
            OracleConnection objConn = new OracleConnection(dbConnection.StringRead());
            OracleCommand objCmd = new OracleCommand();
            objCmd.Connection = objConn;           
             objCmd.CommandText = "FNC_INVOICE_REPORT_LQ";            

            string d = HttpContext.Current.Session["DistributorCode"].ToString();
            objCmd.CommandType = CommandType.StoredProcedure;
            objCmd.Parameters.Add("vP_DATE", OracleType.VarChar).Value = model.InvoiceDate;
            objCmd.Parameters.Add("P_CUSTOMER_CODE", OracleType.VarChar).Value = HttpContext.Current.Session["DistributorCode"].ToString();
            objCmd.Parameters.Add("P_EMP_CODE", OracleType.VarChar).Value = model.EMPLOYEE_CODE;
            objCmd.Parameters.Add("P_INVOICE_NO", OracleType.VarChar).Value = model.InvoiceNo;
            objCmd.Parameters.Add("P_S_NO", OracleType.VarChar).Value = model.FromInvoiceNo;
            objCmd.Parameters.Add("P_E_NO", OracleType.VarChar).Value = model.ToInvoiceNo;           
            objCmd.Parameters.Add("return_value", OracleType.Cursor).Direction = ParameterDirection.ReturnValue;
            objConn.Open();
            objCmd.ExecuteNonQuery();
            OracleDataReader rdr = objCmd.ExecuteReader();
            DataTable dt = new DataTable();


            if (rdr.HasRows)
            {
                dt.Load(rdr);

            }
            ExtensionMethod.ChangeColumnDataType(dt, "Invoice_Date", typeof(string));
            ExtensionMethod.ChangeColumnDataType(dt, "Delivery_Date", typeof(string));


            DataTable viewDTL3 = new DataView(dt).ToTable(true, "INVOICE_NO", "COMBO_DISCOUNT", "GRAND_TOTAL");
            DataRow[] drArrayDTL3 = viewDTL3.Select("INVOICE_NO='2502057827961'");

            DataTable tdt3 = new DataTable();
            tdt3 = viewDTL3.Clone();
            foreach (DataRow row in drArrayDTL3)
            {
                tdt3.ImportRow(row);
            }


            return dt;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

        }
        public DataTable GetDateWiseInvoiceLQ_Normal(InvoiceReportProviderModel model)
        {
            try
            {
                if (model.chkInvoiceDate != "chkTrue")
                {
                    model.InvoiceDate = "";
                }
                if (model.chkInvoiceNo != "chkTrue")
                {
                    model.InvoiceNo = "";
                }
                if (model.chkFromInvoice != "chkTrue")
                {
                    model.FromInvoiceNo = "";
                    model.ToInvoiceNo = "";
                }
                if (model.ChkSR != "chkTrue")
                {
                    model.EMPLOYEE_CODE = "";
                }

                OracleConnection objConn = new OracleConnection(dbConnection.StringRead());
                OracleCommand objCmd = new OracleCommand();
                objCmd.Connection = objConn;
                objCmd.CommandText = "FNC_INVOICE_REPORT_LQ_NORMAL";

                string d = HttpContext.Current.Session["DistributorCode"].ToString();
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.Add("vP_DATE", OracleType.VarChar).Value = model.InvoiceDate;
                objCmd.Parameters.Add("P_CUSTOMER_CODE", OracleType.VarChar).Value = HttpContext.Current.Session["DistributorCode"].ToString();
                objCmd.Parameters.Add("P_EMP_CODE", OracleType.VarChar).Value = model.EMPLOYEE_CODE;
                objCmd.Parameters.Add("P_INVOICE_NO", OracleType.VarChar).Value = model.InvoiceNo;
                objCmd.Parameters.Add("P_S_NO", OracleType.VarChar).Value = model.FromInvoiceNo;
                objCmd.Parameters.Add("P_E_NO", OracleType.VarChar).Value = model.ToInvoiceNo;
               
                objCmd.Parameters.Add("return_value", OracleType.Cursor).Direction = ParameterDirection.ReturnValue;
                objConn.Open();
                objCmd.ExecuteNonQuery();
                OracleDataReader rdr = objCmd.ExecuteReader();
                DataTable dt = new DataTable();


                if (rdr.HasRows)
                {
                    dt.Load(rdr);

                }
                ExtensionMethod.ChangeColumnDataType(dt, "Invoice_Date", typeof(string));
                ExtensionMethod.ChangeColumnDataType(dt, "Delivery_Date", typeof(string));

                return dt;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

        }

        public DataTable GetDateWiseInvoiceLQ_ReplaceFN(InvoiceReportProviderModel model)
        {
            try
            {
                if (model.chkInvoiceDate != "chkTrue")
                {
                    model.InvoiceDate = "";
                }
                if (model.chkInvoiceNo != "chkTrue")
                {
                    model.InvoiceNo = "";
                }
                if (model.chkFromInvoice != "chkTrue")
                {
                    model.FromInvoiceNo = "";
                    model.ToInvoiceNo = "";
                }
                if (model.ChkSR != "chkTrue")
                {
                    model.EMPLOYEE_CODE = "";
                }

                OracleConnection objConn = new OracleConnection(dbConnection.StringRead());
                OracleCommand objCmd = new OracleCommand();
                objCmd.Connection = objConn;
                objCmd.CommandText = "FNC_INVOICE_REPORT_LQ_REPLACE";

                string d = HttpContext.Current.Session["DistributorCode"].ToString();
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.Add("vP_DATE", OracleType.VarChar).Value = model.InvoiceDate;
                objCmd.Parameters.Add("P_CUSTOMER_CODE", OracleType.VarChar).Value = HttpContext.Current.Session["DistributorCode"].ToString();
                objCmd.Parameters.Add("P_EMP_CODE", OracleType.VarChar).Value = model.EMPLOYEE_CODE;
                objCmd.Parameters.Add("P_INVOICE_NO", OracleType.VarChar).Value = model.InvoiceNo;
                objCmd.Parameters.Add("P_S_NO", OracleType.VarChar).Value = model.FromInvoiceNo;
                objCmd.Parameters.Add("P_E_NO", OracleType.VarChar).Value = model.ToInvoiceNo;
            
                objCmd.Parameters.Add("return_value", OracleType.Cursor).Direction = ParameterDirection.ReturnValue;
                objConn.Open();
                objCmd.ExecuteNonQuery();
                OracleDataReader rdr = objCmd.ExecuteReader();
                DataTable dt = new DataTable();


                if (rdr.HasRows)
                {
                    dt.Load(rdr);

                }
                ExtensionMethod.ChangeColumnDataType(dt, "Invoice_Date", typeof(string));
                ExtensionMethod.ChangeColumnDataType(dt, "Delivery_Date", typeof(string));

                return dt;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

        }
        public DataTable GetDateWiseInvoiceReportTPFN(InvoiceReportProviderModel model)
        {
            try
            {
                if (model.chkInvoiceDate != "chkTrue")
                {
                    model.InvoiceDate = "";
                }
                if (model.chkInvoiceNo != "chkTrue")
                {
                    model.InvoiceNo = "";
                }
                if (model.chkFromInvoice != "chkTrue")
                {
                    model.FromInvoiceNo = "";
                    model.ToInvoiceNo = "";
                }
                if (model.ChkSR != "chkTrue")
                {
                    model.EMPLOYEE_CODE = "";
                }

                OracleConnection objConn = new OracleConnection(dbConnection.StringRead());
                OracleCommand objCmd = new OracleCommand();
                objCmd.Connection = objConn;
                objCmd.CommandText = "FNC_INVOICE_REPORT_TP";//"";
                if (model.rdbName == "DateWiseInvoicePOSIssueTpLQ6x8")
                {
                    objCmd.CommandText = "FNC_INVOICE_REPORT_TP";//"";
                }

                string d = HttpContext.Current.Session["DistributorCode"].ToString();
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.Add("vP_DATE", OracleType.VarChar).Value = model.InvoiceDate;
                objCmd.Parameters.Add("P_CUSTOMER_CODE", OracleType.VarChar).Value = HttpContext.Current.Session["DistributorCode"].ToString();
                objCmd.Parameters.Add("P_EMP_CODE", OracleType.VarChar).Value = model.EMPLOYEE_CODE;
                objCmd.Parameters.Add("P_INVOICE_NO", OracleType.VarChar).Value = model.InvoiceNo;
                objCmd.Parameters.Add("P_S_NO", OracleType.VarChar).Value = model.FromInvoiceNo;
                objCmd.Parameters.Add("P_E_NO", OracleType.VarChar).Value = model.ToInvoiceNo;
                objCmd.Parameters.Add("return_value", OracleType.Cursor).Direction = ParameterDirection.ReturnValue;
                objConn.Open();
                objCmd.ExecuteNonQuery();
                OracleDataReader rdr = objCmd.ExecuteReader();
                DataTable dt = new DataTable();


                if (rdr.HasRows)
                {
                    dt.Load(rdr);

                }
                ExtensionMethod.ChangeColumnDataType(dt, "Invoice_Date", typeof(string));
                ExtensionMethod.ChangeColumnDataType(dt, "Delivery_Date", typeof(string));

                return dt;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

        }

        
        public DataTable GetDateWiseInvoiceSummary(InvoiceReportProviderModel model)
        {
            string srDate = "";
            string srCode = "";
            string Qry = " Select INVOICE_DATE,DELIVERY_DATE,CUSTOMER_CODE,CUSTOMER_NAME,MARKET_CODE,MARKET_NAME,ROUTE_CODE,ROUTE_NAME,EMPLOYEE_CODE,EMPLOYEE_NAME,PRODUCT_CODE,PRODUCT_NAME,PRODUCT_NAME_BN,PACK_SIZE,SHIPPER_QTY,Sum(ISSUED_QTY_REPLACE) ISSUED_QTY_REPLACE,Sum(ISSUED_QTY) ISSUED_QTY,Sum(BONUS_QTY) BONUS_QTY,Sum(DISPLAY_BONUS_QTY) DISPLAY_BONUS_QTY,Sum(TRADE_BONUS_QTY) TRADE_BONUS_QTY,Sum(TOTAL_QTY) TOTAL_QTY " +
                         " from VR_RETAILER_INVOICE_SUMMARY " +                      
                         " Where CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";

            //if (model.chkInvoiceDate == "chkTrue")
            //{
            //    Qry = Qry + " and To_char(INVOICE_DATE,'dd/MM/yyyy')='" + model.InvoiceDate + "'";
            //}

            if (model.chkDeliveryDate == "chkTrue")
            {
                Qry = Qry + " and To_char(DELIVERY_DATE,'dd/MM/yyyy')='" + model.DeliveryDate + "'";
                srDate = dateFormate.StringDateDdMonYYYY(model.DeliveryDate);
                //select FN_DELIVERY_CHALLAN_GIFT('01-mar-2016','14-mar-2016','') from Dual
            }

            //if (model.chkInvoiceNo == "chkTrue")
            //{
            //    Qry = Qry + " and INVOICE_NO='" + model.InvoiceNo + "'";
            //}
            //if (model.chkFromInvoice == "chkTrue")
            //{
            //    Qry = Qry + " and INVOICE_NO Between '" + model.FromInvoiceNo + "' and '" + model.ToInvoiceNo + "'";
            //}

            if (model.ChkSR == "chkTrue")
            {
                Qry = Qry + " And EMPLOYEE_CODE= '" + model.EMPLOYEE_CODE + "' ";
                srCode= model.EMPLOYEE_CODE ;
            }
            Qry = Qry + "Group by INVOICE_DATE,DELIVERY_DATE,CUSTOMER_CODE,CUSTOMER_NAME,MARKET_CODE,MARKET_NAME,ROUTE_CODE,ROUTE_NAME,EMPLOYEE_CODE,EMPLOYEE_NAME,PRODUCT_CODE,PRODUCT_NAME,PRODUCT_NAME_BN,PACK_SIZE,SHIPPER_QTY Order by PRODUCT_CODE";
            giftItem = GiftSummary(srDate, srCode);
            invAmt = InvAmtSummary(srDate, srCode);
            DataTable dt = dbHelper.GetDataTable(Qry);
            return dt;
        }

        private string InvAmtSummary(string srDate, string srCode)
        {
            string stinvAmt = "";
            string Qry = "select FN_DELIVERY_CHALLAN_INV_AMT('" + srDate + "','" + srDate + "','" + srCode + "','" + HttpContext.Current.Session["DistributorCode"].ToString() + "') from Dual";
            DataTable dt = dbHelper.GetDataTable(Qry);
            if(dt.Rows.Count>0)
            {
                stinvAmt="Invoice Amt: "+dt.Rows[0][0].ToString();
            }
            return stinvAmt;
        }

        private string GiftSummary(string srDate, string srCode)
        {
            string stGift = "";
            string Qry = "select FN_DELIVERY_CHALLAN_GIFT('" + srDate + "','" + srDate + "','" + srCode + "','" + HttpContext.Current.Session["DistributorCode"].ToString() + "') from Dual";
            DataTable dt = dbHelper.GetDataTable(Qry);
            if (dt.Rows.Count > 0)
            {
                stGift = "Gift Item: " + dt.Rows[0][0].ToString();
            }
            return stGift;
        }


        public List<InvoiceReportProviderModel> GetFromInviceNo(string InvoiceDate)
        {
           // string Qry = "Select distinct INVOICE_NO,INVOICE_DATE From VR_RETAILER_INVOICE where CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "' and INVOICE_DATE='" + InvoiceDate + "' order by INVOICE_NO Asc";          
            InvoiceDate = dateFormate.StringDateDdMonYYYY(InvoiceDate);
            string Qry = "SELECT  INVOICE_NO, TO_CHAR(INVOICE_DATE, 'DD/MM/YYYY') INVOICE_DATE FROM    INVOICE_MST WHERE   CUSTOMER_CODE = '" + HttpContext.Current.Session["DistributorCode"].ToString() + "' AND     TRUNC(INVOICE_DATE) = '" + InvoiceDate + "' ORDER BY INVOICE_NO Asc";

            
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<InvoiceReportProviderModel> item;
            item = (from DataRow row in dt.Rows
                    select new InvoiceReportProviderModel
                    {
                        FromInvoiceNo = row["INVOICE_NO"].ToString(),
                        ToInvoiceNo = row["INVOICE_NO"].ToString()

                    }).ToList();
            return item;
        }

        public List<InvoiceReportProviderModel> GetToInviceNo(string InvoiceDate)
        {
            // string Qry = "Select distinct INVOICE_NO,INVOICE_DATE From VR_RETAILER_INVOICE where CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "' and INVOICE_DATE='" + InvoiceDate + "' order by INVOICE_NO Desc";
          
           InvoiceDate = dateFormate.StringDateDdMonYYYY(InvoiceDate);
           string Qry = "SELECT  INVOICE_NO, TO_CHAR(INVOICE_DATE, 'DD/MM/YYYY') INVOICE_DATE FROM    INVOICE_MST WHERE   CUSTOMER_CODE = '" + HttpContext.Current.Session["DistributorCode"].ToString() + "' AND     TRUNC(INVOICE_DATE) = '" + InvoiceDate + "' ORDER BY INVOICE_NO DESC";

          DataTable dt = dbHelper.GetDataTable(Qry);
            List<InvoiceReportProviderModel> item;
            item = (from DataRow row in dt.Rows
                    select new InvoiceReportProviderModel
                    {
                        FromInvoiceNo = row["INVOICE_NO"].ToString(),
                        ToInvoiceNo = row["INVOICE_NO"].ToString()
                    }).ToList();

            return item;
        }

        public List<TradeProgram> TradeProgramList()
        {
            string Qry = "Select distinct PROGRAM_NO,TITLE,To_Char(TRADE_EFFECT_FROM_DATE,'dd/MM/yyyy') TRADE_EFFECT_FROM_DATE,To_Char(TRADE_EFFECT_TO_DATE,'dd/MM/yyyy') TRADE_EFFECT_TO_DATE,CATEGORY_CODE,CATEGORY_NAME From VW_TRADE_PROGRAM_LIST Order by PROGRAM_NO Desc --Where CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "' ";
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<TradeProgram> item;
            item = (from DataRow row in dt.Rows
                    select new TradeProgram
                    {
                        ProgramNo = row["PROGRAM_NO"].ToString(),
                        ProgramTitle = row["TITLE"].ToString(),                  
                        TypeCode = row["CATEGORY_CODE"].ToString(),
                        TypeName = row["CATEGORY_NAME"].ToString(),
                        FromDate = row["TRADE_EFFECT_FROM_DATE"].ToString(),
                        ToDate = row["TRADE_EFFECT_TO_DATE"].ToString()
                        
                    }).ToList();

            return item;
        }
        public List<TradeProgram> TradeProgramListDateWise(string RouteDate)
        {
            string Qry = "Select distinct PROGRAM_NO,TITLE,To_Char(TRADE_EFFECT_FROM_DATE,'dd/MM/yyyy')TRADE_EFFECT_FROM_DATE,To_Char(TRADE_EFFECT_TO_DATE,'dd/MM/yyyy')TRADE_EFFECT_TO_DATE,CATEGORY_CODE,CATEGORY_NAME From VW_TRADE_PROGRAM_LIST Order by PROGRAM_NO Desc --Where CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "' ";
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<TradeProgram> item;
            item = (from DataRow row in dt.Rows
                    select new TradeProgram
                    {
                        ProgramNo = row["PROGRAM_NO"].ToString(),
                        ProgramTitle = row["TITLE"].ToString(),
                        TypeCode = row["CATEGORY_CODE"].ToString(),
                        TypeName = row["CATEGORY_NAME"].ToString(),
                        FromDate = row["TRADE_EFFECT_FROM_DATE"].ToString(),
                        ToDate = row["TRADE_EFFECT_TO_DATE"].ToString()

                    }).ToList();

            return item;
        }
        public DataTable GetTradeProgramWiseInvoice(InvoiceReportProviderModel model)
        {
    
            //string Qry2 = " SELECT A.INVOICE_NO,A.INV_GIFT,A.CUSTOMER_CODE,A.INVOICE_DATE,A.DELIVERY_DATE,A.INV_TYPE_CODE,A.TYPE_NAME, A.CUSTOMER_NAME,A.CUSTOMER_ADDRESS,A.EMPLOYEE_CODE,A.EMPLOYEE_NAME,A.RETAILER_CODE,A.RETAILER_NAME, A.ADDRESS,A.CONTACT_NO,A.RETAILER_NAME_ENG,A.ADDRESS_ENG,A.RETAILER_NAME_BN,A.RETAILER_ADDRESS_BN,A.MARKET_CODE,A.MARKET_NAME,A.ROUTE_CODE,A.ROUTE_NAME,A.PRODUCT_CODE,A.PRODUCT_NAME,A.PRODUCT_NAME_BN," +
            //              " A.PACK_SIZE,A.SHIPPER_QTY,A.PRODUCT_PRICE, A.QTY,A.IB_PRODUCT_CODE,A.IB_PRODUCT_NAME,A.IB_PRODUCT_NAME_BN,A.IB_PACK_SIZE,A.BONUS_QTY,A.BONUS,A.ISSUED_QTY,A.RTL_DISCOUNT,A.RTL_DISCOUNT_VAL,A.PROD_DISCOUNT,A.PROD_DISCOUNT_VAL,A.BONUS_PRICE_DISCOUNT,A.TOTAL_VAL,A.TOTAL_ADJUSTMENT,"+
            //              " A.NET_INV_AMOUNT,A.GRAND_TOTAL,A.SLAB_ADJUSTMENT,A.SLAB_ADJ_VAL,A.NET_VAL,A.TOTAL_QTY,A.RET_DISC_PER  "+
            //              " FROM (SELECT * FROM VR_RETAILER_INVOICE WHERE CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "') A,(SELECT  DISTINCT  INVOICE_NO, CUSTOMER_CODE FROM VW_TRADE_PROG_WISE_INVOICE_V1 WHERE CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'  AND TYPE='" + model.TypeCode + "'  AND TRADE_PROGRAM_NO=" + model.ProgramNo + ") B " +
            //              " WHERE A.INVOICE_NO=B.INVOICE_NO";

              string Qry = "Select FNC_INVOICE_REPORT_TRADE ('" + HttpContext.Current.Session["DistributorCode"].ToString() + "','" + model.ProgramNo + "') from Dual";
          
            OracleConnection objConn = new OracleConnection(dbConnection.StringRead());
            OracleCommand objCmd = new OracleCommand();
            objCmd.Connection = objConn;
            objCmd.CommandText = "FNC_INVOICE_REPORT_TRADE"; 
            objCmd.CommandType = CommandType.StoredProcedure;         
            objCmd.Parameters.Add("P_CUSTOMER_CODE", OracleType.VarChar).Value = HttpContext.Current.Session["DistributorCode"].ToString();         
             objCmd.Parameters.Add("P_TRADE_PROGRAM_NO", OracleType.VarChar).Value = model.ProgramNo;
            objCmd.Parameters.Add("return_value", OracleType.Cursor).Direction = ParameterDirection.ReturnValue;
            objConn.Open();
            objCmd.ExecuteNonQuery();
            OracleDataReader rdr = objCmd.ExecuteReader();
            DataTable dt = new DataTable();


            if (rdr.HasRows)
            {
                dt.Load(rdr);

            }
            ExtensionMethod.ChangeColumnDataType(dt, "Invoice_Date", typeof(string));
            ExtensionMethod.ChangeColumnDataType(dt, "Delivery_Date", typeof(string));
        
            return dt;
        }

        private string GetString(string WhereCloseQry)
        {
           string Where = "";
           DataTable dt = dbHelper.GetDataTable(WhereCloseQry);

           if (dt.Rows.Count>0)
           {
               for (int i = 0; i < dt.Rows.Count;i++ )
               {
                   if(i==0)
                   {
                       Where = "'"+ dt.Rows[i][0].ToString()+"'";
                   }
                   else if (i == dt.Rows.Count - 1)
                   {
                       Where = Where + "," + "'" + dt.Rows[i][0].ToString() + "'";
                   }
                   else
                   {
                       Where = Where + "," + "'" + dt.Rows[i][0].ToString() + "'";
                   }
               }
           }      
           
            return Where;
        }



        public DataTable GetInvoiceDeliverySummary(InvoiceReportProviderModel model)
        {
            string srDate = "";
            string srCode = "";

            string Qry = " SELECT * FROM VR_INVOICE_DELIVERY_SUMMARY WHERE CUSTOMER_CODE =  '" + HttpContext.Current.Session["DistributorCode"].ToString() + "'  ";

            if (model.chkDeliveryDate == "chkTrue")
            {
                Qry = Qry + " and To_Char(DELIVERY_DATE,'dd/MM/yyyy') ='" + model.DeliveryDate + "'";
                srDate = dateFormate.StringDateDdMonYYYY(model.DeliveryDate);
            }
           

            if (model.ChkSR == "chkTrue")
            {
                Qry = Qry + " and EMPLOYEE_CODE='" + model.EMPLOYEE_CODE + "'";
                srCode = model.EMPLOYEE_CODE;

            }
            //           WHERE     DELIVERY_DATE  =  :P_DATE          
            //AND (CUSTOMER_CODE =  :P_CUSTOMER_CODE OR NVL(:P_CUSTOMER_CODE,'ALL')='ALL')   
            //AND (EMPLOYEE_CODE =  :P_EMP_CODE   OR NVL(:P_EMP_CODE,'ALL')='ALL');

            giftItem = GiftSummary(srDate, srCode);
            invAmt = InvAmtSummary(srDate, srCode);
            DataTable dt = dbHelper.GetDataTable(Qry);
            return dt;
        }


        public DataTable GetDateWiseInvoiceFNForDS(InvoiceReportProviderModel model)
        {
            try
            {
                if (model.chkInvoiceDate != "chkTrue")
                {
                    model.InvoiceDate = "";
                }
                if (model.chkInvoiceNo != "chkTrue")
                {
                    model.InvoiceNo = "";
                }
                if (model.chkFromInvoice != "chkTrue")
                {
                    model.FromInvoiceNo = "";
                    model.ToInvoiceNo = "";
                }
                if (model.ChkSR != "chkTrue")
                {
                    model.EMPLOYEE_CODE = "";
                }

                OracleConnection objConn = new OracleConnection(dbConnection.StringRead());
                OracleCommand objCmd = new OracleCommand();
                objCmd.Connection = objConn;
                objCmd.CommandText = "FNC_INVOICE_REPORT_LQ_NEW";//"";



                string d = HttpContext.Current.Session["DistributorCode"].ToString();
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.Add("vP_DATE", OracleType.VarChar).Value = model.InvoiceDate;
                objCmd.Parameters.Add("P_CUSTOMER_CODE", OracleType.VarChar).Value = HttpContext.Current.Session["DistributorCode"].ToString();
                objCmd.Parameters.Add("P_EMP_CODE", OracleType.VarChar).Value = model.EMPLOYEE_CODE;
                objCmd.Parameters.Add("P_INVOICE_NO", OracleType.VarChar).Value = model.InvoiceNo;
                objCmd.Parameters.Add("P_S_NO", OracleType.VarChar).Value = model.FromInvoiceNo;
                objCmd.Parameters.Add("P_E_NO", OracleType.VarChar).Value = model.ToInvoiceNo;
                objCmd.Parameters.Add("return_value", OracleType.Cursor).Direction = ParameterDirection.ReturnValue;
                objConn.Open();
                objCmd.ExecuteNonQuery();
                OracleDataReader rdr = objCmd.ExecuteReader();
                DataTable dt = new DataTable();
                if (rdr.HasRows)
                {
                    dt.Load(rdr);

                }




      









                DataTable dtDs = new DataTable("tblInvoice");
                dtDs.Columns.Add("Invoice_No");
                dtDs.Columns.Add("Order_No");
                dtDs.Columns.Add("Inv_Gift");
                dtDs.Columns.Add("Invoice_Date");
                dtDs.Columns.Add("Delivery_Date");
                dtDs.Columns.Add("Type");
                dtDs.Columns.Add("Inv_Type_Code");
                dtDs.Columns.Add("Type_Name");
                dtDs.Columns.Add("Customer_Code");
                dtDs.Columns.Add("Customer_Name");
                dtDs.Columns.Add("Customer_Address");

                dtDs.Columns.Add("Employee_Code");
                dtDs.Columns.Add("Employee_Name");

                dtDs.Columns.Add("Retailer_Code");
                dtDs.Columns.Add("Retailer_Name");
                dtDs.Columns.Add("Retailer_Address");
                dtDs.Columns.Add("Retailer_Name_BN");
                dtDs.Columns.Add("Retailer_Address_BN");
                dtDs.Columns.Add("Contact_No");

                dtDs.Columns.Add("Market_Code");
                dtDs.Columns.Add("Market_Name");
                dtDs.Columns.Add("Route_Code");
                dtDs.Columns.Add("Route_Name");
                dtDs.Columns.Add("Product_Code");
                dtDs.Columns.Add("Product_Name");
                dtDs.Columns.Add("Product_Name_BN");
                dtDs.Columns.Add("Pack_Size");

                dtDs.Columns.Add("Product_Batch_No");
                dtDs.Columns.Add("Product_Lot_No");
                dtDs.Columns.Add("Product_Price");
                dtDs.Columns.Add("ShipperQty");
                dtDs.Columns.Add("Qty");
                dtDs.Columns.Add("IB_Product_Code");
                dtDs.Columns.Add("IB_Product_Name");
                dtDs.Columns.Add("IB_Product_Name_BN");
                dtDs.Columns.Add("IB_Pack_Size");
                dtDs.Columns.Add("Bonus_Qty");
                dtDs.Columns.Add("Bonus");
                dtDs.Columns.Add("Bonus_Price_Discount");
                dtDs.Columns.Add("Prod_Discount_Val");
                // dtDs.Columns.Add("BNS");

                dtDs.Columns.Add("Net_Val");
                dtDs.Columns.Add("Net_Inv_Amount");
                dtDs.Columns.Add("Grand_Total");
                dtDs.Columns.Add("Slab_Adjustment");
                dtDs.Columns.Add("Slab_Adj_Val");

                dtDs.Columns.Add("Ret_Disc_Per");
                dtDs.Columns.Add("Bonus_Price_Discount_Deduct");
                dtDs.Columns.Add("Net_Inv_value_After_Deduct");


                dtDs.Columns.Add("Trade_Program_Status");

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    // Create a data row of the created table...
                    DataRow row = dtDs.NewRow();
                    // Assign values to each cell. We can assign any type of data to the cell (object type)           
                    row["Invoice_No"] = dt.Rows[i]["Invoice_No"].ToString();
                    row["Order_No"] = dt.Rows[i]["Order_No"].ToString();
                    row["Inv_Gift"] = dt.Rows[i]["Invoice_No"].ToString();
                    row["Invoice_Date"] = dt.Rows[i]["Invoice_Date"].ToString();
                    row["Delivery_Date"] = dt.Rows[i]["Delivery_Date"].ToString();
                    row["Type"] =  dt.Rows[i]["Type"].ToString();
                    row["Inv_Type_Code"] = dt.Rows[i]["Inv_Type_Code"].ToString();
                    row["Type_Name"] = dt.Rows[i]["Type_Name"].ToString();
                    row["Customer_Code"] = dt.Rows[i]["Customer_Code"].ToString();
                    row["Customer_Name"] = dt.Rows[i]["Customer_Name"].ToString();
                    row["Customer_Address"] = dt.Rows[i]["Customer_Address"].ToString();
                    row["Retailer_Code"] = dt.Rows[i]["Retailer_Code"].ToString();
                    row["Retailer_Name"] = dt.Rows[i]["Retailer_Name"].ToString();
                    row["Retailer_Address"] = dt.Rows[i]["Address"].ToString();
                    row["Retailer_Name_BN"] = dt.Rows[i]["Retailer_Name_BN"].ToString();
                    row["Retailer_Address_BN"] = dt.Rows[i]["Address"].ToString();
                    row["Contact_No"] = dt.Rows[i]["Contact_No"].ToString();

                    row["Market_Code"] = dt.Rows[i]["Market_Code"].ToString();
                    row["Market_Name"] = dt.Rows[i]["Market_Name"].ToString();
                    row["Route_Code"] = dt.Rows[i]["Route_Code"].ToString();
                    row["Route_Name"] = dt.Rows[i]["Route_Name"].ToString();

                    row["Product_Code"] = dt.Rows[i]["Product_Code"].ToString();
                    row["Product_Name"] = dt.Rows[i]["Product_Name"].ToString();
                    row["Product_Name_BN"] = dt.Rows[i]["Product_Name_BN"].ToString();
                    row["Pack_Size"] = dt.Rows[i]["Pack_Size"].ToString();

                    // row["Product_Batch_No"] = dt.Rows[i]["Product_Batch_No"].ToString();
                    //  row["Product_Lot_No"] = dt.Rows[i]["Product_Lot_No"].ToString();
                    row["Product_Price"] = dt.Rows[i]["Product_Price"].ToString();
                    row["ShipperQty"] = dt.Rows[i]["Shipper_Qty"].ToString();
                    row["Qty"] = dt.Rows[i]["Qty"].ToString();

                    row["IB_Product_Code"] = dt.Rows[i]["IB_Product_Code"].ToString();
                    row["IB_Product_Name"] = dt.Rows[i]["Product_Name"].ToString();
                    row["IB_Product_Name_BN"] = dt.Rows[i]["IB_Product_Name_BN"].ToString();
                    row["IB_Pack_Size"] = dt.Rows[i]["IB_Pack_Size"].ToString();
                    row["Bonus_Qty"] = dt.Rows[i]["Bonus_Qty"].ToString();
                    row["Bonus"] = dt.Rows[i]["Bonus"].ToString();

                    row["Bonus_Price_Discount"] = dt.Rows[i]["Bonus_Price_Discount"].ToString();
                    row["Prod_Discount_Val"] = dt.Rows[i]["Prod_Discount_Val"].ToString();
                    //   row["BNS"] = dt.Rows[i]["BNS"].ToString();
                    row["Net_Val"] = dt.Rows[i]["Net_Val"].ToString();
                    row["Net_Inv_Amount"] = dt.Rows[i]["NET_INV_AMOUNT"].ToString();
                    row["Grand_Total"] = dt.Rows[i]["Grand_Total"].ToString();
                    row["Slab_Adjustment"] = dt.Rows[i]["Slab_Adjustment"].ToString();
                    row["Slab_Adj_Val"] = dt.Rows[i]["Slab_Adj_Val"].ToString();


                    row["Ret_Disc_Per"] = 0;// dt.Rows[i]["Ret_Disc_Per"].ToString();
                    row["Bonus_Price_Discount_Deduct"] = 0;// dt.Rows[i]["Bonus_Price_Discount_Deduct"].ToString();
                    row["Net_Inv_value_After_Deduct"] = 0;// dt.Rows[i]["Net_Inv_value_After_Deduct"].ToString();

                    row["Trade_Program_Status"] =  dt.Rows[i]["TRADE_PROGRAM_STATUS"].ToString().Trim();
                    dtDs.Rows.Add(row);
                }
                //ExtensionMethod.ChangeColumnDataType(dt, "Invoice_Date", typeof(string));
                //ExtensionMethod.ChangeColumnDataType(dt, "Delivery_Date", typeof(string));


                DataTable viewDTL3 = new DataView(dt).ToTable(true, "INVOICE_NO", "Type");
                DataRow[] drArrayDTL3 = viewDTL3.Select("INVOICE_NO='2502058531717'");

                DataTable tdt3 = new DataTable();
                tdt3 = viewDTL3.Clone();
                foreach (DataRow row in drArrayDTL3)
                {
                    tdt3.ImportRow(row);
                }







                return dt;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

        }
    }

    public class OrderReportProviderDAO
    {
        DBConnection dbConnection = new DBConnection();
        DBHelper dbHelper = new DBHelper();
        DateFormate dateFormate = new DateFormate();
        // dateFormate.StringDateDdMonYYYY(model.DispatchDate)
        public DataTable GetDateWiseOrder(OrderReportProviderModel model)
        {
            string Qry = " Select * from V_RETAILER_ORDER Where CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "' ";
            if (model.chkOrderDate == "chkTrue")
            {
                Qry = Qry + " and To_Date(ORDER_DATE,'dd-mon-rrrr') Between '" + dateFormate.StringDateDdMonYYYY(model.OrderFromDate) + "' and '" + dateFormate.StringDateDdMonYYYY(model.OrderToDate) + "'";
            }
            if (model.chkSRName == "chkTrue")
            {
                Qry = Qry + " and Employee_Code='" + model.SRCode + "'";
            }
            Qry = Qry + " Order by PRODUCT_CODE";
            DataTable dt = dbHelper.GetDataTable(Qry);
            return dt;
        }
        public List<OrderReportProviderModel> GetCmbDataListForSR()
        {
            string Qry = " SELECT distinct EMP_CODE,EMP_NAME||' | '||EMP_CODE EMP_NAME FROM VW_CUST_SR_RET_RELATION Where CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "' ORDER BY EMP_NAME ";

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<OrderReportProviderModel> item;
            item = (from DataRow row in dt.Rows
                    select new OrderReportProviderModel
                    {
                        SRCode = row["EMP_CODE"].ToString(),
                        SRName = row["EMP_NAME"].ToString()
                    }).ToList();

            return item;
        }

        public DataTable GetDateWiseOrderVsSales(OrderReportProviderModel model)
        {
            string Qry =" Select ORDER_DATE,CUSTOMER_CODE,CUSTOMER_NAME,EMPLOYEE_CODE,EMPLOYEE_NAME,PRODUCT_CODE,PRODUCT_NAME,PACK_SIZE,"+
                        " PRODUCT_PRICE,Sum(ORDER_QTY) ORDER_QTY, Sum(ORDER_VALUE) ORDER_VALUE,Sum(SALES_QTY) SALES_QTY,Sum(SALES_VALUE) SALES_VALUE,"+
                        " Round((Sum(SALES_VALUE)/Decode(Sum(ORDER_VALUE),0,1 ,Sum(ORDER_VALUE)))*100,2) ACHIEVEMENT" +
                        " from VR_ORDER_VS_SALES "+                     
                        " Where CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";

            if (model.chkOrderDate == "chkTrue")
            {
                Qry = Qry + " and To_Date(ORDER_DATE,'dd-mon-rrrr') Between '" + dateFormate.StringDateDdMonYYYY(model.OrderFromDate) + "' and '" + dateFormate.StringDateDdMonYYYY(model.OrderToDate) + "'";
            }
            if (model.chkSRName == "chkTrue")
            {
                Qry = Qry + " and Employee_Code='" + model.SRCode + "'";
            }
            Qry = Qry + " Group by  ORDER_DATE,CUSTOMER_CODE,CUSTOMER_NAME,EMPLOYEE_CODE,EMPLOYEE_NAME,PRODUCT_CODE,PRODUCT_NAME,PACK_SIZE,PRODUCT_PRICE  Order by PRODUCT_CODE";
            DataTable dt = dbHelper.GetDataTable(Qry);
            return dt;
        }

        public DataTable GetInvoicewiseReturnProduct(OrderReportProviderModel model)
        {
            string Qry = "SELECT * FROM VW_RETAILER_RETURN_DETAILS where CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";
            if (model.chkOrderDate == "chkTrue")
            {
                Qry = Qry + " and To_Date(RETURN_DATE,'dd-mon-rrrr') Between '" + dateFormate.StringDateDdMonYYYY(model.OrderFromDate) + "' and '" + dateFormate.StringDateDdMonYYYY(model.OrderToDate) + "'";
            }
            if (model.chkSRName == "chkTrue")
            {
                Qry = Qry + " and Employee_Code='" + model.SRCode + "'";
            }
            Qry = Qry + " Order by RETURN_PRODUCT_CODE";
            DataTable dt = dbHelper.GetDataTable(Qry);
            return dt;
        }

        public DataTable GetReplacementReceiveFromRetailer(OrderReportProviderModel model)
        {
            string Qry = "SELECT TYPE,ORDER_NO,To_Char(ORDER_DATE,'dd/MM/yyyy') ORDER_DATE,CUSTOMER_CODE,CUSTOMER_NAME,CUSTOMER_ADDRESS,MARKET_CODE,MARKET_NAME,ROUTE_CODE,RETAILER_CODE,RETAILER_NAME,RETAILER_ADDRESS,EMPLOYEE_CODE,EMPLOYEE_NAME,PRODUCT_CODE,PRODUCT_NAME,PACK_SIZE,QUANTITY,PRODUCT_PRICE,TOTAL_VALUE " +
                "FROM VW_REPLACE_ORDER_COLLECT_PROD where CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";
            if (model.chkOrderDate == "chkTrue")
            {
                Qry = Qry + " and To_Date(ORDER_DATE,'dd-mon-rrrr') Between '" + dateFormate.StringDateDdMonYYYY(model.OrderFromDate) + "' and '" + dateFormate.StringDateDdMonYYYY(model.OrderToDate) + "'";
            }
            if (model.chkSRName == "chkTrue")
            {
                Qry = Qry + " and EMPLOYEE_CODE='" + model.SRCode + "'";
            }
            Qry = Qry + " ORDER BY ORDER_NO DESC";


            OrderAmt = OrderSum(model);
            CollectionAmt = CollectionSum(model);


            DataTable dt = dbHelper.GetDataTable(Qry);
            return dt;
        }


        public string OrderSum(OrderReportProviderModel model)
        {
            string stinvAmt = "0";
            string Qry = "Select Sum(TOTAL_VALUE)  from VW_REPLACE_ORDER_COLLECT_PROD Where TYPE='Order'";

            if (model.chkOrderDate == "chkTrue")
            {
                Qry = Qry + " and To_Date(ORDER_DATE,'dd-mon-rrrr') Between '" + dateFormate.StringDateDdMonYYYY(model.OrderFromDate) + "' and '" + dateFormate.StringDateDdMonYYYY(model.OrderToDate) + "'";
            }
            if (model.chkSRName == "chkTrue")
            {
                Qry = Qry + " and EMPLOYEE_CODE='" + model.SRCode + "'";
            }

            DataTable dt = dbHelper.GetDataTable(Qry);
            if (dt.Rows.Count > 0)
            {
                stinvAmt = "Order Amount: " + dt.Rows[0][0].ToString();
            }
            else
            {
                stinvAmt = "Order Amount: 0";
            }
            return stinvAmt;
        }
        public string CollectionSum(OrderReportProviderModel model)
        {
            string stinvAmt = "";
            string Qry = "Select Sum(TOTAL_VALUE)  from VW_REPLACE_ORDER_COLLECT_PROD Where TYPE='Collection'";

            if (model.chkOrderDate == "chkTrue")
            {
                Qry = Qry + " and To_Date(ORDER_DATE,'dd-mon-rrrr') Between '" + dateFormate.StringDateDdMonYYYY(model.OrderFromDate) + "' and '" + dateFormate.StringDateDdMonYYYY(model.OrderToDate) + "'";
            }
            if (model.chkSRName == "chkTrue")
            {
                Qry = Qry + " and EMPLOYEE_CODE='" + model.SRCode + "'";
            }

            DataTable dt = dbHelper.GetDataTable(Qry);
            if (dt.Rows.Count > 0)
            {
                stinvAmt = "Collection Amount: " + dt.Rows[0][0].ToString();
            }
            else
            {
                stinvAmt = "Collection Amountt: 0";
            }
            return stinvAmt;
        }



        public string OrderAmt { get; set; }

        public string CollectionAmt { get; set; }


        public DataTable GetReplacementReceiveFromRetailerForRawExcel(OrderReportProviderModel model)
        {
            string Qry = "SELECT TYPE,ORDER_NO,To_Char(ORDER_DATE,'dd/MM/yyyy') ORDER_DATE,CUSTOMER_CODE,CUSTOMER_NAME,CUSTOMER_ADDRESS,MARKET_CODE,MARKET_NAME,ROUTE_CODE,RETAILER_CODE,RETAILER_NAME,RETAILER_ADDRESS,EMPLOYEE_CODE,EMPLOYEE_NAME,PRODUCT_CODE,PRODUCT_NAME,PACK_SIZE,QUANTITY,PRODUCT_PRICE,TOTAL_VALUE " +
                "FROM VW_REPLACE_ORDER_COLLECT_PROD where CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";
            if (model.chkOrderDate == "chkTrue")
            {
                Qry = Qry + " and To_Date(ORDER_DATE,'dd-mon-rrrr') Between '" + dateFormate.StringDateDdMonYYYY(model.OrderFromDate) + "' and '" + dateFormate.StringDateDdMonYYYY(model.OrderToDate) + "'";
            }
            if (model.chkSRName == "chkTrue")
            {
                Qry = Qry + " and EMPLOYEE_CODE='" + model.SRCode + "'";
            }
            Qry = Qry + " ORDER BY ORDER_NO,ORDER_DATE, TYPE DESC";


            OrderAmt = OrderSum(model);
            CollectionAmt = CollectionSum(model);


            DataTable dt = dbHelper.GetDataTable(Qry);
            return dt;
        }
    }
}