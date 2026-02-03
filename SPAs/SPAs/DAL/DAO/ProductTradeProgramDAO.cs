using SPAs.DAL.Common;
using SPAs.DAL.Gateway;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Data.OracleClient;
using System.Linq;
using System.Web;

namespace SPAs.DAL.DAO
{
    public class ProductTradeProgramDAO
    {
        DBConnection dbCon = new DBConnection();
        DBHelper dbHelper = new DBHelper();
        IDGenerated idGenerated = new IDGenerated();
        DateFormate dateFormate = new DateFormate();
        public bool Save(TradeProgramIndModel model)
        {
            model.TradeMstSl = idGenerated.getMAXSL("TRADE_INDV_MST_SLNO", "TRADE_INDV_MST");
            string queryMst = "INSERT INTO TRADE_INDV_MST(TRADE_INDV_MST_SLNO,TRADE_PROGRAM_STATUS,TRADE_EFFECT_FROM_DATE,TRADE_EFFECT_TO_DATE,PRODUCT_CODE,TRADE_TYPE,NO_OF_INVOICE)" +
                            "VALUES('" + model.TradeMstSl + "','" + model.Status + "',TO_DATE('" + model.FromDate + "','dd/MM/yyyy'),TO_DATE('" + model.ToDate + "','dd/MM/yyyy')," +
                            "'" + model.ProductCode + "','" + model.TradeType + "','" + model.NoOfInv + "')";


            if (model.TradeProgramDetails != null)
            {
                string queryDtl = "";
                if (CheckProduct(model) == false)
                {
                    dbHelper.CmdExecute(queryMst);
                    foreach (var detail in model.TradeProgramDetails)
                    {
                        detail.TradeDtlSl = idGenerated.getMAXSL("TRADE_INDV_DTL_SLNO", "TRADE_INDV_DTL");
                        queryDtl = "INSERT INTO TRADE_INDV_DTL(TRADE_INDV_DTL_SLNO,TRADE_INDV_MST_SLNO,TRADE_AMOUNT,TRADE_DISCOUNT) VALUES('" + detail.TradeDtlSl + "', " +
                                          "'" + model.TradeMstSl + "','" + detail.TradeAmount + "','" + detail.TradeDiscount + "')";

                        dbHelper.CmdExecute(queryDtl);
                    }
                    return true;
                }
            }
            return false;
        }

        public bool CheckProduct(TradeProgramIndModel model)
        {
            
            string query = "SELECT PRODUCT_CODE FROM TRADE_INDV_MST WHERE PRODUCT_CODE='" + model.ProductCode + "' AND TRADE_PROGRAM_STATUS='" + model.Status + "' " +
                          " AND (TRADE_EFFECT_FROM_DATE between '" + dateFormate.StringDateDdMonYYYY(model.FromDate) + "' and '" + dateFormate.StringDateDdMonYYYY(model.ToDate) + "' OR " +
                           "TRADE_EFFECT_TO_DATE between '" + dateFormate.StringDateDdMonYYYY(model.FromDate) + "' and '" + dateFormate.StringDateDdMonYYYY(model.ToDate) + "')";

            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(query, con);
            OracleDataReader reader = cmd.ExecuteReader();
            //model.TradeMstSl = 0;
            while (reader.Read())
            {
                return true;
            }
            con.Close();
            return false;
        }

