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
    public class ReplacementSummarySheetDAO
    {

        IDGenerated idGenerated = new IDGenerated();
        DBHelper dbHelper = new DBHelper();
        DBConnection dbConnection = new DBConnection();
        DateFormate dateFormate = new DateFormate();
        public string maxID { get; set; }
        public string ChallanNo { get; set; }


        public List<ReplacementSummarySheetModel> GetDataList()
        {

            string Qry = " Select CUSTOMER_CODE,CUSTOMER_NAME,CUSTOMER_ADDRESS from CUSTOMER_INFO  Where CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";

            Qry = Qry + " Order by TO_Number(CUSTOMER_CODE)";

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<ReplacementSummarySheetModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new ReplacementSummarySheetModel
                    {
                        DistributorCode = row["CUSTOMER_CODE"].ToString(),
                        DistributorName = row["CUSTOMER_NAME"].ToString()
                        //TP = Convert.ToDecimal(row["UNIT_TP"].ToString())

                    }).ToList();

            return item;
        }

        public List<ReplacementSummarySheetModel> GetReplacementCauseList()
        {

            //string Qry = "SELECT DISTINCT CAUSE_ID, CAUSE_NAME FROM "+
            //            " ( "+
            //            " SELECT  CAUSE_ID, CAUSE_NAME FROM REPLACEMENT_CAUSE WHERE CAUSE_ID ='09' "+
            //            " UNION ALL "+
            //            " SELECT  DISTINCT '01,02,03,04,05,06,07,08,10,11' CAUSE_ID, 'Other Policy' CAUSE_NAME FROM DUAL "+
            //            " UNION ALL "+
            //            " SELECT  '99' CAUSE_ID, 'Before August 2021' CAUSE_NAME  FROM DUAL "+
            //            " ) "+
            //            " ORDER BY CAUSE_ID ";
            //Qry = Qry + " Order by TO_Number(CUSTOMER_CODE)";

            string Qry = "SELECT DISTINCT CAUSE_TYPE, CAUSE_TYPE_NAME FROM REPLACEMENT_CAUSE WHERE STATUS='A' ORDER BY CAUSE_TYPE "; 

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<ReplacementSummarySheetModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new ReplacementSummarySheetModel
                    {
                        CauseType = row["CAUSE_TYPE"].ToString(),
                        CauseTypeName = row["CAUSE_TYPE_NAME"].ToString()
                        //TP = Convert.ToDecimal(row["UNIT_TP"].ToString())

                    }).ToList();

            return item;
        }

        

        public List<ReplacementSummarySheetModel> GeMarketList(string DistributorCode)
        {

            string Qry = "Select distinct MARKET_CODE,MARKET_NAME From VW_LOCATION_RELATION Where CUSTOMER_CODE = '" + DistributorCode + "'";

            Qry = Qry + " Order by MARKET_NAME ";

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<ReplacementSummarySheetModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new ReplacementSummarySheetModel
                    {
                        MarketCode = row["MARKET_CODE"].ToString(),
                        MarketName = row["MARKET_NAME"].ToString()
                        //DistributorAddress = row["CUSTOMER_ADDRESS"].ToString(),
                        //TP = Convert.ToDecimal(row["UNIT_TP"].ToString())

                    }).ToList();

            return item;
        }


        public List<ReplacementSummarySheetModel> GetProductList(string MarketCode, string CauseType)
        {

            string Qry = " SELECT PB.CUSTOMER_CODE, PB.MARKET_CODE, PB.PRODUCT_CODE, PI.PRODUCT_NAME,PI.PACK_SIZE,NVL(PB.PRODUCT_MRP,NVL(PI.MRP,0)) PRODUCT_MRP, NVL(PB.PRODUCT_PRICE,0) UNIT_TP,  NVL(SUM(PB.PASSED_QTY),0) REPLACEMENT_STOCK " +
                " FROM REPLACE_BATCH_WISE_STOCK PB, PRODUCT_PRICE PI "+
                " WHERE PB.PRODUCT_CODE = PI.PRODUCT_CODE "+
                " AND NVL(PB.PASSED_QTY, 0) > 0  "+
                " AND  PB.CUSTOMER_CODE  =  '" + HttpContext.Current.Session["DistributorCode"].ToString() + "' "+
                " AND  PB.MARKET_CODE   =  '"+ MarketCode + "'"+
                " AND  CAUSE_CODE  IN (SELECT CAUSE_ID FROM REPLACEMENT_CAUSE WHERE CAUSE_TYPE= '" + CauseType + "' AND STATUS='A') " +
                //" AND  CAUSE_CODE     IN  ("+ CauseCode +")"+
                " GROUP BY PB.CUSTOMER_CODE,PB.MARKET_CODE,PB.PRODUCT_CODE,PI.PRODUCT_NAME,PI.PACK_SIZE,PB.PRODUCT_PRICE,PB.PRODUCT_MRP,PI.MRP ";        
               Qry = Qry+" Order by ltrim(rtrim(PRODUCT_NAME))";

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<ReplacementSummarySheetModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new ReplacementSummarySheetModel
                    {
                        ProductCode = row["PRODUCT_CODE"].ToString(),
                        ProductName = row["PRODUCT_NAME"].ToString(),
                        PackSize = row["PACK_SIZE"].ToString(),
                        MRP = Convert.ToDecimal(row["PRODUCT_MRP"].ToString()),
                        TP = Convert.ToDecimal(row["UNIT_TP"].ToString()),
                        CurrentStock = Convert.ToDecimal(row["REPLACEMENT_STOCK"].ToString()),
                        Qty = Convert.ToDecimal(row["REPLACEMENT_STOCK"].ToString())

                    }).ToList();

            return item;
        }

        public bool DeleteReplacementRequisitionById(string ProductCode, string DtlSLNO)
        {
            string query = "DELETE FROM REPLACEMENT_PROD_DTL WHERE PRODUCT_CODE='" + ProductCode + "' AND PROD_DTL_SLNO=" + DtlSLNO + "";
            dbHelper.CmdExecute(query);
            return true;
        }

        public bool SaveBulk(ReplacementSummarySheetModel master)
        {
            bool isTrue = false;
       
            string month = DateTime.Now.Month.ToString().Length == 1 ? "0" + DateTime.Now.Month.ToString() : DateTime.Now.Month.ToString();
            string year = DateTime.Now.Year.ToString().Substring(2, 2);
  
            try
            {
                 
                    using (OracleConnection objConn = new OracleConnection(dbConnection.StringRead()))
                    {
                        OracleCommand objCmd = new OracleCommand();
                        objCmd.Connection = objConn;
                        objCmd.CommandText = "FNC_REPLACEMENT_PROD_MST_DTL";
                        objCmd.CommandType = CommandType.StoredProcedure;             
                        objCmd.Parameters.Add("P_DISTRIBUTOR_CODE", OracleType.VarChar).Value = HttpContext.Current.Session["DistributorCode"].ToString();
                        objCmd.Parameters.Add("P_MARKET_CODE", OracleType.VarChar).Value = master.MarketCode;
                        objCmd.Parameters.Add("P_CAUSETYPE", OracleType.VarChar).Value = master.CauseType;
                        objCmd.Parameters.Add("return_value", OracleType.Cursor).Direction = ParameterDirection.ReturnValue;
                        objConn.Open();                     
                        OracleDataReader rdr = objCmd.ExecuteReader();
                        DataTable dt = new DataTable();
                        if (rdr.HasRows)
                        {
                            dt.Load(rdr);
                            ChallanNo = dt.Rows[0]["PROD_MST_SLNO"].ToString();
                            maxID = dt.Rows[0]["PROD_MST_SLNO"].ToString();
                            isTrue = true;
                        }                  
                    }
                   

                
            }
            catch (Exception ex)
            {
                if(maxID!="" && maxID!=null)
                {               
                string QM = "Delete from REPLACEMENT_PROD_MST Where PROD_MST_SLNO='" + maxID + "' AND DISTRIBUTOR_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";
                string QD = "Delete from REPLACEMENT_PROD_DTL Where PROD_MST_SLNO='" + maxID + "'";

                
                dbHelper.CmdExecute(QD);
                dbHelper.CmdExecute(QM);
                isTrue = false;
                }
             
                throw ex;
            }
            return isTrue;
        }

        public bool SaveSingle(ReplacementSummarySheetModel master)
        {
            bool isTrue = false;
            string Qry = "";
            string month = DateTime.Now.Month.ToString().Length == 1 ? "0" + DateTime.Now.Month.ToString() : DateTime.Now.Month.ToString();
            string year = DateTime.Now.Year.ToString().Substring(2, 2);
            string QryUpdate = "";
            try
            {
                if ((master.SLNO.ToString() == "") || (master.SLNO == null))
                { //For Insert  

                    using (OracleConnection objConn = new OracleConnection(dbConnection.StringRead()))
                    {
                        OracleCommand objCmd = new OracleCommand();
                        objCmd.Connection = objConn;
                        objCmd.CommandText = "FNC_REPLACEMENT_PROD_MST";
                        objCmd.CommandType = CommandType.StoredProcedure;
                        objCmd.Parameters.Add("P_DISTRIBUTOR_CODE", OracleType.VarChar).Value = HttpContext.Current.Session["DistributorCode"].ToString();
                        objCmd.Parameters.Add("P_MARKET_CODE", OracleType.VarChar).Value = master.MarketCode;
                        objCmd.Parameters.Add("P_CAUSETYPE", OracleType.VarChar).Value = master.CauseType;
                        objCmd.Parameters.Add("P_SUM_DATA", OracleType.Number).Value = master.TotalAmt;
                        
                        objCmd.Parameters.Add("return_value", OracleType.Cursor).Direction = ParameterDirection.ReturnValue;
                        objConn.Open();
                        OracleDataReader rdr = objCmd.ExecuteReader();
                        DataTable dt = new DataTable();
                        if (rdr.HasRows)
                        {
                            dt.Load(rdr);
                            ChallanNo = dt.Rows[0]["PROD_MST_SLNO"].ToString();
                            maxID = dt.Rows[0]["PROD_MST_SLNO"].ToString();
                            isTrue = true;
                        }
                    }

                    if (ChallanNo != null && maxID!=null)
                    {
                        if (master.detailsList != null)
                        {
                            foreach (ReplacementSummarySheetDtlModel qtyModel in master.detailsList)
                            {
                                QryUpdate = "Insert into REPLACEMENT_PROD_DTL(PROD_DTL_SLNO,PROD_MST_SLNO,PRODUCT_CODE,PRODUCT_QTY,MRP,TRADE_PRICE,TOTAL_VALUE,REMARKS) Values (REPLACEMENT_PROD_DTL_SEQ.NEXTVAL," + maxID + ",'" + qtyModel.ProductCode + "'," + qtyModel.Qty + "," + qtyModel.MRP + "," + qtyModel.TP + "," + qtyModel.Amt + ",'" + qtyModel.Remarks + "')";

                                if (dbHelper.CmdExecute(QryUpdate) > 0)
                                {
                                    isTrue = true;
                                }
                            }
                      
                        }
                    }
                }
            /*    else
                {  //For Update 
                    maxID = master.SLNO.ToString();
                
                    ChallanNo = master.ChallanNo;
                    Qry = " Update REPLACEMENT_PROD_MST Set  MARKET_CODE='" + master.MarketCode + "'" +
                         " Where PROD_MST_SLNO=" + master.SLNO + " and CHALLAN_NUMBER='" + ChallanNo + "' and DISTRIBUTOR_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";

                    if (dbHelper.CmdExecute(Qry) > 0)
                    {
                        if (master.detailsList != null)
                        {
                            string QryDel = "Delete from REPLACEMENT_PROD_DTL Where PROD_MST_SLNO='" + maxID + "'";
                            dbHelper.CmdExecute(QryDel);
                            foreach (ReplacementSummarySheetDtlModel qtyModel in master.detailsList)
                            {
                                if (qtyModel.Qty > 0)
                                {                                   
                                    Int64 DtlSL = idGenerated.getMAXSL("PROD_DTL_SLNO", "REPLACEMENT_PROD_DTL");
                                    QryUpdate = "Insert into REPLACEMENT_PROD_DTL(PROD_DTL_SLNO,PROD_MST_SLNO,PRODUCT_CODE,PRODUCT_QTY,TRADE_PRICE,TOTAL_VALUE,REMARKS) Values (" + DtlSL + "," + master.SLNO + ",'" + qtyModel.ProductCode + "'," + qtyModel.Qty + "," + qtyModel.TP + "," + qtyModel.Amt + ",'" + qtyModel.Remarks + "')";
                                  
                                    if (dbHelper.CmdExecute(QryUpdate) > 0)
                                    {
                                        isTrue = true;
                                    }
                                }
                            }
                        }
                    }
                }*/
            }
            catch (Exception ex)
            {              
                string QM = "Delete from REPLACEMENT_PROD_MST Where PROD_MST_SLNO='" + maxID + "' AND DISTRIBUTOR_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";
                string QD = "Delete from REPLACEMENT_PROD_DTL Where PROD_MST_SLNO='" + maxID + "'";              
                dbHelper.CmdExecute(QD);
                dbHelper.CmdExecute(QM);
                isTrue = false;

                throw ex;
            }
            return isTrue;
        }

        public bool Save(ReplacementSummarySheetModel master)
        {
            bool isTrue = false;
            string Qry = "";
            try
            {
            string month = DateTime.Now.Month.ToString().Length == 1 ? "0" + DateTime.Now.Month.ToString() : DateTime.Now.Month.ToString();
            string year = DateTime.Now.Year.ToString().Substring(2, 2);
            string QryUpdate = "";
            if ((master.SLNO.ToString() == "") || (master.SLNO == null))
            { //For Insert  
                master.SLNO = idGenerated.getMAXSL("PROD_MST_SLNO", "REPLACEMENT_PROD_MST");
                maxID = master.SLNO.ToString();

                master.ChallanNo = idGenerated.getMAXChallanNO("CHALLAN_NUMBER", "REPLACEMENT_PROD_MST").ToString();
                ChallanNo = master.ChallanNo;
                maxID = master.SLNO.ToString();

                Qry = "Insert Into REPLACEMENT_PROD_MST(PROD_MST_SLNO,CHALLAN_NUMBER,CHALLAN_DATE,DISTRIBUTOR_CODE,MARKET_CODE,AMOUNT,CAUSE_TYPE) Values(" + master.SLNO + ",'" + master.ChallanNo + "',To_date('" + master.ChallanDate + "','dd/MM/yyyy'),'" + HttpContext.Current.Session["DistributorCode"].ToString() + "','" + master.MarketCode + "'," + master.TotalAmt + ", '" + master.CauseType + "')";

                if (dbHelper.CmdExecute(Qry) > 0)
                {
                    if (master.detailsList != null)
                    {
                        foreach (ReplacementSummarySheetDtlModel qtyModel in master.detailsList)
                        {
                            if (qtyModel.Qty > 0)
                            {
                                Int64 DtlSL = idGenerated.getMAXSL("PROD_DTL_SLNO", "REPLACEMENT_PROD_DTL");
                                string QrySaleQty = "Insert into REPLACEMENT_PROD_DTL(PROD_DTL_SLNO,PROD_MST_SLNO,PRODUCT_CODE,PRODUCT_QTY,TRADE_PRICE,TOTAL_VALUE,REMARKS) Values (" + DtlSL + "," + master.SLNO + ",'" + qtyModel.ProductCode + "'," + qtyModel.Qty + "," + qtyModel.TP + "," + qtyModel.Amt + ",'" + qtyModel.Remarks + "')";

                                if (dbHelper.CmdExecute(QrySaleQty) > 0)
                                {
                                    isTrue = true;
                                }
                            }
                        }
                    }
                }
            }
            else
            {  //For Update 
                maxID = master.SLNO.ToString();
                //string status = master.Status == "Active" ? "A" : "I";
                ChallanNo = master.ChallanNo;
               
                Qry =" Update REPLACEMENT_PROD_MST Set  MARKET_CODE='" + master.MarketCode + "'" +
                     " Where PROD_MST_SLNO=" + master.SLNO + " and CHALLAN_NUMBER='" + ChallanNo + "' and DISTRIBUTOR_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";


                if (dbHelper.CmdExecute(Qry) > 0)
                {
                    if (master.detailsList != null)
                    {
                        string QryDel = "Delete from REPLACEMENT_PROD_DTL Where PROD_MST_SLNO='" + maxID + "'";
                        dbHelper.CmdExecute(QryDel);
                        foreach (ReplacementSummarySheetDtlModel qtyModel in master.detailsList)
                        {
                            if (qtyModel.Qty > 0)
                            {
                                //if (IsDTLExistByProductCode(qtyModel.ProductCode, maxID))//add for multiple product
                                //{
                                //     QryUpdate = "Update REPLACEMENT_PROD_DTL Set PRODUCT_CODE='" + qtyModel.ProductCode + "',PRODUCT_QTY=" + qtyModel.Qty + ",TRADE_PRICE=" + qtyModel.TP + ",TOTAL_VALUE=" + qtyModel.Amt + ",REMARKS='" + qtyModel.Remarks + "' " +
                                //                 " Where PROD_MST_SLNO=" + master.SLNO + " and PRODUCT_CODE='" + qtyModel.ProductCode + "'";
                                //}
                                //else
                                //{
                                    Int64 DtlSL = idGenerated.getMAXSL("PROD_DTL_SLNO", "REPLACEMENT_PROD_DTL");
                                    QryUpdate = "Insert into REPLACEMENT_PROD_DTL(PROD_DTL_SLNO,PROD_MST_SLNO,PRODUCT_CODE,PRODUCT_QTY,TRADE_PRICE,TOTAL_VALUE,REMARKS) Values (" + DtlSL + "," + master.SLNO + ",'" + qtyModel.ProductCode + "'," + qtyModel.Qty + "," + qtyModel.TP + "," + qtyModel.Amt + ",'" + qtyModel.Remarks + "')";
                              //  }
                                if (dbHelper.CmdExecute(QryUpdate) > 0)
                                {
                                    isTrue = true;
                                }
                            }
                        }
                    }
                }

            }
        }
             catch (Exception ex)
            {
               // string Del = "DELETE FROM REPLACEMENT_PROD_MST WHERE PROD_MST_SLNO IN (SELECT PROD_MST_SLNO FROM REPLACEMENT_PROD_MST MINUS SELECT PROD_MST_SLNO FROM REPLACEMENT_PROD_DTL)";

                string QM = "Delete from REPLACEMENT_PROD_MST Where PROD_MST_SLNO='" + maxID + "' AND DISTRIBUTOR_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";
                string QD = "Delete from REPLACEMENT_PROD_DTL Where PROD_MST_SLNO='" + maxID + "'";

                //dbHelper.CmdExecute(Del);
                dbHelper.CmdExecute(QD);
                dbHelper.CmdExecute(QM);
                isTrue = false;

                //if (dbHelper.CmdExecute(QD) > 0)
                //{
                //    if (dbHelper.CmdExecute(QM) > 0)
                //    {
                //        isTrue = false;
                //    }
                //}
                throw ex;
            }
            return isTrue;
        }

        public bool IsDTLExistByProductCode(string ProductCode, string maxID)
        {
            bool isTrue = false;
            string Qry = "SELECT PROD_DTL_SLNO FROM REPLACEMENT_PROD_DTL WHERE PRODUCT_CODE = '" + ProductCode + "' AND PROD_MST_SLNO = '" + maxID + "'";
            DataTable dt = dbHelper.GetDataTable(Qry);
            if (dt.Rows.Count > 0)
            {
                isTrue = true;
            }

            return isTrue;
        }

        public List<ReplacementSummarySheetModel> GetChallanList(string SetDate)
        {
          
            string date = Convert.ToString(DateTime.Now);
            //string Qry = " SELECT distinct NVL(B.PROD_MST_SLNO,0) PROD_MST_SLNO, CHALLAN_NUMBER,TO_Char(CHALLAN_DATE,'dd/MM/yyyy') CHALLAN_DATE ,DISTRIBUTOR_CODE CUSTOMER_CODE, FN_CUSTOMER_NAME(DISTRIBUTOR_CODE) CUSTOMER_NAME, MARKET_CODE,FN_MARKET_NAME(MARKET_CODE) MARKET_NAME, A.CAUSE_TYPE, C.CAUSE_TYPE_NAME " +
            //    " FROM REPLACEMENT_PROD_MST A" +             
            //    " Left join REPLACEMENT_PROD_DTL B on A.PROD_MST_SLNO = B.PROD_MST_SLNO "+
            //    " Left join REPLACEMENT_CAUSE C on A.CAUSE_TYPE = C.CAUSE_TYPE "+
            //    " Where TO_Char(A.CHALLAN_DATE,'dd/MM/yyyy')='" + SetDate + "' AND  A.DISTRIBUTOR_CODE = '" + HttpContext.Current.Session["DistributorCode"].ToString() + "' " +
            //    " ORDER BY TO_NUMBER(CHALLAN_NUMBER) desc, CHALLAN_DATE  desc";



            string Qry = " SELECT PROD_MST_SLNO, CHALLAN_NUMBER, CHALLAN_DATE, CUSTOMER_CODE, CUSTOMER_NAME, MARKET_CODE, MARKET_NAME, CAUSE_TYPE, CAUSE_TYPE_NAME from VW_REPLACEMENT_CHALLAN_LIST " +
                          " Where CUSTOMER_CODE = '" + HttpContext.Current.Session["DistributorCode"].ToString() + "' " +
                          " ORDER BY TO_NUMBER(CHALLAN_NUMBER) desc";


            DataTable dt = dbHelper.GetDataTable(Qry);
            List<ReplacementSummarySheetModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new ReplacementSummarySheetModel
                    {
                        SLNO = Convert.ToInt64(row["PROD_MST_SLNO"].ToString()),
                        ChallanNo = row["CHALLAN_NUMBER"].ToString(),
                        ChallanDate = row["CHALLAN_DATE"].ToString() ,//== null ? date : row["CHALLAN_DATE"].ToString(),
                        ChallanDateHide = row["CHALLAN_DATE"].ToString() ,//== null ? date : row["CHALLAN_DATE"].ToString(),
                        DistributorCode = row["CUSTOMER_CODE"].ToString(),
                        DistributorName = row["CUSTOMER_NAME"].ToString(),
                        MarketCode = row["MARKET_CODE"].ToString(),
                        MarketName = row["MARKET_NAME"].ToString(),
                        CauseType = row["CAUSE_TYPE"].ToString(),
                        CauseTypeName = row["CAUSE_TYPE_NAME"].ToString()

                    }).ToList();

            return item;
        }

        public List<ReplacementSummarySheetDtlModel> GetDetailList(string SLNO)
        {

            string Qry = "Select distinct a.PROD_DTL_SLNO,a.PROD_MST_SLNO,a.PRODUCT_CODE,B.PRODUCT_NAME,B.PACK_SIZE, a.PRODUCT_QTY,a.TRADE_PRICE,NVL(a.MRP,0) MRP, a.TOTAL_VALUE,a.REMARKS " +
                          " from REPLACEMENT_PROD_DTL a, PRODUCT_INFO b  Where A.PRODUCT_CODE = B.PRODUCT_CODE AND a.PROD_MST_SLNO ='" + SLNO + "'";
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<ReplacementSummarySheetDtlModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new ReplacementSummarySheetDtlModel
                    {
                        DtlSLNO = row["PROD_DTL_SLNO"].ToString(),
                        ProductCode = row["PRODUCT_CODE"].ToString(),
                        ProductName = row["PRODUCT_NAME"].ToString(),
                        PackSize = row["PACK_SIZE"].ToString(),
                        CurrentStock = Convert.ToDecimal(row["PRODUCT_QTY"].ToString()),
                        Qty = Convert.ToDecimal(row["PRODUCT_QTY"].ToString()),
                        TP = Convert.ToDecimal(row["TRADE_PRICE"].ToString()),
                        MRP = Convert.ToDecimal(row["MRP"].ToString()),
                        Amt = Convert.ToDecimal(row["TOTAL_VALUE"].ToString()),
                        Remarks = row["REMARKS"].ToString(),
                        //MarketName = row["MARKET_NAME"].ToString()

                    }).ToList();

            return item;
        }

        public DataTable ReplacementSummarySheetReport(ReplacementSummarySheetReportModel model)
        {
            model.ChallanDateHide = dateFormate.StringDateDdMonYYYY(model.ChallanDateHide);
            string Qry =  " Select * From VW_REPLACEMENT_REQUISITION Where CAUSE_TYPE = '"+model.CauseType2+"' AND CHALLAN_DATE = '" + model.ChallanDateHide + "' AND CUSTOMER_CODE = '" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";
         
            DataTable dt = dbHelper.GetDataTable(Qry);
            return dt;
        }

        public DataTable DatewiseSummarySheetReport(ReplacementSummarySheetReportModel model)
        {
            model.ChallanDateHide = dateFormate.StringDateDdMonYYYY(model.ChallanDateHide); 
           string Qry  = "Select * From VW_REPLACEMENT_REQ_TOP_SHEET Where CAUSE_TYPE = '" + model.CauseType2 + "' And CHALLAN_DATE = '" + model.ChallanDateHide + "' AND CUSTOMER_CODE = '" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";
              
            DataTable dt = dbHelper.GetDataTable(Qry);
            return dt;
        }


        public bool ChkEntryForm(ReplacementSummarySheetReportModel model)
        {
         
            bool isTrue = false;
           string ChallanDateHide = dateFormate.StringDateDdMonYYYY(model.ChallanDateHide);
           string Qry = "SELECT * FROM REPLACE_TOP_SHEET_FINALIZE WHERE CAUSE_TYPE = '" + model.CauseType2 + "' AND CUSTOMER_CODE= '" + HttpContext.Current.Session["DistributorCode"].ToString() + "'  AND  CHALLAN_DATE ='" + ChallanDateHide + "'";

            DataTable dt = dbHelper.GetDataTable(Qry);
            if (dt.Rows.Count > 0)
            {
                isTrue = true;
            }
            return isTrue;
        }
    }
}