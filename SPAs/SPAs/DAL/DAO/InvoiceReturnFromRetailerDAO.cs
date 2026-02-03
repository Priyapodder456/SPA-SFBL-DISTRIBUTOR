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
    public class InvoiceReturnFromRetailerDAO
    {
        IDGenerated idGenerated = new IDGenerated();
        DBHelper dbHelper = new DBHelper();
        DBConnection dbConnection = new DBConnection();
        public string RefInvoiceNo { get; set; }
        public string ReturnStatus { get; set; }
        public string ReturnValue { get; set; }
        public List<InvoiceReturnFromRetailerModel> GetRetailerList(string InvoiceNo)
        {

            DataTable dtAll = GetInvoice(InvoiceNo);

            DataView viewMST = new DataView(dtAll);
            DataTable dt = viewMST.ToTable(true, "RETAILER_CODE", "RETAILER_NAME");

             //  V_RETAILER_INVOICE  
            // Select * from FNC_INVOICE_FOR_RETURN ;

            //DataTable viewSubDTL = new DataView(dtAll).ToTable(true, "RETAILER_CODE", "RETAILER_NAME");
            //DataRow[] drArraySubDTL = viewSubDTL.Select("SHIFT_NAME='" + subDetails.ShiftName + "' and  DAY_NUMBER='" + subDetails.DayNumber + "'");

            //DataTable dt4 = new DataTable();
            //dt4 = viewSubDTL.Clone();
            //foreach (DataRow row in drArraySubDTL)
            //{
            //    dt4.ImportRow(row);
            //}


            //string Qry = "Select distinct RETAILER_CODE,RETAILER_NAME " +
            //    " from V_RETAILER_INVOICE Where INVOICE_NO='" + InvoiceNo + "'";

            //DataTable dt = dbHelper.GetDataTable(Qry);
            List<InvoiceReturnFromRetailerModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new InvoiceReturnFromRetailerModel
                    {
                        RetailerCode = row["RETAILER_CODE"].ToString(),
                        RetailerName = row["RETAILER_NAME"].ToString()

                    }).ToList();

            return item;
        }


        public List<InvoiceReturnFromRetailerDTL> GetProductList(string InvoiceNo)
        {
            //string Qry = "Select distinct PRODUCT_CODE,PRODUCT_NAME,PACK_SIZE  " +
            //    " from V_RETAILER_INVOICE Where INVOICE_NO='" + InvoiceNo + "' Order by PRODUCT_NAME";

            //DataTable dt = dbHelper.GetDataTable(Qry);

            DataTable dtAll = GetInvoice(InvoiceNo);

            DataView viewMST = new DataView(dtAll);
            DataTable dt = viewMST.ToTable(true, "PRODUCT_CODE", "PRODUCT_NAME", "PACK_SIZE");

            List<InvoiceReturnFromRetailerDTL> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new InvoiceReturnFromRetailerDTL
                    {
                        ProductCode = row["PRODUCT_CODE"].ToString(),
                        ProductName = row["PRODUCT_NAME"].ToString(),
                        PackSize = row["PACK_SIZE"].ToString()

                    }).ToList();

            return item;
        }


        public List<InvoiceReturnFromRetailerDTL> GetProductDetailsList(string ProductCode, string InvoiceNo)
        {
            //string Qry = "Select distinct PRODUCT_CODE,PRODUCT_NAME,PACK_SIZE,PRODUCT_PRICE,QTY,ISSUED_QTY,FN_BONUS_QTY(INVOICE_NO,PRODUCT_CODE) BONUS_QTY,RTL_DISCOUNT,RTL_DISCOUNT_VAL,PROD_DISCOUNT_VAL,TOTAL_ADJUSTMENT,NET_VAL " +
            //    " from V_RETAILER_INVOICE Where INVOICE_NO='" + InvoiceNo + "'";
            //Qry = Qry + " and PRODUCT_CODE='" + ProductCode + "'";        
            //DataTable dt = dbHelper.GetDataTable(Qry);

            DataTable dtAll = GetInvoice(InvoiceNo);

        

            DataTable viewDTL = new DataView(dtAll).ToTable(true, "PRODUCT_CODE", "PRODUCT_NAME", "PACK_SIZE", "PRODUCT_PRICE", "QTY", "ISSUED_QTY", "BONUS_QTY", "RTL_DISCOUNT", "RTL_DISCOUNT_VAL", "PROD_DISCOUNT_VAL", "TOTAL_ADJUSTMENT", "NET_VAL");
            DataRow[] drArrayDTL = viewDTL.Select("PRODUCT_CODE = '" + ProductCode + "'");

            DataTable dt3 = new DataTable();
            dt3 = viewDTL.Clone();
            foreach (DataRow row in drArrayDTL)
            {
                dt3.ImportRow(row);
            } 
             
            List<InvoiceReturnFromRetailerDTL> item;
            //using lamdaexpression
            item = (from DataRow row in dt3.Rows
                    select new InvoiceReturnFromRetailerDTL
                    {
                        ProductCode = row["PRODUCT_CODE"].ToString(),
                        ProductName = row["PRODUCT_NAME"].ToString(),
                        PackSize = row["PACK_SIZE"].ToString(),
                        TP =Convert.ToDecimal(row["PRODUCT_PRICE"].ToString()),
                        Qty = Convert.ToDecimal(row["QTY"].ToString()),
                        IssueQty = Convert.ToDecimal(row["ISSUED_QTY"].ToString()),
                        BonusQty = Convert.ToDecimal(row["BONUS_QTY"].ToString()),
                        ReturnQty =0,
                        RTLDisPercentage = Convert.ToDecimal(row["RTL_DISCOUNT"].ToString()),
                        DiscountValue = Convert.ToDecimal(row["RTL_DISCOUNT_VAL"].ToString()),
                        BonusDiscount = Convert.ToDecimal(row["PROD_DISCOUNT_VAL"].ToString()),
                        AdjustmentValue = Convert.ToDecimal(row["TOTAL_ADJUSTMENT"].ToString()),
                        ReturnValue =0// Convert.ToDecimal(row["NET_VAL"].ToString())
                       

                    }).ToList();

            return item;
        }

        public InvoiceReturnFromRetailerDTL GetProductDetailsObject(List<InvoiceReturnFromRetailerDTL> list)
        {
            InvoiceReturnFromRetailerDTL model = new InvoiceReturnFromRetailerDTL();
            if (list != null)
            {
                foreach (InvoiceReturnFromRetailerDTL nList in list)
                {
                    model.ProductCode = nList.ProductCode;
                    model.ProductName = nList.ProductName;
                    model.PackSize = nList.PackSize;
                    model.TP = nList.TP;
                    model.Qty = nList.Qty;
                    model.IssueQty = nList.IssueQty;
                    model.BonusQty = nList.BonusQty;
                    model.ReturnQty = nList.ReturnQty;
                    model.RTLDisPercentage = nList.RTLDisPercentage;
                    model.DiscountValue = nList.DiscountValue;
                    model.BonusDiscount = nList.BonusDiscount;
                    model.AdjustmentValue = nList.AdjustmentValue;
                    model.ReturnValue = nList.ReturnValue;                  

                }

            }

            return model;
        }

        public IList<InvoiceReturnFromRetailerIssueDTL> GetListIssue(string ProductCode, string InvoiceNo)
        {
            //string Qry = "Select PRODUCT_CODE,PRODUCT_NAME,PACK_SIZE,ISSUED_BATCH,PRODUCT_PRICE,ISSUED_QTY,ISSUED_LOT " +
            //    " from V_RETAILER_INVOICE Where INVOICE_NO='" + InvoiceNo + "'";
            //Qry = Qry + " and PRODUCT_CODE='" + ProductCode + "'";
         

            //DataTable dt = dbHelper.GetDataTable(Qry);

            DataTable dtAll = GetInvoice(InvoiceNo);



            DataTable viewDTL = new DataView(dtAll).ToTable(true, "PRODUCT_CODE", "PRODUCT_NAME", "PACK_SIZE", "ISSUED_BATCH", "PRODUCT_PRICE", "ISSUED_QTY", "ISSUED_LOT");
            DataRow[] drArrayDTL = viewDTL.Select("PRODUCT_CODE = '" + ProductCode + "'");

            DataTable dt3 = new DataTable();
            dt3 = viewDTL.Clone();
            foreach (DataRow row in drArrayDTL)
            {
                dt3.ImportRow(row);
            } 

            List<InvoiceReturnFromRetailerIssueDTL> item;
            //using lamdaexpression
            item = (from DataRow row in dt3.Rows
                    select new InvoiceReturnFromRetailerIssueDTL
                    {
                        ProductCode = row["PRODUCT_CODE"].ToString(),
                        ProductName = row["PRODUCT_NAME"].ToString(),
                        PackSize = row["PACK_SIZE"].ToString(),
                        BatchNo = row["ISSUED_BATCH"].ToString(),
                        LotNo = row["ISSUED_LOT"].ToString(),
                        TP = Convert.ToDecimal(row["PRODUCT_PRICE"].ToString()),
                        Qty = Convert.ToDecimal(row["ISSUED_QTY"].ToString()),
                        Value = Convert.ToDecimal(row["PRODUCT_PRICE"].ToString()) * Convert.ToDecimal(row["ISSUED_QTY"].ToString())                   


                    }).ToList();

            return item;
        }

        public IList<InvoiceReturnFromRetailerBonusDTL> GetListBonus(string ProductCode, string InvoiceNo)
        {
            //string Qry = "Select  PRODUCT_CODE,PRODUCT_NAME,PACK_SIZE,BONUS_BATCH,PRODUCT_PRICE,BONUS_QTY,BONUS_LOT,PROD_DISCOUNT_VAL " +
            //    " from V_RETAILER_INVOICE Where INVOICE_NO='" + InvoiceNo + "'";
            //Qry = Qry + " and PRODUCT_CODE='" + ProductCode + "'";        

            //DataTable dt = dbHelper.GetDataTable(Qry);


            DataTable dtAll = GetInvoice(InvoiceNo);



            DataTable viewDTL = new DataView(dtAll).ToTable(true, "PRODUCT_CODE", "PRODUCT_NAME", "PACK_SIZE", "BONUS_BATCH", "PRODUCT_PRICE", "BONUS_QTY", "BONUS_LOT", "PROD_DISCOUNT_VAL");
          
            DataRow[] drArrayDTL = viewDTL.Select("PRODUCT_CODE = '" + ProductCode + "'");

            DataTable dt3 = new DataTable();
            dt3 = viewDTL.Clone();
            foreach (DataRow row in drArrayDTL)
            {
                dt3.ImportRow(row);
            } 



            List<InvoiceReturnFromRetailerBonusDTL> item;
            //using lamdaexpression
            item = (from DataRow row in dt3.Rows
                    select new InvoiceReturnFromRetailerBonusDTL
                    {
                        ProductCode = row["PRODUCT_CODE"].ToString(),
                        ProductName = row["PRODUCT_NAME"].ToString(),
                        PackSize = row["PACK_SIZE"].ToString(),
                        BatchNo = row["BONUS_BATCH"].ToString(),
                        LotNo = row["BONUS_LOT"].ToString(),
                        TP = Convert.ToDecimal(row["PRODUCT_PRICE"].ToString()),
                        Qty = Convert.ToDecimal(row["BONUS_QTY"].ToString()),
                        Value = Convert.ToDecimal(row["PROD_DISCOUNT_VAL"].ToString())   


                    }).ToList();

            return item;
        }
        public List<InvoiceReturnFromRetailerModel> GetInvoiceReutnList(string InvoiceNo)
        {          
            string Qry = " Select distinct RET_RECV_MST_SLNO ReturnNo, INVOICE_NO,RETAILER_CODE,RETAILER_NAME from V_RETAILER_INVOICE_RETURN Where CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";         
            if (InvoiceNo != "")
            {
                Qry = Qry + " and RETURN_DATE='" + InvoiceNo + "'"; 
            }
            Qry = Qry + " Order by RET_RECV_MST_SLNO";
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<InvoiceReturnFromRetailerModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new InvoiceReturnFromRetailerModel
                    {
                        InvoiceNo = row["INVOICE_NO"].ToString(),
                        ReturnNo = row["ReturnNo"].ToString(),
                        RetailerCode = row["RETAILER_CODE"].ToString(),
                        RetailerName = row["RETAILER_NAME"].ToString()

                    }).ToList();

            return item;
        }

        public DataTable GetInvoice(string InvoiceNo)
        {
            string UserId = HttpContext.Current.Session["DistributorCode"].ToString();
            OracleConnection objConn = new OracleConnection(dbConnection.StringRead());
            OracleCommand objCmd = new OracleCommand();
            objCmd.Connection = objConn;
            objCmd.CommandText = "FNC_INVOICE_FOR_RETURN";           
            objCmd.CommandType = CommandType.StoredProcedure;
            objCmd.Parameters.Add("vINVOICE_NO", OracleType.VarChar).Value = InvoiceNo;
            objCmd.Parameters.Add("vCUSTOMER_CODE", OracleType.VarChar).Value = UserId;
            objCmd.Parameters.Add("return_value", OracleType.Cursor).Direction = ParameterDirection.ReturnValue;
            objConn.Open();
            objCmd.ExecuteNonQuery();
            OracleDataReader rdr = objCmd.ExecuteReader();
            DataTable dt = new DataTable();
            if (rdr.HasRows)
            {
                dt.Load(rdr);

            }
            return dt;
        }
        public List<InvoiceReturnFromRetailerModel> GetInvoiceList(string InvoiceNo)
        {
            //string Qry = "Select distinct 0 ReturnNo, INVOICE_NO,INVOICE_DATE,RETAILER_CODE,RETAILER_NAME " +
            //   " from V_RETAILER_INVOICE Where INVOICE_NO='" + InvoiceNo.Trim() + "'  and CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";

          
            DataTable dtAll = GetInvoice(InvoiceNo);
            DataTable dt = new DataView(dtAll).ToTable(true, "INVOICE_NO", "INVOICE_DATE", "RETAILER_CODE", "RETAILER_NAME");       


            string QryChk = "Select FNC_PARTIAL_RETURN_CHECK('" + InvoiceNo + "') from Dual";
            DataTable dtChk = dbHelper.GetDataTable(QryChk);        
            ReturnStatus = dtChk.Rows[0][0].ToString();

           // DataTable dt = dbHelper.GetDataTable(Qry);
            List<InvoiceReturnFromRetailerModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new InvoiceReturnFromRetailerModel
                    {                      

                        InvoiceNo = row["INVOICE_NO"].ToString(),
                        ReturnDate = row["INVOICE_DATE"].ToString(),
                        ReturnNo ="0",// row["ReturnNo"].ToString(), 
                        RetailerCode = row["RETAILER_CODE"].ToString(),
                        RetailerName = row["RETAILER_NAME"].ToString(),
                        Status =  "Active"
                      
                    }).ToList();

            return item;
        }

        public InvoiceReturnFromRetailerModel GetProductMasterObject(List<InvoiceReturnFromRetailerModel> list)
        {
            InvoiceReturnFromRetailerModel model = new InvoiceReturnFromRetailerModel();
            if (list != null)
            {
                foreach (InvoiceReturnFromRetailerModel nList in list)
                {
                    model.InvoiceNo = nList.InvoiceNo;
                    model.ReturnDate = nList.ReturnDate;
                    model.ReturnNo = nList.ReturnNo;
                    model.RetailerCode = nList.RetailerCode;
                    model.RetailerName = nList.RetailerName;
                    model.Status = nList.Status;
                }
            }

            return model;
        }

        public IList<InvoiceReturnFromRetailerDTL> GetListDTLFull(string InvoiceNo)
        {
            //string Qry = "Select distinct PRODUCT_CODE,PRODUCT_NAME,PACK_SIZE,PRODUCT_PRICE,QTY,FN_ISSUE_QTY(INVOICE_NO,PRODUCT_CODE) ISSUED_QTY,FN_BONUS_QTY(INVOICE_NO,PRODUCT_CODE) BONUS_QTY,RTL_DISCOUNT,RTL_DISCOUNT_VAL,PROD_DISCOUNT_VAL,TOTAL_ADJUSTMENT,NET_VAL " +
            //  " from V_RETAILER_INVOICE Where INVOICE_NO='" + InvoiceNo + "' AND CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'  order by PRODUCT_CODE";
       
            //DataTable dt = dbHelper.GetDataTable(Qry);


     
            DataTable dtAll = GetInvoice(InvoiceNo);
            //DataTable dt = new DataView(dtAll).ToTable(true, "PRODUCT_CODE", "PRODUCT_NAME", "PACK_SIZE", "PRODUCT_PRICE", "QTY", "BONUS_QTY", "RTL_DISCOUNT", "RTL_DISCOUNT_VAL", "PROD_DISCOUNT_VAL", "TOTAL_ADJUSTMENT", "NET_VAL");     

            DataView dv = new DataView(dtAll);
            dv.Sort = "PRODUCT_CODE ASC";
            DataTable dt = dv.ToTable(true, "PRODUCT_CODE", "PRODUCT_NAME", "PACK_SIZE", "PRODUCT_PRICE", "QTY", "BONUS_QTY", "RTL_DISCOUNT", "RTL_DISCOUNT_VAL", "PROD_DISCOUNT_VAL", "TOTAL_ADJUSTMENT", "NET_VAL");     


            List<InvoiceReturnFromRetailerDTL> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new InvoiceReturnFromRetailerDTL
                    {
                        ProductCode = row["PRODUCT_CODE"].ToString(),
                        ProductName = row["PRODUCT_NAME"].ToString(),
                        PackSize = row["PACK_SIZE"].ToString(),
                        TP =Convert.ToDecimal(row["PRODUCT_PRICE"].ToString()),
                        Qty = Convert.ToDecimal(row["QTY"].ToString()),
                       // IssueQty = Convert.ToDecimal(row["ISSUED_QTY"].ToString()),
                        IssueQty = Convert.ToDecimal(row["QTY"].ToString()),
                        BonusQty = Convert.ToDecimal(row["BONUS_QTY"].ToString()),
                        ReturnQty = 0,
                        RTLDisPercentage = Convert.ToDecimal(row["RTL_DISCOUNT"].ToString()),
                        DiscountValue = Convert.ToDecimal(row["RTL_DISCOUNT_VAL"].ToString()),
                        BonusDiscount = Convert.ToDecimal(row["PROD_DISCOUNT_VAL"].ToString()),
                        AdjustmentValue = Convert.ToDecimal(row["TOTAL_ADJUSTMENT"].ToString()),
                        ReturnValue = 0// Convert.ToDecimal(row["NET_VAL"].ToString())

                    }).ToList();

            return item;
        }

        public IList<InvoiceReturnFromRetailerIssueDTL> GetListIssueFull(string InvoiceNo)
        {
            //string Qry = "Select II_PRODUCT_CODE,II_PRODUCT_NAME,II_PACK_SIZE,ISSUED_BATCH,PRODUCT_PRICE,ISSUED_QTY,ISSUED_LOT " +
            //  " from V_RETAILER_INVOICE Where CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'  AND INVOICE_NO='" + InvoiceNo + "' AND ISSUED_QTY>0 ";
            //DataTable dt = dbHelper.GetDataTable(Qry);


            DataTable dtAll = GetInvoice(InvoiceNo);
            DataTable dt = new DataView(dtAll).ToTable(true, "II_PRODUCT_CODE", "II_PRODUCT_NAME", "II_PACK_SIZE", "ISSUED_BATCH", "PRODUCT_PRICE", "ISSUED_QTY", "ISSUED_LOT");
            DataRow[] drArrayDTL = dt.Select("II_PRODUCT_CODE IS NOT NULL");

            DataTable dt3 = new DataTable();
            dt3 = dt.Clone();
            foreach (DataRow row in drArrayDTL)
            {
                dt3.ImportRow(row);
            } 

        
            List<InvoiceReturnFromRetailerIssueDTL> item;
            //using lamdaexpression
            item = (from DataRow row in dt3.Rows
                    select new InvoiceReturnFromRetailerIssueDTL
                    {
                        ProductCode = row["II_PRODUCT_CODE"].ToString(),
                        ProductName = row["II_PRODUCT_NAME"].ToString(),
                        PackSize = row["II_PACK_SIZE"].ToString(),
                        BatchNo = row["ISSUED_BATCH"].ToString(),
                        LotNo = row["ISSUED_LOT"].ToString(),
                        TP = Convert.ToDecimal(row["PRODUCT_PRICE"].ToString()),
                        Qty = Convert.ToDecimal(row["ISSUED_QTY"].ToString()),
                        Value = Convert.ToDecimal(row["PRODUCT_PRICE"].ToString()) * Convert.ToDecimal(row["ISSUED_QTY"].ToString())


                    }).ToList();

            return item;
        }

        public IList<InvoiceReturnFromRetailerBonusDTL> GetListBonusFull(string InvoiceNo)
        {

            //string Qry = "Select IB_PRODUCT_CODE,IB_PRODUCT_NAME,IB_PACK_SIZE,BONUS_BATCH,PRODUCT_PRICE,BONUS_QTY,BONUS_LOT,PROD_DISCOUNT_VAL " +
            //    " from V_RETAILER_INVOICE Where CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "' AND INVOICE_NO='" + InvoiceNo + "' and BONUS_QTY>0";
            //DataTable dt = dbHelper.GetDataTable(Qry);


            DataTable dtAll = GetInvoice(InvoiceNo);
            DataTable dt = new DataView(dtAll).ToTable(true, "IB_PRODUCT_CODE", "IB_PRODUCT_NAME", "IB_PACK_SIZE", "BONUS_BATCH", "PRODUCT_PRICE", "BONUS_QTY", "BONUS_LOT", "PROD_DISCOUNT_VAL");
            DataRow[] drArrayDTL = dt.Select("IB_PRODUCT_CODE IS NOT NULL");

            DataTable dt3 = new DataTable();
            dt3 = dt.Clone();
            foreach (DataRow row in drArrayDTL)
            {
                dt3.ImportRow(row);
            } 
       
            List<InvoiceReturnFromRetailerBonusDTL> item;
            //using lamdaexpression
            item = (from DataRow row in dt3.Rows
                    select new InvoiceReturnFromRetailerBonusDTL
                    {
                        ProductCode = row["IB_PRODUCT_CODE"].ToString(),
                        ProductName = row["IB_PRODUCT_NAME"].ToString(),
                        PackSize = row["IB_PACK_SIZE"].ToString(),
                        BatchNo = row["BONUS_BATCH"].ToString(),
                        LotNo = row["BONUS_LOT"].ToString(),
                        TP = Convert.ToDecimal(row["PRODUCT_PRICE"].ToString()),
                        Qty = Convert.ToDecimal(row["BONUS_QTY"].ToString()),
                        Value = Convert.ToDecimal(row["PROD_DISCOUNT_VAL"].ToString())   


                    }).ToList();

            return item;
        }

        public bool Save(InvoiceReturnFromRetailerModel master)
        {
            bool isTrue = false;    
            OracleConnection oracleConnection = new OracleConnection(dbConnection.StringRead());

            try
            {
                if (master.Mode=="Inv")
                {
                    if (master != null)
                    {
                        RefInvoiceNo = master.InvoiceNo;
                        if (master.InvoiceReturnType == "FullReturn")
                        {
                            ////string QryTemp = " Exec PRC_FULL_RETURN_RECEIVE('" + master.InvoiceNo + "')";
                            OracleCommand oracleCommand = new OracleCommand();
                            oracleCommand.Connection = oracleConnection;
                            oracleCommand.CommandText = "PRC_FULL_RETURN_RECEIVE";
                            oracleCommand.CommandType = CommandType.StoredProcedure;
                            oracleCommand.Parameters.Add("pINVOICE_NO", OracleType.VarChar).Value = master.InvoiceNo;
                      
                                
                            oracleConnection.Open();
                            if (oracleCommand.ExecuteNonQuery() > 0)
                            {
                                oracleConnection.Close();
                                isTrue = true;
                            }
                        }
                        if (master.InvoiceReturnType == "PartialReturn")
                        {
                            foreach (InvoiceReturnFromRetailerDTL details in master.detailsList)
                            {                                

                                if (details.ReturnQty > 0)
                                {
                                    ////string QryTemp = " Exec PRC_PARTIAL_RETURN_PRODUCT_V1('" + master.InvoiceNo + "','" + details.ProductCode + "'," + details.ReturnQty + ")";
                                    OracleCommand oracleCommand = new OracleCommand();
                                    oracleCommand.Connection = oracleConnection;
                                    oracleCommand.CommandText = "PRC_PARTIAL_RETURN_PRODUCT_V1";
                                    oracleCommand.CommandType = CommandType.StoredProcedure;
                                    oracleCommand.Parameters.Add("pINVOICE_NO", OracleType.VarChar).Value = master.InvoiceNo;
                                    oracleCommand.Parameters.Add("pPRODUCT_CODE", OracleType.VarChar).Value = details.ProductCode;
                                    oracleCommand.Parameters.Add("pRETURN_QTY", OracleType.Double).Value = details.ReturnQty;
                                    oracleConnection.Open();
                                    if (oracleCommand.ExecuteNonQuery() > 0)
                                    {
                                        oracleConnection.Close();
                                        isTrue = true;
                                    }
                                }

                            }//Close foreach
                            if (isTrue == true)
                            {
                                OracleCommand oracleCommand2 = new OracleCommand();
                                oracleCommand2.Connection = oracleConnection;
                                oracleCommand2.CommandText = "PRC_PARTIAL_RETURN_V1";
                                oracleCommand2.CommandType = CommandType.StoredProcedure;
                                oracleCommand2.Parameters.Add("pINVOICE_NO", OracleType.VarChar).Value = master.InvoiceNo;
                                oracleConnection.Open();
                                if (oracleCommand2.ExecuteNonQuery() > 0)
                                {
                                    oracleConnection.Close();
                                    isTrue = true;
                                }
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
        public bool SaveReturnSingleSP(InvoiceReturnFromRetailerModel master)
        {
            bool isTrue = false;
            using (OracleConnection oracleConnection = new OracleConnection(dbConnection.StringRead()))
            {
                oracleConnection.Open();
                try
                {
                   
                            RefInvoiceNo = master.InvoiceNo;
                            if (master.InvoiceReturnType == "FullReturn" && master != null && master.Mode == "Inv")
                            {
                               // string QryTemp = " Exec PRC_FULL_RETURN_RECEIVE ('" + master.InvoiceNo + "')";
                                OracleCommand oracleCommand = new OracleCommand();
                                oracleCommand.Connection = oracleConnection;
                                oracleCommand.CommandText = "PRC_FULL_RETURN_RECEIVE";
                                oracleCommand.CommandType = CommandType.StoredProcedure;
                                oracleCommand.Parameters.Add("pINVOICE_NO", OracleType.VarChar).Value = master.InvoiceNo;

                                if (oracleCommand.ExecuteNonQuery() > 0)
                                {
                                    oracleConnection.Close();
                                    isTrue = true;
                                }
                            }
                            if (master.InvoiceReturnType == "PartialReturn" && master != null && master.Mode == "Inv")
                            {
                               
                                    //connection.Open();
                                    OracleCommand command = oracleConnection.CreateCommand();
                                    //OracleTransaction transaction;
                                    // Start a local transaction
                                    OracleTransaction transaction = oracleConnection.BeginTransaction(IsolationLevel.ReadCommitted);
                                    // Assign transaction object for a pending local transaction
                                    command.Transaction = transaction;
                                    try
                                    {
                                        bool rows = false;
                                        foreach (InvoiceReturnFromRetailerDTL details in master.detailsList)
                                         {
                                             if (details.ReturnQty > 0)
                                             {
                                                 string FirstQry = "PRC_PARTIAL_RETURN_PRODUCT_V1";

                                                 int numberReturnQty = (int)details.ReturnQty;

                                                 command.CommandText = FirstQry;
                                                 command.CommandType = CommandType.StoredProcedure;
                                                 command.Parameters.Add("pINVOICE_NO", OracleType.VarChar).Value = master.InvoiceNo;
                                                 command.Parameters.Add("pPRODUCT_CODE", OracleType.VarChar).Value = details.ProductCode;
                                                 command.Parameters.Add("pRETURN_QTY", OracleType.Double).Value = numberReturnQty;


                                                 command.ExecuteNonQuery();

                                                 command.Parameters.Clear();
                                             }
                                         }//End Foreach loop
                                        string SecondQry = "PRC_PARTIAL_RETURN_V1";
                                        command.CommandText = SecondQry;

                                        command.Parameters.Add("pINVOICE_NO", OracleType.VarChar).Value = master.InvoiceNo;

                                        if (command.ExecuteNonQuery() > 0)
                                        {
                                            rows = true;
                                        }
                                        if (rows == true)
                                        {
                                            transaction.Commit();
                                            isTrue = true;
                                        }
                                        if (rows == false)
                                        {
                                            transaction.Rollback();
                                        }
                                    } // Second Try
                                    catch (Exception ex)
                                    {
                                        //throw ex;
                                        transaction.Rollback();

                                    }
                                    finally
                                    {
                                        oracleConnection.Close();
                                    }

                          
                                




                            }//End if PartialReturn
                     
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    oracleConnection.Close();
                }
            }
            return isTrue;
        }
        public List<InvoiceReturnFromRetailerModel> GetReturnList(string RefInoiceNo)
        {

            string QryRetuen = "Select  ' Total Return: '||RETURN_VALUE ||', Slab Adjustment:' ||RETURN_SLAB_AMOUNT  ||', Special Discount:'||SPECIAL_BONUS_DISC||', Net Return:'|| NET_RETURN_VAL Return_All from RET_RETURN_MST Where  INVOICE_NO='" + RefInoiceNo + "'";

           ReturnValue=dbHelper.GetValue(QryRetuen);



            string Qry = "Select RET_RECV_MST_SLNO ,RETURN_DATE,INVOICE_NO,RETAILER_CODE,RETAILER_NAME,RETURN_TYPE,RETURN_STATUS " +
               " from V_RETAILER_INVOICE_RETURN Where CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'  ";
           if (RefInoiceNo != "")
            {
                Qry = Qry + " AND INVOICE_NO='" + RefInoiceNo + "'";
            }

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<InvoiceReturnFromRetailerModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new InvoiceReturnFromRetailerModel
                    {
                        ReturnNo = row["RET_RECV_MST_SLNO"].ToString(),
                        ReturnDate = row["RETURN_DATE"].ToString(),
                        InvoiceReturnType = row["RETURN_TYPE"].ToString(),
                        InvoiceNo = row["INVOICE_NO"].ToString(),
                        RetailerCode = row["RETAILER_CODE"].ToString(),
                        RetailerName = row["RETAILER_NAME"].ToString(),
                        Status = row["RETURN_STATUS"].ToString() == "A" ? "Active" : "Inactive"

                    }).ToList();

            return item;
        }

        public IList<InvoiceReturnFromRetailerDTL> GetReturnListDTL(string RefInoiceNo)
        {
            string Qry = "Select distinct PRODUCT_CODE,PRODUCT_NAME,PACK_SIZE,TRADE_PRICE,ISSUED_QTY,RETURN_QTY,RECEIVED_QTY,BONUS_QTY,CUST_DISCOUNT_VAL,CUST_BONUS_DISCOUNT,ADJUSTMENT_VAL,RETURN_VALUE " +
                " from V_RETAILER_INVOICE_RETURN Where CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";
            if (RefInoiceNo != "")
            {
                Qry = Qry + " AND INVOICE_NO='" + RefInoiceNo + "'";
            }

            Qry = Qry + " Order by PRODUCT_CODE";
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<InvoiceReturnFromRetailerDTL> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new InvoiceReturnFromRetailerDTL
                    {
                        ProductCode = row["PRODUCT_CODE"].ToString(),
                        ProductName = row["PRODUCT_NAME"].ToString(),
                        PackSize = row["PACK_SIZE"].ToString(),
                        TP = Convert.ToDecimal(row["TRADE_PRICE"].ToString()),
                        Qty = Convert.ToDecimal(row["ISSUED_QTY"].ToString()),
                        IssueQty = Convert.ToDecimal(row["RECEIVED_QTY"].ToString()),
                        BonusQty = Convert.ToDecimal(row["BONUS_QTY"].ToString()),
                        ReturnQty = Convert.ToDecimal(row["RETURN_QTY"].ToString()),
                      //  RTLDisPercentage = Convert.ToDecimal(row["RTL_DISCOUNT"].ToString()),
                        DiscountValue = Convert.ToDecimal(row["CUST_DISCOUNT_VAL"].ToString()),
                        BonusDiscount = Convert.ToDecimal(row["CUST_BONUS_DISCOUNT"].ToString()),
                        AdjustmentValue = Convert.ToDecimal(row["ADJUSTMENT_VAL"].ToString()),
                        ReturnValue =  Convert.ToDecimal(row["RETURN_VALUE"].ToString())


                    }).ToList();

            return item;
        }

        public IList<InvoiceReturnFromRetailerIssueDTL> GetReturnListIssue(string RefInoiceNo)
        {

            string Qry = " Select PRODUCT_CODE,PRODUCT_NAME,PACK_SIZE,ISSUED_BATCH,TRADE_PRICE,RECEIVED_QTY,LOT_NO " +
                         " from V_RETAILER_INVOICE_RETURN Where CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "' AND INVOICE_NO='" + RefInoiceNo + "' and RECEIVED_QTY>0";

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<InvoiceReturnFromRetailerIssueDTL> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new InvoiceReturnFromRetailerIssueDTL
                    {
                        ProductCode = row["PRODUCT_CODE"].ToString(),
                        ProductName = row["PRODUCT_NAME"].ToString(),
                        PackSize = row["PACK_SIZE"].ToString(),
                        BatchNo = row["ISSUED_BATCH"].ToString(),
                        LotNo = row["LOT_NO"].ToString(),
                        TP = Convert.ToDecimal(row["TRADE_PRICE"].ToString()),
                        Qty = Convert.ToDecimal(row["RECEIVED_QTY"].ToString()),
                        Value = Convert.ToDecimal(row["TRADE_PRICE"].ToString()) * Convert.ToDecimal(row["RECEIVED_QTY"].ToString())


                    }).ToList();

            return item;
        }

        public IList<InvoiceReturnFromRetailerBonusDTL> GetReturnListBonus(string RefInoiceNo)
        {

            string Qry = "Select PRODUCT_CODE,PRODUCT_NAME,PACK_SIZE,BONUS_BATCH,TRADE_PRICE,BONUS_QTY,LOT_NO,BONUS_VALUE " +
                " from V_RETAILER_INVOICE_RETURN Where CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "' AND INVOICE_NO='" + RefInoiceNo + "' and BONUS_QTY>0";
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<InvoiceReturnFromRetailerBonusDTL> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new InvoiceReturnFromRetailerBonusDTL
                    {
                        ProductCode = row["PRODUCT_CODE"].ToString(),
                        ProductName = row["PRODUCT_NAME"].ToString(),
                        PackSize = row["PACK_SIZE"].ToString(),
                        BatchNo = row["BONUS_BATCH"].ToString(),
                        LotNo = row["LOT_NO"].ToString(),
                        TP = Convert.ToDecimal(row["TRADE_PRICE"].ToString()),
                        Qty = Convert.ToDecimal(row["BONUS_QTY"].ToString()),
                        Value = Convert.ToDecimal(row["BONUS_VALUE"].ToString())

                    }).ToList();

            return item;
        }

        public InvoiceReturnFromRetailerModel GetReturnObject(List<InvoiceReturnFromRetailerModel> list)
        {
            InvoiceReturnFromRetailerModel model = new InvoiceReturnFromRetailerModel();
            if (list != null)
            {
                foreach (InvoiceReturnFromRetailerModel nList in list)
                {
                    model.InvoiceNo = nList.InvoiceNo;
                    model.ReturnNo = nList.ReturnNo;
                    model.ReturnDate = nList.ReturnDate;
                    model.RetailerCode = nList.RetailerCode;
                    model.RetailerName = nList.RetailerName;
                    model.InvoiceReturnType = nList.InvoiceReturnType;
                    model.Status = nList.Status;              
                   
                }
            }

            return model;
        }

        public bool DeleteDetails(string ProductCode, string InvoiceNo)
        {
            //    FROM Invoice_MST M, Invoice_DTL D  WHERE     M.INV_MST_SLNO = D.INV_MST_SLNO
            bool IsTrue = false;
            string qry = "DELETE FROM Invoice_DTL WHERE PRODUCT_CODE = '" + ProductCode + "' And INV_MST_SLNO=(Select distinct D.INV_MST_SLNO FROM Invoice_MST M, Invoice_DTL D WHERE M.INV_MST_SLNO = D.INV_MST_SLNO And  M.Invoice_NO='" + InvoiceNo + "') ";
            if (dbHelper.CmdExecute(qry) > 0)
            {
                IsTrue = true;
            }
            else
            {
                IsTrue = false;
            }
            return IsTrue;
        }
    }
}