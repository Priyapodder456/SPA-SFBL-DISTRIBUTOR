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
    public class InvoiceDisplayDAO
    {
        IDGenerated idGenerated = new IDGenerated();
        DBHelper dbHelper = new DBHelper();
        DBConnection dbConnection = new DBConnection();



        //********************************************************************************************************************************
        public List<InvoiceDisplayDetails> GetDetailsList(string DeliveryDate)
        {
            string Qry = " Select distinct INVOICE_NO,INV_TYPE_CODE,RETAILER_CODE,RETAILER_NAME,MARKET_CODE,MARKET_NAME,CUSTOMER_CODE,DELIVERY_DATE,SLAB_ADJUSTMENT,NET_INV_AMOUNT from V_RETAILER_INVOICE "+                
                         " Where CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString()+"'";
            
            DateTime dt2;
            bool valid = DateTime.TryParseExact(DeliveryDate, "dd/MM/yyyy", null, DateTimeStyles.None, out dt2);
            if (valid == true)
            {
                Qry = Qry + " and  DELIVERY_DATE='" + DeliveryDate + "' ";
            }
            else
            {
                Qry = Qry + " and INVOICE_NO='" + DeliveryDate + "' ";
            }
            Qry = Qry + " Order by INVOICE_NO ASC";       
                
           
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<InvoiceDisplayDetails> item;

            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new InvoiceDisplayDetails
                    {
                        InvoiceNo = row["INVOICE_NO"].ToString(),
                        InvType = row["INV_TYPE_CODE"].ToString(),
                        RetailerCode = row["RETAILER_CODE"].ToString(),
                        RetailerName = row["RETAILER_NAME"].ToString(),
                        MarketCode =row["MARKET_CODE"].ToString(),
                        MarketName =row["MARKET_NAME"].ToString(),
                        SlabAdjustment = Convert.ToDecimal(row["SLAB_ADJUSTMENT"].ToString()),
                        InvoiceValue = Convert.ToDecimal(row["NET_INV_AMOUNT"].ToString())

                    }).ToList();

            return item;
        }


        public IList<InvoiceDisplaySubDetails> GetSubDetailsList(string InvoiceNo)
        {
            string Qry = "select distinct PRODUCT_CODE,PRODUCT_NAME,PACK_SIZE, PRODUCT_PRICE, QTY,TOTAL_VAL,RTL_DISCOUNT,RTL_DISCOUNT_VAL,PROD_DISCOUNT,PROD_DISCOUNT_VAL,BONUS_PRICE_DISCOUNT,SLAB_ADJ_VAL,NET_VAL " +
                " from V_RETAILER_INVOICE " +
                " Where INVOICE_NO='" + InvoiceNo + "' and CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "' order by PRODUCT_CODE";
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<InvoiceDisplaySubDetails> item;

            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new InvoiceDisplaySubDetails
                    {
                        ProductCode = row["PRODUCT_CODE"].ToString(),
                        ProductName = row["PRODUCT_NAME"].ToString(),
                        PackSize = row["PACK_SIZE"].ToString(),
                        TP = Convert.ToDecimal(row["PRODUCT_PRICE"].ToString()),
                        Qty = Convert.ToDecimal(row["QTY"].ToString()),
                        TotalPrice = Convert.ToDecimal(row["TOTAL_VAL"].ToString()),
                        RTLDiscount = Convert.ToDecimal(row["RTL_DISCOUNT"].ToString()),
                        RTLDiscValue = Convert.ToDecimal(row["RTL_DISCOUNT_VAL"].ToString()),
                        ProductDisc = Convert.ToDecimal(row["PROD_DISCOUNT"].ToString()),
                        ProductDiscValue = Convert.ToDecimal(row["PROD_DISCOUNT_VAL"].ToString()),
                        BonusPriceDiscount = Convert.ToDecimal(row["BONUS_PRICE_DISCOUNT"].ToString()),                     
                        NetValue = Convert.ToDecimal(row["NET_VAL"].ToString())
                       

                    }).ToList();

            return item;
        }



        public IList<InvoiceDisplaySubDetails3> GetSubDetailsList3(string pCode, string pInvNo)
        {
            string Qry = "select distinct II_PRODUCT_CODE,II_PRODUCT_NAME,II_PACK_SIZE,ISSUED_BATCH, ISSUED_QTY,ISSUED_LOT from V_RETAILER_INVOICE Where PRODUCT_CODE='" + pCode + "' and INVOICE_NO='" + pInvNo + "'";
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<InvoiceDisplaySubDetails3> item;

            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new InvoiceDisplaySubDetails3
                    {
                        ProductCode = row["II_PRODUCT_CODE"].ToString(),
                        ProductName = row["II_PRODUCT_NAME"].ToString(),
                        PackSize = row["II_PACK_SIZE"].ToString(),
                        BatchNo = row["ISSUED_BATCH"].ToString(),
                        IssueQty = Convert.ToDecimal(row["Issued_Qty"].ToString()),
                        IssueLOT = Convert.ToDecimal(row["Issued_LOT"].ToString())

                    }).ToList();

            return item;
        }

        public IList<InvoiceDisplaySubDetails4> GetSubDetailsList4(string pCode, string pInvNo)
        {
            string Qry = "select distinct IB_PRODUCT_CODE,IB_PRODUCT_NAME,IB_PACK_SIZE,BONUS_BATCH,BONUS_QTY,BONUS_LOT from V_RETAILER_INVOICE Where PRODUCT_CODE='" + pCode + "' and INVOICE_NO='" + pInvNo + "'";
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<InvoiceDisplaySubDetails4> item;
            
                //using lamdaexpression
                item = (from DataRow row in dt.Rows
                        select new InvoiceDisplaySubDetails4
                        {
                            ProductCode = row["IB_PRODUCT_CODE"].ToString(),
                            ProductName = row["IB_PRODUCT_NAME"].ToString(),
                            PackSize = row["IB_PACK_SIZE"].ToString(),
                            BatchNo = row["BONUS_BATCH"].ToString(),
                            BonusQty = Convert.ToDecimal(row["BONUS_QTY"].ToString()),
                            BonusLOT = Convert.ToDecimal(row["BONUS_LOT"].ToString())

                        }).ToList();
            
            return item;
        }

    }
}