        public TradeProgramIndModel GetProductById(string productCode,string status, string fromDate, string toDate)
        {


            string query = "SELECT TRADE_INDV_MST_SLNO,TRADE_PROGRAM_STATUS,TRADE_TYPE,NO_OF_INVOICE FROM TRADE_INDV_MST WHERE PRODUCT_CODE='" + productCode + "' AND TRADE_PROGRAM_STATUS='" + status + "' " +
                          " AND (TRADE_EFFECT_FROM_DATE between '" + dateFormate.StringDateDdMonYYYY(fromDate) + "' and '" + dateFormate.StringDateDdMonYYYY(toDate) + "' OR " +
                           "TRADE_EFFECT_TO_DATE between '" + dateFormate.StringDateDdMonYYYY(fromDate) + "' and '" + dateFormate.StringDateDdMonYYYY(toDate) + "')";

            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(query, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<TradeProgramIndModel> getId = new List<TradeProgramIndModel>();
            TradeProgramIndModel model = new TradeProgramIndModel();
            while (reader.Read())
            {
                model.TradeMstSl = reader.GetInt32(0);
                model.Status = reader["TRADE_PROGRAM_STATUS"].ToString();
                model.TradeType = reader["TRADE_TYPE"].ToString();
                model.NoOfInv = reader.GetInt32(3);
                model.TradeProgramDetails = new List<TradeProgramIndDtlModel>();
                var tradeProgramDetail = TPDetails(model.TradeMstSl);

                foreach (var details in tradeProgramDetail)
                {
                    TradeProgramIndDtlModel detailModel = new TradeProgramIndDtlModel();
                    detailModel.TradeDtlSl = details.TradeDtlSl;
                    detailModel.TradeMstSl = details.TradeMstSl;
                    detailModel.TradeAmount = details.TradeAmount;
                    detailModel.TradeDiscount = details.TradeDiscount;
                    model.TradeProgramDetails.Add(detailModel);
                }
            }
            con.Close();
            return model; 
        }

        public List<TradeProgramIndDtlModel> TPDetails(Int64 mstSl)
        {
            string query = "SELECT TRADE_INDV_DTL_SLNO,TRADE_INDV_MST_SLNO,TRADE_AMOUNT,TRADE_DISCOUNT FROM TRADE_INDV_DTL WHERE TRADE_INDV_MST_SLNO='" + mstSl + "'";
            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(query, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<TradeProgramIndDtlModel> getId = new List<TradeProgramIndDtlModel>();
            while (reader.Read())
            {
                TradeProgramIndDtlModel model = new TradeProgramIndDtlModel();
                model.TradeDtlSl = reader.GetInt32(0);
                model.TradeMstSl = reader.GetInt32(1);
                model.TradeAmount = reader.GetDecimal(2);
                model.TradeDiscount = reader.GetDecimal(3);
                getId.Add(model);
            }
            con.Close();
            return getId;
        }

        public bool Update(TradeProgramIndModel model)
        {
            string query = "UPDATE TRADE_INDV_MST SET TRADE_PROGRAM_STATUS='" + model.Status + "',NO_OF_INVOICE='" + model.NoOfInv + "' WHERE TRADE_INDV_MST_SLNO='" + model.TradeMstSl + "'";
            dbHelper.CmdExecute(query);
            if (model.TradeProgramDetails != null)
            {
                foreach (var detail in model.TradeProgramDetails)
                {
                    if(detail.TradeDtlSl!=0)
                    {
                        string queryDtl = "UPDATE TRADE_INDV_DTL SET TRADE_AMOUNT='" + detail.TradeAmount + "',TRADE_DISCOUNT='" + detail.TradeDiscount + "' WHERE TRADE_INDV_DTL_SLNO='" + detail.TradeDtlSl + "'";
                        dbHelper.CmdExecute(queryDtl);
                    }
                    else
                    {
                        detail.TradeDtlSl = idGenerated.getMAXSL("TRADE_INDV_DTL_SLNO", "TRADE_INDV_DTL");
                        string queryIns = "INSERT INTO TRADE_INDV_DTL(TRADE_INDV_DTL_SLNO,TRADE_INDV_MST_SLNO,TRADE_AMOUNT,TRADE_DISCOUNT) VALUES('" + detail.TradeDtlSl + "', " +
                                          "'" + model.TradeMstSl + "','" + detail.TradeAmount + "','" + detail.TradeDiscount + "')";
                        dbHelper.CmdExecute(queryIns);
                    }
                }
                return true;
            }
            return false;
        }

        public bool Delete(Int64 sl)
        {
            string query = "DELETE FROM TRADE_INDV_DTL WHERE TRADE_INDV_DTL_SLNO='" + sl + "'";
            dbHelper.CmdExecute(query);
            return true;
        }

        /*******************Product Categorywise operation***********************************/
        public List<ProductInfoModel> GetCategoryWiseProduct(string categoryId)
        {
            string query = "SELECT PRODUCT_CODE, PRODUCT_NAME, PACK_SIZE FROM PRODUCT_INFO WHERE PRODUCT_CATEGORY='" + categoryId + "'";
            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(query, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<ProductInfoModel> getId = new List<ProductInfoModel>();
            while (reader.Read())
            {
                ProductInfoModel model = new ProductInfoModel();
                model.PRODUCT_CODE = reader["PRODUCT_CODE"].ToString();
                model.PRODUCT_NAME = reader["PRODUCT_NAME"].ToString();
                model.PACK_SIZE = reader["PACK_SIZE"].ToString();
                getId.Add(model);
            }
            con.Close();
            return getId;
        }

        public bool SaveTP(TradeProgramCategoryModel model)
        {
            model.TradeMstSl = idGenerated.getMAXSL("TRADE_CAT_MST_SLNO", "TRADE_CAT_MST");
            string query = "INSERT INTO TRADE_CAT_MST(TRADE_CAT_MST_SLNO,TRADE_PROGRAM_STATUS,TRADE_EFFECT_FROM_DATE,TRADE_EFFECT_TO_DATE,CATEGORY_CODE,TRADE_TYPE,NO_OF_INVOICE)" +
                         "VALUES('" + model.TradeMstSl + "','" + model.Status + "',TO_DATE('" + model.FromDate + "','dd/MM/yyyy'),TO_DATE('" + model.ToDate + "','dd/MM/yyyy'),'" + model.CategoryCode + "','" + model.TradeType + "','" + model.NoOfInv + "')";

            if (model.TradeProgramProducts != null)
            {
                if (CheckCategory(model) == false)
                {
                    dbHelper.CmdExecute(query);
                    foreach (var product in model.TradeProgramProducts)
                    {
                        product.TradeProdSlNo = idGenerated.getMAXSL("TRADE_CAT_PROD_SLNO", "TRADE_CAT_PROD");
                        string queryProduct = "INSERT INTO TRADE_CAT_PROD(TRADE_CAT_PROD_SLNO,TRADE_CAT_MST_SLNO,PRODUCT_CODE) " +
                                            " VALUES('" + product.TradeProdSlNo + "','" + model.TradeMstSl + "','" + product.ProductCode + "')";
                        dbHelper.CmdExecute(queryProduct);
                    }

                    foreach (var detail in model.TradeProgramDiscounts)
                    {
                        detail.TradeDiscSlNo = idGenerated.getMAXSL("TRADE_CAT_DISC_SLNO", "TRADE_CAT_DISCOUNT");
                        string queryTPAmt = "INSERT INTO TRADE_CAT_DISCOUNT(TRADE_CAT_DISC_SLNO,TRADE_CAT_MST_SLNO,TRADE_AMOUNT,TRADE_DISCOUNT)" +
                                          "VALUES('" + detail.TradeDiscSlNo + "','" + model.TradeMstSl + "','" + detail.TradeAmount + "','" + detail.TradeDiscount + "')";
                        dbHelper.CmdExecute(queryTPAmt);
                    }
                    return true;
                }
            }

            return false;
        }

        public bool CheckCategory(TradeProgramCategoryModel model)
        {
            string query = "SELECT CATEGORY_CODE FROM TRADE_CAT_MST WHERE CATEGORY_CODE='" + model.CategoryCode + "' AND TRADE_PROGRAM_STATUS='" + model.Status + "' " +
                           " AND (TRADE_EFFECT_FROM_DATE between '" + dateFormate.StringDateDdMonYYYY(model.FromDate) + "' and '" + dateFormate.StringDateDdMonYYYY(model.ToDate) + "' OR " +
                            "TRADE_EFFECT_TO_DATE between '" + dateFormate.StringDateDdMonYYYY(model.FromDate) + "' and '" + dateFormate.StringDateDdMonYYYY(model.ToDate) + "')";

            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(query, con);
            OracleDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                return true;
            }
            con.Close();
            return false;
        }

        public TradeProgramCategoryModel GetCategoryById(string categoryCode,string status, string fromDate, string toDate)
        {
            //string query = "SELECT TRADE_CAT_MST_SLNO,TRADE_PROGRAM_STATUS,TRADE_TYPE FROM TRADE_CAT_MST WHERE PRODUCT_CODE='" + categoryCode + "' AND " +
            //             "TRADE_EFFECT_FROM_DATE >='" + dateFormate.StringDateDdMonYYYY(fromDate) + "'" +
            //             " AND TRADE_EFFECT_TO_DATE <='" + dateFormate.StringDateDdMonYYYY(toDate) + "'";

            string query = "SELECT TRADE_CAT_MST_SLNO,TRADE_PROGRAM_STATUS,TRADE_TYPE,NO_OF_INVOICE FROM TRADE_CAT_MST WHERE CATEGORY_CODE='" + categoryCode + "' AND TRADE_PROGRAM_STATUS='" + status + "' " +
                           " AND (TRADE_EFFECT_FROM_DATE between '" + dateFormate.StringDateDdMonYYYY(fromDate) + "' and '" + dateFormate.StringDateDdMonYYYY(toDate) + "' OR " +
                            "TRADE_EFFECT_TO_DATE between '" + dateFormate.StringDateDdMonYYYY(fromDate) + "' and '" + dateFormate.StringDateDdMonYYYY(toDate) + "')";


            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(query, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<TradeProgramCategoryModel> getId = new List<TradeProgramCategoryModel>();
            TradeProgramCategoryModel model = new TradeProgramCategoryModel();
            while (reader.Read())
            {
                model.TradeMstSl = reader.GetInt32(0);
                model.Status = reader["TRADE_PROGRAM_STATUS"].ToString();
                model.TradeType = reader["TRADE_TYPE"].ToString();
                model.NoOfInv = reader.GetInt32(3);
                model.TradeProgramProducts = new List<TradeProgramProduct>();
                var tradeCategory = TPCatDetails(model.TradeMstSl);

                model.TradeProgramDiscounts = new List<TradeProgramDiscount>();
                var categoryDisc = TPAmtDetails(model.TradeMstSl);

                foreach(var detailCategory in tradeCategory)
                {
                    TradeProgramProduct tpModel = new TradeProgramProduct();
                    tpModel.TradeMstSl = detailCategory.TradeMstSl;
                    tpModel.TradeProdSlNo = detailCategory.TradeProdSlNo;
                    tpModel.PRODUCT_CODE = detailCategory.PRODUCT_CODE;
                    tpModel.PRODUCT_NAME = detailCategory.PRODUCT_NAME;
                    tpModel.PACK_SIZE = detailCategory.PACK_SIZE;
                    model.TradeProgramProducts.Add(tpModel);
                }

                foreach(var detailAmount in categoryDisc)
                {
                    TradeProgramDiscount disModel = new TradeProgramDiscount();
                    disModel.TradeDiscSlNo = detailAmount.TradeDiscSlNo;
                    disModel.TradeMstSl = detailAmount.TradeMstSl;
                    disModel.TradeAmount = detailAmount.TradeAmount;
                    disModel.TradeDiscount = detailAmount.TradeDiscount;
                    model.TradeProgramDiscounts.Add(disModel);
                }
            }
            con.Close();
            return model;
        }


        public List<TradeProgramProduct> TPCatDetails(Int64 mstSl)
        {
            string query = "SELECT TP.TRADE_CAT_PROD_SLNO, TP.PRODUCT_CODE, P.PRODUCT_NAME, P.PACK_SIZE FROM TRADE_CAT_PROD TP, PRODUCT_INFO P WHERE TRADE_CAT_MST_SLNO ='" + mstSl + "' AND TP.PRODUCT_CODE=P.PRODUCT_CODE";
            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(query, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<TradeProgramProduct> getId = new List<TradeProgramProduct>();
            while (reader.Read())
            {
                TradeProgramProduct model = new TradeProgramProduct();
                model.TradeProdSlNo = reader.GetInt32(0);
                model.PRODUCT_CODE = reader["PRODUCT_CODE"].ToString();
                model.PRODUCT_NAME = reader["PRODUCT_NAME"].ToString();
                model.PACK_SIZE = reader["PACK_SIZE"].ToString();
                getId.Add(model);
            }
            con.Close();
            return getId;
        }

        public List<TradeProgramDiscount> TPAmtDetails(Int64 mstSl)
        {
            string query = "SELECT TRADE_CAT_DISC_SLNO,TRADE_CAT_MST_SLNO,TRADE_AMOUNT,TRADE_DISCOUNT FROM TRADE_CAT_DISCOUNT WHERE TRADE_CAT_MST_SLNO='" + mstSl + "'";
            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(query, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<TradeProgramDiscount> getId = new List<TradeProgramDiscount>();
            while (reader.Read())
            {
                TradeProgramDiscount model = new TradeProgramDiscount();
                model.TradeDiscSlNo = reader.GetInt32(0);
                model.TradeMstSl = reader.GetInt32(1);
                model.TradeAmount = reader.GetDecimal(2);
                model.TradeDiscount = reader.GetDecimal(3);
                getId.Add(model);
            }
            con.Close();
            return getId;
        }

        public bool Edit(TradeProgramCategoryModel model)
        {
            string query = "UPDATE TRADE_CAT_MST SET TRADE_PROGRAM_STATUS='" + model.Status + "',NO_OF_INVOICE='" + model.NoOfInv + "' WHERE TRADE_CAT_MST_SLNO='" + model.TradeMstSl + "'";
            dbHelper.CmdExecute(query);
            if (model.TradeProgramProducts != null)
            {
                foreach (var product in model.TradeProgramProducts)
                {
                    if (product.TradeProdSlNo == 0)
                    {
                        product.TradeProdSlNo = idGenerated.getMAXSL("TRADE_CAT_PROD_SLNO", "TRADE_CAT_PROD");
                        string queryProduct = "INSERT INTO TRADE_CAT_PROD(TRADE_CAT_PROD_SLNO,TRADE_CAT_MST_SLNO,PRODUCT_CODE) " +
                                            " VALUES('" + product.TradeProdSlNo + "','" + model.TradeMstSl + "','" + product.ProductCode + "')";
                        dbHelper.CmdExecute(queryProduct);
                    }
                }

            }
            if (model.TradeProgramDiscounts != null)
            {
                foreach (var tradeAmt in model.TradeProgramDiscounts)
                {
                    if(tradeAmt.TradeDiscSlNo!=0)
                    {
                        string queryAmt = "UPDATE TRADE_CAT_DISCOUNT SET TRADE_AMOUNT='" + tradeAmt.TradeAmount + "',TRADE_DISCOUNT='" + tradeAmt.TradeDiscount + "' WHERE TRADE_CAT_DISC_SLNO='" + tradeAmt.TradeDiscSlNo + "'";
                        dbHelper.CmdExecute(queryAmt);
                    }
                    else
                    {
                        tradeAmt.TradeDiscSlNo = idGenerated.getMAXSL("TRADE_CAT_DISC_SLNO", "TRADE_CAT_DISCOUNT");
                        string queryIns = "INSERT INTO TRADE_CAT_DISCOUNT(TRADE_CAT_DISC_SLNO,TRADE_CAT_MST_SLNO,TRADE_AMOUNT,TRADE_DISCOUNT) VALUES('" + tradeAmt.TradeDiscSlNo + "', " +
                                          "'" + model.TradeMstSl + "','" + tradeAmt.TradeAmount + "','" + tradeAmt.TradeDiscount + "')";
                        dbHelper.CmdExecute(queryIns);
                    }
                }
            }
            return true;
        }

        public bool DeleteCatProduct(Int64 slNo)
        {
            string query = "DELETE FROM TRADE_CAT_PROD WHERE TRADE_CAT_PROD_SLNO='" + slNo + "'";
            try
            {
                dbHelper.CmdExecute(query);
                return true;
            }
            catch (Exception ex)
            {
                return false;
                throw ex;
            }
        }

        public bool DeleteCatAmt(Int64 slNo)
        {
            string query = "DELETE FROM TRADE_CAT_DISCOUNT WHERE TRADE_CAT_DISC_SLNO='" + slNo + "'";
            try
            {
                dbHelper.CmdExecute(query);
                return true;
            }
            catch (Exception ex)
            {
                return false;
                throw ex;
            }
        }
    }
}


