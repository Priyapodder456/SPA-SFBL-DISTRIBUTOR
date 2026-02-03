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
    public class ManualReplacementReceiveInfoDAO
    {

        DateFormate dateFormate = new DateFormate();
        IDGenerated idGenerated = new IDGenerated();
        DBHelper dbHelper = new DBHelper();
        DBConnection dbConnection = new DBConnection();
        public string maxID { get; set; }
        public string ReplaceNo { get; set; }
        public string ProductBatchNo{ get; set; }

        public List<ManualReplacementReceiveInfoModel> GetCustomerDataList()
        {

            string Qry = "select distinct CUSTOMER_NAME,CUSTOMER_CODE from VW_LOCATION_RELATION  Order by CUSTOMER_NAME ";
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<ManualReplacementReceiveInfoModel> item;
            item = (from DataRow row in dt.Rows
                    select new ManualReplacementReceiveInfoModel
                    {
                        CustomerName = row["CUSTOMER_NAME"].ToString(),
                        CustomerCode = row["CUSTOMER_CODE"].ToString()

                    }).ToList();
            return item;
        }

        public List<ManualReplacementReceiveInfoModel> GetMarketDataList( string customerCode)
        {

            string Qry = "select distinct MARKET_NAME, MARKET_CODE from VW_LOCATION_RELATION where CUSTOMER_CODE='" + customerCode + "'  Order by MARKET_NAME ";
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<ManualReplacementReceiveInfoModel> item;
            item = (from DataRow row in dt.Rows
                    select new ManualReplacementReceiveInfoModel
                    {
                        MarketName = row["MARKET_NAME"].ToString(),
                        MarketCode = row["MARKET_CODE"].ToString()

                    }).ToList();
            return item;
        }

        public Boolean Save(ManualReplacementReceiveInfoModel master)
        {
            bool isTrue = false;
            string Qry = "";
            string month = DateTime.Now.Month.ToString().Length == 1 ? "0" + DateTime.Now.Month.ToString() : DateTime.Now.Month.ToString();
            string year = DateTime.Now.Year.ToString().Substring(2, 2);
            string YM = year + month;

            if ((master.SLNO == "") || (master.SLNO == null))
            { //For Insert  
               string ID= idGenerated.getMAXID("SUBSTR(REPLACE_NO,-4,4)", "REPLACE_MANUAL_RECV_MST", "fm0000");
         
                master.SLNO = idGenerated.getMAXSL("REP_RECV_MST_SLNO", "REPLACE_MANUAL_RECV_MST").ToString();
                master.ReplaceNo = YM + ID;

                ReplaceNo = master.ReplaceNo;
                maxID = master.SLNO;



                Qry = " Insert Into REPLACE_MANUAL_RECV_MST(REP_RECV_MST_SLNO,REPLACE_NO,REP_RECV_DATE,CUSTOMER_CODE,MARKET_CODE,TOTAL_VALUE,REMARKS)"+
                      " Values(" + master.SLNO + ",'" + master.ReplaceNo + "',To_date('" + master.ReplaceDate + "','dd/MM/yyyy'),'" + master.CustomerCode + "','" + master.MarketCode + "'," + master.TotalRCVQuantity + ",'" + master.Remarks + "')";

                if (dbHelper.CmdExecute(Qry) > 0)
                {
                    if (master.detailsList != null)
                    {
                        foreach (ManualReplacementReceiveInfoDTL qtyModel in master.detailsList)
                        {
                            if (qtyModel.Qty > 0)
                            {
                                Int64 DtlSL = idGenerated.getMAXSL("REP_RECV_DTL_SLNO", "REPLACE_MANUAL_RECV_DTL");
                                string DtlID = idGenerated.getMAXID("TO_NUMBER(SUBSTR(PRODUCT_BATCH_NO,6,LENGTH(PRODUCT_BATCH_NO)-5))", "REPLACE_MANUAL_RECV_DTL", "fm00000");
                                ProductBatchNo = "M" + YM + DtlID;

                                string QrySaleQty = "Insert into REPLACE_MANUAL_RECV_DTL(REP_RECV_DTL_SLNO,REP_RECV_MST_SLNO,PRODUCT_CODE,PRODUCT_BATCH_NO,REPLACE_QTY,PRODUCT_PRICE,TOTAL_VALUE)"+
                                    " Values (" + DtlSL + "," + master.SLNO + ",'" + qtyModel.ProductCode + "','"+ ProductBatchNo + "'," + qtyModel.Qty + "," + qtyModel.TP + ", '"+ qtyModel.Qty * qtyModel.TP + "')";

                                if (dbHelper.CmdExecute(QrySaleQty) > 0)
                                {
                                    isTrue = true;
                                }
                            }


                        }
                    }
                }
            }


            return isTrue;
        }

        public bool DeleteReplacementById(string ProductCode, string DtlSLNO)
        {
            string query = "DELETE FROM REPLACE_MANUAL_RECV_DTL WHERE PRODUCT_CODE='" + ProductCode + "' AND REP_RECV_DTL_SLNO=" + DtlSLNO + "";
            dbHelper.CmdExecute(query);
            return true;
        }

        public Boolean Edit(ManualReplacementReceiveInfoModel master)
        {
            bool isTrue = false;

            string query = "UPDATE REPLACE_MANUAL_RECV_MST SET REMARKS='" + master.Remarks + "' WHERE REP_RECV_MST_SLNO=" + master.SLNO + "";
            dbHelper.CmdExecute(query);

            if (master.detailsList != null)
            {
                foreach (var detail in master.detailsList)
                {
                    if (detail.Qty > 0)
                    {

                        if (detail.DtlSLNO != "" && detail.DtlSLNO != null)
                        {
                            string queryDtlUpdate = "UPDATE REPLACE_MANUAL_RECV_DTL SET PRODUCT_PRICE=" + detail.TP + ",REPLACE_QTY=" + detail.Qty + ",TOTAL_VALUE=" + detail.Qty * detail.TP + " WHERE REP_RECV_DTL_SLNO=" + detail.DtlSLNO + "";
                            dbHelper.CmdExecute(queryDtlUpdate);
                        }
                        else
                        {
                            Int64 DtlSL = idGenerated.getMAXSL("REP_RECV_DTL_SLNO", "REPLACE_MANUAL_RECV_DTL");
                            string QrySaleQty = "Insert into REPLACE_MANUAL_RECV_DTL(REP_RECV_DTL_SLNO,REP_RECV_MST_SLNO,PRODUCT_CODE,PRODUCT_BATCH_NO,REPLACE_QTY,PRODUCT_PRICE,TOTAL_VALUE)" +
                                " Values (" + DtlSL + "," + master.SLNO + ",'" + detail.ProductCode + "','" + ProductBatchNo + "'," + detail.Qty + "," + detail.TP + ", '" + detail.Qty * detail.TP + "')";

                            if (dbHelper.CmdExecute(QrySaleQty) > 0)
                            {
                                isTrue = true;
                            }
                        }
                    }
                }
                return true;
            }
            return isTrue;
        }

        public List<ManualReplacementReceiveInfoDTL> GetReplacementReceiveListDetails(string ReplaceNo)
        {
            string Qry = "Select distinct m.REP_RECV_MST_SLNO,d.REP_RECV_DTL_SLNO,d.PRODUCT_CODE,Fn_PRODUCT_NAME(d.PRODUCT_CODE) PRODUCT_NAME,FN_PACK_SIZE(d.PRODUCT_CODE) PACK_SIZE,d.PRODUCT_PRICE,d.REPLACE_QTY,d.TOTAL_VALUE " +
                "from REPLACE_MANUAL_RECV_MST m, REPLACE_MANUAL_RECV_DTL d Where M.REP_RECV_MST_SLNO=D.REP_RECV_MST_SLNO and ltrim(rtrim(m.REPLACE_NO))='"+ ReplaceNo + "'";
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<ManualReplacementReceiveInfoDTL> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new ManualReplacementReceiveInfoDTL
                    {
                        DtlSLNO = row["REP_RECV_DTL_SLNO"].ToString(),
                        ProductCode = row["PRODUCT_CODE"].ToString(),
                        ProductName = row["PRODUCT_NAME"].ToString(),
                        PackSize = row["PACK_SIZE"].ToString(),
                        TP = Convert.ToDecimal(row["PRODUCT_PRICE"].ToString()),
                        Qty = Convert.ToDecimal(row["REPLACE_QTY"].ToString()),
                        TOTAL_VALUE = Convert.ToDecimal(row["PRODUCT_PRICE"].ToString()) * Convert.ToDecimal(row["REPLACE_QTY"].ToString()),


                    }).ToList();

            return item;
        }

        public ManualReplacementReceiveInfoModel GetReplacementReceiveObject(List<ManualReplacementReceiveInfoModel> list)
        {
            ManualReplacementReceiveInfoModel model = new ManualReplacementReceiveInfoModel();
            if (list != null)
            {
                foreach (ManualReplacementReceiveInfoModel nList in list)
                {
                    model.SLNO = nList.SLNO;
                    model.ReplaceNo = nList.ReplaceNo;
                    model.ReplaceDate = nList.ReplaceDate;
                    model.CustomerCode = nList.CustomerCode;
                    model.CustomerName = nList.CustomerName;
                    model.MarketCode = nList.MarketCode;
                    model.MarketName = nList.MarketName;
                    model.Remarks = nList.Remarks;
                    model.TotalRCVQuantity = nList.TotalRCVQuantity;

                }

            }

            return model;
        }

        public List<ManualReplacementReceiveInfoModel> GetReplacementReceiveMasterList(string ReplaceNo)
        {
            string Qry = "Select distinct REP_RECV_MST_SLNO,REPLACE_NO,To_Char(REP_RECV_DATE,'dd/MM/yyyy') REP_RECV_DATE,CUSTOMER_CODE,Fn_CUSTOMER_NAME(CUSTOMER_CODE) CUSTOMER_NAME,MARKET_CODE, FN_MARKET_NAME(MARKET_CODE) MARKET_NAME, REMARKS  from REPLACE_MANUAL_RECV_MST Where REPLACE_NO='" + ReplaceNo + "'";

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<ManualReplacementReceiveInfoModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new ManualReplacementReceiveInfoModel
                    {
                        SLNO = row["REP_RECV_MST_SLNO"].ToString(),
                        ReplaceNo = row["REPLACE_NO"].ToString(),
                        ReplaceDate = row["REP_RECV_DATE"].ToString(),
                        CustomerCode = row["CUSTOMER_CODE"].ToString(),
                        CustomerName=row["CUSTOMER_NAME"].ToString(),
                        MarketCode = row["MARKET_CODE"].ToString(),
                        MarketName= row["MARKET_NAME"].ToString(),
                        Remarks = row["REMARKS"].ToString()
                    }).ToList();

            return item;
        }

        public List<ManualReplacementReceiveInfoModel> GetReplacementList( string CustomerCode)
        {
            string Qry = "Select distinct m.REP_RECV_MST_SLNO,m.REPLACE_NO,To_Char(m.REP_RECV_DATE,'dd/MM/yyyy') REP_RECV_DATE, m.CUSTOMER_CODE,Fn_CUSTOMER_NAME(m.CUSTOMER_CODE) CUSTOMER_NAME from REPLACE_MANUAL_RECV_MST m, REPLACE_MANUAL_RECV_DTL d Where M.REP_RECV_MST_SLNO=D.REP_RECV_MST_SLNO and m.CUSTOMER_CODE='" + CustomerCode+"'   Order By m.REPLACE_NO";

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<ManualReplacementReceiveInfoModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new ManualReplacementReceiveInfoModel
                    {

                        SLNO = row["REP_RECV_MST_SLNO"].ToString(),
                        ReplaceNo = row["REPLACE_NO"].ToString(),
                        ReplaceDate = row["REP_RECV_DATE"].ToString(),
                        CustomerCode= row["CUSTOMER_CODE"].ToString(),
                        CustomerName=row["CUSTOMER_NAME"].ToString()

                    }).ToList();

            return item;
        }

        public List<ManualReplacementReceiveInfoDTL> GetAllProductReplacementList()
        {
            string Qry = "Select PRODUCT_CODE,PRODUCT_NAME,PACK_SIZE,NVL(UNIT_TP,0) UNIT_TP from PRODUCT_PRICE Where STATUS='A'  Order by ltrim(rtrim(PRODUCT_NAME))";
       

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<ManualReplacementReceiveInfoDTL> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new ManualReplacementReceiveInfoDTL
                    {
                        ProductCode = row["PRODUCT_CODE"].ToString(),
                        ProductName = row["PRODUCT_NAME"].ToString(),
                        PackSize = row["PACK_SIZE"].ToString(),
                        TP = Convert.ToDecimal(row["UNIT_TP"].ToString())

                    }).ToList();

            return item;
        }
    }
}