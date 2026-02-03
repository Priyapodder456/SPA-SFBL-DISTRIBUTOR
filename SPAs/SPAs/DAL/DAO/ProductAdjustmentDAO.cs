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
    public class ProductAdjustmentDAO
    {
        IDGenerated idGenerated = new IDGenerated();
        DBHelper dbHelper = new DBHelper();
        DBConnection dbConnection = new DBConnection();
        DateFormate dateFormate = new DateFormate();
        public string ProductCodeStatus { get; set; }
        public string maxID { get; set; }
        //Batch No Retirve Information
        public List<BatchInfo> GetBatchNo(string productCode)
        {
            string query = "SELECT PRODUCT_BATCH_NO FROM BATCH_LOT_WISE_STOCK WHERE PRODUCT_CODE='" + productCode + "'";
            OracleConnection con = new OracleConnection(dbConnection.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(query, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<BatchInfo> batchId = new List<BatchInfo>();
            while (reader.Read())
            {
                BatchInfo batchInfo = new BatchInfo();
                batchInfo.BatchNo = reader["PRODUCT_BATCH_NO"].ToString();
                batchInfo.BatchName = reader["PRODUCT_BATCH_NO"].ToString();

                batchId.Add(batchInfo);
            }
            con.Close();
            return batchId;
        }

        //Lot No Retrieve Infromation
        public List<LotInfo> GetLotNo()
        {
            string query = "SELECT DISTINCT(LOT_NO) FROM BATCH_LOT_WISE_STOCK";
            OracleConnection con = new OracleConnection(dbConnection.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(query, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<LotInfo> lotId = new List<LotInfo>();
            while (reader.Read())
            {
                LotInfo lotInfo = new LotInfo();
                lotInfo.LotName = reader["LOT_NO"].ToString();
                lotInfo.LotNo = reader["LOT_NO"].ToString();

                lotId.Add(lotInfo);
            }
            con.Close();
            return lotId;
        }

        public bool Insert(ProductAjdustmentModel model)
        {
            bool isTrue = false;
            string queryMst = "";

            if (model.ADJUSTMENT_MST_SLNO == 0)
            {
                model.ADJUSTMENT_MST_SLNO = idGenerated.getMAXSL("ADJUSTMENT_MST_SLNO", "ADJUSTMENT_MST");
                queryMst = "INSERT INTO ADJUSTMENT_MST(ADJUSTMENT_MST_SLNO,CUSTOMER_CODE,ADJUSTMENT_DATE) VALUES('" + model.ADJUSTMENT_MST_SLNO + "','" + model.CUSTOMER_CODE + "', " +
                            "TO_DATE('" + model.ADJUSTMENT_DATE + "','dd/MM/yyyy'))";
            }
            else
            {
                queryMst = "UPDATE ADJUSTMENT_MST Set ADJUSTMENT_DATE=TO_DATE('" + model.ADJUSTMENT_DATE + "','dd/MM/yyyy') Where ADJUSTMENT_MST_SLNO=" + model.ADJUSTMENT_MST_SLNO + " and CUSTOMER_CODE='" + model.CUSTOMER_CODE + "'";

            }
            maxID = model.ADJUSTMENT_MST_SLNO.ToString();

            if (AvailableQtyForLoss(model.DetailAdjustment))  //Check Adjustment Qty For Loss Adjustment Type
            {
                if (model.DetailAdjustment != null)
                {
                    dbHelper.CmdExecute(queryMst);
                }
                foreach (var product in model.DetailAdjustment)
                {
                    isTrue = false;
                    if (IsExits(model.ADJUSTMENT_MST_SLNO, product.PRODUCT_CODE))
                    {
                        if (product.ADJUSTMENT_TYPE == "GAIN")
                        {
                            product.ADJUSTMENT_TYPE = "G";
                        }
                        else if (product.ADJUSTMENT_TYPE == "LOSS")
                        {
                            product.ADJUSTMENT_TYPE = "L";
                        }
                        else if (product.ADJUSTMENT_TYPE == "Replacement")
                        {
                            product.ADJUSTMENT_TYPE = "R";
                        }
                        string queryDtl = "UPDATE ADJUSTMENT_DTL SET ADJUSTMENT_QTY='" + product.ADJUSTMENT_QTY + "',ADJUSTMENT_TYPE='" + product.ADJUSTMENT_TYPE + "',ADJUSTMENT_CAUSE='" + product.ADJUSTMENT_CAUSE + "' " +
                                      "WHERE  PRODUCT_CODE='" + product.PRODUCT_CODE + "' and ADJUSTMENT_MST_SLNO=" + model.ADJUSTMENT_MST_SLNO + "";
                        dbHelper.CmdExecute(queryDtl);
                        isTrue = true;
                    }
                    else
                    {
                        if (product.ADJUSTMENT_TYPE == "GAIN")
                        {
                            product.ADJUSTMENT_TYPE = "G";
                        }
                        else if (product.ADJUSTMENT_TYPE == "LOSS")
                        {
                            product.ADJUSTMENT_TYPE = "L";
                        }
                        else if (product.ADJUSTMENT_TYPE == "Replacement")
                        {
                            product.ADJUSTMENT_TYPE = "R";
                        }

                        product.ADJUSTMENT_DTL_SLNO = idGenerated.getMAXSL("ADJUSTMENT_DTL_SLNO", "ADJUSTMENT_DTL");
                        string queryDtl = "INSERT INTO ADJUSTMENT_DTL(ADJUSTMENT_DTL_SLNO,ADJUSTMENT_MST_SLNO,PRODUCT_CODE,BATCH_NO,LOT_NO,ADJUSTMENT_TYPE,ADJUSTMENT_QTY,ADJUSTMENT_CAUSE) VALUES( " +
                                        "'" + product.ADJUSTMENT_DTL_SLNO + "','" + model.ADJUSTMENT_MST_SLNO + "','" + product.PRODUCT_CODE + "','" + product.BATCH_NO + "','" + product.LOT_NO + "', " +
                                        "'" + product.ADJUSTMENT_TYPE + "','" + product.ADJUSTMENT_QTY + "','" + product.ADJUSTMENT_CAUSE + "')";

                        dbHelper.CmdExecute(queryDtl);
                        isTrue = true;
                    }
                }
            }

            //}
            return isTrue;
        }
        public bool Update(ProductAjdustmentModel model)
        {
            bool isTrue = false;

            if (AvailableQtyForLoss(model.DetailAdjustment))  //Check Adjustment Qty For Loss Adjustment Type
            {
                foreach (var product in model.DetailAdjustment)
                {
                    isTrue = false;
                    if (IsExits(model.ADJUSTMENT_MST_SLNO, product.PRODUCT_CODE))
                    {
                        if (product.ADJUSTMENT_TYPE == "GAIN")
                        {
                            product.ADJUSTMENT_TYPE = "G";
                        }
                        else if (product.ADJUSTMENT_TYPE == "LOSS")
                        {
                            product.ADJUSTMENT_TYPE = "L";
                        }
                        else if (product.ADJUSTMENT_TYPE == "Replacement")
                        {
                            product.ADJUSTMENT_TYPE = "R";
                        }

                        string queryDtl = "UPDATE ADJUSTMENT_DTL SET ADJUSTMENT_QTY='" + product.ADJUSTMENT_QTY + "',ADJUSTMENT_TYPE='" + product.ADJUSTMENT_TYPE + "',ADJUSTMENT_CAUSE='" + product.ADJUSTMENT_CAUSE + "' " +
                                      "WHERE  PRODUCT_CODE='" + product.PRODUCT_CODE + "' and ADJUSTMENT_MST_SLNO=" + model.ADJUSTMENT_MST_SLNO + "";
                        dbHelper.CmdExecute(queryDtl);
                        isTrue = true;
                    }
                }
            }
            return isTrue;
        }
        private bool AvailableQtyForLoss(List<ProductAdjDtlModel> list)
        {
            bool isTrue = false;
            int chk = 0;
            foreach (var data in list)
            {
                if (data.ADJUSTMENT_TYPE == "LOSS")
                {
                    string query = "SELECT PASSED_QTY FROM BATCH_LOT_WISE_STOCK WHERE PRODUCT_CODE='" + data.PRODUCT_CODE + "' and PRODUCT_BATCH_NO='" + data.BATCH_NO + "' and LOT_NO=" + data.LOT_NO + "";
                    OracleConnection con = new OracleConnection(dbConnection.StringRead());
                    con.Open();
                    OracleCommand cmd = new OracleCommand(query, con);
                    OracleDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        if (reader.GetInt32(0) >= data.ADJUSTMENT_QTY)
                        {
                            isTrue = true;
                            chk = chk + 0;
                        }
                        else
                        {
                            isTrue = false;
                            chk = chk + 1;
                        }
                    }
                    con.Close();
                }
                else
                {
                    isTrue = true;
                    chk = chk + 0;
                }

                isTrue = chk == 0 ? true : false;
            }
            return isTrue;
        }

        public bool ChkQtyForLoss(ProductAjdustmentModel model)
        {
            bool isTrue = false;
            int chk = 0;
            foreach (var data in model.DetailAdjustment)
            {
                if (data.ADJUSTMENT_TYPE == "LOSS")
                {
                    string query = "SELECT PASSED_QTY FROM BATCH_LOT_WISE_STOCK WHERE PRODUCT_CODE='" + data.PRODUCT_CODE + "' and PRODUCT_BATCH_NO='" + data.BATCH_NO + "' and LOT_NO=" + data.LOT_NO + "";
                    OracleConnection con = new OracleConnection(dbConnection.StringRead());
                    con.Open();
                    OracleCommand cmd = new OracleCommand(query, con);
                    OracleDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        if (reader.GetInt32(0) <= data.ADJUSTMENT_QTY)
                        {
                            isTrue = true;
                            chk = chk + 0;
                            ProductCodeStatus = data.PRODUCT_CODE;
                        }
                        
                    }
                    con.Close();
                }
               

                isTrue = chk == 0 ? true : false;
            }
            return isTrue;
        }


        private bool IsExits(long MST_ID, string productcode)
        {
            string query = " SELECT PRODUCT_CODE FROM ADJUSTMENT_DTL LEFT OUTER JOIN ADJUSTMENT_MST ON  ADJUSTMENT_DTL.ADJUSTMENT_MST_SLNO=ADJUSTMENT_MST.ADJUSTMENT_MST_SLNO " +
                           " WHERE ADJUSTMENT_MST.ADJUSTMENT_MST_SLNO=" + MST_ID + " AND ADJUSTMENT_MST.CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "' AND ADJUSTMENT_DTL.PRODUCT_CODE='" + productcode + "'";

            OracleConnection con = new OracleConnection(dbConnection.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(query, con);
            OracleDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                con.Close();
                return true;
                //return false;
            }
            con.Close();

            return false;
        }
        public string Save(ProductAjdustmentModel model)
        {
            if (model.ADJUSTMENT_MST_SLNO == 0)
            {
                model.ADJUSTMENT_MST_SLNO = idGenerated.getMAXSL("ADJUSTMENT_MST_SLNO", "ADJUSTMENT_MST");
                string queryMst = "INSERT INTO ADJUSTMENT_MST(ADJUSTMENT_MST_SLNO,CUSTOMER_CODE,ADJUSTMENT_DATE) VALUES('" + model.ADJUSTMENT_MST_SLNO + "','" + model.CUSTOMER_CODE + "', " +
                                "TO_DATE('" + model.ADJUSTMENT_DATE + "','dd/MM/yyyy'))";

                if (model.DetailAdjustment != null)
                {
                    dbHelper.CmdExecute(queryMst);
                    foreach (var product in model.DetailAdjustment)
                    {
                        //Check Adjustment Qty For Loss Adjustment Type
                        if (CheckAdjQty(model.DetailAdjustment) != "0")
                        {
                            ProductCodeStatus = CheckAdjQty(model.DetailAdjustment);
                            return ProductCodeStatus;
                        }
                        else
                        {
                            if (product.ADJUSTMENT_TYPE == "GAIN")
                            {
                                product.ADJUSTMENT_TYPE = "G";
                            }
                            else if (product.ADJUSTMENT_TYPE == "LOSS")
                            {
                                product.ADJUSTMENT_TYPE = "L";
                            }
                            else if (product.ADJUSTMENT_TYPE == "Replacement")
                            {
                                product.ADJUSTMENT_TYPE = "R";
                            }

                            if (!CheckProduct(model, product.PRODUCT_CODE))
                            {
                                product.ADJUSTMENT_DTL_SLNO = idGenerated.getMAXSL("ADJUSTMENT_DTL_SLNO", "ADJUSTMENT_DTL");
                                string queryDtl = "INSERT INTO ADJUSTMENT_DTL(ADJUSTMENT_DTL_SLNO,ADJUSTMENT_MST_SLNO,PRODUCT_CODE,BATCH_NO,LOT_NO,ADJUSTMENT_TYPE,ADJUSTMENT_QTY,ADJUSTMENT_CAUSE) VALUES( " +
                                                "'" + product.ADJUSTMENT_DTL_SLNO + "','" + model.ADJUSTMENT_MST_SLNO + "','" + product.PRODUCT_CODE + "','" + product.BATCH_NO + "','" + product.LOT_NO + "', " +
                                                "'" + product.ADJUSTMENT_TYPE + "','" + product.ADJUSTMENT_QTY + "','" + product.ADJUSTMENT_CAUSE + "')";

                                dbHelper.CmdExecute(queryDtl);
                            }
                        }
                    }

                    return Convert.ToString(model.ADJUSTMENT_MST_SLNO);
                }
            }
            else
            {
                foreach (var product in model.DetailAdjustment)
                {
                    //Check Adjustment Qty For Loss Adjustment Type
                    if (CheckAdjQty(model.DetailAdjustment) != "0")
                    {
                        ProductCodeStatus = CheckAdjQty(model.DetailAdjustment);
                        return ProductCodeStatus;
                    }
                    else
                    {
                        if (product.ADJUSTMENT_TYPE == "GAIN")
                        {
                            product.ADJUSTMENT_TYPE = "G";
                        }
                        else if (product.ADJUSTMENT_TYPE == "LOSS")
                        {
                            product.ADJUSTMENT_TYPE = "L";
                        }
                        else if (product.ADJUSTMENT_TYPE == "Replacement")
                        {
                            product.ADJUSTMENT_TYPE = "R";
                        }

                        if (!CheckProduct(model, product.PRODUCT_CODE))
                        {
                            product.ADJUSTMENT_DTL_SLNO = idGenerated.getMAXSL("ADJUSTMENT_DTL_SLNO", "ADJUSTMENT_DTL");
                            string queryDtl = "INSERT INTO ADJUSTMENT_DTL(ADJUSTMENT_DTL_SLNO,ADJUSTMENT_MST_SLNO,PRODUCT_CODE,BATCH_NO,LOT_NO,ADJUSTMENT_TYPE,ADJUSTMENT_QTY,ADJUSTMENT_CAUSE) VALUES( " +
                                            "'" + product.ADJUSTMENT_DTL_SLNO + "','" + model.ADJUSTMENT_MST_SLNO + "','" + product.PRODUCT_CODE + "','" + product.BATCH_NO + "','" + product.LOT_NO + "', " +
                                            "'" + product.ADJUSTMENT_TYPE + "','" + product.ADJUSTMENT_QTY + "','" + product.ADJUSTMENT_CAUSE + "')";

                            dbHelper.CmdExecute(queryDtl);
                        }
                        else
                        {
                            string queryDtl = "UPDATE ADJUSTMENT_DTL SET ADJUSTMENT_QTY='" + product.ADJUSTMENT_QTY + "',ADJUSTMENT_CAUSE='" + product.ADJUSTMENT_CAUSE + "' " +
                                              "WHERE  PRODUCT_CODE='" + product.PRODUCT_CODE + "' and ADJUSTMENT_MST_SLNO=" + GetMaxMstSl(model) + "";
                            dbHelper.CmdExecute(queryDtl);
                        }
                    }
                }
                return Convert.ToString(model.ADJUSTMENT_MST_SLNO);
            }
            return "1";
        }

        private Int64 GetMaxMstSl(ProductAjdustmentModel model)
        {
            string query = "Select MAX(ADJUSTMENT_MST_SLNO) from ADJUSTMENT_MST Where ADJUSTMENT_DATE='" + dateFormate.StringDateDdMonYYYY(model.ADJUSTMENT_DATE) + "' AND CUSTOMER_CODE='" + model.CUSTOMER_CODE + "'";
            OracleConnection con = new OracleConnection(dbConnection.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(query, con);
            OracleDataReader reader = cmd.ExecuteReader();
            Int64 maxSlNo = 0;
            while (reader.Read())
            {
                maxSlNo = reader.GetInt32(0);
            }
            con.Close();
            return maxSlNo;
        }


        private bool CheckProduct(ProductAjdustmentModel model, string productcode)
        {
            string query = "SELECT PRODUCT_CODE FROM ADJUSTMENT_DTL LEFT OUTER JOIN ADJUSTMENT_MST ON  ADJUSTMENT_DTL.ADJUSTMENT_MST_SLNO=ADJUSTMENT_MST.ADJUSTMENT_MST_SLNO " +
                                          "WHERE ADJUSTMENT_MST.ADJUSTMENT_DATE='" + dateFormate.StringDateDdMonYYYY(model.ADJUSTMENT_DATE) + "' AND ADJUSTMENT_MST.CUSTOMER_CODE='" + model.CUSTOMER_CODE + "' AND ADJUSTMENT_DTL.PRODUCT_CODE='" + productcode + "'";

            OracleConnection con = new OracleConnection(dbConnection.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(query, con);
            OracleDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                con.Close();
                //  return true;
                return false;
            }
            con.Close();
            return false;

        }


        //Check Adjustment Qty 0 or Not
        private string CheckAdjQty(List<ProductAdjDtlModel> models)
        {
            string checkData = "0";
            string query = "";
            ProductAdjDtlModel model = new ProductAdjDtlModel();
            foreach (var data in models)
            {
                if (data.ADJUSTMENT_TYPE == "LOSS")
                {
                    query = "SELECT PASSED_QTY FROM BATCH_LOT_WISE_STOCK WHERE PRODUCT_CODE='" + data.PRODUCT_CODE + "' and PRODUCT_BATCH_NO='" + data.BATCH_NO + "' and LOT_NO=" + data.LOT_NO + "";
                    OracleConnection con = new OracleConnection(dbConnection.StringRead());
                    con.Open();
                    OracleCommand cmd = new OracleCommand(query, con);
                    OracleDataReader reader = cmd.ExecuteReader();
                    //List<ProductAdjDtlModel> getId = new List<ProductAdjDtlModel>();
                    while (reader.Read())
                    {
                        model.ADJUSTMENT_QTY = reader.GetInt32(0);
                        if (model.ADJUSTMENT_QTY == 0)
                        {
                            return data.PRODUCT_CODE;
                        }
                    }
                    con.Close();
                }

            }
            return checkData;
        }

        //Retrieve Maseter Data
        public ProductAjdustmentModel GetMstAdjustmentData(string date)
        {
            string query = "SELECT * FROM ADJUSTMENT_MST WHERE CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'AND TO_CHAR(ADJUSTMENT_DATE,'dd/MM/yyyy')='" + date + "'";
            OracleConnection con = new OracleConnection(dbConnection.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(query, con);
            OracleDataReader reader = cmd.ExecuteReader();
            ProductAjdustmentModel model = new ProductAjdustmentModel();
            while (reader.Read())
            {
                model.ADJUSTMENT_MST_SLNO = reader.GetInt32(0);
                model.CUSTOMER_CODE = reader["CUSTOMER_CODE"].ToString();
                model.ADJUSTMENT_DATE = reader["ADJUSTMENT_DATE"].ToString();
            }
            con.Close();
            return model;
        }

        //Retrive Detail Data
        public List<ProductAdjDtlModel> GetDetailAdjustmentData(string date,string Distributor)
        {
            string query = "SELECT  AD.ADJUSTMENT_DTL_SLNO, AM.ADJUSTMENT_MST_SLNO,AD.PRODUCT_CODE, PI.PRODUCT_NAME,PI.PACK_SIZE, AD.BATCH_NO,AD.LOT_NO,AD.ADJUSTMENT_TYPE,AD.ADJUSTMENT_QTY, " +
                         "AD.ADJUSTMENT_CAUSE FROM ADJUSTMENT_DTL AD,PRODUCT_INFO PI, ADJUSTMENT_MST AM WHERE AD.ADJUSTMENT_MST_SLNO=AM.ADJUSTMENT_MST_SLNO AND AD.PRODUCT_CODE=PI.PRODUCT_CODE " +
                         "AND AM.CUSTOMER_CODE='" + Distributor + "' AND TO_CHAR(AM.ADJUSTMENT_DATE,'dd/MM/yyyy')='" + date + "'";
            //Session["DistributorCode"].ToString()

            OracleConnection con = new OracleConnection(dbConnection.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(query, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<ProductAdjDtlModel> getId = new List<ProductAdjDtlModel>();
            while (reader.Read())
            {
                ProductAdjDtlModel model = new ProductAdjDtlModel();
                model.CUSTOMER_CODE = Distributor;

                model.ADJUSTMENT_DTL_SLNO = reader.GetInt32(0);
                model.ADJUSTMENT_MST_SLNO = reader.GetInt32(1);
                model.PRODUCT_CODE = reader["PRODUCT_CODE"].ToString();
                model.PRODUCT_NAME = reader["PRODUCT_NAME"].ToString();
                model.PACK_SIZE = reader["PACK_SIZE"].ToString();
                model.BATCH_NO = reader["BATCH_NO"].ToString();
                model.LOT_NO = reader.GetInt32(6);

                if (reader["ADJUSTMENT_TYPE"].ToString() == "G")
                {
                    model.ADJUSTMENT_TYPE = "GAIN";
                }
                else if (reader["ADJUSTMENT_TYPE"].ToString() == "L")
                {
                    model.ADJUSTMENT_TYPE = "LOSS";
                }
                else if (reader["ADJUSTMENT_TYPE"].ToString() == "R")
                {
                    model.ADJUSTMENT_TYPE = "Replacement";
                }

                //model.ADJUSTMENT_TYPE = reader["ADJUSTMENT_TYPE"].ToString();
                model.ADJUSTMENT_QTY = reader.GetInt32(8);
                model.ADJUSTMENT_CAUSE = reader["ADJUSTMENT_CAUSE"].ToString();

                getId.Add(model);
            }
            con.Close();
            return getId;
        }

        //Delete  Data
      
        //Populate Product Info From Batch Lot Wise Stock
        public List<ProductAdjDtlModel> GetProductInfo(string productName)
        {
           /* string query = "SELECT P.PRODUCT_CODE, P.PRODUCT_NAME, P.PACK_SIZE,P.PRODUCT_BATCH_NO,P.LOT_NO,N.PRODUCT_PRICE,NVL(P.PASSED_QTY,0) PASSED_QTY" +
                         " FROM "+
                         "(SELECT PB.PRODUCT_CODE, PI.PRODUCT_NAME, PI.PACK_SIZE,PB.PRODUCT_BATCH_NO,PB.LOT_NO,PB.PASSED_QTY,PB.CUSTOMER_CODE "+
                         " FROM BATCH_LOT_WISE_STOCK PB , PRODUCT_INFO PI "+
                         " WHERE PB.PRODUCT_CODE=PI.PRODUCT_CODE "+
                         " AND CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "') P," +
                         " ( "+
                         " SELECT A.PRODUCT_PRICE ,B.PRODUCT_BATCH_NO,C.LOT_NO,C.CUSTOMER_CODE,A.PRODUCT_CODE  "+
                         " FROM "+
                         "  REQUISITION_RECEIVE_DTL A,"+
                         "  REQUISITION_RECEIVE_ISSUE B,"+
                         "  REQUISITION_RECEIVE_MST C"+
                         "  WHERE A.RECEIVE_ORDER_SLNO=B.RECEIVE_ORDER_SLNO"+
                         "  AND A.RECEIVE_MST_SLNO=C.RECEIVE_MST_SLNO"+
                         " AND C.CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "') N" +
                         "  WHERE P.CUSTOMER_CODE=N.CUSTOMER_CODE"+                          
                         "  AND P.PRODUCT_CODE=N.PRODUCT_CODE"+
                         "  AND P.PRODUCT_BATCH_NO=N.PRODUCT_BATCH_NO"+
                         "   AND P.LOT_NO=N.LOT_NO " +
                       //"  AND P.LOT_NO=N.LOT_NO and P.PASSED_QTY>0 " +
                         "    ORDER BY P.PRODUCT_CODE ASC,"+
                         "   P.PRODUCT_BATCH_NO DESC,P.LOT_NO DESC"; */

            string query = "SELECT CUSTOMER_CODE, PRODUCT_CODE, PRODUCT_NAME, PACK_SIZE, PRODUCT_BATCH_NO, LOT_NO, PRODUCT_PRICE,PASSED_QTY from VW_PROD_ADJUST_LIST Where CUSTOMER_CODE='" + productName + "' ";

            OracleConnection con = new OracleConnection(dbConnection.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(query, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<ProductAdjDtlModel> getId = new List<ProductAdjDtlModel>();
            while (reader.Read())
            {
                ProductAdjDtlModel model = new ProductAdjDtlModel();
                model.PRODUCT_CODE = reader["PRODUCT_CODE"].ToString();
                model.PRODUCT_NAME = reader["PRODUCT_NAME"].ToString();
                model.PACK_SIZE = reader["PACK_SIZE"].ToString();
                model.BATCH_NO = reader["PRODUCT_BATCH_NO"].ToString();
                model.LOT_NO = Convert.ToInt64(reader["LOT_NO"].ToString());
                model.TP= Convert.ToDecimal(reader["PRODUCT_PRICE"].ToString());
                model.PASSED_QTY = Convert.ToInt64(reader["PASSED_QTY"].ToString());
                getId.Add(model);
            }
            con.Close();
            return getId;
        }


        public Int64 Delete(string ProductCode, string Date)
        {
            string query = "DELETE FROM ADJUSTMENT_DTL WHERE PRODUCT_CODE='" + ProductCode + "' and ADJUSTMENT_MST_SLNO='" + Date + "'";
            if (dbHelper.CmdExecute(query) > 0)
            {
                return 0;
            }
            else
            {
                return 1;
            }
        }

        public List<UserCreationVM> GetCustomer(string TypeCode)
        {
            TypeCode = "D";
            TypeCode = (TypeCode == null || TypeCode == "") ? HttpContext.Current.Session["TypeCode"].ToString() : TypeCode;

            string Qry = "Select CUSTOMER_CODE,CUSTOMER_NAME||' | '|| CUSTOMER_CODE CUSTOMER_NAME,CUSTOMER_ADDRESS, TYPE,TYPE_NAME  from VW_ALL_USER_INFO ";
            if (HttpContext.Current.Session["TypeCode"].ToString() == "D")
            {
                Qry = Qry + " Where TYPE='" + HttpContext.Current.Session["TypeCode"].ToString() + "' And CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";
            }
            else if (HttpContext.Current.Session["TypeCode"].ToString() != "D" && TypeCode != null)
            {
                Qry = Qry + "  Where TYPE='" + TypeCode + "' ";
            }
            Qry = Qry + " Order by TO_Number(CUSTOMER_CODE)";
            OracleConnection con = new OracleConnection(dbConnection.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(Qry, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<UserCreationVM> getId = new List<UserCreationVM>();
            while (reader.Read())
            {
                UserCreationVM modelData = new UserCreationVM();
                modelData.CustomerCode = reader["CUSTOMER_CODE"].ToString();
                modelData.CustomerName = reader["CUSTOMER_NAME"].ToString();
                modelData.Address = reader["CUSTOMER_ADDRESS"].ToString();
                getId.Add(modelData);
            }
            con.Close();
            return getId;
        }
    }
   
    public class BatchInfo
    {
        public string BatchNo { get; set; }
        public string BatchName { get; set; }
    }

    public class LotInfo
    {
        public string LotNo { get; set; }
        public string LotName { get; set; }
    }
}