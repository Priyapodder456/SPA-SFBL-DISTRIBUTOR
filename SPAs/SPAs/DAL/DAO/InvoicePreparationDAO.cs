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
    public class InvoicePreparationDAO
    {
        IDGenerated idGenerated = new IDGenerated();
        DBHelper dbHelper = new DBHelper();
        DBConnection dbConnection=new DBConnection();
        DateFormate dateFormate = new DateFormate();
        public string StockHistory { get; set; }
        public int StockHistory2 { get; set; }
        public List<InvoicePreparationDetails> GetDetailsList(string DeliveryDate,string EmpCode)
        {
            string Qry = " Select ORDER_MST_SLNO,ORDER_NO,f_ORDER_DATE,EMPLOYEE_CODE,RETAILER_CODE,RETAILER_NAME,MARKET_CODE,MARKET_NAME,sum(ORDER_QTY) ORDER_QTY,INVOICE_STATUS,f_DELIVERY_DATE,CUSTOMER_CODE" +
            " from V_RETAILER_ORDER " +        
            " Where ltrim(rtrim(INVOICE_STATUS))='I' and f_DELIVERY_DATE='" + DeliveryDate + "' and CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "' ";

            if (EmpCode!= "All")
            {
                Qry = Qry + " and EMPLOYEE_CODE='" + EmpCode + "'";

            }


            Qry = Qry + " Group by ORDER_MST_SLNO,ORDER_NO,f_ORDER_DATE,EMPLOYEE_CODE,RETAILER_CODE,RETAILER_NAME,MARKET_CODE,MARKET_NAME,INVOICE_STATUS,f_DELIVERY_DATE,CUSTOMER_CODE Order By ORDER_MST_SLNO";
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<InvoicePreparationDetails> item;

            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new InvoicePreparationDetails
                    {
                        SLNO = Convert.ToInt64(row["ORDER_MST_SLNO"]),
                        OrderNo = Convert.ToInt64(row["ORDER_NO"]),
                        OrderDate = row["f_ORDER_DATE"].ToString(),
                        RetailerCode = row["RETAILER_CODE"].ToString(),
                        RetailerName = row["RETAILER_NAME"].ToString(),
                        MarketCode = row["MARKET_CODE"].ToString(),
                        MarketName = row["MARKET_NAME"].ToString(),
                       TotalProuctQty =Convert.ToDecimal(row["ORDER_QTY"].ToString())                         

                    }).ToList();

            return item;
        }

      
        public IList<InvoicePreparationSubDetails> GetSubDetailsList(string mstSLNO)
        {
            string Qry = "Select PRODUCT_CODE,PRODUCT_NAME, PACK_SIZE,nvl(ORDER_QTY,0) ORDER_QTY,nvl(REVISED_ORDER_QTY,0) REVISED_ORDER_QTY from V_RETAILER_ORDER Where ORDER_MST_SLNO='" + mstSLNO + "' Order by PRODUCT_CODE";
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<InvoicePreparationSubDetails> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new InvoicePreparationSubDetails
                    {
                        ProductCode = row["PRODUCT_CODE"].ToString(),
                        ProductName = row["PRODUCT_NAME"].ToString(),
                        PackSize = row["PACK_SIZE"].ToString(),
                        OrderQty =Convert.ToDecimal(row["ORDER_QTY"].ToString()),
                        RevisedQty =Convert.ToDecimal(row["REVISED_ORDER_QTY"].ToString()) 

                    }).ToList();

            return item;
        }
        public string GetValue(string Qry)
        {
            string Value = "";
            OracleConnection odbcConnection = new OracleConnection(dbConnection.StringRead());
            odbcConnection.Open();
            OracleCommand odbcCommand = new OracleCommand(Qry, odbcConnection);
            OracleDataReader rdr = odbcCommand.ExecuteReader();
            if (rdr.Read())
            {
                Value = rdr[0].ToString();
            }
            rdr.Close();
            odbcConnection.Close();
            return Value;
        }
        public Tuple<bool, string> Save(InvoicePreparationModel master)
        {
            bool isTrue = false;
            string ReturnVal = "";
            OracleConnection oracleConnection = new OracleConnection(dbConnection.StringRead());

            try
            {
                if (master.masterDetailsList != null)
                {
                    foreach (InvoicePreparationDetails detailsModel in master.masterDetailsList)
                    {
                        master.DeliveryDate = dateFormate.StringDateDdMonYYYY(master.DeliveryDate);

                        OracleCommand oracleCommand = new OracleCommand();
                        oracleCommand.Connection = oracleConnection;
                        oracleCommand.CommandText = "PRC_SINGLE_ORDER_POST_V12";
                        oracleCommand.CommandType = CommandType.StoredProcedure;
                        oracleCommand.Parameters.Add("ORDER_MST_SLNO", OracleType.Number).Value = detailsModel.SLNO;
                        oracleCommand.Parameters.Add("DELIVERY_DT", OracleType.DateTime).Value = master.DeliveryDate;
                        oracleCommand.Parameters.Add("FLAG", OracleType.Number).Direction = ParameterDirection.Output;

                        oracleConnection.Open();
                        oracleCommand.ExecuteNonQuery();


                        isTrue = true;
                        ReturnVal = oracleCommand.Parameters["FLAG"].Value.ToString().Trim();
                        StockHistory = ReturnVal;
                       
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
            return Tuple.Create(isTrue, ReturnVal);
        }

       

        //public bool Save(InvoicePreparationModel master)
        //{
        //    bool isTrue = false;
        //    OracleConnection oracleConnection = new OracleConnection(dbConnection.StringRead());

        //    try
        //    {
        //        if (master.masterDetailsList != null)
        //        {
        //            foreach (InvoicePreparationDetails detailsModel in master.masterDetailsList)
        //            {
        //                master.DeliveryDate = dateFormate.StringDateDdMonYYYY(master.DeliveryDate);

        //                OracleCommand oracleCommand = new OracleCommand();
        //                oracleCommand.Connection = oracleConnection;
        //                oracleCommand.CommandText = "PRC_SINGLE_ORDER_POST_V1";
        //                oracleCommand.CommandType = CommandType.StoredProcedure;
        //                oracleCommand.Parameters.Add("ORDER_MST_SLNO", OracleType.Number).Value = detailsModel.SLNO;
        //                oracleCommand.Parameters.Add("DELIVERY_DT", OracleType.DateTime).Value = master.DeliveryDate;
        //                oracleCommand.Parameters.Add("FLAG", OracleType.VarChar,100).Direction = ParameterDirection.Output;

        //                oracleConnection.Open();
        //                if (oracleCommand.ExecuteNonQuery() > 0)
        //                {
        //                    isTrue = true;
        //                    string rows = oracleCommand.Parameters["FLAG"].Value.ToString().Trim();
        //                    StockHistory = rows;
        //                    //if (rows == "1")
        //                    //{
        //                    //    isTrue = true;
                               
        //                    //}

        //                    //if (rows == "0")
        //                    //{
        //                    //    StockHistory = "Stock not available, please stock check for Qty revise";
        //                    //}
                          
                           

        //                        //if (rows != null && rows != "")
        //                        //{
        //                        //    isTrue = false;//no success  
        //                        //    StockHistory = rows;
        //                        //}
        //                        //else
        //                        //{
        //                        //    isTrue = true;//success
        //                        //}
        //                    }
        //                }

        //            }
                


        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //    finally
        //    {
        //        oracleConnection.Close();
        //    }
        //    return isTrue;
        //}
        public bool OrderCancel(string OrderNo)
        {
            bool isTrue = false;
            
            try
            {
                string Qry = "Update ORDER_MST Set INVOICE_STATUS='N' Where ORDER_MST_SLNO=" + OrderNo + "";
               
                if (dbHelper.CmdExecute(Qry) > 0)
                {
                    isTrue = true;
                }
             }
        catch (Exception ex)
        {
            throw ex;
        }
       
            return isTrue;
        }



      


        public IList<StockReviseDetails> GetStockListData(string OrderSL, string OrderDate)
        {



            string Qry = "Select ORDER_NO,PRODUCT_CODE,PRODUCT_NAME, PACK_SIZE,STOCK,TOTAL_QTY,ORDER_QTY,BONUS_QTY,REVISED_ORDER_QTY  from VW_REVISE_PROD_CHECK_V1 Where ORDER_NO=" + OrderSL + "";
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<StockReviseDetails> item;

            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new StockReviseDetails
                    {
                        OrderSL = row["ORDER_NO"].ToString(),
                        ProductCode = row["PRODUCT_CODE"].ToString(),
                        ProductName = row["PRODUCT_NAME"].ToString(),
                        PackSize = row["PACK_SIZE"].ToString(),
                        StockQty = Convert.ToDecimal(row["STOCK"].ToString()),
                        OrderQty = Convert.ToDecimal(row["ORDER_QTY"].ToString()),
                        BonusQty = Convert.ToDecimal(row["BONUS_QTY"].ToString()),
                        TotalQty = Convert.ToDecimal(row["TOTAL_QTY"].ToString()),
                        Shortage = Convert.ToDecimal(row["STOCK"].ToString())-Convert.ToDecimal(row["TOTAL_QTY"].ToString()),
                        RevisedQty = Convert.ToInt32(row["REVISED_ORDER_QTY"].ToString())

                    }).ToList();

            return item;
        }
        public IList<StockReviseDetails> GetStockListDataAfterCheck(string OrderSL, string OrderDate)
        {
           DataTable dt= new DataTable();
           OrderDate = dateFormate.StringDateDdMonYYYY(OrderDate);
           string QryTable = "Select * from table(FN_TBL_ORDER_STOCK_REVISE_V1(" + OrderSL + ",'" + OrderDate + "'))";

          List<StockReviseDetails> item;  
           
            try
            {
                dt = dbHelper.GetDataTable(QryTable);
                //using lamdaexpression
                item = (from DataRow row in dt.Rows
                        select new StockReviseDetails
                        {
                            OrderSL = row["ORDER_NO"].ToString(),
                            ProductCode = row["PRODUCT_CODE"].ToString(),
                            ProductName = row["PRODUCT_NAME"].ToString(),
                            PackSize = row["PACK_SIZE"].ToString(),
                            StockQty = Convert.ToDecimal(row["STOCK"].ToString()),
                            OrderQty = Convert.ToDecimal(row["ORDER_QTY"].ToString()),
                            BonusQty = Convert.ToDecimal(row["BONUS_QTY"].ToString()),
                            TotalQty = Convert.ToDecimal(row["TOTAL_QTY"].ToString()),
                            Shortage = Convert.ToDecimal(row["STOCK"].ToString()) - Convert.ToDecimal(row["TOTAL_QTY"].ToString()),
                            RevisedQty = Convert.ToInt32(row["REVISED_ORDER_QTY"].ToString())

                        }).ToList();



            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                //oracleConnection.Dispose();
                //oracleConnection.Close();
                //OracleConnection.ClearPool(oracleConnection);
               
            }

            return item;
        }

        public bool SpForStockData(string OrderSL, string OrderDate)
        { 
            
            bool isTrue = false;
            OracleConnection oracleConnection = new OracleConnection(dbConnection.StringRead());

            try
            {
                OrderDate = dateFormate.StringDateDdMonYYYY(OrderDate);
                OracleCommand oracleCommand = new OracleCommand();
                oracleCommand.Connection = oracleConnection;
                oracleCommand.CommandText = "PRC_PROD_CHECK_FOR_REVISE_V1";
                oracleCommand.CommandType = CommandType.StoredProcedure;
                oracleCommand.Parameters.Add("ORDER_MST_SLNO", OracleType.VarChar).Value =OrderSL;
                oracleCommand.Parameters.Add("DELIVERY_DT", OracleType.DateTime).Value = OrderDate;
                oracleConnection.Open();

                if (oracleCommand.ExecuteNonQuery() > 0)
                {
                    isTrue = true;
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


        public bool StockRevised(InvoicePreparationModel stockMaster)
        {
            bool isTrue = false;
         
            try
            {
                if (stockMaster.stockDetailsList != null)
                {
                    foreach (StockReviseDetails detailsModel in stockMaster.stockDetailsList)
                    {
                        string Qry = " Update ORDER_DTL Set REVISED_ORDER_QTY=" + detailsModel.RevisedQty + " Where ORDER_MST_SLNO=" + detailsModel.OrderSL + " and PRODUCT_CODE='" + detailsModel.ProductCode + "'";
                        
                        if (dbHelper.CmdExecute(Qry) > 0)
                        {
                            isTrue = true;
                        }
                        else
                        {
                            isTrue = false;
                        }
                    }
                }
            }
        catch (Exception ex)
        {
            throw ex;
        }
       
            return isTrue;
        }


        public bool AllPosting(InvoicePreparationModel master)
        {
            bool isTrue = false;
            OracleConnection oracleConnection = new OracleConnection(dbConnection.StringRead());
            try
            {
                string strProcedureName = "";

                //if (HttpContext.Current.Session["DistributorCode"].ToString() == "25")
                //{
                    strProcedureName = "PRC_ALL_ORDER_POST_V1";
                //}
                //else
                //{
                //    strProcedureName = "PRC_ORDER_POST_ALL";
                //}

                master.DeliveryDate = dateFormate.StringDateDdMonYYYY(master.DeliveryDate);
                OracleCommand oracleCommand = new OracleCommand();
                oracleCommand.Connection = oracleConnection;
                oracleCommand.CommandText = strProcedureName;
                oracleCommand.CommandType = CommandType.StoredProcedure;
                oracleCommand.Parameters.Add("vCUSTOMER_CODE", OracleType.VarChar).Value = HttpContext.Current.Session["DistributorCode"].ToString();
                oracleCommand.Parameters.Add("vEMP_CODE", OracleType.VarChar).Value = master.SalesRepresentative;
                oracleCommand.Parameters.Add("vDELIVERY_DATE", OracleType.DateTime).Value = master.DeliveryDate;
                oracleConnection.Open();
                if (oracleCommand.ExecuteNonQuery() > 0)
                {

                    string QryStockCheck = "Select * from GTT_INVOICE_STK_CHK_FLAG_V1 Where UPPER(STATUS)=UPPER('N') And EMPLOYEE_CODE='" + master.SalesRepresentative + "' ";
                    OracleCommand odbcCommand = new OracleCommand(QryStockCheck, oracleConnection);
                    OracleDataReader rdr = odbcCommand.ExecuteReader();
                    if (rdr.Read())
                    {
                        var Value = rdr[0].ToString();
                        if (Value != null && Value != "")
                        {
                            isTrue = false;//no success  
                            StockHistory = "stock not available, please stock check for Qty revise";
                        }
                        else
                        {
                            isTrue = true;//success
                        }
                    }

                    //DataTable dt = dbHelper.GetDataTable(" Select * from GTT_INVOICE_STK_CHK_FLAG_V1 Where UPPER(STATUS)=UPPER('N') And EMPLOYEE_CODE='" + master.SalesRepresentative + "' ");
                    //if (dt.Rows.Count > 0)
                    //{
                    //    isTrue = false;//no success  
                    //    StockHistory = "stock not available, please stock check for Qty revise";
                    //}
                    //else
                    //{
                    //    isTrue = true;//success
                    //}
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


        public List<OrderCmbListModel> GetEmployeeList()
        {
            string Qry = @"SELECT distinct EMPLOYEE_CODE,EMPLOYEE_NAME||' | '||EMPLOYEE_CODE EMPLOYEE_NAME 
            FROM VW_EMP_RETAILER_RELATION Where  CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'  ";

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<OrderCmbListModel> item;
            item = (from DataRow row in dt.Rows
                    select new OrderCmbListModel
                    {
                        EmployeeCode = row["EMPLOYEE_CODE"].ToString(),
                        EmployeeName = row["EMPLOYEE_NAME"].ToString()
                    }).ToList();

            return item;
        }
       
    }
}