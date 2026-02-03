using SPAs.DAL.Common;
using SPAs.DAL.Gateway;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace SPAs.DAL.DAO
{
    public class DamageStockTransferForReplacementDAO
    {
        IDGenerated idGenerated = new IDGenerated();
        DBHelper dbHelper = new DBHelper();
        DBConnection dbConnection = new DBConnection();
        DateFormate dateFormate = new DateFormate();
        public string maxID { get; set; }
        public string TransferNo { get; set; }
        public List<DamageStockTransferForReplacementModel> GetProductList(string MarketCode)
        {
            string Qry = " SELECT CUSTOMER_CODE, PRODUCT_CODE,PRODUCT_NAME, PACK_SIZE, UNIT_TP,MRP, CURRENT_STOCK FROM ( " +
                  "  SELECT A.CUSTOMER_CODE, A.PRODUCT_CODE,P.PRODUCT_NAME, P.PACK_SIZE, P.UNIT_TP,NVL(P.MRP,0) MRP, SUM(NVL(A.PASSED_QTY,0)) CURRENT_STOCK  " +
                  "  FROM BATCH_WISE_STOCK  A , MV_PBN_PRODUCT_PRICE P " +
                  "  WHERE A.PRODUCT_CODE= P.PRODUCT_CODE " +
                  "  AND  CUSTOMER_CODE = '" + HttpContext.Current.Session["DistributorCode"].ToString() + "'" +
                  "  GROUP BY A.CUSTOMER_CODE, A.PRODUCT_CODE,P.PRODUCT_NAME, P.PACK_SIZE, P.UNIT_TP,P.MRP) " +
                  "  WHERE CURRENT_STOCK >0 ORDER BY PRODUCT_CODE";

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<DamageStockTransferForReplacementModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new DamageStockTransferForReplacementModel
                    {
                        ProductCode = row["PRODUCT_CODE"].ToString(),
                        ProductName = row["PRODUCT_NAME"].ToString(),
                        PackSize = row["PACK_SIZE"].ToString(),
                        TP = Convert.ToDecimal(row["UNIT_TP"].ToString()),
                        MRP = Convert.ToDecimal(row["MRP"].ToString()),
                        CurrentStock = Convert.ToDecimal(row["CURRENT_STOCK"].ToString()),
                        Remarks = "Press (F9)",
                        //Qty = Convert.ToDecimal(row["CURRENT_STOCK"].ToString())

                    }).ToList();

            return item;
        }
        public List<DamageStockTransferForReplacementModel> GetMRPList(string ProductCode)
        {
            string Qry = @"SELECT TO_DATE(PP.PRICE_DATE,'DD/MM/RRRR')PRICE_DATE ,NVL(PP.MRP,0) MRP,NVL(PP.UNIT_TP,0) UNIT_TP, UNIT_TP REVISED_TP, PP.PRODUCT_CODE,PI.PRODUCT_NAME, PI.PACK_SIZE
                            FROM MV_PBN_PRODUCT_PRICE_INFO  PP, PRODUCT_INFO PI
                            WHERE PP.PRODUCT_CODE=PI.PRODUCT_CODE   AND    PP.PRODUCT_CODE= '" + ProductCode +"'   ORDER BY TO_DATE(PP.PRICE_DATE,'DD/MM/RRRR')desc,PP.PRODUCT_CODE ";

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<DamageStockTransferForReplacementModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new DamageStockTransferForReplacementModel
                    {
                        ProductCode = row["PRODUCT_CODE"].ToString(),
                        ProductName = row["PRODUCT_NAME"].ToString(),
                        PackSize = row["PACK_SIZE"].ToString(),
                        TP = Convert.ToDecimal(row["UNIT_TP"].ToString()),
                        MRP = Convert.ToDecimal(row["MRP"].ToString()),
                     
                     

                    }).ToList();

            return item;
        }

        public List<DamageStockTransferForReplacementDtlModel> GetRemarkList()
        {
            string Qry = "SELECT CAUSE_NAME,CAUSE_ID FROM REPLACEMENT_CAUSE ORDER BY CAUSE_ID DESC";

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<DamageStockTransferForReplacementDtlModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new DamageStockTransferForReplacementDtlModel
                    {
                        CauseCode = row["CAUSE_ID"].ToString(),
                        Remarks = row["CAUSE_NAME"].ToString(),

                    }).ToList();

            return item;
        }

        public bool Save(DamageStockTransferForReplacementModel master)
        {
            bool isTrue = false;
            try
            {
            string Qry = "";
            string month = DateTime.Now.Month.ToString().Length == 1 ? "0" + DateTime.Now.Month.ToString() : DateTime.Now.Month.ToString();
            string year = DateTime.Now.Year.ToString().Substring(2, 2);
            string QryUpdate = "";
            if ((master.SLNO.ToString() == "") || (master.SLNO == null))
            { //For Insert  
                master.SLNO = idGenerated.getMAXSL("MST_SLNO", "DAMAGE_STOCK_TRANSFER_MST");
                maxID = master.SLNO.ToString();
             
                master.TransferNo = idGenerated.getMAXChallanNO("TRANSFER_NUMBER", "DAMAGE_STOCK_TRANSFER_MST").ToString();
                TransferNo = master.TransferNo;
                maxID = master.SLNO.ToString();

                Qry = "Insert Into DAMAGE_STOCK_TRANSFER_MST(MST_SLNO,TRANSFER_NUMBER,TRANSFER_DATE,CUSTOMER_CODE,MARKET_CODE,TOTAL_AMOUNT,CAUSE_TYPE,CAUSE_TYPE_NAME) Values(" + master.SLNO + ",'" + master.TransferNo + "',To_date('" + master.TransferDate + "','dd/MM/yyyy'),'" + HttpContext.Current.Session["DistributorCode"].ToString() + "','" + master.MarketCode + "'," + master.TotalAmt + ",'" + master.CauseTypeCode + "','" + master.CauseTypeName + "')";

                if (dbHelper.CmdExecute(Qry) > 0)
                {
                    if (master.detailsList != null)
                    {
                        foreach (DamageStockTransferForReplacementDtlModel qtyModel in master.detailsList)
                        {
                            if (qtyModel.Qty > 0 && qtyModel.Remarks != "Press (F9)")
                            {
                                Int64 DtlSL = idGenerated.getMAXSL("DTL_SLNO", "DAMAGE_STOCK_TRANSFER_DTL");
                                string QrySaleQty = "Insert into DAMAGE_STOCK_TRANSFER_DTL(DTL_SLNO,MST_SLNO,PRODUCT_CODE,TRADE_PRICE,LAST_STOCK_QTY,TRANSFER_QTY,TOTAL_VALUE,CAUSE_CODE,REMARKS,MRP) Values (" + DtlSL + "," + master.SLNO + ",'" + qtyModel.ProductCode + "'," + qtyModel.TP + "," + qtyModel.CurrentStock + "," + qtyModel.Qty + "," + qtyModel.Amt + ",'" + qtyModel.CauseCode + "','" + qtyModel.Remarks + "'," + qtyModel.MRP + ")";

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
                TransferNo = GetTransferNo(master.MarketCode, maxID);
       
                Qry =" Update DAMAGE_STOCK_TRANSFER_MST Set  MARKET_CODE='" + master.MarketCode + "'" +
                     " Where MST_SLNO=" + master.SLNO + " and TRANSFER_NUMBER='" + TransferNo + "' and CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";


                if (dbHelper.CmdExecute(Qry) > 0)
                {
                    if (master.detailsList != null)
                    {
                        foreach (DamageStockTransferForReplacementDtlModel qtyModel in master.detailsList)
                        {
                            if (qtyModel.Qty > 0)
                            {
                                if (IsDTLExistByProductCode(qtyModel.ProductCode, maxID))
                                {
                                    QryUpdate = "Update DAMAGE_STOCK_TRANSFER_DTL Set PRODUCT_CODE='" + qtyModel.ProductCode + "',TRADE_PRICE=" + qtyModel.TP + ",MRP=" + qtyModel.MRP + ",TRANSFER_QTY=" + qtyModel.Qty + ",LAST_STOCK_QTY=" + qtyModel.CurrentStock + ",TOTAL_VALUE=" + qtyModel.Amt + ",REMARKS='" + qtyModel.Remarks + "',CAUSE_CODE='" + qtyModel.CauseCode + "' " +
                                                " Where MST_SLNO=" + master.SLNO + " and PRODUCT_CODE='" + qtyModel.ProductCode + "'";
                                }
                                else
                                {
                                    Int64 DtlSL = idGenerated.getMAXSL("DTL_SLNO", "DAMAGE_STOCK_TRANSFER_DTL");
                                    QryUpdate = "Insert into DAMAGE_STOCK_TRANSFER_DTL(DTL_SLNO,MST_SLNO,PRODUCT_CODE,TRADE_PRICE,LAST_STOCK_QTY,TRANSFER_QTY,TOTAL_VALUE,REMARKS,CAUSE_CODE,MRP) Values (" + DtlSL + "," + master.SLNO + ",'" + qtyModel.ProductCode + "'," + qtyModel.TP + "," + qtyModel.CurrentStock + "," + qtyModel.Qty + "," + qtyModel.Amt + ",'" + qtyModel.Remarks + "','" + qtyModel.CauseCode + "',"+qtyModel.MRP+")";
                                }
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

                   string QM = "Delete from DAMAGE_STOCK_TRANSFER_MST Where MST_SLNO=" + maxID + "";
                   string QD = "Delete from DAMAGE_STOCK_TRANSFER_DTL Where MST_SLNO=" + maxID + "";
                   dbHelper.CmdExecute(QD);
                   dbHelper.CmdExecute(QM);               
                   isTrue = false;
               
                   throw ex;
               }
            return isTrue;
        }

        private string GetTransferNo(string MarketCode, string maxID)
        {
            string TransferNo = "";
            string Qry = "Select TRANSFER_NUMBER from DAMAGE_STOCK_TRANSFER_MST Where MST_SLNO=" + maxID + " AND MARKET_CODE='" + MarketCode + "'";
            DataTable dt = dbHelper.GetDataTable(Qry);
            if (dt.Rows.Count > 0)
            {
                TransferNo = dt.Rows[0][0].ToString();
            }

            return TransferNo;
        }

     

        public bool IsDTLExistByProductCode(string ProductCode, string maxID)
        {
            bool isTrue = false;
            string Qry = "SELECT DTL_SLNO FROM DAMAGE_STOCK_TRANSFER_DTL WHERE PRODUCT_CODE = '" + ProductCode + "' AND MST_SLNO = '" + maxID + "'";
            DataTable dt = dbHelper.GetDataTable(Qry);
            if (dt.Rows.Count > 0)
            {
                isTrue = true;
            }

            return isTrue;
        }



        public bool DeleteDamageStockTransferForReplacementById(string ProductCode, string DtlSLNO)
        {
            string query = "DELETE FROM DAMAGE_STOCK_TRANSFER_DTL WHERE PRODUCT_CODE='" + ProductCode + "' AND DTL_SLNO=" + DtlSLNO + "";
            dbHelper.CmdExecute(query);
            return true;
        }


        public List<DamageStockTransferForReplacementModel> GetTransferList()
        {
            string Qry = " SELECT DISTINCT B.MST_SLNO,TRANSFER_NUMBER,TO_CHAR (TRANSFER_DATE, 'dd/MM/yyyy') TRANSFER_DATE,CUSTOMER_CODE, " +
                         "  FN_CUSTOMER_NAME (CUSTOMER_CODE) CUSTOMER_NAME,MARKET_CODE,FN_MARKET_NAME (MARKET_CODE) MARKET_NAME " +
                         "  FROM DAMAGE_STOCK_TRANSFER_MST A, DAMAGE_STOCK_TRANSFER_DTL B " +
                         "  WHERE A.MST_SLNO = B.MST_SLNO AND A.CUSTOMER_CODE = '" + HttpContext.Current.Session["DistributorCode"].ToString() + "' " +
                         "  ORDER BY TO_NUMBER (TRANSFER_NUMBER) DESC, TRANSFER_DATE DESC ";


            DataTable dt = dbHelper.GetDataTable(Qry);
            List<DamageStockTransferForReplacementModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new DamageStockTransferForReplacementModel
                    {
                        SLNO = Convert.ToInt64(row["MST_SLNO"].ToString()),
                        TransferNo = row["TRANSFER_NUMBER"].ToString(),
                        TransferDate = row["TRANSFER_DATE"].ToString(),
                        DistributorCode = row["CUSTOMER_CODE"].ToString(),
                        DistributorName = row["CUSTOMER_NAME"].ToString(),
                        MarketCode = row["MARKET_CODE"].ToString(),
                        MarketName = row["MARKET_NAME"].ToString()

                    }).ToList();

            return item;
        }

        public List<DamageStockTransferForReplacementDtlModel> GetDetailList(string SLNO)
        {

            string Qry = " SELECT DISTINCT a.DTL_SLNO,a.MST_SLNO,a.PRODUCT_CODE,B.PRODUCT_NAME,B.PACK_SIZE,A.LAST_STOCK_QTY,A.TRANSFER_QTY,a.TRADE_PRICE,a.TOTAL_VALUE,a.REMARKS,a.CAUSE_CODE,NVL(a.MRP,0) MRP " +
                          " FROM DAMAGE_STOCK_TRANSFER_DTL a, PRODUCT_INFO b "+
                         " WHERE A.PRODUCT_CODE = B.PRODUCT_CODE AND a.MST_SLNO = '" + SLNO + "'";
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<DamageStockTransferForReplacementDtlModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new DamageStockTransferForReplacementDtlModel
                    {
                        DtlSLNO = row["DTL_SLNO"].ToString(),
                        ProductCode = row["PRODUCT_CODE"].ToString(),
                        ProductName = row["PRODUCT_NAME"].ToString(),
                        PackSize = row["PACK_SIZE"].ToString(),
                        CurrentStock = Convert.ToDecimal(row["LAST_STOCK_QTY"].ToString()),
                        Qty = Convert.ToDecimal(row["TRANSFER_QTY"].ToString()),
                        TP = Convert.ToDecimal(row["TRADE_PRICE"].ToString()),
                        MRP = Convert.ToDecimal(row["MRP"].ToString()),
                        Amt = Convert.ToDecimal(row["TOTAL_VALUE"].ToString()),
                        Remarks = row["REMARKS"].ToString(),
                        CauseCode = row["CAUSE_CODE"].ToString(),
          

                    }).ToList();

            return item;
        }

        public DataTable DamageStockTransferForReplacementReport(DamageStockTransferForReplacementReportModel model)
        {
            string TransferDate = dateFormate.StringDateDdMonYYYY(model.TransferDate);
            string Qry = " SELECT DISTINCT CUSTOMER_CODE,CUSTOMER_NAME,CUSTOMER_ADDRESS, TRANSFER_NUMBER,MRP,TOTAL_AMOUNT,TOTAL_VALUE,TO_CHAR (TRANSFER_DATE, 'dd/MM/yyyy') TRANSFER_DATE,MARKET_CODE,MARKET_NAME,MST_SLNO,DTL_SLNO, " +
                " PRODUCT_CODE, PRODUCT_NAME, PACK_SIZE,TRANSFER_QTY,TRADE_PRICE,REPLACEMENT_CAUSE " +
                " FROM VW_DAMAGE_STK_TRANSFER_SUMMARY WHERE CUSTOMER_CODE = '" + HttpContext.Current.Session["DistributorCode"].ToString() + "' ";

            if(model.TransferDate != null)
            {
                Qry = Qry + " AND TRANSFER_DATE ='" + TransferDate + "'";
            }

            if (model.TransferNo != null)
            {
                Qry = Qry + " AND TRANSFER_NUMBER = '" + model.TransferNo + "'";
            }
            Qry = Qry + " Order by TO_NUMBER(TRANSFER_NUMBER) DESC";
            DataTable dt = dbHelper.GetDataTable(Qry);
            return dt;
        }
        public DataTable DamageStockTransferForReplacementTopSheet(DamageStockTransferForReplacementReportModel model)
        {
            string TransferDate = dateFormate.StringDateDdMonYYYY(model.TransferDate);
            string Qry = " SELECT DISTINCT TRANSFER_NUMBER, TO_CHAR(TRANSFER_DATE,'dd/MM/yyyy') TRANSFER_DATE, TERRITORY_CODE, TERRITORY_NAME, CUSTOMER_CODE, CUSTOMER_NAME, CUSTOMER_ADDRESS, DB_LOCATION, MARKET_CODE_NAME, PRODUCT_CODE, PRODUCT_NAME, PACK_SIZE, TRADE_PRICE,MRP, TRANSFER_QTY, TOTAL_VALUE, TOTAL_AMOUNT, REPLACEMENT_CAUSE, CAUSE_TYPE, CAUSE_TYPE_NAME, SEND_CARTON_QTY, SEND_BAG_QTY, CUST_CONTACT_PERSON, CUSTOMER_CONTACT_NO, TSO_NAME, TSO_CONTACT_NO, DRIVER_NAME, DRIVER_CONTACT_NO, VEHICLE_NO " +
                         " FROM VW_DAMAGE_TRANSFER_TOP_SHEET WHERE CUSTOMER_CODE = '" + HttpContext.Current.Session["DistributorCode"].ToString() + "' ";
            if (model.TransferDate != null)
            {
                Qry = Qry + " AND TRANSFER_DATE ='" + TransferDate + "'";
            }

            //
            //if (model.TransferNo != null)
            //{
            //    Qry = Qry + " AND TRANSFER_NUMBER = '" + model.TransferNo + "'";
            //}
            //Qry = Qry + " Order by TO_NUMBER(TRANSFER_NUMBER) DESC";
            //

            DataTable dt = dbHelper.GetDataTable(Qry);
            return dt;
        }
        public bool ChkEntryForm(DamageStockTransferForReplacementReportModel model)
        {
            bool isTrue = false;
            string TransferDate = dateFormate.StringDateDdMonYYYY(model.TransferDate);
            string Qry = "SELECT * FROM DAMAGE_TRANSFER_SHEET_FINALIZE WHERE CUSTOMER_CODE= '" + HttpContext.Current.Session["DistributorCode"].ToString() + "'  AND  CHALLAN_DATE ='" + TransferDate + "'";

            DataTable dt = dbHelper.GetDataTable(Qry);
            if (dt.Rows.Count > 0)
            {
                isTrue = true;
            }
            return isTrue;
        }
    }
}