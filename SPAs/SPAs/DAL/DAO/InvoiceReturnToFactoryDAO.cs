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
    public class InvoiceReturnToFactoryDAO
    {
        public string maxID { get; set; }
        DBConnection dbConnection = new DBConnection();
        DBHelper dbHelper=new DBHelper();

        public string RefInvoiceNo { get; set; }

        public List<InvoiceReturnToFactoryModel> GetRequisitionReceivedList(string InvoiceNo)
        {
            string Qry = "Select distinct INVOICE_NO,0 ReturnNo " +
                " from V_DIS_CHALLAN_RECEIVED Where INVOICE_NO='" + InvoiceNo + "'";
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<InvoiceReturnToFactoryModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new InvoiceReturnToFactoryModel
                    {
                        InvoiceNo = row["INVOICE_NO"].ToString(),
                        ReturnNo = row["ReturnNo"].ToString()

                    }).ToList();

            return item;
        }

        public IList<InvoiceReturnToFactoryDTL> GetDetailsList(string InvoiceNo)
        {
            string Qry = "Select PRODUCT_CODE,PRODUCT_NAME,PACK_SIZE,PRODUCT_NAME,PRODUCT_PRICE,RECEIVE_QTY " +
                " from V_DIS_CHALLAN_RECEIVED Where INVOICE_NO='" + InvoiceNo + "' ";        
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<InvoiceReturnToFactoryDTL> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new InvoiceReturnToFactoryDTL
                    {
                        ProductCode = row["PRODUCT_CODE"].ToString(),
                        ProductName = row["PRODUCT_NAME"].ToString(),
                        PackSize = row["PACK_SIZE"].ToString(),                      
                        TP = Convert.ToDecimal(row["PRODUCT_PRICE"].ToString()),
                        ReceivedQty = Convert.ToDecimal(row["RECEIVE_QTY"].ToString()),
                        ReturnQty = Convert.ToDecimal(row["RECEIVE_QTY"].ToString()) ,
                        ReturnValue= Convert.ToDecimal(row["PRODUCT_PRICE"].ToString())*Convert.ToDecimal(row["RECEIVE_QTY"].ToString())

                    }).ToList();

            return item;
        }

        public InvoiceReturnToFactoryModel GetDetaultObjectRequisition(List<InvoiceReturnToFactoryModel> list)
        {
            InvoiceReturnToFactoryModel model = new InvoiceReturnToFactoryModel();
            if (list != null)
            {
                foreach (InvoiceReturnToFactoryModel nList in list)
                {
                    model.InvoiceNo = nList.InvoiceNo;
                    model.ReturnDate = nList.ReturnDate;                
                    model.Destination = nList.Destination;
                }

            }

            return model;
        }

        public List<InvoiceReturnToFactoryModel> GetRequisitionReceivedAllList(string InvoiceNo)
        {          

            string Qry = "Select distinct INVOICE_NO,INVOICE_FACTORY,INVOICE_NO,RECEIVE_DATE " +
                " from V_DIS_CHALLAN_RECEIVED Where INVOICE_NO='" + InvoiceNo + "' ";
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<InvoiceReturnToFactoryModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new InvoiceReturnToFactoryModel
                    {
                        InvoiceNo = row["INVOICE_NO"].ToString(),
                        ReturnDate = row["RECEIVE_DATE"].ToString(),
                        Destination = row["INVOICE_FACTORY"].ToString()                      

                    }).ToList();

            return item;
        }

        public List<InvoiceReturnToFactoryDTL> GetProductList(string InvoiceNo)
        {

            string Qry = "Select distinct PRODUCT_CODE,PRODUCT_NAME,PACK_SIZE,PRODUCT_PRICE,RECEIVE_QTY " +
                " from V_DIS_CHALLAN_RECEIVED Where INVOICE_NO='" + InvoiceNo + "'  Order by PRODUCT_NAME";

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<InvoiceReturnToFactoryDTL> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new InvoiceReturnToFactoryDTL
                    {
                        ProductCode = row["PRODUCT_CODE"].ToString(),
                        ProductName = row["PRODUCT_NAME"].ToString(),
                        PackSize = row["PACK_SIZE"].ToString(),
                        TP = Convert.ToDecimal(row["PRODUCT_PRICE"].ToString()),
                        ReceivedQty = Convert.ToDecimal(row["RECEIVE_QTY"].ToString()),
                        ReturnQty = Convert.ToDecimal(row["RECEIVE_QTY"].ToString()), 
                        ReturnValue= Convert.ToDecimal(row["PRODUCT_PRICE"].ToString())*Convert.ToDecimal(row["RECEIVE_QTY"].ToString())
                    }).ToList();

            return item;
        }

        public List<InvoiceReturnToFactoryModel> GetDateWiseInvoiceList(string InvoiceDate)
        {
            string Qry = "Select distinct INVOICE_NO,REQ_RETURN_MST_SLNO " +
                " from V_DIS_CHALLAN_RECEIVED_RETURN Where F_DATE='" + InvoiceDate + "' and CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<InvoiceReturnToFactoryModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new InvoiceReturnToFactoryModel
                    {
                        InvoiceNo = row["INVOICE_NO"].ToString(),
                        ReturnNo = row["REQ_RETURN_MST_SLNO"].ToString()

                    }).ToList();

            return item;
        }

        public List<InvoiceReturnToFactoryModel> GetReturnList(string InvoiceNo)
        {
            string Qry = "Select distinct REQ_RETURN_MST_SLNO,INVOICE_NO,F_DATE,REQ_RETURN_TYPE,REQ_RETURN_STATUS " +
               " from V_DIS_CHALLAN_RECEIVED_RETURN Where INVOICE_NO='" + InvoiceNo + "' ";
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<InvoiceReturnToFactoryModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new InvoiceReturnToFactoryModel
                    {
                        ReturnNo = row["REQ_RETURN_MST_SLNO"].ToString(),
                        ReturnDate = row["F_DATE"].ToString(),
                        InvoiceNo = row["INVOICE_NO"].ToString(),                    
                       
                        InvoiceReturnType = row["REQ_RETURN_TYPE"].ToString(),
                        Destination=row["REQ_RETURN_STATUS"].ToString()

                    }).ToList();

            return item;
        }

        public InvoiceReturnToFactoryModel GetDetaultObjectReturn(List<InvoiceReturnToFactoryModel> list)
        {
            InvoiceReturnToFactoryModel model = new InvoiceReturnToFactoryModel();
            if (list != null)
            {
                foreach (InvoiceReturnToFactoryModel nList in list)
                {                
                    model.ReturnNo = nList.ReturnNo;
                    model.ReturnDate = nList.ReturnDate;
                    model.InvoiceNo = nList.InvoiceNo;
                    model.Destination = nList.Destination;
                    model.InvoiceReturnType = nList.InvoiceReturnType;
                }

            }

            return model;
        }

        public IList<InvoiceReturnToFactoryDTL> GetReturnDetailsList(string InvoiceNo)
        {
            string Qry = "Select PRODUCT_CODE,PRODUCT_NAME,PACK_SIZE,PRODUCT_NAME,PRODUCT_PRICE,RETURN_QTY,RETURN_QTY " +
                " from V_DIS_CHALLAN_RECEIVED_RETURN Where INVOICE_NO='" + InvoiceNo + "'";
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<InvoiceReturnToFactoryDTL> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new InvoiceReturnToFactoryDTL
                    {
                        ProductCode = row["PRODUCT_CODE"].ToString(),
                        ProductName = row["PRODUCT_NAME"].ToString(),
                        PackSize = row["PACK_SIZE"].ToString(),
                        TP = Convert.ToDecimal(row["PRODUCT_PRICE"].ToString()),
                        ReceivedQty = Convert.ToDecimal(row["RETURN_QTY"].ToString()),
                        ReturnQty = Convert.ToDecimal(row["RETURN_QTY"].ToString()),
                        ReturnValue = Convert.ToDecimal(row["PRODUCT_PRICE"].ToString()) * Convert.ToDecimal(row["RETURN_QTY"].ToString())

                    }).ToList();

            return item;
        }

       


        public bool Save(InvoiceReturnToFactoryModel master)
        {
            bool isTrue = false;
            OracleConnection oracleConnection = new OracleConnection(dbConnection.StringRead());
            try
            {
                if (master != null)
                {
                    maxID = master.InvoiceNo;
                    if (master.InvoiceReturnType == "FullReturn")
                    {
                        string QryTemp = " Exec PRC_FULL_RETURN_DISTRIBUTOR ('" + master.InvoiceNo + "')";
                        OracleCommand oracleCommand = new OracleCommand();
                        oracleCommand.Connection = oracleConnection;
                        oracleCommand.CommandText = "PRC_FULL_RETURN_DISTRIBUTOR";
                        oracleCommand.CommandType = CommandType.StoredProcedure;
                        oracleCommand.Parameters.Add("P_INVOICE_NO", OracleType.VarChar).Value = master.InvoiceNo;
                        oracleConnection.Open();
                        if (oracleCommand.ExecuteNonQuery() > 0)
                        {                        
                            isTrue = true;
                        }
                    }
                    if (master.InvoiceReturnType == "PartialReturn")
                    {
                        foreach (InvoiceReturnToFactoryDTL details in master.detailsList)
                        {
                            string QryTemp = " Exec PRC_PARTIAL_RETURN_DISTRIBUTOR ('" + master.InvoiceNo + "','" + details.ProductCode + "'," + details.ReturnQty + ")";
                            OracleCommand oracleCommand = new OracleCommand();
                            oracleCommand.Connection = oracleConnection;
                            oracleCommand.CommandText = "PRC_PARTIAL_RETURN_DISTRIBUTOR";
                            oracleCommand.CommandType = CommandType.StoredProcedure;
                            oracleCommand.Parameters.Add("pINVOICE_NO", OracleType.VarChar).Value = master.InvoiceNo;
                            oracleCommand.Parameters.Add("pPRODUCT_CODE", OracleType.VarChar).Value = details.ProductCode;
                            oracleCommand.Parameters.Add("pRETURN_QTY", OracleType.Double).Value = Convert.ToDouble(details.ReturnQty);
                            oracleConnection.Open();
                            if (oracleCommand.ExecuteNonQuery() > 0)
                            {
                                isTrue = true;
                            }
                        }
                    }
                }



            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                oracleConnection.Close();
            }
            return isTrue;
        }


        public List<InvoiceReturnToFactoryModel> GetCmbDataList()
        {
            string Qry = "";
            Qry = "SELECT FACTORY_CODE,FACTORY_NAME FROM FACTORY_INFO ORDER BY FACTORY_NAME ";

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<InvoiceReturnToFactoryModel> item;
            item = (from DataRow row in dt.Rows
                    select new InvoiceReturnToFactoryModel
                    {
                        Destination = row["FACTORY_CODE"].ToString(),
                        DestinationName = row["FACTORY_NAME"].ToString()

                    }).ToList();

            return item;
        }
    }
}