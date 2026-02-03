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
    public class RequisitionToFactoryDAO
    {
        IDGenerated idGenerated = new IDGenerated();
        DBHelper dbHelper = new DBHelper();
        DBConnection dbConnection = new DBConnection();

        DateFormate dateFormate = new DateFormate();
        public string maxID { get; set; }
        public string RequisitionNo { get; set; }


        string CntDateTime = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss", CultureInfo.CurrentCulture);
        string CntDate = DateTime.Now.ToString("dd/MM/yyyy", CultureInfo.CurrentCulture);


        public List<RequisitionToFactoryDTL> ProductListWithStock(string DistributorCode, string Destination)
        {


            string Qry = "";
            if (Destination == "6")
            {
                Qry = " SELECT A.PRODUCT_CODE," +
           "         A.PRODUCT_NAME," +
           "         A.PACK_SIZE," +
           "         NVL (A.UNIT_TP, 0) UNIT_TP," +
           "         NVL (B.CURRENT_STOCK, 0) CURRENT_STOCK," +
           "          A.SHIPPER_QTY," +
           "         NVL(FN_SPA_SLAB_SPA(A.PRODUCT_CODE,'" + DistributorCode + "'),0)SLAB_QTY," + "  " +
           "         NVL(FN_SPA_BONUS_SPA(A.PRODUCT_CODE,'" + DistributorCode + "'),0) BONUS_QTY," + " " +
           "         a.DISCOUNT_TYPE," +
           "         NVL (A.DISCOUNT_VAL, 0) DISCOUNT_VAL" +
           "    FROM (SELECT PP.PRODUCT_CODE," +
           "                 PP.PRODUCT_NAME," +
           "                 PP.PACK_SIZE," +
           "                 NVL (PP.UNIT_TP, 0) UNIT_TP," +
           "                 PP.STATUS," +
           "                 MV.SHIPPER_QTY," +
           "                 PR.DISCOUNT_TYPE," +
           "                 PR.DISCOUNT_VAL" +
           "            FROM PRODUCT_PRICE PP, PRODUCT_INFO_REQ PR, PRODUCT_DETAILS_MV MV, PRODUCT_PRICE_DIN DN " +
           "           WHERE PP.STATUS = 'A' AND PP.PRODUCT_CODE = PR.PRODUCT_CODE(+) " +
           "           AND PP.PRODUCT_CODE = DN.PRODUCT_CODE " +
           "           AND PP.PRODUCT_CODE = MV.S_PRODUCT_CODE(+)) A," +
           "         (  SELECT DISTINCT" +
           "                   CUSTOMER_CODE, PRODUCT_CODE, SUM (PASSED_QTY) CURRENT_STOCK" +
           "              FROM BATCH_WISE_STOCK" +
           "             WHERE CUSTOMER_CODE ='" + DistributorCode + "' AND NVL (PASSED_QTY, 0) > 0" +
           "          GROUP BY CUSTOMER_CODE, PRODUCT_CODE) B" +
           "   WHERE A.PRODUCT_CODE = B.PRODUCT_CODE(+)";
            }

            else
            {
                Qry = " SELECT A.PRODUCT_CODE," +
           "         A.PRODUCT_NAME," +
           "         A.PACK_SIZE," +
           "         NVL (A.UNIT_TP, 0) UNIT_TP," +
           "         NVL (B.CURRENT_STOCK, 0) CURRENT_STOCK," +
           "          A.SHIPPER_QTY," +
           "         NVL(FN_SPA_SLAB_SPA(A.PRODUCT_CODE,'" + DistributorCode + "'),0)SLAB_QTY," + "  " +
           "         NVL(FN_SPA_BONUS_SPA(A.PRODUCT_CODE,'" + DistributorCode + "'),0) BONUS_QTY," + " " +
           "         a.DISCOUNT_TYPE," +
           "         NVL (A.DISCOUNT_VAL, 0) DISCOUNT_VAL" +
           "    FROM (SELECT PP.PRODUCT_CODE," +
           "                 PP.PRODUCT_NAME," +
           "                 PP.PACK_SIZE," +
           "                 NVL (PP.UNIT_TP, 0) UNIT_TP," +
           "                 PP.STATUS," +
           "                 MV.SHIPPER_QTY," +
           "                 PR.DISCOUNT_TYPE," +
           "                 PR.DISCOUNT_VAL" +
           "            FROM PRODUCT_PRICE PP, PRODUCT_INFO_REQ PR, PRODUCT_DETAILS_MV MV " +
           "           WHERE PP.STATUS = 'A' AND PP.PRODUCT_CODE = PR.PRODUCT_CODE(+) " +
           "           AND PP.PRODUCT_CODE = MV.S_PRODUCT_CODE(+)) A," +
           "         (  SELECT DISTINCT" +
           "                   CUSTOMER_CODE, PRODUCT_CODE, SUM (PASSED_QTY) CURRENT_STOCK" +
           "              FROM BATCH_WISE_STOCK" +
           "             WHERE CUSTOMER_CODE ='" + DistributorCode + "' AND NVL (PASSED_QTY, 0) > 0" +
           "          GROUP BY CUSTOMER_CODE, PRODUCT_CODE) B" +
           "   WHERE A.PRODUCT_CODE = B.PRODUCT_CODE(+)";
            }


            //Qry=Qry+" Order by ltrim(rtrim(PRODUCT_NAME))";
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<RequisitionToFactoryDTL> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new RequisitionToFactoryDTL
                    {
                        //SLNO = Convert.ToInt64(row["REQ_DTL_SLNO"].ToString()),
                        ProductCode = row["PRODUCT_CODE"].ToString(),
                        ProductName = row["PRODUCT_NAME"].ToString(),
                        PackSize = row["PACK_SIZE"].ToString(),
                        TP = Convert.ToDecimal(row["UNIT_TP"].ToString()),
                        CurrentStock = Convert.ToInt32(row["CURRENT_STOCK"]),
                        ShipperQty = Convert.ToInt32(row["SHIPPER_QTY"]),
                        SlabQty = Convert.ToInt32(row["SLAB_QTY"]),
                        BonusQty = Convert.ToInt32(row["BONUS_QTY"]),
                        DiscountType = row["DISCOUNT_TYPE"].ToString(),
                        Discount = Convert.ToDecimal(row["DISCOUNT_VAL"].ToString())
                    }).ToList();

            return item;
        }



        public List<RequisitionToFactoryDTL> GetDataList(string ItemName, string Destination)
        {
           
            string Qry = "";
            if (Destination == "6")
            {
                 Qry = " SELECT A.PRODUCT_CODE," +
            "         A.PRODUCT_NAME," +
            "         A.PACK_SIZE," +
            "         NVL (A.UNIT_TP, 0) UNIT_TP," +
            "         NVL (B.CURRENT_STOCK, 0) CURRENT_STOCK," +
            "          A.SHIPPER_QTY," +
            "         NVL(FN_SPA_SLAB_SPA(A.PRODUCT_CODE,'" + HttpContext.Current.Session["DistributorCode"].ToString() + "'),0)SLAB_QTY," + "  " +
            "         NVL(FN_SPA_BONUS_SPA(A.PRODUCT_CODE,'" + HttpContext.Current.Session["DistributorCode"].ToString() + "'),0) BONUS_QTY," + " " +
            "         a.DISCOUNT_TYPE," +
            "         NVL (A.DISCOUNT_VAL, 0) DISCOUNT_VAL" +
            "    FROM (SELECT PP.PRODUCT_CODE," +
            "                 PP.PRODUCT_NAME," +
            "                 PP.PACK_SIZE," +
            "                 NVL (PP.UNIT_TP, 0) UNIT_TP," +
            "                 PP.STATUS," +
            "                 MV.SHIPPER_QTY," +
            "                 PR.DISCOUNT_TYPE," +
            "                 PR.DISCOUNT_VAL" +
            "            FROM PRODUCT_PRICE PP, PRODUCT_INFO_REQ PR, PRODUCT_DETAILS_MV MV, PRODUCT_PRICE_DIN DN " +
            "           WHERE PP.STATUS = 'A' AND PP.PRODUCT_CODE = PR.PRODUCT_CODE(+) " +
            "           AND PP.PRODUCT_CODE = DN.PRODUCT_CODE " +
            "           AND PP.PRODUCT_CODE = MV.S_PRODUCT_CODE(+)) A," +
            "         (  SELECT DISTINCT" +
            "                   CUSTOMER_CODE, PRODUCT_CODE, SUM (PASSED_QTY) CURRENT_STOCK" +
            "              FROM BATCH_WISE_STOCK" +
            "             WHERE CUSTOMER_CODE ='" + HttpContext.Current.Session["DistributorCode"].ToString() + "' AND NVL (PASSED_QTY, 0) > 0" +
            "          GROUP BY CUSTOMER_CODE, PRODUCT_CODE) B" +
            "   WHERE A.PRODUCT_CODE = B.PRODUCT_CODE(+)";
            }

            else
            {
                 Qry = " SELECT A.PRODUCT_CODE," +
            "         A.PRODUCT_NAME," +
            "         A.PACK_SIZE," +
            "         NVL (A.UNIT_TP, 0) UNIT_TP," +
            "         NVL (B.CURRENT_STOCK, 0) CURRENT_STOCK," +
            "          A.SHIPPER_QTY," +
            "         NVL(FN_SPA_SLAB_SPA(A.PRODUCT_CODE,'" + HttpContext.Current.Session["DistributorCode"].ToString() + "'),0)SLAB_QTY," + "  " +
            "         NVL(FN_SPA_BONUS_SPA(A.PRODUCT_CODE,'" + HttpContext.Current.Session["DistributorCode"].ToString() + "'),0) BONUS_QTY," + " " +
            "         a.DISCOUNT_TYPE," +
            "         NVL (A.DISCOUNT_VAL, 0) DISCOUNT_VAL" +
            "    FROM (SELECT PP.PRODUCT_CODE," +
            "                 PP.PRODUCT_NAME," +
            "                 PP.PACK_SIZE," +
            "                 NVL (PP.UNIT_TP, 0) UNIT_TP," +
            "                 PP.STATUS," +
            "                 MV.SHIPPER_QTY," +
            "                 PR.DISCOUNT_TYPE," +
            "                 PR.DISCOUNT_VAL" +
            "            FROM PRODUCT_PRICE PP, PRODUCT_INFO_REQ PR, PRODUCT_DETAILS_MV MV " +
            "           WHERE PP.STATUS = 'A' AND PP.PRODUCT_CODE = PR.PRODUCT_CODE(+) " +
            "           AND PP.PRODUCT_CODE = MV.S_PRODUCT_CODE(+)) A," +
            "         (  SELECT DISTINCT" +
            "                   CUSTOMER_CODE, PRODUCT_CODE, SUM (PASSED_QTY) CURRENT_STOCK" +
            "              FROM BATCH_WISE_STOCK" +
            "             WHERE CUSTOMER_CODE ='" + HttpContext.Current.Session["DistributorCode"].ToString() + "' AND NVL (PASSED_QTY, 0) > 0" +
            "          GROUP BY CUSTOMER_CODE, PRODUCT_CODE) B" +
            "   WHERE A.PRODUCT_CODE = B.PRODUCT_CODE(+)";
            }

            if (ItemName != "" && ItemName != null)
            {
                Qry = Qry + " Where UPPER(PRODUCT_NAME) Like UPPER('" + ItemName + "%')";
            }
            Qry = Qry + " ORDER BY LTRIM (RTRIM (PRODUCT_CODE))";

            
            //Qry=Qry+" Order by ltrim(rtrim(PRODUCT_NAME))";
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<RequisitionToFactoryDTL> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new RequisitionToFactoryDTL
                    {
                        //SLNO = Convert.ToInt64(row["REQ_DTL_SLNO"].ToString()),
                        ProductCode = row["PRODUCT_CODE"].ToString(),
                        ProductName = row["PRODUCT_NAME"].ToString(),
                        PackSize = row["PACK_SIZE"].ToString(),
                        TP = Convert.ToDecimal(row["UNIT_TP"].ToString()),
                        CurrentStock=Convert.ToInt32(row["CURRENT_STOCK"]),
                        ShipperQty = Convert.ToInt32(row["SHIPPER_QTY"]),
                        SlabQty = Convert.ToInt32(row["SLAB_QTY"]),
                        BonusQty = Convert.ToInt32(row["BONUS_QTY"]),
                        DiscountType =row["DISCOUNT_TYPE"].ToString(),
                        Discount= Convert.ToDecimal(row["DISCOUNT_VAL"].ToString())
                    }).ToList();

            return item;
        }

        public bool DetailsDeleteData(string ProductCodeMstSLNO)
        {
            string[] vCodeSLNO = ProductCodeMstSLNO.Split('|');
            string ProductCode= vCodeSLNO[0].ToString();
            string mstSLNO = vCodeSLNO[1].ToString();

            bool isTrue = false;
            string Qry = "Delete from REQUISITION_DTL Where PRODUCT_CODE='" + ProductCode + "' and REQ_MST_SLNO=" + mstSLNO + "";

            if (dbHelper.CmdExecute(Qry) > 0)
            {
                isTrue = true;
            }
            return isTrue;
        }

        public bool Save(RequisitionToFactoryModel master)
        {
            bool isTrue = false;
            string Qry = "";
            string month = DateTime.Now.Month.ToString().Length == 1 ? "0" + DateTime.Now.Month.ToString() : DateTime.Now.Month.ToString();
            string year = DateTime.Now.Year.ToString().Substring(2, 2);

            if ((master.SLNO.ToString() == "") || (master.SLNO == null))
            { //For Insert  
                master.SLNO = idGenerated.getMAXSL("REQ_MST_SLNO", "REQUISITION_MST");
                maxID = master.SLNO.ToString();

                master.RefDate = (master.RefDate == "" || master.RefDate == null) ? master.RequisitionDate : master.RefDate;

                master.RequisitionNo = idGenerated.getRequisitionMAXID("SUBSTR(REQUISITION_NO,-3,3)", "REQUISITION_MST  Where SUBSTR(REQUISITION_NO,0,4)='" + year + month + "' and SUBSTR(REQUISITION_NO,5,4)='" + HttpContext.Current.Session["DistributorCode"].ToString().PadLeft(4, '0') + "' ", "fm000");
                master.RequisitionNo = year + month + HttpContext.Current.Session["DistributorCode"].ToString().PadLeft(4, '0') + master.RequisitionNo;

                string YearMonth = master.RequisitionNo.Substring(0, 4);
                string DistributorCode = master.RequisitionNo.Substring(4, 4);
                string SLNo = master.RequisitionNo.Substring(8, 3);
                RequisitionNo = YearMonth + " " + DistributorCode+" " + SLNo;//master.RequisitionNo;
   

                string status = master.Status=="Active"?"A":"I";
                //, COMMISSION_PCT,COMMISSION_AMOUNT,NET_AMOUNT
                   if (master.ReqSendToFactory == "No")
                {
                    Qry = "Insert Into REQUISITION_MST(REQ_MST_SLNO,REQUISITION_NO,REQUISITION_DATE,CUSTOMER_CODE,FACTORY_NO,REQUISITION_STATUS,COMMISSION_AMOUNT,TOTAL_AMOUNT,TDS_AMOUNT,PAYMENT_TYPE,REQ_SEND_FACTORY,REMARKS,TRANSACTION_NO, TRANSACTION_DATE, TRANSACTION_AMOUNT)" +
                    " Values(" + master.SLNO + ",'" + master.RequisitionNo + "',To_date('" + CntDate + "','dd/MM/yyyy'),'" + HttpContext.Current.Session["DistributorCode"].ToString() + "','" + master.Destination + "','" + status + "','" + master.CommisionAmt + "','" + master.TotalRCVQuantity + "','" + master.TotalTdsAmt + "','" + master.PaymentType + "','" + master.ReqSendToFactory + "','" + master.Remarks + "','" + master.RefNo + "',TO_DATE('" + master.RefDate + "','dd/MM/yyyy')," + master.Amount + ")";
                   }
                if (master.ReqSendToFactory == "Yes")
                {
                    Qry = "Insert Into REQUISITION_MST(REQ_MST_SLNO,REQUISITION_NO,REQUISITION_DATE,REQ_SEND_DATE,CUSTOMER_CODE,FACTORY_NO,REQUISITION_STATUS,COMMISSION_AMOUNT,TOTAL_AMOUNT,TDS_AMOUNT,PAYMENT_TYPE,REQ_SEND_FACTORY,REMARKS,TRANSACTION_NO, TRANSACTION_DATE, TRANSACTION_AMOUNT)" +
                    " Values(" + master.SLNO + ",'" + master.RequisitionNo + "',To_date('" + CntDate + "','dd/MM/yyyy'),To_date('" + CntDateTime + "','dd/mm/yyyy HH24:MI:SS'),'" + HttpContext.Current.Session["DistributorCode"].ToString() + "','" + master.Destination + "','" + status + "','" + master.CommisionAmt + "','" + master.TotalRCVQuantity + "','" + master.TotalTdsAmt + "','" + master.PaymentType + "','" + master.ReqSendToFactory + "','" + master.Remarks + "','" + master.RefNo + "',TO_DATE('" + master.RefDate + "','dd/MM/yyyy')," + master.Amount + ")";
              
                }

                if (dbHelper.CmdExecute(Qry) > 0)
                {
                    if (master.detailsList != null)
                    {
                        foreach (RequisitionToFactoryDTL qtyModel in master.detailsList)
                        {
                            if (qtyModel.Qty > 0)
                            {
                                qtyModel.Amt = qtyModel.TP * qtyModel.Qty;
                                Int64 DtlSL = idGenerated.getMAXSL("REQ_DTL_SLNO", "REQUISITION_DTL");
                                string QrySaleQty = "Insert into REQUISITION_DTL(REQ_DTL_SLNO,REQ_MST_SLNO,PRODUCT_CODE,UNIT_TP,REQUISITION_QTY,AMOUNT,REMARKS,REQ_TIME_STOCK, DISCOUNT_TYPE,DISCOUNT_VAL_PCT,CUST_COM, DISCOUNT_AMOUNT, TOTAL_AMOUNT, REQUISITION_BOX, SHIPPER_QTY, SLAB_QTY, BONUS_QTY) " +
                                    " Values (" + DtlSL + "," + master.SLNO + ",'" + qtyModel.ProductCode + "'," + qtyModel.TP + "," + qtyModel.Qty + "," + qtyModel.Amt + ",'" + qtyModel.Remarks + "', " + qtyModel.CurrentStock + ",'" + qtyModel.DiscountType + "', " + qtyModel.Discount + ", " + qtyModel.Commission + "," + qtyModel.DiscountAmount + ", " + qtyModel.AmtAfterDiscount + ", " + qtyModel.RequisitionBox + "," + qtyModel.ShipperQty + "," + qtyModel.SlabQty + "," + qtyModel.BonusQty + " )";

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
            {
                //For Update 
                maxID = master.SLNO.ToString();
                string status = master.Status == "Active" ? "A" : "I";
                RequisitionNo = master.RequisitionNo;

                string YearMonth = master.RequisitionNo.Substring(0, 4);
                string DistributorCode = master.RequisitionNo.Substring(4, 4);
                string SLNo2 = master.RequisitionNo.Substring(8, 3);
                RequisitionNo = YearMonth + " " + DistributorCode + " " + SLNo2;//master.RequisitionNo;
                string RequisitionNo2 = YearMonth + DistributorCode + SLNo2;

                if (master.ReqSendToFactory == "No")
                {
                   
                    Qry = "Update REQUISITION_MST Set REQUISITION_STATUS='" + status + "',FACTORY_NO='" + master.Destination + "' ,REMARKS='" + master.Remarks + "',COMMISSION_AMOUNT='" + master.CommisionAmt + "',TOTAL_AMOUNT='" + master.TotalRCVQuantity + "',TDS_AMOUNT='" + master.TotalTdsAmt + "',PAYMENT_TYPE='" + master.PaymentType + "', REQ_SEND_FACTORY='" + master.ReqSendToFactory + "',  " +
                        " TRANSACTION_NO='" + master.RefNo + "',TRANSACTION_DATE=TO_DATE('" + master.RefDate + "','dd/MM/yyyy'),TRANSACTION_AMOUNT=" + master.Amount + " " +
                        " Where REQ_MST_SLNO=" + master.SLNO + " and REQUISITION_NO='" + RequisitionNo2 + "' and CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";
                }
                if (master.ReqSendToFactory == "Yes")
                {
                    Qry = "Update REQUISITION_MST Set REQ_SEND_DATE = To_date('" + CntDateTime + "','dd/mm/yyyy HH24:MI:SS'),REQUISITION_STATUS='" + status + "',FACTORY_NO='" + master.Destination + "' ,REMARKS='" + master.Remarks + "',COMMISSION_AMOUNT='" + master.CommisionAmt + "',TOTAL_AMOUNT='" + master.TotalRCVQuantity + "',TDS_AMOUNT='" + master.TotalTdsAmt + "',PAYMENT_TYPE='" + master.PaymentType + "', REQ_SEND_FACTORY='" + master.ReqSendToFactory + "', " +
                           " TRANSACTION_NO='" + master.RefNo + "',TRANSACTION_DATE=TO_DATE('" + master.RefDate + "','dd/MM/yyyy'),TRANSACTION_AMOUNT=" + master.Amount + " " +
                        " Where REQ_MST_SLNO=" + master.SLNO + "  ";

                }
                if (dbHelper.CmdExecute(Qry) > 0)
                {
                    if (master.detailsList != null)
                    {
                        foreach (RequisitionToFactoryDTL qtyModel in master.detailsList)
                        {
                            if (qtyModel.Qty > 0)
                            {
                                //Add New Check
                                string IsExists="Select * From REQUISITION_DTL Where REQ_MST_SLNO=" + master.SLNO + " and PRODUCT_CODE='" + qtyModel.ProductCode + "'";
                                var touple = dbHelper.IsExistsWithGetValue(IsExists);

                                qtyModel.Amt = qtyModel.TP * qtyModel.Qty;

                                if (touple.Item1)
                                {
                                   
                                    string QrySaleQty = " Update REQUISITION_DTL Set PRODUCT_CODE='" + qtyModel.ProductCode + "',UNIT_TP=" + qtyModel.TP + ",REQUISITION_QTY=" + qtyModel.Qty + ",AMOUNT=" + qtyModel.Amt + ",REMARKS='" + qtyModel.Remarks + "',DISCOUNT_VAL_PCT=" + qtyModel.Discount + ", CUST_COM=" + qtyModel.Commission + ", DISCOUNT_AMOUNT=" + qtyModel.DiscountAmount + ", TOTAL_AMOUNT=" + qtyModel.AmtAfterDiscount + ", REQUISITION_BOX="+ qtyModel.RequisitionBox + ", SHIPPER_QTY=" + qtyModel.ShipperQty + ", SLAB_QTY=" + qtyModel.SlabQty + ", BONUS_QTY = " + qtyModel.BonusQty + " " +
                                                        " Where REQ_MST_SLNO=" + master.SLNO + " and PRODUCT_CODE='" + qtyModel.ProductCode + "'";
                                    if (dbHelper.CmdExecute(QrySaleQty) > 0)
                                    {
                                        isTrue = true;
                                    }
                                }
                                //For Update time insert
                               else
                                {
                                  
                                    Int64 DtlSL = idGenerated.getMAXSL("REQ_DTL_SLNO", "REQUISITION_DTL");
                                    string QrySaleQty = "Insert into REQUISITION_DTL(REQ_DTL_SLNO,REQ_MST_SLNO,PRODUCT_CODE,UNIT_TP,REQUISITION_QTY,AMOUNT,REMARKS,REQ_TIME_STOCK, DISCOUNT_TYPE,DISCOUNT_VAL_PCT,CUST_COM, DISCOUNT_AMOUNT, TOTAL_AMOUNT, REQUISITION_BOX, SHIPPER_QTY, SLAB_QTY, BONUS_QTY) " +
                                    " Values (" + DtlSL + "," + master.SLNO + ",'" + qtyModel.ProductCode + "'," + qtyModel.TP + "," + qtyModel.Qty + "," + qtyModel.Amt + ",'" + qtyModel.Remarks + "', " + qtyModel.CurrentStock + ",'" + qtyModel.DiscountType + "', " + qtyModel.Discount + ", " + qtyModel.Commission + "," + qtyModel.DiscountAmount + ", " + qtyModel.AmtAfterDiscount + ", " + qtyModel.RequisitionBox + "," + qtyModel.ShipperQty + "," + qtyModel.SlabQty + "," + qtyModel.BonusQty + " )";

                                    if (dbHelper.CmdExecute(QrySaleQty) > 0)
                                    {
                                        isTrue = true;
                                    }
                                }
                            }
                        }
                    }
                }
            }

            return isTrue;
        }

        public DataTable RequisitionToFactoryReport(RequisitionToFactoryReportModel model)
        {
            //string day = DateTime.Now.Day.ToString().Length == 1 ? "0" + DateTime.Now.Day.ToString() : DateTime.Now.Day.ToString();
            //string month = DateTime.Now.Month.ToString().Length == 1 ? "0" + DateTime.Now.Month.ToString() : DateTime.Now.Month.ToString();
            //string dDate = day + "/" + month + "/" + DateTime.Now.Year.ToString();
            string requisitionDate = dateFormate.StringDateDdMonYYYY(model.RequisitionDate);
            
            DataTable dt = new DataTable();
            string query = "SELECT * FROM V_DISTRIBUTOR_REQUISITION Where CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'  And To_Date(REQUISITION_DATE,'dd-mon-rrrr') ='" + requisitionDate + "'";

            query = query + " order by PRODUCT_NAME";

            dt = dbHelper.GetDataTable(query);

            return dt;
        }

        public RequisitionToFactoryModel GetCustomerOutstanding()
        {
            string Qry = "";
            Qry = "SELECT SUM(NVL(INVOICE_BALANCE,0)) TOTAL_OUTSTANDING " +
                "FROM CUST_BALANCE_MV " +
                " WHERE CUSTOMER_CODE = '" + HttpContext.Current.Session["DistributorCode"].ToString() + "' " +
                " GROUP BY CUSTOMER_CODE";
            var res = dbHelper.GetValue(Qry);
            RequisitionToFactoryModel item = new RequisitionToFactoryModel();
            item.TotalOutstanding = Convert.ToDecimal(res);
            return item;
        }

        public RequisitionToFactoryModel GetCustomerCommissionPct()
        {
            string Qry = "";
            Qry = "SELECT NVL(CUSTOMER_COMMISSION,0) CUSTOMER_COMMISSION  FROM CUSTOMER_INFO WHERE CUSTOMER_CODE ='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";
            var res = dbHelper.GetValue(Qry);
            //string res1 = "0";
            //DataTable dt = dbHelper.GetDataTable(Qry);
            //if(dt.Rows.Count>0)
            //{
            //    res1 = dt.Rows[0]["CUSTOMER_COMMISSION"].ToString();
            //}
            RequisitionToFactoryModel item = new RequisitionToFactoryModel();
            item.CommissionPct = Convert.ToDecimal(res);
            return item;
        }

        public List<RequisitionToFactoryModel> GetRequisitionList(string RequisitionDate)
        {
            RequisitionDate = dateFormate.StringDateDdMonYYYY(RequisitionDate);
            string Qry = "Select distinct REQ_MST_SLNO,REQUISITION_NO,TO_CHAR(REQUISITION_DATE,'dd/mm/yyyy') REQUISITION_DATE ,PAYMENT_TYPE,REQ_SEND_FACTORY,TRANSACTION_NO,TO_CHAR(TRANSACTION_DATE,'dd/mm/yyyy') TRANSACTION_DATE, TRANSACTION_AMOUNT, " +
                " FACTORY_NO,FACTORY_DESTINATION  from V_DISTRIBUTOR_REQUISITION " +
                " Where CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "' and  To_Date(REQUISITION_DATE,'dd-mon-rrrr')  ='" + RequisitionDate + "'" +
                "  ORDER BY REQUISITION_NO DESC";           
        
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<RequisitionToFactoryModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new RequisitionToFactoryModel
                    {
                        SLNO =Convert.ToInt64(row["REQ_MST_SLNO"].ToString()),
                        RequisitionNo = row["REQUISITION_NO"].ToString(),
                        RequisitionDate = row["REQUISITION_DATE"].ToString(),
                        ReqSendToFactory = row["REQ_SEND_FACTORY"].ToString(),
                        PaymentType = row["PAYMENT_TYPE"].ToString(),

                        //Add
                        RefNo = row["TRANSACTION_NO"].ToString(),
                        RefDate = row["TRANSACTION_DATE"].ToString(),
                        Amount = row["TRANSACTION_AMOUNT"].ToString(),
                        Destination = row["FACTORY_NO"].ToString(),
                        DestinationName = row["FACTORY_DESTINATION"].ToString()

                       // TotalRCVQuantity = Convert.ToDecimal(row["TOTAL_AMOUNT"]),
                       // CommissionPct= Convert.ToDecimal(row["COMMISSION_PCT"])
                        //CommisionAmt = Convert.ToDecimal(row["COMMISSION_AMOUNT"]),
                        //NetAmt = Convert.ToDecimal(row["NET_AMOUNT"])

                    }).ToList();

            return item;
        }

        public RequisitionToFactoryModel GetRequisitionObject(List<RequisitionToFactoryModel> list)
        {
            RequisitionToFactoryModel model = new RequisitionToFactoryModel();
            if (list != null)
            {
                foreach (RequisitionToFactoryModel nList in list)
                {   
                    model.SLNO = nList.SLNO;
                    model.RequisitionNo = nList.RequisitionNo;
                    model.RequisitionDate = nList.RequisitionDate;
                    model.Destination = nList.Destination;
                    model.Status = nList.Status=="A"?"Active":"Inactive";
                    model.TotalRCVQuantity = nList.TotalRCVQuantity;
                    model.CommisionAmt = nList.CommisionAmt;
                    model.Remarks = nList.Remarks;    
                    model.PaymentType = nList.PaymentType;    
                    model.ReqSendToFactory = nList.ReqSendToFactory;    
                    model.TotalTdsAmt = nList.TotalTdsAmt;

                    //Add
                    model.RefNo = nList.RefNo;
                    model.RefDate = nList.RefDate;
                    model.Amount = nList.Amount; 


                    
                }

            }
          
            return model;
        }

        public List<RequisitionToFactoryModel> GetRequisitionMasterList(string RequisitionNo)
        {
            string Qry = "Select REQ_MST_SLNO,REQUISITION_NO,TO_CHAR(REQUISITION_DATE,'dd/mm/yyyy') REQUISITION_DATE,FACTORY_NO,REQUISITION_STATUS,REMARKS,NVL(TOTAL_AMOUNT, 0) TOTAL_AMOUNT, NVL(CUST_COM,0) CUST_COM, NVL(COMMISSION_AMOUNT,0) COMMISSION_AMOUNT," +
                " NVL(TDS_AMOUNT,0) TDS_AMOUNT, PAYMENT_TYPE,REQ_SEND_FACTORY,TRANSACTION_NO,TO_CHAR(TRANSACTION_DATE,'dd/mm/yyyy') TRANSACTION_DATE, TRANSACTION_AMOUNT " +
                " from V_DISTRIBUTOR_REQUISITION Where REQUISITION_NO='" + RequisitionNo + "' and CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";
           
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<RequisitionToFactoryModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new RequisitionToFactoryModel
                    {
                        SLNO =Convert.ToInt64(row["REQ_MST_SLNO"].ToString()),
                        RequisitionNo = row["REQUISITION_NO"].ToString(),
                        RequisitionDate = row["REQUISITION_DATE"].ToString(),
                        Destination = row["FACTORY_NO"].ToString(),
                        Status = row["REQUISITION_STATUS"].ToString(),
                        Remarks = row["REMARKS"].ToString(),
                        TotalRCVQuantity = Convert.ToDecimal(row["TOTAL_AMOUNT"]),
                        CommissionPct = Convert.ToDecimal(row["CUST_COM"]), 
                        CommisionAmt = Convert.ToDecimal(row["COMMISSION_AMOUNT"]),
                        TotalTdsAmt = Convert.ToDecimal(row["TDS_AMOUNT"]),
                        PaymentType= row["PAYMENT_TYPE"].ToString(),
                        ReqSendToFactory= row["REQ_SEND_FACTORY"].ToString(),


                        //Add
                        RefNo = row["TRANSACTION_NO"].ToString(),
                        RefDate = row["TRANSACTION_DATE"].ToString(),
                        Amount = row["TRANSACTION_AMOUNT"].ToString()
                    
                    }).ToList();

            return item;
        }

        public List<RequisitionToFactoryDTL> GetRequisitionListDetails(string RequisitionNo)
        {
            string Qry = "Select REQ_DTL_SLNO,PRODUCT_CODE,PRODUCT_NAME, PACK_SIZE,NVL(REQUISITION_QTY,0) REQUISITION_QTY,NVL(UNIT_TP,0) UNIT_TP, NVL(CURRENT_STOCK,0) CURRENT_STOCK,DISCOUNT_TYPE,NVL(DISCOUNT_VAL_PCT,0) DISCOUNT_VAL_PCT, NVL(CUST_COM,0) CUST_COM,NVL(DISCOUNT_AMOUNT,0) DISCOUNT_AMOUNT,NVL(TOTAL_AMOUNT_AFT_DISC,0) TOTAL_AMOUNT_AFT_DISC, REMARKS," +
                " REQUISITION_BOX,SHIPPER_QTY,SLAB_QTY,BONUS_QTY from V_DISTRIBUTOR_REQUISITION  Where REQUISITION_NO='" + RequisitionNo + "' and CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";
            Qry = Qry + " ORDER BY LTRIM (RTRIM (PRODUCT_CODE))";

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<RequisitionToFactoryDTL> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new RequisitionToFactoryDTL
                    {
                        SLNO =Convert.ToInt64(row["REQ_DTL_SLNO"].ToString()),
                        ProductCode = row["PRODUCT_CODE"].ToString(),
                        ProductName = row["PRODUCT_NAME"].ToString(),
                        PackSize = row["PACK_SIZE"].ToString(),
                        TP = Convert.ToDecimal(row["UNIT_TP"]),
                        CurrentStock = Convert.ToInt32(row["CURRENT_STOCK"]),
                        RequisitionBox = Convert.ToInt32(row["REQUISITION_BOX"]),
                        ShipperQty = Convert.ToInt32(row["SHIPPER_QTY"]),
                        SlabQty = Convert.ToInt32(row["SLAB_QTY"]),
                        BonusQty = Convert.ToInt32(row["BONUS_QTY"]),
                        Qty = Convert.ToDecimal(row["REQUISITION_QTY"]),
                        Amt =Convert.ToDecimal(row["UNIT_TP"]) * Convert.ToDecimal(row["REQUISITION_QTY"]),
                        DiscountType= row["DISCOUNT_TYPE"].ToString(),
                        Discount= Convert.ToDecimal(row["DISCOUNT_VAL_PCT"]),
                        Commission= Convert.ToDecimal(row["CUST_COM"]),
                        DiscountAmount = Convert.ToDecimal(row["DISCOUNT_AMOUNT"]),
                        //DiscountAmount = 0 ? Commission : Convert.ToDecimal(row["DISCOUNT_AMOUNT"]),
                        AmtAfterDiscount = Convert.ToDecimal(row["TOTAL_AMOUNT_AFT_DISC"]),
                        Remarks = row["REMARKS"].ToString()

                    }).ToList();

            return item;
        }

        public List<RequisitionToFactoryModel> GetCmbDataList()
        {
            string Qry = "";
            Qry = "SELECT FACTORY_CODE,FACTORY_NAME FROM FACTORY_INFO ORDER BY FACTORY_CODE ";          
           
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<RequisitionToFactoryModel> item;
            item = (from DataRow row in dt.Rows
                    select new RequisitionToFactoryModel
                    {
                        Destination = row["FACTORY_CODE"].ToString(),
                        DestinationName = row["FACTORY_NAME"].ToString()

                    }).ToList();

            return item;
        }

        public List<RequisitionToFactoryDTL> GetDataList(string Destination)
        {

            string Qry = "";
            // string Qry = "Select PRODUCT_CODE,PRODUCT_NAME,PACK_SIZE,NVL(UNIT_TP,0) UNIT_TP from PRODUCT_PRICE Where STATUS='A'  Order by ltrim(rtrim(PRODUCT_CODE))";
            //string Qry = "SELECT A.PRODUCT_CODE,A.PRODUCT_NAME,A.PACK_SIZE,NVL(A.UNIT_TP,0) UNIT_TP,NVL(B.CURRENT_STOCK,0) CURRENT_STOCK ,DISCOUNT_TYPE ,NVL(A.DISCOUNT_VAL,0) DISCOUNT_VAL " +
            //    "FROM (Select PRODUCT_CODE, PRODUCT_NAME, PACK_SIZE, NVL(UNIT_TP, 0) UNIT_TP, STATUS, DISCOUNT_TYPE, DISCOUNT_VAL from PRODUCT_PRICE Where STATUS = 'A' ) A," +
            //    " ( SELECT DISTINCT CUSTOMER_CODE, PRODUCT_CODE, SUM(PASSED_QTY)CURRENT_STOCK FROM BATCH_WISE_STOCK " +
            //    "WHERE CUSTOMER_CODE ='" + HttpContext.Current.Session["DistributorCode"].ToString() + "' AND NVL(PASSED_QTY,0) > 0 GROUP BY CUSTOMER_CODE, PRODUCT_CODE ) B WHERE A.PRODUCT_CODE = B.PRODUCT_CODE(+)";

            //Qry = Qry + " Order by ltrim(rtrim(PRODUCT_CODE))";
            //modified query by Ashiq- 21/06/2020
            if (Destination == "6")
            {
                 Qry = " SELECT A.PRODUCT_CODE," +
             "         A.PRODUCT_NAME," +
             "         A.PACK_SIZE," +
             "         NVL (A.UNIT_TP, 0) UNIT_TP," +
             "         NVL (B.CURRENT_STOCK, 0) CURRENT_STOCK," +
             "          A.SHIPPER_QTY," + " " +
             "         NVL(FN_SPA_SLAB_SPA(A.PRODUCT_CODE,'" + HttpContext.Current.Session["DistributorCode"].ToString() + "'),0)SLAB_QTY," + "  " +
             "         NVL(FN_SPA_BONUS_SPA(A.PRODUCT_CODE,'" + HttpContext.Current.Session["DistributorCode"].ToString() + "'),0) BONUS_QTY," + " " +
             "         a.DISCOUNT_TYPE," +
             "         NVL (A.DISCOUNT_VAL, 0) DISCOUNT_VAL" +
             "    FROM (SELECT PP.PRODUCT_CODE," +
             "                 PP.PRODUCT_NAME," +
             "                 PP.PACK_SIZE," +
             "                 NVL (PP.UNIT_TP, 0) UNIT_TP," +
             "                 PP.STATUS," +
             "                 MV.SHIPPER_QTY," +
             "                 PR.DISCOUNT_TYPE," +
             "                 PR.DISCOUNT_VAL" +
             "            FROM PRODUCT_PRICE PP, PRODUCT_INFO_REQ PR, PRODUCT_DETAILS_MV MV, PRODUCT_PRICE_DIN DN " +
             "           WHERE PP.STATUS = 'A' AND PP.PRODUCT_CODE = PR.PRODUCT_CODE(+)" +
             "          AND PP.PRODUCT_CODE = DN.PRODUCT_CODE "+
             "           AND PP.PRODUCT_CODE = MV.S_PRODUCT_CODE(+)) A," +
             "         (  SELECT DISTINCT" +
             "                   CUSTOMER_CODE, PRODUCT_CODE, SUM (PASSED_QTY) CURRENT_STOCK" +
             "              FROM BATCH_WISE_STOCK" +
             "             WHERE CUSTOMER_CODE ='" + HttpContext.Current.Session["DistributorCode"].ToString() + "' AND NVL (PASSED_QTY, 0) > 0" +
             "          GROUP BY CUSTOMER_CODE, PRODUCT_CODE) B" +
             "  WHERE A.PRODUCT_CODE = B.PRODUCT_CODE(+)";
            }

            else
            {
                 Qry = " SELECT A.PRODUCT_CODE," +
             "         A.PRODUCT_NAME," +
             "         A.PACK_SIZE," +
             "         NVL (A.UNIT_TP, 0) UNIT_TP," +
             "         NVL (B.CURRENT_STOCK, 0) CURRENT_STOCK," +
             "          A.SHIPPER_QTY," + " " +
             "         NVL(FN_SPA_SLAB_SPA(A.PRODUCT_CODE,'" + HttpContext.Current.Session["DistributorCode"].ToString() + "'),0)SLAB_QTY," + "  " +
             "         NVL(FN_SPA_BONUS_SPA(A.PRODUCT_CODE,'" + HttpContext.Current.Session["DistributorCode"].ToString() + "'),0) BONUS_QTY," + " " +
             "         a.DISCOUNT_TYPE," +
             "         NVL (A.DISCOUNT_VAL, 0) DISCOUNT_VAL" +
             "    FROM (SELECT PP.PRODUCT_CODE," +
             "                 PP.PRODUCT_NAME," +
             "                 PP.PACK_SIZE," +
             "                 NVL (PP.UNIT_TP, 0) UNIT_TP," +
             "                 PP.STATUS," +
             "                 MV.SHIPPER_QTY," +
             "                 PR.DISCOUNT_TYPE," +
             "                 PR.DISCOUNT_VAL" +
             "            FROM PRODUCT_PRICE PP, PRODUCT_INFO_REQ PR, PRODUCT_DETAILS_MV MV " +
             "           WHERE PP.STATUS = 'A' AND PP.PRODUCT_CODE = PR.PRODUCT_CODE(+)" +
             "           AND PP.PRODUCT_CODE = MV.S_PRODUCT_CODE(+)) A," +
             "         (  SELECT DISTINCT" +
             "                   CUSTOMER_CODE, PRODUCT_CODE, SUM (PASSED_QTY) CURRENT_STOCK" +
             "              FROM BATCH_WISE_STOCK" +
             "             WHERE CUSTOMER_CODE ='" + HttpContext.Current.Session["DistributorCode"].ToString() + "' AND NVL (PASSED_QTY, 0) > 0" +
             "          GROUP BY CUSTOMER_CODE, PRODUCT_CODE) B" +
             "  WHERE A.PRODUCT_CODE = B.PRODUCT_CODE(+)";
            }
 


            Qry = Qry + " ORDER BY LTRIM (RTRIM (PRODUCT_CODE))";


            DataTable dt = dbHelper.GetDataTable(Qry);
            string query = "";
            query = "SELECT NVL(CUSTOMER_COMMISSION,0) CUSTOMER_COMMISSION  FROM CUSTOMER_INFO WHERE CUSTOMER_CODE ='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";
            var res = dbHelper.GetValue(query);

            List<RequisitionToFactoryDTL> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new RequisitionToFactoryDTL
                    {
                        //SLNO = Convert.ToInt64(row["REQ_DTL_SLNO"].ToString()),
                        ProductCode = row["PRODUCT_CODE"].ToString(),
                        ProductName = row["PRODUCT_NAME"].ToString(),
                        PackSize = row["PACK_SIZE"].ToString(),
                        TP = Convert.ToDecimal(row["UNIT_TP"].ToString()),
                        CurrentStock = Convert.ToInt32(row["CURRENT_STOCK"]),
                        ShipperQty = Convert.ToInt32(row["SHIPPER_QTY"]),
                        SlabQty = Convert.ToInt32(row["SLAB_QTY"]),
                        BonusQty = Convert.ToInt32(row["BONUS_QTY"]),
                        DiscountType = row["DISCOUNT_TYPE"].ToString(),
                        Discount = Convert.ToDecimal(row["DISCOUNT_VAL"].ToString()),
                        Commission= Convert.ToDecimal(res)
                       

                    }).ToList();

            return item;
        }

        public List<RequisitionToFactoryDTL> GetDataListWithoutAlreadyRequistion(string RequisitionNo, string Destination)
        {
            string Qry = "";

            if (Destination == "6")
            {
                 Qry = " SELECT DISTINCT NVL(REQ_DTL_SLNO,0) REQ_DTL_SLNO," +
                        "       PRODUCT_CODE," +
                        "       PRODUCT_NAME," +
                        "       PACK_SIZE," +
                        "       UNIT_TP," +
                        "       CURRENT_STOCK," +
                        "       SHIPPER_QTY," +
                        "       SLAB_QTY," +
                        "       BONUS_QTY," +
                        "       DISCOUNT_TYPE," +
                        "       DISCOUNT_VAL_PCT," +
                        "       DISCOUNT_VAL," +
                        "       REQUISITION_QTY," +
                        "       AMOUNT," +
                        "       CUST_COM," +
                        "       TOTAL_AMOUNT," +
                        "       REQUISITION_BOX," +
                        "       REMARKS" +
                        "  FROM (SELECT DISTINCT B.REQ_DTL_SLNO," +
                        "               B.PRODUCT_CODE," +
                        "               D.PRODUCT_NAME," +
                        "               D.PACK_SIZE," +
                        "               B.UNIT_TP," +
                        "               B.REQ_TIME_STOCK CURRENT_STOCK," +
                        "               B.SHIPPER_QTY," +
                        "               B.SLAB_QTY," +
                        "               B.BONUS_QTY," +
                        "               B.DISCOUNT_TYPE," +
                        "               B.DISCOUNT_VAL_PCT," +
                        "               B.DISCOUNT_AMOUNT DISCOUNT_VAL," +
                        "               B.REQUISITION_QTY," +
                        "               B.AMOUNT," +
                        "               B.CUST_COM," +
                        "               B.TOTAL_AMOUNT," +
                        "               B.REQUISITION_BOX," +
                        "               B.REMARKS" +
                        "          FROM REQUISITION_MST A," +
                        "               REQUISITION_DTL B," +
                        "               PRODUCT_INFO_REQ C," +
                        "               PRODUCT_DETAILS_MV D," +
                        "               PRODUCT_PRICE_DIN DN "+
                        "         WHERE     A.REQ_MST_SLNO = B.REQ_MST_SLNO" +
                        "               AND B.PRODUCT_CODE = C.PRODUCT_CODE(+)" +
                        "               AND B.PRODUCT_CODE = DN.PRODUCT_CODE "+
                        "               AND B.PRODUCT_CODE = D.S_PRODUCT_CODE(+)" +
                        "               AND A.REQUISITION_NO = '" + RequisitionNo + "'" +
                        "        UNION ALL" +
                        "        SELECT DISTINCT NULL REQ_DTL_SLNO," +
                        "               A.PRODUCT_CODE," +
                        "               A.PRODUCT_NAME," +
                        "               A.PACK_SIZE," +
                        "               NVL (A.UNIT_TP, 0) UNIT_TP," +
                        "               NVL (B.CURRENT_STOCK, 0) CURRENT_STOCK," +
                        "               A.SHIPPER_QTY," +
                        "               NVL (FN_SPA_SLAB_SPA (A.PRODUCT_CODE, '" + HttpContext.Current.Session["DistributorCode"].ToString() + "'), 0) SLAB_QTY," +
                        "               NVL (FN_SPA_BONUS_SPA (A.PRODUCT_CODE, '" + HttpContext.Current.Session["DistributorCode"].ToString() + "'), 0) BONUS_QTY," +
                        "               a.DISCOUNT_TYPE," +
                        "               NVL (A.DISCOUNT_VAL, 0) DISCOUNT_VAL_PCT," +
                        "               0 DISCOUNT_VAL," +
                        "               0 REQUISITION_QTY," +
                        "               0 AMOUNT," +
                        "               0 CUST_COM," +
                        "               0 TOTAL_AMOUNT," +
                        "               0 REQUISITION_BOX," +
                        "               '' REMARKS" +
                        "          FROM (SELECT DISTINCT PP.PRODUCT_CODE," +
                        "                       PP.PRODUCT_NAME," +
                        "                       PP.PACK_SIZE," +
                        "                       NVL (PP.UNIT_TP, 0) UNIT_TP," +
                        "                       PP.STATUS," +
                        "                       MV.SHIPPER_QTY," +
                        "                       PR.DISCOUNT_TYPE," +
                        "                       PR.DISCOUNT_VAL" +
                        "                  FROM PRODUCT_PRICE PP," +
                        "                       PRODUCT_INFO_REQ PR," +
                        "                       PRODUCT_DETAILS_MV MV," +
                        "                       PRODUCT_PRICE_DIN DN"+
                        "                 WHERE     PP.STATUS = 'A'" +
                        "                       AND PP.PRODUCT_CODE = PR.PRODUCT_CODE(+)" +
                        "                       AND PP.PRODUCT_CODE = DN.PRODUCT_CODE "+
                        "                       AND PP.PRODUCT_CODE = MV.S_PRODUCT_CODE(+)" +
                        "                       AND PP.PRODUCT_CODE NOT IN" +
                        "                              (SELECT B.PRODUCT_CODE" +
                        "                                 FROM REQUISITION_MST A, REQUISITION_DTL B" +
                        "                                WHERE     A.REQ_MST_SLNO = B.REQ_MST_SLNO" +
                        "                                      AND A.REQUISITION_NO = '" + RequisitionNo + "')) A," +
                        "               (  SELECT DISTINCT" +
                        "                         CUSTOMER_CODE," +
                        "                         PRODUCT_CODE," +
                        "                         SUM (PASSED_QTY) CURRENT_STOCK" +
                        "                    FROM BATCH_WISE_STOCK" +
                        "                   WHERE CUSTOMER_CODE = '" + HttpContext.Current.Session["DistributorCode"].ToString() + "' AND NVL (PASSED_QTY, 0) > 0" +
                        "                GROUP BY CUSTOMER_CODE, PRODUCT_CODE) B" +
                        "         WHERE A.PRODUCT_CODE = B.PRODUCT_CODE(+))";
            }
            else
            {
                 Qry = " SELECT DISTINCT NVL(REQ_DTL_SLNO,0) REQ_DTL_SLNO," +
                        "       PRODUCT_CODE," +
                        "       PRODUCT_NAME," +
                        "       PACK_SIZE," +
                        "       UNIT_TP," +
                        "       CURRENT_STOCK," +
                        "       SHIPPER_QTY," +
                        "       SLAB_QTY," +
                        "       BONUS_QTY," +
                        "       DISCOUNT_TYPE," +
                        "       DISCOUNT_VAL_PCT," +
                        "       DISCOUNT_VAL," +
                        "       REQUISITION_QTY," +
                        "       AMOUNT," +
                        "       CUST_COM," +
                        "       TOTAL_AMOUNT," +
                        "       REQUISITION_BOX," +
                        "       REMARKS" +
                        "  FROM (SELECT DISTINCT B.REQ_DTL_SLNO," +
                        "               B.PRODUCT_CODE," +
                        "               D.PRODUCT_NAME," +
                        "               D.PACK_SIZE," +
                        "               B.UNIT_TP," +
                        "               B.REQ_TIME_STOCK CURRENT_STOCK," +
                        "               B.SHIPPER_QTY," +
                        "               B.SLAB_QTY," +
                        "               B.BONUS_QTY," +
                        "               B.DISCOUNT_TYPE," +
                        "               B.DISCOUNT_VAL_PCT," +
                        "               B.DISCOUNT_AMOUNT DISCOUNT_VAL," +
                        "               B.REQUISITION_QTY," +
                        "               B.AMOUNT," +
                        "               B.CUST_COM," +
                        "               B.TOTAL_AMOUNT," +
                        "               B.REQUISITION_BOX," +
                        "               B.REMARKS" +
                        "          FROM REQUISITION_MST A," +
                        "               REQUISITION_DTL B," +
                        "               PRODUCT_INFO_REQ C," +
                        "               PRODUCT_DETAILS_MV D" +
                        "         WHERE     A.REQ_MST_SLNO = B.REQ_MST_SLNO" +
                        "               AND B.PRODUCT_CODE = C.PRODUCT_CODE(+)" +
                        "               AND B.PRODUCT_CODE = D.S_PRODUCT_CODE(+)" +
                        "               AND A.REQUISITION_NO = '" + RequisitionNo + "'" +
                        "        UNION ALL" +
                        "        SELECT DISTINCT NULL REQ_DTL_SLNO," +
                        "               A.PRODUCT_CODE," +
                        "               A.PRODUCT_NAME," +
                        "               A.PACK_SIZE," +
                        "               NVL (A.UNIT_TP, 0) UNIT_TP," +
                        "               NVL (B.CURRENT_STOCK, 0) CURRENT_STOCK," +
                        "               A.SHIPPER_QTY," +
                        "               NVL (FN_SPA_SLAB_SPA (A.PRODUCT_CODE, '" + HttpContext.Current.Session["DistributorCode"].ToString() + "'), 0) SLAB_QTY," +
                        "               NVL (FN_SPA_BONUS_SPA (A.PRODUCT_CODE, '" + HttpContext.Current.Session["DistributorCode"].ToString() + "'), 0) BONUS_QTY," +
                        "               a.DISCOUNT_TYPE," +
                        "               NVL (A.DISCOUNT_VAL, 0) DISCOUNT_VAL_PCT," +
                        "               0 DISCOUNT_VAL," +
                        "               0 REQUISITION_QTY," +
                        "               0 AMOUNT," +
                        "               0 CUST_COM," +
                        "               0 TOTAL_AMOUNT," +
                        "               0 REQUISITION_BOX," +
                        "               '' REMARKS" +
                        "          FROM (SELECT DISTINCT PP.PRODUCT_CODE," +
                        "                       PP.PRODUCT_NAME," +
                        "                       PP.PACK_SIZE," +
                        "                       NVL (PP.UNIT_TP, 0) UNIT_TP," +
                        "                       PP.STATUS," +
                        "                       MV.SHIPPER_QTY," +
                        "                       PR.DISCOUNT_TYPE," +
                        "                       PR.DISCOUNT_VAL" +
                        "                  FROM PRODUCT_PRICE PP," +
                        "                       PRODUCT_INFO_REQ PR," +
                        "                       PRODUCT_DETAILS_MV MV" +
                        "                 WHERE     PP.STATUS = 'A'" +
                        "                       AND PP.PRODUCT_CODE = PR.PRODUCT_CODE(+)" +
                        "                       AND PP.PRODUCT_CODE = MV.S_PRODUCT_CODE(+)" +
                        "                       AND PP.PRODUCT_CODE NOT IN" +
                        "                              (SELECT B.PRODUCT_CODE" +
                        "                                 FROM REQUISITION_MST A, REQUISITION_DTL B" +
                        "                                WHERE     A.REQ_MST_SLNO = B.REQ_MST_SLNO" +
                        "                                      AND A.REQUISITION_NO = '" + RequisitionNo + "')) A," +
                        "               (  SELECT DISTINCT" +
                        "                         CUSTOMER_CODE," +
                        "                         PRODUCT_CODE," +
                        "                         SUM (PASSED_QTY) CURRENT_STOCK" +
                        "                    FROM BATCH_WISE_STOCK" +
                        "                   WHERE CUSTOMER_CODE = '" + HttpContext.Current.Session["DistributorCode"].ToString() + "' AND NVL (PASSED_QTY, 0) > 0" +
                        "                GROUP BY CUSTOMER_CODE, PRODUCT_CODE) B" +
                        "         WHERE A.PRODUCT_CODE = B.PRODUCT_CODE(+))";
            }
            

            Qry = Qry + " ORDER BY LTRIM (RTRIM (PRODUCT_CODE))";


            DataTable dt = dbHelper.GetDataTable(Qry);
            string query = "";
            query = "SELECT NVL(CUSTOMER_COMMISSION,0) CUSTOMER_COMMISSION  FROM CUSTOMER_INFO WHERE CUSTOMER_CODE ='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";
            var res = dbHelper.GetValue(query);

            List<RequisitionToFactoryDTL> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new RequisitionToFactoryDTL
                    {
                        SLNO = Convert.ToInt64(row["REQ_DTL_SLNO"].ToString()),
                        ProductCode = row["PRODUCT_CODE"].ToString(),
                        ProductName = row["PRODUCT_NAME"].ToString(),
                        PackSize = row["PACK_SIZE"].ToString(),
                        TP = Convert.ToDecimal(row["UNIT_TP"].ToString()),
                        CurrentStock = Convert.ToInt32(row["CURRENT_STOCK"]),
                        RequisitionBox = Convert.ToInt32(row["REQUISITION_BOX"]),
                        ShipperQty = Convert.ToInt32(row["SHIPPER_QTY"]),
                        SlabQty = Convert.ToInt32(row["SLAB_QTY"]),
                        BonusQty = Convert.ToInt32(row["BONUS_QTY"]),
                        Qty = Convert.ToDecimal(row["REQUISITION_QTY"]),
                        Amt = Convert.ToDecimal(row["AMOUNT"]),
                        DiscountType = row["DISCOUNT_TYPE"].ToString(),
                        Discount = Convert.ToDecimal(row["DISCOUNT_VAL_PCT"]),
                        DiscountAmount = Convert.ToDecimal(row["DISCOUNT_VAL"]),
                        AmtAfterDiscount = Convert.ToDecimal(row["TOTAL_AMOUNT"]),
                        Remarks = row["REMARKS"].ToString(),
                        Commission = Convert.ToDecimal(res),

                    }).ToList();

            return item;
        }










        public List<RequisitionToFactoryModel> GetAsmWaitingRequisitionList(RequisitionToFactoryModel model)
        {
            model.RequisitionDate = dateFormate.StringDateDdMonYYYY(model.RequisitionDate);

            string Qry = "  SELECT AREA_CODE, CUSTOMER_CODE, CUSTOMER_NAME, REQUISITION_NO,TO_CHAR(REQUISITION_DATE,'DD/MM/RRRR') REQUISITION_DATE, REQ_SEND_FACTORY, PAYMENT_TYPE, REQ_MST_SLNO, FACTORY_NO, FACTORY_DESTINATION, TOTAL_AMOUNT, TOTAL_DISCOUNT_AMOUNT, TOTAL_TDS_AMOUNT, TRANSACTION_NO, TRANSACTION_DATE, TRANSACTION_AMOUNT, TOTAL_OUTSTANDING, CUSTOMER_COMMISSION  " +
            " FROM VW_REQ_FACTORY_ASM" +
            " WHERE  AREA_CODE ='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'" +
            " AND  TO_DATE(REQUISITION_DATE,'dd-mon-rrrr')  ='" + model.RequisitionDate + "' " +
            " AND  REQ_SEND_FACTORY ='Yes' AND  REQUISITION_DATE >TO_DATE (SYSDATE, 'DD/MM/RRRR') - 15  ORDER BY CUSTOMER_CODE,REQUISITION_NO DESC ";

          
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<RequisitionToFactoryModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new RequisitionToFactoryModel
                    {
                        DistributorCode = row["CUSTOMER_CODE"].ToString(),
                        DistributorName = row["CUSTOMER_NAME"].ToString(),
                        SLNO =dt.Rows.Count>0? Convert.ToInt64(row["REQ_MST_SLNO"].ToString()): 0,
                        RequisitionNo = row["REQUISITION_NO"].ToString(),
                        RequisitionDate = row["REQUISITION_DATE"].ToString(),
                        ReqSendToFactory = row["REQ_SEND_FACTORY"].ToString(),
                        PaymentType = row["PAYMENT_TYPE"].ToString(),

                        Destination = row["FACTORY_NO"].ToString(),


                        RefNo = row["TRANSACTION_NO"].ToString(),
                        RefDate = row["TRANSACTION_DATE"].ToString(),
                        Amount = row["TRANSACTION_AMOUNT"].ToString(),

                        TotalRCVQuantity =dt.Rows.Count>0?  Convert.ToDecimal(row["TOTAL_TDS_AMOUNT"].ToString()):0,
                        CommissionPct =dt.Rows.Count>0?  Convert.ToDecimal(row["CUSTOMER_COMMISSION"].ToString()):0,
                        CommisionAmt =dt.Rows.Count>0?  Convert.ToDecimal(row["TOTAL_DISCOUNT_AMOUNT"].ToString()):0,
                        TotalOutstanding =dt.Rows.Count>0?  Convert.ToDecimal(row["TOTAL_OUTSTANDING"].ToString()):0,
                      
                    }).ToList();

            return item;
        }
        public List<RequisitionToFactoryModel> GetAsmApproveRequisitionList(RequisitionToFactoryModel model)
        {
            model.ApprovedDate = dateFormate.StringDateDdMonYYYY(model.ApprovedDate);

            //string Qry = "  SELECT DISTINCT A.CUSTOMER_CODE,A.CUSTOMER_NAME,A.REQUISITION_NO,A.REQUISITION_DATE ," +
            //" DECODE(I.INVOICE_NO,'',A.REQ_SEND_FACTORY,'InvoicePost') REQ_SEND_FACTORY ," +
            //" PAYMENT_TYPE,A.REQ_MST_SLNO,FACTORY_NO, FACTORY_DESTINATION," +
            //" NVL(A.TOTAL_AMOUNT,0)TOTAL_AMOUNT, NVL(A.COMMISSION_AMOUNT,0) TOTAL_DISCOUNT_AMOUNT, NVL(A.TDS_AMOUNT,0) TOTAL_TDS_AMOUNT," +
            //" A.TRANSACTION_NO,TO_CHAR(A.TRANSACTION_DATE,'dd/mm/yyyy') TRANSACTION_DATE, A.TRANSACTION_AMOUNT," +
            //" NVL(C.INVOICE_BALANCE,0) TOTAL_OUTSTANDING,NVL(D.CUSTOMER_COMMISSION,0) CUSTOMER_COMMISSION" +
            //" FROM V_DISTRIBUTOR_REQUISITION A,CUST_BALANCE_MV C,CUSTOMER_INFO D,INVOICE_MST@SFBLDB1.SQUAREGROUP.COM@DL_PSCPL_SALES I" +
            //" WHERE  A.CUSTOMER_CODE = C.CUSTOMER_CODE   AND  A.FACTORY_NO  = C.INVOICE_UNIT AND A.CUSTOMER_CODE = D.CUSTOMER_CODE AND   A.REQUISITION_NO=I.REQUISITION_NO(+)" +
            //" AND    A.AREA_CODE ='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'" +
            //" AND  TO_DATE(REQ_APPROVED_DATE,'dd-mon-rrrr')  ='" + model.ApprovedDate + "' " +
            //" AND  A.REQ_SEND_FACTORY ='Approved' AND  A.REQUISITION_DATE >TO_DATE (SYSDATE, 'DD/MM/RRRR') - 15  ORDER BY A.REQUISITION_DATE DESC ";


            string Qry = "  SELECT AREA_CODE, CUSTOMER_CODE, CUSTOMER_NAME, REQUISITION_NO,TO_CHAR(REQUISITION_DATE,'DD/MM/RRRR') REQUISITION_DATE, REQ_SEND_FACTORY,REQ_SEND_FACTORY_INV, PAYMENT_TYPE, REQ_MST_SLNO, FACTORY_NO, FACTORY_DESTINATION, TOTAL_AMOUNT, TOTAL_DISCOUNT_AMOUNT, TOTAL_TDS_AMOUNT, TRANSACTION_NO, TRANSACTION_DATE, TRANSACTION_AMOUNT, TOTAL_OUTSTANDING, CUSTOMER_COMMISSION  " +
            " FROM VW_REQ_FACTORY_ASM " +
            " WHERE  AREA_CODE ='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'" +
            " AND  TO_DATE(REQ_APPROVED_DATE,'dd-mon-rrrr')  ='" + model.ApprovedDate + "' " +
            " AND  REQ_SEND_FACTORY ='Approved' AND  REQUISITION_DATE > TO_DATE (SYSDATE, 'DD/MM/RRRR') - 15  ORDER BY REQUISITION_DATE DESC ";


            DataTable dt = dbHelper.GetDataTable(Qry);
            List<RequisitionToFactoryModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new RequisitionToFactoryModel
                    {
                        DistributorCode = row["CUSTOMER_CODE"].ToString(),
                        DistributorName = row["CUSTOMER_NAME"].ToString(),
                      
                        SLNO =dt.Rows.Count>0? Convert.ToInt64(row["REQ_MST_SLNO"].ToString()):0,
                        RequisitionNo = row["REQUISITION_NO"].ToString(),
                        RequisitionDate = row["REQUISITION_DATE"].ToString(),
                        ReqSendToFactory = row["REQ_SEND_FACTORY_INV"].ToString(),

                        Destination = row["FACTORY_NO"].ToString(),

                        PaymentType = row["PAYMENT_TYPE"].ToString(),
                        RefNo = row["TRANSACTION_NO"].ToString(),
                        RefDate = row["TRANSACTION_DATE"].ToString(),
                        Amount = row["TRANSACTION_AMOUNT"].ToString(),
                        TotalRCVQuantity =dt.Rows.Count>0? Convert.ToDecimal(row["TOTAL_TDS_AMOUNT"].ToString()):0,
                        CommissionPct =dt.Rows.Count>0? Convert.ToDecimal(row["CUSTOMER_COMMISSION"].ToString()):0,
                        CommisionAmt =dt.Rows.Count>0? Convert.ToDecimal(row["TOTAL_DISCOUNT_AMOUNT"].ToString()):0,
                        TotalOutstanding =dt.Rows.Count>0? Convert.ToDecimal(row["TOTAL_OUTSTANDING"].ToString()):0

                    }).ToList();

            return item;
        }




        public List<RequisitionToFactoryModel> GetAsmRequisitionMasterList(string RequisitionNo)
        {
            string Qry = "Select REQ_MST_SLNO,REQUISITION_NO,TO_CHAR(REQUISITION_DATE,'dd/mm/yyyy') REQUISITION_DATE,FACTORY_NO,REQUISITION_STATUS,REMARKS,NVL(TOTAL_AMOUNT, 0) TOTAL_AMOUNT, NVL(CUST_COM,0) CUST_COM, NVL(COMMISSION_AMOUNT,0) COMMISSION_AMOUNT,TRANSACTION_NO,TO_CHAR(TRANSACTION_DATE,'dd/mm/yyyy') TRANSACTION_DATE, TRANSACTION_AMOUNT," +
                " NVL(TDS_AMOUNT,0) TDS_AMOUNT, PAYMENT_TYPE,REQ_SEND_FACTORY " +
                " from V_DISTRIBUTOR_REQUISITION Where REQUISITION_NO='" + RequisitionNo + "' ";

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<RequisitionToFactoryModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new RequisitionToFactoryModel
                    {
                        SLNO = Convert.ToInt64(row["REQ_MST_SLNO"].ToString()),
                        RequisitionNo = row["REQUISITION_NO"].ToString(),
                        RequisitionDate = row["REQUISITION_DATE"].ToString(),
                        Destination = row["FACTORY_NO"].ToString(),
                        Status = row["REQUISITION_STATUS"].ToString(),
                        Remarks = row["REMARKS"].ToString(),
                        RefNo = row["TRANSACTION_NO"].ToString(),
                        RefDate = row["TRANSACTION_DATE"].ToString(),
                        Amount = row["TRANSACTION_AMOUNT"].ToString(),

                        TotalRCVQuantity = Convert.ToDecimal(row["TOTAL_AMOUNT"]),
                        CommissionPct = Convert.ToDecimal(row["CUST_COM"]),
                        CommisionAmt = Convert.ToDecimal(row["COMMISSION_AMOUNT"]),
                        TotalTdsAmt = Convert.ToDecimal(row["TDS_AMOUNT"]),
                        PaymentType = row["PAYMENT_TYPE"].ToString(),
                        ReqSendToFactory = row["REQ_SEND_FACTORY"].ToString()

                    }).ToList();

            return item;
        }

        public List<RequisitionToFactoryDTL> GetAsmRequisitionListDetails(string RequisitionNo)
        {
            string Qry = "Select REQ_DTL_SLNO,PRODUCT_CODE,PRODUCT_NAME, PACK_SIZE,NVL(REQUISITION_QTY,0) REQUISITION_QTY,NVL(UNIT_TP,0) UNIT_TP, NVL(CURRENT_STOCK,0) CURRENT_STOCK,NVL((SELECT  SUM (NVL(PASSED_QTY,0)) FROM BATCH_WISE_STOCK  WHERE CUSTOMER_CODE=A.CUSTOMER_CODE   AND   PRODUCT_CODE=A.PRODUCT_CODE ),0)CURRENT_STOCK_ACTUAL," +
                 " DISCOUNT_TYPE,NVL(DISCOUNT_VAL_PCT,0) DISCOUNT_VAL_PCT, NVL(CUST_COM,0) CUST_COM,NVL(DISCOUNT_AMOUNT,0) DISCOUNT_AMOUNT,NVL(TOTAL_AMOUNT_AFT_DISC,0) TOTAL_AMOUNT_AFT_DISC, REMARKS," +
                " REQUISITION_BOX,SHIPPER_QTY,SLAB_QTY,BONUS_QTY from V_DISTRIBUTOR_REQUISITION A"+  
           " Where REQUISITION_NO='" + RequisitionNo + "' ";
            Qry = Qry + " ORDER BY LTRIM (RTRIM (PRODUCT_CODE))";

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<RequisitionToFactoryDTL> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new RequisitionToFactoryDTL
                    {
                        SLNO = Convert.ToInt64(row["REQ_DTL_SLNO"].ToString()),
                        ProductCode = row["PRODUCT_CODE"].ToString(),
                        ProductName = row["PRODUCT_NAME"].ToString(),
                        PackSize = row["PACK_SIZE"].ToString(),
                        TP = Convert.ToDecimal(row["UNIT_TP"]),
                        CurrentStock = Convert.ToInt32(row["CURRENT_STOCK"]),
                        CurrentStockActual = Convert.ToInt32(row["CURRENT_STOCK_ACTUAL"]),
                        RequisitionBox = Convert.ToInt32(row["REQUISITION_BOX"]),
                        ShipperQty = Convert.ToInt32(row["SHIPPER_QTY"]),
                        SlabQty = Convert.ToInt32(row["SLAB_QTY"]),
                        BonusQty = Convert.ToInt32(row["BONUS_QTY"]),
                        Qty = Convert.ToDecimal(row["REQUISITION_QTY"]),
                        Amt = Convert.ToDecimal(row["UNIT_TP"]) * Convert.ToDecimal(row["REQUISITION_QTY"]),
                        DiscountType = row["DISCOUNT_TYPE"].ToString(),
                        Discount = Convert.ToDecimal(row["DISCOUNT_VAL_PCT"]),
                        Commission = Convert.ToDecimal(row["CUST_COM"]),
                        DiscountAmount = Convert.ToDecimal(row["DISCOUNT_AMOUNT"]),
                        //DiscountAmount = 0 ? Commission : Convert.ToDecimal(row["DISCOUNT_AMOUNT"]),
                        AmtAfterDiscount = Convert.ToDecimal(row["TOTAL_AMOUNT_AFT_DISC"]),
                        Remarks = row["REMARKS"].ToString()

                    }).ToList();

            return item;
        }


        public bool SaveASM(RequisitionToFactoryModel master)
        {
            bool isTrue = false;
            string Qry = "";
            string month = DateTime.Now.Month.ToString().Length == 1 ? "0" + DateTime.Now.Month.ToString() : DateTime.Now.Month.ToString();
            string year = DateTime.Now.Year.ToString().Substring(2, 2);

            master.RefDate = (master.RefDate == "" || master.RefDate == null) ? master.RequisitionDate : master.RefDate;
                //For Update 
                maxID = master.SLNO.ToString();
                string status = master.Status == "Active" ? "A" : "I";
                RequisitionNo = master.RequisitionNo;

                string YearMonth = master.RequisitionNo.Substring(0, 4);
                string DistributorCode = master.RequisitionNo.Substring(4, 4);
                string SLNo2 = master.RequisitionNo.Substring(8, 3);
                RequisitionNo = YearMonth + " " + DistributorCode + " " + SLNo2;//master.RequisitionNo;
                string RequisitionNo2 = YearMonth + DistributorCode + SLNo2;

            
                    if(master.ReqSendToFactory=="Yes")
                    {
                        Qry = "Update REQUISITION_MST Set REQ_SEND_DATE = To_date('" + CntDate + "','dd/mm/yyyy HH24:MI:SS'),REQUISITION_STATUS='" + status + "',FACTORY_NO='" + master.Destination + "' ,REMARKS='" + master.Remarks + "',COMMISSION_AMOUNT='" + master.CommisionAmt + "',TOTAL_AMOUNT='" + master.TotalRCVQuantity + "',TDS_AMOUNT='" + master.TotalTdsAmt + "',PAYMENT_TYPE='" + master.PaymentType + "', REQ_SEND_FACTORY='" + master.ReqSendToFactory + "', " +
                                               " TRANSACTION_NO='" + master.RefNo + "',TRANSACTION_DATE=TO_DATE('" + master.RefDate + "','dd/MM/yyyy'),TRANSACTION_AMOUNT=" + master.Amount + " " +
                    " Where REQ_MST_SLNO=" + master.SLNO + " --and REQUISITION_NO='" + RequisitionNo2 + "' ";

                    }
                    if (master.ReqSendToFactory == "Approved")
                       {
               Qry = " Update REQUISITION_MST Set REQ_APPROVED_DATE  =To_date('" + CntDate + "','dd/mm/yyyy HH24:MI:SS'), REQUISITION_STATUS='" + status + "',FACTORY_NO='" + master.Destination + "' ,REMARKS='" + master.Remarks + "',COMMISSION_AMOUNT='" + master.CommisionAmt + "',TOTAL_AMOUNT='" + master.TotalRCVQuantity + "',TDS_AMOUNT='" + master.TotalTdsAmt + "',PAYMENT_TYPE='" + master.PaymentType + "', REQ_SEND_FACTORY='" + master.ReqSendToFactory + "' ," +
                     " TRANSACTION_NO='" + master.RefNo + "',TRANSACTION_DATE=TO_DATE('" + master.RefDate + "','dd/MM/yyyy'),TRANSACTION_AMOUNT=" + master.Amount + " " +
                     " Where REQ_MST_SLNO=" + master.SLNO + " --and REQUISITION_NO='" + RequisitionNo2 + "' ";

                    }

                if (dbHelper.CmdExecute(Qry) > 0)
                {
                    if (master.detailsList != null)
                    {
                        foreach (RequisitionToFactoryDTL qtyModel in master.detailsList)
                        {
                            if (qtyModel.Qty > 0)
                            {
                                
                                    qtyModel.Amt = qtyModel.TP * qtyModel.Qty;
                                    string QrySaleQty = "";
                                    string IsExists = "Select * from REQUISITION_DTL Where  REQ_MST_SLNO=" + master.SLNO + " and PRODUCT_CODE='" + qtyModel.ProductCode.Trim() + "'";

                                    var touple = dbHelper.IsExistsWithGetValue(IsExists);
                                    if (touple.Item1)
                                    {
                                        QrySaleQty = " Update REQUISITION_DTL Set PRODUCT_CODE='" + qtyModel.ProductCode + "',UNIT_TP=" + qtyModel.TP + ",REQUISITION_QTY=" + qtyModel.Qty + ",AMOUNT=" + qtyModel.Amt + ",REMARKS='" + qtyModel.Remarks + "',DISCOUNT_VAL_PCT=" + qtyModel.Discount + ", CUST_COM=" + qtyModel.Commission + ", DISCOUNT_AMOUNT=" + qtyModel.DiscountAmount + ", TOTAL_AMOUNT=" + qtyModel.AmtAfterDiscount + ", REQUISITION_BOX=" + qtyModel.RequisitionBox + ", SHIPPER_QTY=" + qtyModel.ShipperQty + ", SLAB_QTY=" + qtyModel.SlabQty + ", BONUS_QTY = " + qtyModel.BonusQty + " " +
                                                     " Where REQ_MST_SLNO=" + master.SLNO + " and PRODUCT_CODE='" + qtyModel.ProductCode + "'";

                                    }
                                    else
                                    {
                                        Int64 DtlSL = idGenerated.getMAXSL("REQ_DTL_SLNO", "REQUISITION_DTL");
                                        QrySaleQty = "Insert into REQUISITION_DTL(REQ_DTL_SLNO,REQ_MST_SLNO,PRODUCT_CODE,UNIT_TP,REQUISITION_QTY,AMOUNT,REMARKS,REQ_TIME_STOCK, DISCOUNT_TYPE,DISCOUNT_VAL_PCT,CUST_COM, DISCOUNT_AMOUNT, TOTAL_AMOUNT, REQUISITION_BOX, SHIPPER_QTY, SLAB_QTY, BONUS_QTY) " +
                                       " Values (" + DtlSL + "," + master.SLNO + ",'" + qtyModel.ProductCode + "'," + qtyModel.TP + "," + qtyModel.Qty + "," + qtyModel.Amt + ",'" + qtyModel.Remarks + "', " + qtyModel.CurrentStock + ",'" + qtyModel.DiscountType + "', " + qtyModel.Discount + ", " + qtyModel.Commission + "," + qtyModel.DiscountAmount + ", " + qtyModel.AmtAfterDiscount + ", " + qtyModel.RequisitionBox + "," + qtyModel.ShipperQty + "," + qtyModel.SlabQty + "," + qtyModel.BonusQty + " )";

                                    }                               
                                  
                                    if (dbHelper.CmdExecute(QrySaleQty) > 0)
                                    {
                                        isTrue = true;
                                    }
                                }





                            
                        }
                    }
                }
            

            return isTrue;
        }


        public DataTable ExcelProductWise(RequisitionToFactoryReportModel model)
        {

            model.ApprovedDate = dateFormate.StringDateDdMonYYYY(model.ApprovedDate);  

            DataTable dt = new DataTable();
      

            string query = "  SELECT AREA_CODE, AREA_NAME,REQUISITION_NO,REQUISITION_DATE,FACTORY_DESTINATION,DISTRIBUTOR_CODE ,DISTRIBUTOR_NAME,DISTRIBUTOR_ADDRESS," +
                           "  DB_LOCATION,CUSTOMER_COMMISSION,PRODUCT_CODE,PRODUCT_NAME,PACK_SIZE,UNIT_TP,REQUISITION_QTY,GRAND_TOTAL," +
                           "  COMMISSION_AMOUNT,TOTAL_AMOUNT " +
                           "  FROM VW_ASM_REQ_APPROVED_RPT" +
                           "  WHERE AREA_CODE      ='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'" +
                           "  AND REQ_APPROVED_DATE  = '" + model.ApprovedDate + "' ORDER BY DISTRIBUTOR_CODE,REQUISITION_NO,PRODUCT_CODE";

                   dt = dbHelper.GetDataTable(query);
            return dt;
        }
        public DataTable ExcelDistributorWise(RequisitionToFactoryReportModel model)
        {

            model.ApprovedDate = dateFormate.StringDateDdMonYYYY(model.ApprovedDate);

            DataTable dt = new DataTable();

            string query = " SELECT AREA_CODE, AREA_NAME,FACTORY_DESTINATION,DISTRIBUTOR_CODE ,DISTRIBUTOR_NAME,DISTRIBUTOR_ADDRESS," +
                           " DB_LOCATION,SUM(GRAND_TOTAL)GRAND_TOTAL,SUM(COMMISSION_AMOUNT)COMMISSION_AMOUNT,SUM(TOTAL_AMOUNT)TOTAL_AMOUNT" +
                           " FROM VW_ASM_REQ_APPROVED_RPT" +
                           " WHERE AREA_CODE       ='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'" +
                           " AND REQ_APPROVED_DATE = '" + model.ApprovedDate + "'" +
                           " GROUP BY AREA_CODE, AREA_NAME,FACTORY_DESTINATION,DISTRIBUTOR_CODE ,DISTRIBUTOR_NAME,DISTRIBUTOR_ADDRESS,DB_LOCATION ORDER BY DISTRIBUTOR_CODE";


           

            dt = dbHelper.GetDataTable(query);
            return dt;
        }

        public DataTable ExcelAreaWise(RequisitionToFactoryReportModel model)
        {

            model.ApprovedDate = dateFormate.StringDateDdMonYYYY(model.ApprovedDate);

            DataTable dt = new DataTable();
            //string query = " SELECT DISTINCT  AREA_CODE, AREA_NAME,FACTORY_DESTINATION, DISTRIBUTOR_CODE , DISTRIBUTOR_NAME,DISTRIBUTOR_ADDRESS,"+
            //                " DB_LOCATION,CUSTOMER_COMMISSION,REQ_TOTAL_AMOUNT,REQ_COMMISSION_AMOUNT,TDS_AMOUNT"+
            //                " FROM(SELECT  R.AREA_CODE, R.AREA_NAME,M.REQUISITION_NO,M.REQUISITION_DATE,'[ ' || M.FACTORY_NO || ' ]' || ' ' || F.FACTORY_NAME FACTORY_DESTINATION,"+
            //                " M.CUSTOMER_CODE DISTRIBUTOR_CODE ,C.CUSTOMER_NAME DISTRIBUTOR_NAME,C.CUSTOMER_ADDRESS DISTRIBUTOR_ADDRESS,"+
            //                " R.DB_LOCATION,C.CUSTOMER_COMMISSION,D.PRODUCT_CODE,P.PRODUCT_NAME,P.PACK_SIZE,D.UNIT_TP,D.REQUISITION_QTY,"+
            //                " D.REQUISITION_QTY*D.UNIT_TP GRAND_TOTAL,D.DISCOUNT_AMOUNT COMMISSION_AMOUNT, D.TOTAL_AMOUNT,"+
            //                " M.TOTAL_AMOUNT REQ_TOTAL_AMOUNT,M.COMMISSION_AMOUNT REQ_COMMISSION_AMOUNT,M.TDS_AMOUNT"+
            //                " FROM REQUISITION_MST M,REQUISITION_DTL D,CUSTOMER_INFO C,FACTORY_INFO F, PRODUCT_INFO P,"+
            //                " (SELECT DISTINCT BELT_CODE AREA_CODE, BELT_NAME AREA_NAME, CUSTOMER_CODE, CUSTOMER_NAME, DB_LOCATION FROM VW_LOCATION_RELATION) R"+
            //                " WHERE  M.REQ_MST_SLNO = D.REQ_MST_SLNO  AND M.CUSTOMER_CODE = C.CUSTOMER_CODE AND  M.CUSTOMER_CODE = R.CUSTOMER_CODE"+
            //                " AND M.REQ_SEND_FACTORY ='Approved'  AND  R.AREA_CODE  ='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'  AND M.REQ_APPROVED_DATE = '" + model.ApprovedDate + "'" +
            //                " AND M.FACTORY_NO = F.FACTORY_CODE(+) AND D.PRODUCT_CODE = P.PRODUCT_CODE(+))";




            string query = " SELECT AREA_CODE, AREA_NAME,FACTORY_DESTINATION,PRODUCT_CODE,PRODUCT_NAME,PACK_SIZE,UNIT_TP,SUM(REQUISITION_QTY)REQUISITION_QTY," +
                             " SUM(GRAND_TOTAL)GRAND_TOTAL,SUM(COMMISSION_AMOUNT)COMMISSION_AMOUNT,SUM(TOTAL_AMOUNT)TOTAL_AMOUNT "+
                             " FROM VW_ASM_REQ_APPROVED_RPT"+
                             " WHERE AREA_CODE ='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'"+
                              "AND REQ_APPROVED_DATE = '" + model.ApprovedDate + "'" +
                             " GROUP BY AREA_CODE, AREA_NAME,FACTORY_DESTINATION,PRODUCT_CODE,PRODUCT_NAME,PACK_SIZE,UNIT_TP ORDER BY PRODUCT_CODE"; 

               
            dt = dbHelper.GetDataTable(query);
            return dt;
        }


        public DataTable RequisitionToFactoryAsmReport(RequisitionToFactoryReportModel model)
        {

            model.RequisitionDate = dateFormate.StringDateDdMonYYYY(model.RequisitionDate);

            DataTable dt = new DataTable();
            //string query = "SELECT AREA_CODE, AREA_NAME, FACTORY_DESTINATION, DISTRIBUTOR_CODE , DISTRIBUTOR_NAME,DISTRIBUTOR_ADDRESS,DB_LOCATION," +
            //     " CUSTOMER_COMMISSION,PRODUCT_CODE,PRODUCT_NAME,PACK_SIZE,UNIT_TP,REQUISITION_QTY,GRAND_TOTAL,COMMISSION_AMOUNT, TOTAL_AMOUNT,REQ_TOTAL_AMOUNT,REQ_COMMISSION_AMOUNT, TDS_AMOUNT" +
            //     " FROM( SELECT      R.AREA_CODE,  R.AREA_NAME,M.REQUISITION_NO, M.REQUISITION_DATE,'[ ' || M.FACTORY_NO || ' ]' || ' ' || F.FACTORY_NAME FACTORY_DESTINATION," +
            //     " M.CUSTOMER_CODE DISTRIBUTOR_CODE ,C.CUSTOMER_NAME DISTRIBUTOR_NAME, C.CUSTOMER_ADDRESS DISTRIBUTOR_ADDRESS, R.DB_LOCATION, C.CUSTOMER_COMMISSION,D.PRODUCT_CODE," +
            //     " P.PRODUCT_NAME,P.PACK_SIZE,D.UNIT_TP, D.REQUISITION_QTY,D.REQUISITION_QTY*D.UNIT_TP GRAND_TOTAL,D.DISCOUNT_AMOUNT COMMISSION_AMOUNT, " +
            //     " D.TOTAL_AMOUNT,M.TOTAL_AMOUNT REQ_TOTAL_AMOUNT,M.COMMISSION_AMOUNT REQ_COMMISSION_AMOUNT,M.TDS_AMOUNT" +
            //     " FROM REQUISITION_MST M,REQUISITION_DTL D,CUSTOMER_INFO C,FACTORY_INFO F,PRODUCT_INFO P," +
            //     " (SELECT DISTINCT BELT_CODE AREA_CODE, BELT_NAME AREA_NAME, CUSTOMER_CODE, CUSTOMER_NAME, DB_LOCATION FROM VW_LOCATION_RELATION) R" +
            //     " WHERE     M.REQ_MST_SLNO = D.REQ_MST_SLNO  AND M.CUSTOMER_CODE = C.CUSTOMER_CODE  AND  M.CUSTOMER_CODE = R.CUSTOMER_CODE" +
            //    " AND M.REQ_SEND_FACTORY ='Approved'  AND  R.AREA_CODE  ='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'  AND M.REQ_APPROVED_DATE = '" + model.ApprovedDate + "' AND M.FACTORY_NO = F.FACTORY_CODE(+)  AND D.PRODUCT_CODE = P.PRODUCT_CODE(+))";

            string query = "SELECT * FROM V_DISTRIBUTOR_REQUISITION Where AREA_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'  And To_Date(REQUISITION_DATE,'dd-mon-rrrr') ='" + model.RequisitionDate + "' order by PRODUCT_NAME";

            dt = dbHelper.GetDataTable(query);
            return dt;
        }
    }
}
    
