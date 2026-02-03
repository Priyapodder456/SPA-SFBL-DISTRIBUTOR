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
    public class RequisitionReceivedFromFactoryDAO
    {
        IDGenerated idGenerated = new IDGenerated();
        DBHelper dbHelper = new DBHelper();
        DBConnection dbConnection = new DBConnection();

        public IList<RequisitionReceiveMaster> RequisitionReceivedMaster(RequisitionReceiveMaster model)
        {

            string Qry = "Select distinct RECEIVE_MST_SLNO,REQUISITION_NO,INVOICE_NO,RECEIVE_DATE,INVOICE_FACTORY,FACTORY_NAME,RECEIVE_STATUS" +
                " from V_DIS_CHALLAN_RECEIVED Where REQUISITION_NO='" + model.RequisitionNo + "' and CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "' ";

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<RequisitionReceiveMaster> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new RequisitionReceiveMaster
                    {
                        mstSLNO = row["RECEIVE_MST_SLNO"].ToString(),
                        RequisitionNo = row["REQUISITION_NO"].ToString(),
                        InvoiceNo = row["INVOICE_NO"].ToString(),
                        InvoiceDate = row["RECEIVE_DATE"].ToString(),
                        ReceivedCode = row["INVOICE_FACTORY"].ToString(),
                        ReceivedFrom = row["FACTORY_NAME"].ToString(),
                        Status = row["RECEIVE_STATUS"].ToString() == "C" ? "Complete" : "Incomplete"
                    }).ToList();

            return item;
        }
        public IList<RequisitionReceiveDetails> RequisitionReceivedDetail(RequisitionReceiveMaster model)
        {

            string Qry = "  Select distinct RECEIVE_ORDER_SLNO,REQUISITION_NO,PRODUCT_CODE,PRODUCT_NAME,PRODUCT_PRICE,PACK_SIZE,RECEIVE_QTY " +
                " from  V_DIS_CHALLAN_RECEIVED Where REQUISITION_NO='" + model.RequisitionNo + "' " +
                " and CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<RequisitionReceiveDetails> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new RequisitionReceiveDetails
                    {
                        dtlSLNO = row["RECEIVE_ORDER_SLNO"].ToString(),
                        ProductCode = row["PRODUCT_CODE"].ToString(),
                        ProductName = row["PRODUCT_NAME"].ToString(),
                        RequisitionNo = row["REQUISITION_NO"].ToString(),
                        TP = Convert.ToDecimal(row["PRODUCT_PRICE"].ToString()),
                        PackSize = row["PACK_SIZE"].ToString(),
                        OrderQty = Convert.ToDecimal(row["RECEIVE_QTY"].ToString()),
                        InvoiceQty = Convert.ToDecimal(row["RECEIVE_QTY"].ToString()),
                        ReceivedQty = Convert.ToDecimal(row["RECEIVE_QTY"].ToString()),
                        RemainedQty = Convert.ToDecimal(row["RECEIVE_QTY"].ToString()),
                        RevisedQty = Convert.ToDecimal(row["RECEIVE_QTY"].ToString())


                    }).ToList();

            return item;
        }




        public RequisitionReceiveList GetReceivedData(string RequisitionNo)
        {
            RequisitionReceiveList model = new RequisitionReceiveList();

            string Qry ="Select distinct RECEIVE_MST_SLNO,REQUISITION_NO,INVOICE_NO,RECEIVE_DATE,INVOICE_FACTORY,FACTORY_NAME,RECEIVE_STATUS," +
                " PRODUCT_CODE,PRODUCT_NAME,PRODUCT_PRICE,PACK_SIZE,RECEIVE_QTY " +
                " from V_DIS_CHALLAN_RECEIVED " +
                " Where REQUISITION_NO='" + RequisitionNo + "' and CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "' ";

            DataTable dt = dbHelper.GetDataTable(Qry);


            DataView viewMST = new DataView(dt);
            DataTable dtMST = viewMST.ToTable(true, "RECEIVE_MST_SLNO", "REQUISITION_NO", "INVOICE_NO", "RECEIVE_DATE", "INVOICE_FACTORY", "FACTORY_NAME", "RECEIVE_STATUS");


            model.MasterList = (from DataRow row in dtMST.Rows
                                select new RequisitionReceiveMaster
                                {
                                    mstSLNO = row["RECEIVE_MST_SLNO"].ToString(),
                                    RequisitionNo = row["REQUISITION_NO"].ToString(),
                                    InvoiceNo = row["INVOICE_NO"].ToString(),
                                    InvoiceDate = row["RECEIVE_DATE"].ToString(),
                                    ReceivedCode = row["INVOICE_FACTORY"].ToString(),
                                    ReceivedFrom = row["FACTORY_NAME"].ToString(),
                                    Status = row["RECEIVE_STATUS"].ToString() == "C" ? "Complete" : "Incomplete"
                                }).ToList();


         
            DataTable dtDTL = viewMST.ToTable(true, "RECEIVE_MST_SLNO", "REQUISITION_NO", "PRODUCT_CODE", "PRODUCT_NAME", "PRODUCT_PRICE", "PACK_SIZE", "RECEIVE_QTY");

            model.DetailList = (from DataRow row in dtDTL.Rows
                                select new RequisitionReceiveDetails
                                {
                                    dtlSLNO = row["RECEIVE_ORDER_SLNO"].ToString(),
                                    ProductCode = row["PRODUCT_CODE"].ToString(),
                                    ProductName = row["PRODUCT_NAME"].ToString(),
                                    RequisitionNo = row["REQUISITION_NO"].ToString(),
                                    TP = Convert.ToDecimal(row["PRODUCT_PRICE"].ToString()),
                                    PackSize = row["PACK_SIZE"].ToString(),
                                    OrderQty = Convert.ToDecimal(row["RECEIVE_QTY"].ToString()),
                                    InvoiceQty = Convert.ToDecimal(row["RECEIVE_QTY"].ToString()),
                                    ReceivedQty = Convert.ToDecimal(row["RECEIVE_QTY"].ToString()),
                                    RemainedQty = Convert.ToDecimal(row["RECEIVE_QTY"].ToString()),
                                    RevisedQty = Convert.ToDecimal(row["RECEIVE_QTY"].ToString())

                                }).ToList();

            return model;

        }


        public IList<RequisitionReceiveMaster> PendingRequisitionMaster(RequisitionReceiveMaster model)
        {
          
            string Qry = "";
            DataTable dt = new DataTable();
            if (model.ReceivedCode == "6")
            {
                 Qry = "Select distinct REQUISITION_NO,FACTORY_CODE,FACTORY_NAME,INVOICE_NO,INVOICE_DATE,INV_TYPE_CODE,DELIVERY_DATE" +
                " from VW_FACTORY_INVOICE_DIN Where REQUISITION_NO='" + model.RequisitionNo + "' and CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "' ";

                 using (OracleConnection objConn = new OracleConnection(dbConnection.StringRead()))
                 {
                     OracleCommand objCmd = new OracleCommand();
                     objCmd.Connection = objConn;
                     objCmd.CommandText = "FN_PENDING_REQUISITON_DTL_DIN";
                     objCmd.CommandType = CommandType.StoredProcedure;
                     objCmd.Parameters.Add("vCUSTOMER_CODE", OracleType.VarChar).Value = HttpContext.Current.Session["DistributorCode"].ToString();
                     objCmd.Parameters.Add("vREQUISITION_NO", OracleType.VarChar).Value = model.RequisitionNo;
                     objCmd.Parameters.Add("vINVOICE_NO", OracleType.VarChar).Value = model.InvoiceNo;
                     objCmd.Parameters.Add("return_value", OracleType.Cursor).Direction = ParameterDirection.ReturnValue;
                     objConn.Open();
                     objCmd.ExecuteNonQuery();
                     OracleDataReader rdr = objCmd.ExecuteReader();

                     if (rdr.HasRows)
                     {
                         dt.Load(rdr);
                     }
                 }
            }
            else
            {
                Qry = "Select distinct REQUISITION_NO,FACTORY_CODE,FACTORY_NAME,INVOICE_NO,INVOICE_DATE,INV_TYPE_CODE,DELIVERY_DATE" +
               " from VW_FACTORY_INVOICE_PBN Where REQUISITION_NO='" + model.RequisitionNo + "' and CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "' ";

                using (OracleConnection objConn = new OracleConnection(dbConnection.StringRead()))
                {
                    OracleCommand objCmd = new OracleCommand();
                    objCmd.Connection = objConn;
                    objCmd.CommandText = "FN_PENDING_REQUISITON_DTL_PBN";
                    objCmd.CommandType = CommandType.StoredProcedure;
                    objCmd.Parameters.Add("vCUSTOMER_CODE", OracleType.VarChar).Value = HttpContext.Current.Session["DistributorCode"].ToString();
                    objCmd.Parameters.Add("vREQUISITION_NO", OracleType.VarChar).Value = model.RequisitionNo;
                    objCmd.Parameters.Add("vINVOICE_NO", OracleType.VarChar).Value = model.InvoiceNo;
                    objCmd.Parameters.Add("return_value", OracleType.Cursor).Direction = ParameterDirection.ReturnValue;
                    objConn.Open();
                    objCmd.ExecuteNonQuery();
                    OracleDataReader rdr = objCmd.ExecuteReader();

                    if (rdr.HasRows)
                    {
                        dt.Load(rdr);
                    }
                }
            }



            //DataTable dt = dbHelper.GetDataTable(Qry);
            List<RequisitionReceiveMaster> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new RequisitionReceiveMaster
                    {
                        RequisitionNo = row["REQUISITION_NO"].ToString(),
                        InvoiceNo = row["INVOICE_NO"].ToString(),
                        InvoiceDate = row["INVOICE_DATE"].ToString(),
                        DeliveryDate = row["DELIVERY_DATE"].ToString(),
                        ReceivedCode = row["FACTORY_CODE"].ToString(),
                        ReceivedFrom = row["FACTORY_NAME"].ToString(),
                        Status = "Complete"


                    }).ToList();

            return item;
        }

        public IList<RequisitionReceiveMaster> ViewPopupPendingRequisition(RequisitionReceiveMaster model)
        {
               string Qry = "";
               DataTable dt = new DataTable();
            if (model.Destination == "6")
            {
                Qry = "Select distinct REQUISITION_NO,INVOICE_NO,FACTORY_CODE From VW_FACTORY_INVOICE_RECEIVE_DIN Where CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "' --and REQUISITION_NO NOT IN (Select REQUISITION_NO from REQUISITION_RECEIVE_MST Where RECEIVE_STATUS='C')";


                using (OracleConnection objConn = new OracleConnection(dbConnection.StringRead()))
                {
                    OracleCommand objCmd = new OracleCommand();
                    objCmd.Connection = objConn;
                    objCmd.CommandText = "FN_PENDING_REQUISITON_LIST_DIN";
                    objCmd.CommandType = CommandType.StoredProcedure;
                    objCmd.Parameters.Add("vCUSTOMER_CODE", OracleType.VarChar).Value = HttpContext.Current.Session["DistributorCode"].ToString();
                    objCmd.Parameters.Add("return_value", OracleType.Cursor).Direction = ParameterDirection.ReturnValue;
                    objConn.Open();
                    objCmd.ExecuteNonQuery();
                    OracleDataReader rdr = objCmd.ExecuteReader();
                  
                    if (rdr.HasRows)
                    {
                        dt.Load(rdr);
                    }
                }
            }
            else
            {
                Qry = "Select distinct REQUISITION_NO,INVOICE_NO,FACTORY_CODE From VW_FACTORY_INVOICE_RECEIVE_PBN Where CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "' --and REQUISITION_NO NOT IN (Select REQUISITION_NO from REQUISITION_RECEIVE_MST Where RECEIVE_STATUS='C')";
                using (OracleConnection objConn = new OracleConnection(dbConnection.StringRead()))
                {
                    OracleCommand objCmd = new OracleCommand();
                    objCmd.Connection = objConn;
                    objCmd.CommandText = "FN_PENDING_REQUISITON_LIST_PBN";
                    objCmd.CommandType = CommandType.StoredProcedure;
                    objCmd.Parameters.Add("vCUSTOMER_CODE", OracleType.VarChar).Value = HttpContext.Current.Session["DistributorCode"].ToString();
                    objCmd.Parameters.Add("return_value", OracleType.Cursor).Direction = ParameterDirection.ReturnValue;
                    objConn.Open();
                    objCmd.ExecuteNonQuery();
                    OracleDataReader rdr = objCmd.ExecuteReader();
               
                    if (rdr.HasRows)
                    {
                        dt.Load(rdr);
                    }
                }
          
            }

    
         //   DataTable dt = dbHelper.GetDataTable(Qry);
            List<RequisitionReceiveMaster> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new RequisitionReceiveMaster
                    {
                        RequisitionNo = row["REQUISITION_NO"].ToString(),
                        InvoiceNo = row["INVOICE_NO"].ToString(),
                        ReceivedCode = row["FACTORY_CODE"].ToString(),

                    
                        InvoiceDate = row["INVOICE_DATE"].ToString(),
                        DeliveryDate = row["DELIVERY_DATE"].ToString(),
                        ReceivedFrom = row["FACTORY_NAME"].ToString(),
                        Status = "Complete"
                    }).ToList();

            return item;

          
        }
        public IList<RequisitionReceiveDetails> GetDetailsList(string RequisitionDate)
        {
            string Qry = "Select PRODUCT_CODE,PRODUCT_NAME,TRADE_PRICE,DTL_Qty" +
                " from v_FACTORY_INVOICE Where INVOICE_DATE='" + RequisitionDate + "' and CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";


            DataTable dt = dbHelper.GetDataTable(Qry);
            List<RequisitionReceiveDetails> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new RequisitionReceiveDetails
                    {
                        ProductCode = row["PRODUCT_CODE"].ToString(),
                        ProductName = row["PRODUCT_NAME"].ToString(),
                        TP = Convert.ToDecimal(row["TRADE_PRICE"].ToString()),
                        PackSize = row["TRADE_PRICE"].ToString(),
                        InvoiceQty = Convert.ToDecimal(row["DTL_Qty"].ToString()),
                        RemainedQty = Convert.ToDecimal(row["DTL_Qty"].ToString()),
                        ReceivedQty = Convert.ToDecimal(row["DTL_Qty"].ToString())
                    }).ToList();

            return item;
        }



        public IList<RequisitionReceiveDetails> PendingRequisitionDetail(RequisitionReceiveMaster model)
        {

            DataTable dt = new DataTable();
            string Qry = "";
         
            if (model.ReceivedCode == "6")
            {
                 Qry = "Select distinct REQUISITION_NO,PRODUCT_CODE,PRODUCT_NAME,UNIT_TP,PACK_SIZE,oQty,iQTY,rQTY,lQty" +
                    " from VW_FACTORY_INVOICE_RECEIVE_DIN Where REQUISITION_NO='" + model.RequisitionNo + "' ";
                 using (OracleConnection objConn = new OracleConnection(dbConnection.StringRead()))
                 {
                     OracleCommand objCmd = new OracleCommand();
                     objCmd.Connection = objConn;
                     objCmd.CommandText = "FN_PENDING_REQUISITON_DTL_DIN";
                     objCmd.CommandType = CommandType.StoredProcedure;
                     objCmd.Parameters.Add("vCUSTOMER_CODE", OracleType.VarChar).Value = HttpContext.Current.Session["DistributorCode"].ToString();
                     objCmd.Parameters.Add("vREQUISITION_NO", OracleType.VarChar).Value = model.RequisitionNo;
                     objCmd.Parameters.Add("vINVOICE_NO", OracleType.VarChar).Value = model.InvoiceNo;
                     objCmd.Parameters.Add("return_value", OracleType.Cursor).Direction = ParameterDirection.ReturnValue;
                     objConn.Open();
                     objCmd.ExecuteNonQuery();
                     OracleDataReader rdr = objCmd.ExecuteReader();

                     if (rdr.HasRows)
                     {
                         dt.Load(rdr);
                     }
                 }
            }

            else 
            {
                Qry = "Select distinct REQUISITION_NO,PRODUCT_CODE,PRODUCT_NAME,UNIT_TP,PACK_SIZE,oQty,iQTY,rQTY,lQty" +
                   " from VW_FACTORY_INVOICE_RECEIVE_PBN Where REQUISITION_NO='" + model.RequisitionNo + "' ";

                using (OracleConnection objConn = new OracleConnection(dbConnection.StringRead()))
                {
                    OracleCommand objCmd = new OracleCommand();
                    objCmd.Connection = objConn;
                    objCmd.CommandText = "FN_PENDING_REQUISITON_DTL_PBN";
                    objCmd.CommandType = CommandType.StoredProcedure;
                    objCmd.Parameters.Add("vCUSTOMER_CODE", OracleType.VarChar).Value = HttpContext.Current.Session["DistributorCode"].ToString();
                    objCmd.Parameters.Add("vREQUISITION_NO", OracleType.VarChar).Value = model.RequisitionNo;
                    objCmd.Parameters.Add("vINVOICE_NO", OracleType.VarChar).Value = model.InvoiceNo;
                    objCmd.Parameters.Add("return_value", OracleType.Cursor).Direction = ParameterDirection.ReturnValue;
                    objConn.Open();
                    objCmd.ExecuteNonQuery();
                    OracleDataReader rdr = objCmd.ExecuteReader();

                    if (rdr.HasRows)
                    {
                        dt.Load(rdr);
                    }
                }

            }

            if (dt.Rows.Count > 0)
            {
                DataView viewMST = new DataView(dt);
                dt = viewMST.ToTable(true, "PRODUCT_CODE", "PRODUCT_NAME", "REQUISITION_NO", "UNIT_TP", "PACK_SIZE", "oQty", "iQTY", "rQTY", "lQty");

            }
          
            List<RequisitionReceiveDetails> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new RequisitionReceiveDetails
                    {
                        ProductCode = row["PRODUCT_CODE"].ToString(),
                        ProductName = row["PRODUCT_NAME"].ToString(),
                        RequisitionNo = row["REQUISITION_NO"].ToString(),
                        TP = Convert.ToDecimal(row["UNIT_TP"].ToString()),
                        PackSize = row["PACK_SIZE"].ToString(),
                        OrderQty = Convert.ToDecimal(row["oQty"].ToString()),
                        InvoiceQty = Convert.ToDecimal(row["iQTY"].ToString()),
                        ReceivedQty = Convert.ToDecimal(row["rQTY"].ToString()),
                        RemainedQty = Convert.ToDecimal(row["lQty"].ToString()),
                        RevisedQty = Convert.ToDecimal(row["lQTY"].ToString())


                    }).ToList();

            return item;
        }


        public RequisitionReceiveList GetWaitingData(string RequisitionNo)
        {
            RequisitionReceiveList model = new RequisitionReceiveList();

            string Qry = "Select distinct REQUISITION_NO,FACTORY_CODE,FACTORY_NAME,INVOICE_NO,INVOICE_DATE,INV_TYPE_CODE,DELIVERY_DATE," +
                " PRODUCT_CODE,PRODUCT_NAME,UNIT_TP,PACK_SIZE,oQty,iQTY,rQTY,lQty" +
              " from  V_FACTORY_INVOICE_RECEIVED  Where REQUISITION_NO='" + RequisitionNo + "' ";

            DataTable dt = dbHelper.GetDataTable(Qry);


            DataView viewMST = new DataView(dt);
            DataTable dtMST = viewMST.ToTable(true, "REQUISITION_NO", "FACTORY_CODE", "FACTORY_NAME", "INVOICE_NO", "INVOICE_DATE", "INV_TYPE_CODE", "DELIVERY_DATE");




            model.MasterList = (from DataRow row in dtMST.Rows
                                select new RequisitionReceiveMaster
                                {
                                    RequisitionNo = row["REQUISITION_NO"].ToString(),
                                    InvoiceNo = row["INVOICE_NO"].ToString(),
                                    InvoiceDate = row["INVOICE_DATE"].ToString(),
                                    DeliveryDate = row["DELIVERY_DATE"].ToString(),
                                    ReceivedCode = row["FACTORY_CODE"].ToString(),
                                    ReceivedFrom = row["FACTORY_NAME"].ToString(),
                                    Status = "Complete"
                                }).ToList();


            DataTable dtDTL = viewMST.ToTable(true, "REQUISITION_NO", "PRODUCT_CODE", "PRODUCT_NAME", "UNIT_TP", "PACK_SIZE", "oQty", "iQTY", "rQTY", "lQty");

            model.DetailList = (from DataRow row in dtDTL.Rows
                                select new RequisitionReceiveDetails
                                {
                                    ProductCode = row["PRODUCT_CODE"].ToString(),
                                    ProductName = row["PRODUCT_NAME"].ToString(),
                                    RequisitionNo = row["REQUISITION_NO"].ToString(),
                                    TP = Convert.ToDecimal(row["UNIT_TP"].ToString()),
                                    PackSize = row["PACK_SIZE"].ToString(),
                                    OrderQty = Convert.ToDecimal(row["oQty"].ToString()),
                                    InvoiceQty = Convert.ToDecimal(row["iQTY"].ToString()),
                                    ReceivedQty = Convert.ToDecimal(row["rQTY"].ToString()),
                                    RemainedQty = Convert.ToDecimal(row["lQty"].ToString()),
                                    RevisedQty = Convert.ToDecimal(row["lQTY"].ToString())

                                }).ToList();



            return model;

        }
        public bool Save(RequisitionReceivedModel master)
        {
            bool isTrue = false;
            string ReqNo = "";
            try
            {
                if ((master.RequisitionNo == null))
                {
                    if (master.masterList != null)
                    {
                        Int64 mstSL = idGenerated.getMAXSL("RECEIVE_MST_SLNO", "REQUISITION_RECEIVE_MST");
                        foreach (RequisitionReceiveMaster masterModel in master.masterList)
                        {
                            string QryType = "";
                            if (masterModel.ReceivedCode == "6")
                            {
                                 QryType = "Select  distinct INV_TYPE_CODE " +
                               " from VW_FACTORY_INVOICE_DIN Where REQUISITION_NO='" + masterModel.RequisitionNo + "'  ";

                            }
                            else
                            {
                                 QryType = "Select distinct  INV_TYPE_CODE " +
                              " from VW_FACTORY_INVOICE_PBN Where REQUISITION_NO='" + masterModel.RequisitionNo + "'  ";
                            }                          
                            string InvTypeCode = dbHelper.GetValue(QryType);
                            ReqNo = masterModel.RequisitionNo;                     
                            string dt = DateTime.Now.ToString("dd/MM/yyyy hh:mm tt");
                            string Active = masterModel.Status == "Complete" ? "C" : "I";
                            string Qry = " Insert Into REQUISITION_RECEIVE_MST(RECEIVE_MST_SLNO,REQUISITION_NO,CUSTOMER_CODE,LOT_NO,INVOICE_NO,INVOICE_FACTORY,RECEIVE_DATE,RECEIVE_STATUS,INV_TYPE_CODE) " +
                                " Values (" + mstSL + ",'" + masterModel.RequisitionNo + "','" + HttpContext.Current.Session["DistributorCode"].ToString() + "','" + mstSL + "','" + masterModel.InvoiceNo + "','" + masterModel.ReceivedCode + "',To_date('" + dt + "','DD/MM/RRRR HH:MI AM'),'" + Active + "','" + InvTypeCode + "')";


                            if (dbHelper.CmdExecute(Qry) > 0)
                            {
                                if (master.detailsList != null)
                                {
                                    foreach (RequisitionReceiveDetails detailsModel in master.detailsList)
                                    {
                                        if (detailsModel.RevisedQty>0)
                                        {
                                            Int64 dtlSL = idGenerated.getMAXSL("RECEIVE_ORDER_SLNO", "REQUISITION_RECEIVE_DTL");
                                            string QryStr = " Insert into REQUISITION_RECEIVE_DTL(RECEIVE_ORDER_SLNO,RECEIVE_MST_SLNO,PRODUCT_CODE,PRODUCT_PRICE,RECEIVE_QTY) " +
                                                " values (" + dtlSL + "," + mstSL + ",'" + detailsModel.ProductCode + "'," + detailsModel.TP + "," + detailsModel.RevisedQty + ")";

                                            if (dbHelper.CmdExecute(QryStr) > 0)
                                            {
                                                isTrue = true;
                                            }
                                        }
                                     
                                    }
                                }

                            }
                        }

                    }
                }
                else
                {
                    bool isTrueStock = false;
                    if (master.masterList != null)
                    {
                        if (isTrueStock == false)
                        {
                            foreach (RequisitionReceiveDetails detailsModel in master.detailsList)
                            {
                                if (isStockQtyExists(detailsModel))
                                {
                                    isTrueStock = true;
                                }
                            }
                        }
                        if (isTrueStock == true)
                        {
                            foreach (RequisitionReceiveMaster masterModel in master.masterList)
                            {
                                string mstSLNO = masterModel.mstSLNO;
                                string dt = DateTime.Now.ToString("dd/MM/yyyy hh:mm tt");
                                string Active = masterModel.Status == "Complete" ? "C" : "I";
                                string Qry = " Update REQUISITION_RECEIVE_MST Set RECEIVE_DATE=To_date('" + dt + "','DD/MM/RRRR HH:MI AM'), RECEIVE_STATUS='" + Active + "' " +
                                    " Where RECEIVE_MST_SLNO=" + masterModel.mstSLNO + " and REQUISITION_NO='" + masterModel.RequisitionNo + "'";

                                if (dbHelper.CmdExecute(Qry) > 0)
                                {
                                    if (master.detailsList != null)
                                    {
                                        foreach (RequisitionReceiveDetails detailsModel in master.detailsList)
                                        {
                                            string QryStr = " Update REQUISITION_RECEIVE_DTL Set RECEIVE_QTY=" + detailsModel.RevisedQty + "" +
                                                            " Where RECEIVE_ORDER_SLNO=" + detailsModel.dtlSLNO + " and RECEIVE_MST_SLNO=" + mstSLNO + " and PRODUCT_CODE='" + detailsModel.ProductCode + "' ";

                                            if (dbHelper.CmdExecute(QryStr) > 0)
                                            {
                                                isTrue = true;
                                            }
                                        }
                                    }

                                }
                            }

                        }
                    }
                }
            }

            catch (Exception ex)
            {

                string QM = "Delete from REQUISITION_RECEIVE_MST Where REQUISITION_NO='" + ReqNo + "'";
                string QD = "Delete from REQUISITION_RECEIVE_DTL Where RECEIVE_MST_SLNO=(Select RECEIVE_MST_SLNO  from REQUISITION_RECEIVE_MST Where REQUISITION_NO='" + ReqNo + "')";
                if (dbHelper.CmdExecute(QD) > 0)
                {
                    if (dbHelper.CmdExecute(QM) > 0)
                    {
                        isTrue = false;
                    }
                }
                throw ex;
            }

            return isTrue;
        }

        private bool isStockQtyExists(RequisitionReceiveDetails detailsModel)
        {
            bool isTrue = false;
            string QryStr = " Select LQTY from V_FACTORY_INVOICE_RECEIVED Where REQUISITION_NO='" + detailsModel.RequisitionNo + "' and PRODUCT_CODE='" + detailsModel.ProductCode + "'";
            DataTable dt = dbHelper.GetDataTable(QryStr);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    decimal lQty = Convert.ToDecimal(dt.Rows[i][0].ToString());
                    if (lQty < detailsModel.RevisedQty)
                    {
                        isTrue = true;
                    }
                }

            }
            return isTrue;
        }

        public bool Delete(RequisitionReceiveDetails master)
        {
            master.dtlSLNO = master.dtlSLNO == "" || master.dtlSLNO == null ? "0" : master.dtlSLNO;
            bool isTrue = false;

            string Qry = "Delete from REQUISITION_RECEIVE_DTL " +
                         "Where RECEIVE_ORDER_SLNO=" + master.dtlSLNO + "  and PRODUCT_CODE='" + master.ProductCode + "' and RECEIVE_QTY=" + master.RevisedQty + "";
            if (dbHelper.CmdExecute(Qry) > 0)
            {
                isTrue = true;
            }
            return isTrue;
        }



      
    }
}