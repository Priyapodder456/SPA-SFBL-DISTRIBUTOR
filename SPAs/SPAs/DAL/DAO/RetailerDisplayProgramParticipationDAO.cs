using MRS.DAL.Common;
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
    public class RetailerDisplayProgramParticipationDAO
    {
        IDGenerated idGenerated = new IDGenerated();
        DBHelper dbHelper = new DBHelper();
        DBConnection dbConnection = new DBConnection();
        public string maxID { get; set; }

        public List<RetailerDisplayProgramParticipationModel> GetProgramList(int RetailerCode)
        {
            try
            {               
                using (OracleConnection objConn = new OracleConnection(dbConnection.StringRead()))
                {
                    using (OracleCommand objCmd = new OracleCommand())
                    {
                        objCmd.Connection = objConn;
                        objCmd.CommandText = "FNC_DISPLAY_PROGRAM_LIST";
                        objCmd.CommandType = CommandType.StoredProcedure;
                        objCmd.Parameters.Add("vCUSTOMER_CODE", OracleType.VarChar).Value = HttpContext.Current.Session["DistributorCode"].ToString();
                        objCmd.Parameters.Add("vRETAILER_CODE", OracleType.VarChar).Value = RetailerCode;
                        objCmd.Parameters.Add("return_value", OracleType.Cursor).Direction = ParameterDirection.ReturnValue;
                        objConn.Open();
                        objCmd.ExecuteNonQuery();
                        OracleDataReader rdr = objCmd.ExecuteReader();
                        DataTable dt = new DataTable();
                        if (rdr.HasRows)
                        {
                            dt.Load(rdr);
                        }
                        List<RetailerDisplayProgramParticipationModel> item;
                        //using lamdaexpression
                        item = (from DataRow row in dt.Rows
                                select new RetailerDisplayProgramParticipationModel
                                {
                                    DisplayProgramName = row["DISPLAY_PROGRAM_NAME"].ToString(),
                                    DisplayProgramCode = row["DISPLAY_PROGRAM_NO"].ToString(),
                                    FromDate = Convert.ToDateTime(row["EFFECT_FROM_DATE"]).ToString("dd-MMM-yyyy"),
                                    ToDate = Convert.ToDateTime(row["EFFECT_TO_DATE"]).ToString("dd-MMM-yyyy"),
                                   
                                    ALLOCATION_LIMIT = Convert.ToInt32(row["ALLOCATION_LIMIT"].ToString()),
                                    NO_OF_PARTICIPATE = Convert.ToInt32(row["NO_OF_PARTICIPATE"].ToString()),
                                    Status = row["PROGRAM_STATUS"].ToString() == "A" ? "Active" : "Inactive",
                                    //Remarks = "Damage at DB Point",
                                    //Qty = Convert.ToDecimal(row["CURRENT_STOCK"].ToString())

                                }).ToList();

                        return item;
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

        }
        public List<RetailerDisplayProgramParticipationModel> GetAllProgramList()
        {
            string Qry = @"SELECT DISPLAY_PROGRAM_NO, DISPLAY_PROGRAM_NAME, EFFECT_FROM_DATE, EFFECT_TO_DATE, PROGRAM_TYPE, PROGRAM_STATUS 
                        FROM RETAILER_DISPLAY_PROGRAM_MST
                        ORDER BY DISPLAY_PROGRAM_NO desc
                        ";

                        DataTable dt = dbHelper.GetDataTable(Qry);
                        List<RetailerDisplayProgramParticipationModel> item;
                        //using lamdaexpression
                        item = (from DataRow row in dt.Rows
                                select new RetailerDisplayProgramParticipationModel
                                {
                                    DisplayProgramName = row["DISPLAY_PROGRAM_NAME"].ToString(),
                                    DisplayProgramCode = row["DISPLAY_PROGRAM_NO"].ToString(),
                                    FromDate = Convert.ToDateTime(row["EFFECT_FROM_DATE"]).ToString("dd-MMM-yyyy"),
                                    ToDate = Convert.ToDateTime(row["EFFECT_TO_DATE"]).ToString("dd-MMM-yyyy"),

                                    //ALLOCATION_LIMIT = Convert.ToInt32(row["ALLOCATION_LIMIT"].ToString()),
                                    //NO_OF_PARTICIPATE = Convert.ToInt32(row["NO_OF_PARTICIPATE"].ToString()),
                                    Status = row["PROGRAM_STATUS"].ToString() == "A" ? "Active" : "Inactive",
                                    //Remarks = "Damage at DB Point",
                                    //Qty = Convert.ToDecimal(row["CURRENT_STOCK"].ToString())

                                }).ToList();


            return item;
        }

        //public List<RetailerDisplayProgramParticipationModel> GetProgramList()
        //{
        //    string Qry = "SELECT DISPLAY_PROGRAM_NO, DISPLAY_PROGRAM_NAME, TO_CHAR (EFFECT_FROM_DATE, 'dd/MM/yyyy') EFFECT_FROM_DATE, TO_CHAR (EFFECT_TO_DATE, 'dd/MM/yyyy') EFFECT_TO_DATE, PROGRAM_TYPE, PROGRAM_STATUS FROM RETAILER_DISPLAY_PROGRAM_MST WHERE PROGRAM_STATUS ='A' ORDER BY DISPLAY_PROGRAM_NO DESC";

        //    DataTable dt = dbHelper.GetDataTable(Qry);
        //    List<RetailerDisplayProgramParticipationModel> item;
        //    //using lamdaexpression
        //    item = (from DataRow row in dt.Rows
        //            select new RetailerDisplayProgramParticipationModel
        //            {
        //                DisplayProgramName = row["DISPLAY_PROGRAM_NAME"].ToString(),
        //                DisplayProgramCode = row["DISPLAY_PROGRAM_NO"].ToString(),
        //                FromDate = row["EFFECT_FROM_DATE"].ToString(),
        //                ToDate = row["EFFECT_TO_DATE"].ToString(),
        //                Status = row["PROGRAM_STATUS"].ToString() == "A" ? "Active" : "Inactive",
        //                //Remarks = "Damage at DB Point",
        //                //Qty = Convert.ToDecimal(row["CURRENT_STOCK"].ToString())

        //            }).ToList();

        //    return item;
        //}

        public List<RetailerDisplayProgramParticipationModel> GetRetailerList()
        {
            string Qry = "SELECt A.RETAILER_CODE, A.RETAILER_NAME, A.ROUTE_CODE, A.ROUTE_NAME,A.MARKET_CODE, A.MARKET_NAME,A.CUSTOMER_CODE, A.CUSTOMER_NAME,B.TERRITORY_CODE,A.DB_Location, B.TERRITORY_NAME " +
                         " FROM VW_MAR_ROUTE_RET_SR A, VW_ALL_LOCATION_RELATION B WHERE A.MARKET_CODE=B.MARKET_CODE " +
                          "  AND A.ROUTE_CODE   =B.ROUTE_CODE AND A.RETAILER_CODE  =B.RETAILER_CODE AND  A.CUSTOMER_CODE = '" + HttpContext.Current.Session["DistributorCode"].ToString() + "' Order By A.RETAILER_CODE asc ";

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<RetailerDisplayProgramParticipationModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new RetailerDisplayProgramParticipationModel
                    {
                        RetailerName = row["RETAILER_NAME"].ToString(),
                        RetailerCode = row["RETAILER_CODE"].ToString(),
                        RouteCode = row["ROUTE_CODE"].ToString(),
                        RouteName = row["ROUTE_NAME"].ToString(),
                        MarketCode = row["MARKET_CODE"].ToString(),
                        MarketName = row["MARKET_NAME"].ToString(),
                        DistributorCode = row["CUSTOMER_CODE"].ToString(),
                        DistributorName = row["CUSTOMER_NAME"].ToString(),
                        TerritoryCode = row["TERRITORY_CODE"].ToString(),
                        TerritoryName = row["TERRITORY_NAME"].ToString(),
                        DBLocation = row["DB_Location"].ToString(),
                        //Remarks = "Damage at DB Point",
                        //Qty = Convert.ToDecimal(row["CURRENT_STOCK"].ToString())

                    }).ToList();

            return item;
        }

        public List<RetailerDisplayProgramParticipationModel> GetMonthList(int ProgramNo)
        {
            //string Qry = "SELECT * From MONTH_INFO";
            try
            {
                List<RetailerDisplayProgramParticipationModel> item;
                using (OracleConnection objConn = new OracleConnection(dbConnection.StringRead()))
                {
                    using (OracleCommand objCmd = new OracleCommand())
                    {
                        objCmd.Connection = objConn;
                        objCmd.CommandText = "FNC_DISPLAY_PROGRAM_MONTH_LIST";
                        objCmd.CommandType = CommandType.StoredProcedure;
                        objCmd.Parameters.Add("vDISPLAY_PROGRAM_NO", OracleType.Number).Value = ProgramNo;
                        objCmd.Parameters.Add("return_value", OracleType.Cursor).Direction = ParameterDirection.ReturnValue;
                        objConn.Open();
                        objCmd.ExecuteNonQuery();
                        OracleDataReader rdr = objCmd.ExecuteReader();
                        DataTable dt = new DataTable();
                        if (rdr.HasRows)
                        {
                            dt.Load(rdr);
                        }
                     
                        //using lamdaexpression
                        item = (from DataRow row in dt.Rows
                                select new RetailerDisplayProgramParticipationModel
                                {
                                    ParticipationMonthName = row["MONTH_NAME"].ToString(),
                                    ParticipationMonthCode = row["MONTH_CODE"].ToString(),
                                    PARTICIPATION_START_DATE = Convert.ToDateTime(row["PARTICIPATION_START_DATE"]).ToString("dd-MMM-yyyy"),
                                    PARTICIPATION_END_DATE = Convert.ToDateTime(row["PARTICIPATION_END_DATE"]).ToString("dd-MMM-yyyy"),
                                    SETTLEMENT_END_DATE = Convert.ToDateTime(row["SETTLEMENT_END_DATE"]).ToString("dd-MMM-yyyy"),
                                    SETTLEMENT_START_DATE = Convert.ToDateTime(row["SETTLEMENT_START_DATE"]).ToString("dd-MMM-yyyy"),
                                    MATURITY_DATE = Convert.ToDateTime(row["MATURITY_DATE"]).ToString("dd-MMM-yyyy"),
                                    
                                  
                                }).ToList();

                    
                    }
                }
                return item;
            }catch(Exception ex)
            {
                Console.WriteLine(ex);
                throw;
            }
           
        }

        public ParticipateCheckModel GetParticipationCheck(string RetailerCode, string DisplayProgramCode, string ForMonth, string ParticipationLimit, string NoOfParticipate)
        {
            //string Qry = "SELECT * From MONTH_INFO";
            string Qry = string.Format("SELECT FNC_DISPLAY_PARTICIPATE_CHECK('{0}','{1}','{2}','{3}','{4}') flag FROM DUAL", RetailerCode, DisplayProgramCode, ForMonth, ParticipationLimit, NoOfParticipate);
            DataTable dt = dbHelper.GetDataTable(Qry);
            ParticipateCheckModel result = new ParticipateCheckModel();
            //using lamdaexpression
            result = (from DataRow row in dt.Rows
                    select new ParticipateCheckModel
                    {
                        IsEqual = Convert.ToInt16(row["flag"].ToString()),

                    }).ToList().FirstOrDefault();

            return result;

        }

        public List<RetailerDisplayProgramParticipationModel> GetInvoiceList(string fromDate, string toDate, string retailerCode,string ProgramNo)
        {
           
//            string Qry = String.Format(@"SELECT INVOICE_NO,  TO_CHAR (INVOICE_DATE, 'dd/MM/yyyy') INVOICE_DATE 
//                        FROM INVOICE_MST 
//                        WHERE RETAILER_CODE  =  '{0}'
//                        AND TRUNC(INVOICE_DATE) BETWEEN '{1}'  AND  '{2}'
//                        ",retailerCode,fromDate,toDate);




            string Qry = @"SELECT Distinct M.INVOICE_NO,  TO_CHAR (M.INVOICE_DATE, 'dd/MM/yyyy') INVOICE_DATE 
                        FROM INVOICE_MST M , INVOICE_DTL D
                        WHERE M.INV_MST_SLNO =D.INV_MST_SLNO
                        AND   D.PRODUCT_CODE IN (SELECT  PRODUCT_CODE FROM RETAILER_DISPLAY_PROGRAM_DTL WHERE STATUS   ='A' AND  MST_SLNO = '"+ProgramNo+"') ";

                      Qry=Qry+"  AND RETAILER_CODE  =  '"+retailerCode +"'    AND TRUNC(INVOICE_DATE) BETWEEN '"+fromDate+"'  AND  '" +toDate+"' ";
                       


            DataTable dt = dbHelper.GetDataTable(Qry);
            List<RetailerDisplayProgramParticipationModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new RetailerDisplayProgramParticipationModel
                    {
                        InvoiceNo = row["INVOICE_NO"].ToString(),
                        InvoiceDate = row["INVOICE_DATE"].ToString()
                        //FromDate = row["EFFECT_FROM_DATE"].ToString(),
                        //ToDate = row["EFFECT_TO_DATE"].ToString(),
                        //Status = row["PROGRAM_STATUS"].ToString() == "A" ? "Active" : "Inactive",
                        //Remarks = "Damage at DB Point",
                        //Qty = Convert.ToDecimal(row["CURRENT_STOCK"].ToString())

                    }).ToList();

            return item;
        }



        internal bool Save(RetailerDisplayProgramParticipationModel displayProgramModel)
        {
            bool isTrue = false;
            string Qry = "";
            string month = DateTime.Now.Month.ToString().Length == 1 ? "0" + DateTime.Now.Month.ToString() : DateTime.Now.Month.ToString();
            string year = DateTime.Now.Year.ToString().Substring(2, 2);
            string status = displayProgramModel.ContinueStatus == "Active" ? "A" : "I";
            string CurrentDate = DateTime.Now.ToString("dd/MM/yyyy");

            displayProgramModel.ParticipationDate = CurrentDate;

            if ((displayProgramModel.SLNO == 0) || (displayProgramModel.SLNO == null))
            {
                displayProgramModel.SLNO = idGenerated.getMAXSL("MST_SLNO", "RETAILER_DISPLAY_PROG_STATUS");
                maxID = displayProgramModel.SLNO.ToString();
                string qry = "";
               
                if (status == "I")
                {
                  
                     qry = "INSERT INTO RETAILER_DISPLAY_PROG_STATUS (MST_SLNO,DISPLAY_PROGRAM_NO,FOR_MONTH_CODE,PARTICIPATE_DATE,INVOICE_NO,INVOICE_DATE,TERRITORY_CODE,CUSTOMER_CODE,MARKET_CODE,ROUTE_CODE,RETAILER_CODE,STATUS,DISCONTINUE_REASON,DISCONTINUE_DATE,ENTERED_BY,ENTERED_DATE,ENTERED_TERMINAL) " +
                    " VALUES('" + maxID + "', '" + displayProgramModel.DisplayProgramCode + "', '" + displayProgramModel.ParticipationMonthCode + "',To_date('" + displayProgramModel.ParticipationDate + "','dd/MM/yyyy'),'" + displayProgramModel.InvoiceNo + "', To_date('" + displayProgramModel.InvoiceDate + "','dd/MM/yyyy'), " +
                    "'" + displayProgramModel.TerritoryCode + "', '" + displayProgramModel.DistributorCode + "', '" + displayProgramModel.MarketCode + "', '" + displayProgramModel.RouteCode + "', '" + displayProgramModel.RetailerCode + "', '" + status + "', '" + displayProgramModel.InactiveReason + "', To_date('" + displayProgramModel.InactiveDate + "','dd/MM/yyyy'), '" + HttpContext.Current.Session["UserId"].ToString() + "', (TO_DATE('" + CurrentDate + "','dd/MM/yyyy')),'" + GetIPAddress.LocalIPAddress() + "') ";
                }
                else
                {
                    
                     qry = "INSERT INTO RETAILER_DISPLAY_PROG_STATUS (MST_SLNO,DISPLAY_PROGRAM_NO,FOR_MONTH_CODE,PARTICIPATE_DATE,INVOICE_NO,INVOICE_DATE,TERRITORY_CODE,CUSTOMER_CODE,MARKET_CODE,ROUTE_CODE,RETAILER_CODE,STATUS,ENTERED_BY,ENTERED_DATE,ENTERED_TERMINAL) " +
                       " VALUES('" + maxID + "', '" + displayProgramModel.DisplayProgramCode + "', '" + displayProgramModel.ParticipationMonthCode + "',To_date('" + displayProgramModel.ParticipationDate + "','dd/MM/yyyy'),'" + displayProgramModel.InvoiceNo + "', To_date('" + displayProgramModel.InvoiceDate + "','dd/MM/yyyy'), " +
                       "'" + displayProgramModel.TerritoryCode + "', '" + displayProgramModel.DistributorCode + "', '" + displayProgramModel.MarketCode + "', '" + displayProgramModel.RouteCode + "', '" + displayProgramModel.RetailerCode + "', '" + status + "',  '" + HttpContext.Current.Session["UserId"].ToString() + "', (TO_DATE('" + CurrentDate + "','dd/MM/yyyy')),'" + GetIPAddress.LocalIPAddress() + "') ";
                    
                }
                    if (dbHelper.CmdExecute(qry) > 0)
                {
                    isTrue = true;
                }
            }
            else
            {
                string qry = "";
                if (status == "I")
                {
                     qry = "UPDATE RETAILER_DISPLAY_PROG_STATUS SET FOR_MONTH_CODE = '" + displayProgramModel.ParticipationMonthCode + "', PARTICIPATE_DATE = To_date('" + displayProgramModel.ParticipationDate + "','dd/MM/yyyy'),INVOICE_NO = '" + displayProgramModel.InvoiceNo + "'," +
                      "INVOICE_DATE = To_date('" + displayProgramModel.InvoiceDate + "','dd/MM/yyyy'), TERRITORY_CODE = '" + displayProgramModel.TerritoryCode + "', CUSTOMER_CODE = '" + displayProgramModel.DistributorCode + "', MARKET_CODE = '" + displayProgramModel.MarketCode + "'," +
                    "  ROUTE_CODE = '" + displayProgramModel.RouteCode + "',RETAILER_CODE = '" + displayProgramModel.RetailerCode + "', STATUS = '" + status + "', DISCONTINUE_REASON = '" + displayProgramModel.InactiveReason + "', DISCONTINUE_DATE = To_date('" + displayProgramModel.InactiveDate + "','dd/MM/yyyy'), UPDATED_BY = '" + HttpContext.Current.Session["UserId"].ToString() + "', UPDATED_DATE = (TO_DATE('" + CurrentDate + "','dd/MM/yyyy')),UPDATED_TERMINAL= '" + GetIPAddress.LocalIPAddress() + "' WHERE MST_SLNO = " + displayProgramModel.SLNO + "";
                }
                else
                {
                     qry = "UPDATE RETAILER_DISPLAY_PROG_STATUS SET FOR_MONTH_CODE = '" + displayProgramModel.ParticipationMonthCode + "', PARTICIPATE_DATE = To_date('" + displayProgramModel.ParticipationDate + "','dd/MM/yyyy'),INVOICE_NO = '" + displayProgramModel.InvoiceNo + "'," +
           "INVOICE_DATE = To_date('" + displayProgramModel.InvoiceDate + "','dd/MM/yyyy'), TERRITORY_CODE = '" + displayProgramModel.TerritoryCode + "', CUSTOMER_CODE = '" + displayProgramModel.DistributorCode + "', MARKET_CODE = '" + displayProgramModel.MarketCode + "'," +
         "  ROUTE_CODE = '" + displayProgramModel.RouteCode + "',RETAILER_CODE = '" + displayProgramModel.RetailerCode + "', STATUS = '" + status + "',  UPDATED_BY = '" + HttpContext.Current.Session["UserId"].ToString() + "', UPDATED_DATE = (TO_DATE('" + CurrentDate + "','dd/MM/yyyy')),UPDATED_TERMINAL= '" + GetIPAddress.LocalIPAddress() + "' WHERE MST_SLNO = " + displayProgramModel.SLNO + "";
            
                }                
                if (dbHelper.CmdExecute(qry) > 0)
                {
                    isTrue = true;
                }
            }

            return isTrue;
        }

        public List<RetailerDisplayProgramParticipationModel> GetSearchList(string programNo)
        {
            string Qry = string.Format(@"SELECT Distinct  A.MST_SLNO, C.CUSTOMER_CODE, C.CUSTOMER_NAME, A.RETAILER_CODE, R.RETAILER_NAME ,R.ROUTE_CODE, R.ROUTE_NAME,R.MARKET_CODE,  
                 R.MARKET_NAME, R.TERRITORY_CODE,R.TERRITORY_NAME, A.DISPLAY_PROGRAM_NO, B.DISPLAY_PROGRAM_NAME, A.FOR_MONTH_CODE, M.MONTH_NAME, TO_CHAR (A.PARTICIPATE_DATE, 'dd/MM/yyyy') PARTICIPATE_DATE, 
                 A.INVOICE_NO,TO_CHAR (A.INVOICE_DATE, 'dd/MM/yyyy') INVOICE_DATE, A.STATUS,A.DISCONTINUE_REASON,TO_CHAR (A.DISCONTINUE_DATE, 'dd/MM/yyyy') DISCONTINUE_DATE  ,
                 PM.PARTICIPATION_START_DATE,  TO_CHAR(PM.PARTICIPATION_END_DATE, 'dd/MM/yyyy') PARTICIPATION_END_DATE,TO_CHAR( PM.MATURITY_DATE, 'dd/MM/yyyy') MATURITY_DATE,TO_CHAR(PM.SETTLEMENT_START_DATE, 'dd/MM/yyyy')  SETTLEMENT_START_DATE,TO_CHAR(PM.SETTLEMENT_END_DATE, 'dd/MM/yyyy') SETTLEMENT_END_DATE  
                 FROM RETAILER_DISPLAY_PROG_STATUS A,RETAILER_DISPLAY_PROGRAM_MST B , VW_ALL_LOCATION_RELATION R, VW_LOCATION_RELATION C, MONTH_INFO M ,
                      RETAILER_DISPLAY_PROGRAM_MONTH PM
                 WHERE A.DISPLAY_PROGRAM_NO =B.DISPLAY_PROGRAM_NO 
                 AND   B.MST_SLNO       =  PM.MST_SLNO
                 AND   PM.MONTH_CODE   = A.FOR_MONTH_CODE
                 AND   A.RETAILER_CODE  =  R.RETAILER_CODE 
                 AND   R.MARKET_CODE    =  C.MARKET_CODE 
                 AND   A.FOR_MONTH_CODE =  M.MONTH_CODE 
                 AND  C.CUSTOMER_CODE  = '{0}'
                ", HttpContext.Current.Session["DistributorCode"].ToString());
 
            if (programNo != "")
            {
               Qry = Qry + " AND A.DISPLAY_PROGRAM_NO = '" + programNo + "'";
            }

            Qry = Qry + " ORDER BY A.MST_SLNO Desc ";
                        

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<RetailerDisplayProgramParticipationModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new RetailerDisplayProgramParticipationModel
                    {
                        SLNO = Convert.ToInt64(row["MST_SLNO"].ToString()),
                        RetailerCode = row["RETAILER_CODE"].ToString(),
                        RetailerName = row["RETAILER_NAME"].ToString(),
                        RouteCode = row["ROUTE_CODE"].ToString(),
                        RouteName = row["ROUTE_NAME"].ToString(),
                        MarketCode = row["MARKET_CODE"].ToString(),
                        MarketName = row["MARKET_NAME"].ToString(),
                        DisplayProgramCode = row["DISPLAY_PROGRAM_NO"].ToString(),
                        DisplayProgramName = row["DISPLAY_PROGRAM_NAME"].ToString(),
                        DistributorCode = row["CUSTOMER_CODE"].ToString(),
                        DistributorName = row["CUSTOMER_NAME"].ToString(),
                        TerritoryCode = row["TERRITORY_CODE"].ToString(),
                        TerritoryName = row["TERRITORY_NAME"].ToString(),
                        ParticipationMonthCode = row["FOR_MONTH_CODE"].ToString(),
                        ParticipationMonthName = row["MONTH_NAME"].ToString(),
                        ParticipationDate = row["PARTICIPATE_DATE"].ToString(),
                        InvoiceNo = row["INVOICE_NO"].ToString(),
                        InvoiceDate = row["INVOICE_DATE"].ToString(),
                        ContinueStatus = row["STATUS"].ToString() == "A" ? "Active" : "Inactive",
                        InactiveReason = row["DISCONTINUE_REASON"].ToString(),
                        InactiveDate = row["DISCONTINUE_DATE"].ToString(),
                        PARTICIPATION_END_DATE = row["PARTICIPATION_END_DATE"].ToString(),
                         MATURITY_DATE = row["MATURITY_DATE"].ToString(),
                        SETTLEMENT_START_DATE = row["SETTLEMENT_START_DATE"].ToString(),
                        SETTLEMENT_END_DATE = row["SETTLEMENT_END_DATE"].ToString(),
                        //DisplayProgramCode = row["MARKET_NAME"].ToString(),
                        //DisplayProgramCode = row["MARKET_NAME"].ToString(),
                        //DisplayProgramCode = row["MARKET_NAME"].ToString(),

                    }).ToList();

            return item;
        }

        public DataTable RetailerDisplayProgramParticipationReport(RetailerDisplayProgramParticipationModel model)
        {

            DataTable dt = new DataTable();
            string query = "Select * From DISPLAY_PROG_PARTICIPATION_RPT WHERE DISPLAY_PROGRAM_NO= '" + model.DisplayProgramCode + "' AND CUSTOMER_CODE = '" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";
            dt = dbHelper.GetDataTable(query);
            return dt;
        }
    }
}