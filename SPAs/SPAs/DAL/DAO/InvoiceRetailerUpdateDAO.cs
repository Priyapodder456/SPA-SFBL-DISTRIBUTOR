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
    public class InvoiceRetailerUpdateDAO
    {
        DBConnection dbCon = new DBConnection();
        DBHelper dbHelper = new DBHelper();
        public bool Update(List<RetailerInvoiceModel> productQty)
        {
            Int64 n = 0;

            bool isTrue = false;
            Double mstSL = 0;
            if(productQty !=null)
            {
                foreach (var product in productQty)
                {
                    string Qry = "UPDATE INVOICE_DTL SET ISSUED_QTY=" + product.Qty + " WHERE PRODUCT_CODE='" + product.ProductCode + "' AND INV_MST_SLNO=" + product.InvMstSl + "";
                 
                    mstSL = product.InvMstSl;
                 
                    if (dbHelper.CmdExecute(Qry) > 0)
                    {
                        OracleConnection oracleConnection2 = new OracleConnection(dbCon.StringRead());
                        OracleCommand oracleCommand2 = new OracleCommand();
                        oracleCommand2.Connection = oracleConnection2;
                        oracleCommand2.CommandText = "PRC_INVOICE_UPDATE";
                        oracleCommand2.CommandType = CommandType.StoredProcedure;
                        oracleCommand2.Parameters.Add("pINV_MST_SLNO", OracleType.Number).Value = mstSL;
                        oracleConnection2.Open();
                        if (oracleCommand2.ExecuteNonQuery() > 0)
                        {
                            oracleConnection2.Close();
                            isTrue = true;
                        }
                    }
                }

           

              

            }
            return isTrue;
        }
        public List<IssueModel> GetIssueInfo(string invoiceNo)
        {
            string Qry = "SELECT  II_PRODUCT_CODE,II_PRODUCT_NAME,II_PACK_SIZE,ISSUED_QTY,ISSUED_LOT,ISSUED_BATCH,PRODUCT_PRICE FROM V_RETAILER_INVOICE WHERE INVOICE_NO='" + invoiceNo + "'";


            DataTable dt = dbHelper.GetDataTable(Qry);
            List<IssueModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new IssueModel
                    {
                    ProductCode = row["II_PRODUCT_CODE"].ToString(),
                    ProductName = row["II_PRODUCT_NAME"].ToString(),
                    PackSize = row["II_PACK_SIZE"].ToString(),
                    IssueQty =Convert.ToInt64(row["ISSUED_QTY"].ToString()),
                    LotNo =Convert.ToInt64( row["ISSUED_LOT"].ToString()),
                    BatchNo = row["ISSUED_BATCH"].ToString(),
                    Value = Convert.ToInt64(row["PRODUCT_PRICE"].ToString()),             

              }).ToList();
            return item; 
            
            
          
        }

        public List<BonusModel> GetBonusInfo(string invoiceNo)
        {
            string Qry = "SELECT  IB_PRODUCT_CODE,IB_PRODUCT_NAME,IB_PACK_SIZE,BONUS_QTY,BONUS_LOT,BONUS_BATCH FROM V_RETAILER_INVOICE WHERE INVOICE_NO='" + invoiceNo + "'";


            DataTable dt = dbHelper.GetDataTable(Qry);
            List<BonusModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new BonusModel
                    {
                        ProductCode = row["IB_PRODUCT_CODE"].ToString(),
                        ProductName = row["IB_PRODUCT_NAME"].ToString(),
                        PackSize = row["IB_PACK_SIZE"].ToString(),
                        BonusQty = Convert.ToInt64(row["BONUS_QTY"].ToString()),
                        LotNo = Convert.ToInt64(row["BONUS_LOT"].ToString()),
                        BatchNo = row["BONUS_BATCH"].ToString(),
                      

                    }).ToList();
            return item; 
            
            
          
        }

        public List<RetailerInvoiceModel> GetDetailsInfo(string invoiceNo)
        {
            string query = "SELECT INV_MST_SLNO,INVOICE_DATE,DELIVERY_DATE, PRODUCT_CODE,PRODUCT_NAME,PACK_SIZE,PRODUCT_PRICE,QTY,RTL_DISCOUNT_VAL,PROD_DISCOUNT_VAL,TOTAL_ADJUSTMENT FROM V_RETAILER_INVOICE WHERE INVOICE_NO='" + invoiceNo + "'";
            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(query, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<RetailerInvoiceModel> getId = new List<RetailerInvoiceModel>();
            while (reader.Read())
            {
                RetailerInvoiceModel model = new RetailerInvoiceModel();
                model.InvMstSl = reader.GetInt64(0);
                model.InvoiceDate = reader["INVOICE_DATE"].ToString();
                model.DeliveryDate = reader["DELIVERY_DATE"].ToString();
                model.ProductCode = reader["PRODUCT_CODE"].ToString();
                model.ProductName = reader["PRODUCT_NAME"].ToString();
                model.PackSize = reader["PACK_SIZE"].ToString();
                model.TP = reader.GetDecimal(6);
                model.Qty = reader.GetInt64(7);
                model.DiscountVal = reader.GetDecimal(8);
                model.BonusDiscount = reader.GetDecimal(9);
                model.AdjustmentVal = reader.GetDecimal(10);
                getId.Add(model);
            }
            return getId;
        }

        public List<InvoiceType> GetInvoiceType()
        {
            string query = "SELECT  TYPE_CODE,TYPE_NAME FROM INVOICE_TYPE";
            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(query, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<InvoiceType> getId = new List<InvoiceType>();
            while (reader.Read())
            {
                InvoiceType model = new InvoiceType();
                model.TypeCode = reader["TYPE_CODE"].ToString();
                model.TypeName = reader["TYPE_NAME"].ToString();
                getId.Add(model);
            }
            return getId;
        }

        public List<RetailerInfoModel> GetRetailer()
        {
            string query = "SELECT DISTINCT RETAILER_CODE,RETAILER_NAME FROM VW_CUST_SR_RET_RELATION Where CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "' Order by RETAILER_NAME ";
            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(query, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<RetailerInfoModel> getId = new List<RetailerInfoModel>();
            while (reader.Read())
            {
                RetailerInfoModel model = new RetailerInfoModel();
                model.RETAILER_CODE = reader["RETAILER_CODE"].ToString();
                model.RETAILER_NAME = reader["RETAILER_NAME"].ToString();
                getId.Add(model);
            }
            return getId;
        }

        public List<string> GetInvoiceNo(string invoiceno)
        {
            string query = "SELECT INVOICE_NO FROM V_RETAILER_INVOICE WHERE INVOICE_NO LIKE '" + invoiceno + "'";
            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(query, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<string> getId = new List<string>();
            while (reader.Read())
            {
                string invoice = reader["INVOICE_NO"].ToString();
                getId.Add(invoice);
            }
            return getId;
        }

        public InvoiceMstModel GetMstData(string invoiceno)
        {
            string query = "SELECT DISTINCT INV_MST_SLNO,INVOICE_DATE,DELIVERY_DATE,INV_TYPE_CODE,TYPE_NAME,EMPLOYEE_CODE FROM V_RETAILER_INVOICE WHERE INVOICE_NO LIKE '" + invoiceno + "'";
            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(query, con);
            OracleDataReader reader = cmd.ExecuteReader();
            InvoiceMstModel model = new InvoiceMstModel();
            while (reader.Read())
            {
                model.InvMstSl = reader.GetInt64(0);
                model.InvoiceDate = reader["INVOICE_DATE"].ToString();
                model.DeliveryDate = reader["DELIVERY_DATE"].ToString();
                model.InvoiceType = reader["TYPE_NAME"].ToString();
                model.SR = reader["EMPLOYEE_CODE"].ToString();
            }
            return model;
        }

    }

    public class InvoiceType
    {
        public string TypeCode { get; set; }
        public string TypeName { get; set; }
    }

}
