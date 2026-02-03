using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using SPAs.Models;
using SPAs.DAL.Gateway;
using System.Data.OracleClient;
using System.Text.RegularExpressions;
using System.Globalization;

namespace SPAs.DAL.DAO
{
    public class CollectionFromDistributorDAO
    {
        DBConnection dbCon = new DBConnection();
        DBHelper dbHelper = new DBHelper();
        IDGenerated idGenerated = new IDGenerated();

        public string maxBatchNo { get; set; }
        public Int64 Save(CollDistributorModel model)
        {
            model.COLL_DIST_MST_SLNO = idGenerated.getMAXSL("COLL_DIST_MST_SLNO", "COLLECTION_DIST_MST");
            model.BATCH_POSTING_STATUS = "N";
            string queryMst = "INSERT INTO COLLECTION_DIST_MST(COLL_DIST_MST_SLNO,BATCH_NO,BATCH_DATE,BATCH_STATUS,BATCH_POSTING_STATUS) VALUES('" + model.COLL_DIST_MST_SLNO + "', " +
                "'" + model.BATCH_NO + "',(TO_DATE('" + model.BATCH_DATE + "','dd/MM/yyyy')),'" + model.BATCH_STATUS + "','" + model.BATCH_POSTING_STATUS + "')";

            if (model.GetDetailDisData != null)
            {
                dbHelper.CmdExecute(queryMst);
                foreach (var modelDtl in model.GetDetailDisData)
                {
                    if ((modelDtl.CUSTOMER_CODE != "Press (F9)" || modelDtl.CUSTOMER_CODE != null) && modelDtl.BRANCH_CODE != "Press (F9)" && modelDtl.INVOICE_NO != null && modelDtl.VOUCHER_NO != null)
                    {
                        
                        string[] formattedDate = Regex.Split(modelDtl.VOUCHER_DATE, "-");
                        string year = formattedDate[0];
                        string month = formattedDate[1];
                        string day = formattedDate[2];
                        Int64 currentDay = 0;
                        if (day.Length > 2)
                        {
                            string splitDay = day.Substring(0, 2);
                            currentDay = Int64.Parse(splitDay);
                        }
                        else
                        {
                            currentDay = Int64.Parse(day);
                        }
                        string currentDate = currentDay + "/" + month + "/" + year;
                        modelDtl.VOUCHER_DATE = currentDate;

                        modelDtl.COLL_DIST_DTL_SLNO = idGenerated.getMAXSL("COLL_DIST_DTL_SLNO", "COLLECTION_DIST_DTL");

                        string queryDtl = "INSERT INTO COLLECTION_DIST_DTL(COLL_DIST_DTL_SLNO,COLL_DIST_MST_SLNO,CUSTOMER_CODE,VOUCHER_NO, VOUCHER_DATE, " +
                                       "BRANCH_CODE,INVOICE_NO,COLLECTION_MODE,COLLECTION_AMT,TDS_AMT,MEMO_COST,ENTERED_BY,ENTERED_DATE,ENTERED_TERMINAL) VALUES('" + modelDtl.COLL_DIST_DTL_SLNO + "', " +
                                       "'" + model.COLL_DIST_MST_SLNO + "','" + modelDtl.CUSTOMER_CODE + "','" + modelDtl.VOUCHER_NO + "',(TO_DATE('" + modelDtl.VOUCHER_DATE + "','dd/MM/yyyy')),'" + modelDtl.BRANCH_CODE + "', " +
                                       "'" + modelDtl.INVOICE_NO + "','" + modelDtl.COLLECTION_MODE + "','" + modelDtl.COLLECTION_AMT + "','" + modelDtl.TDS_AMT + "','" + modelDtl.MEMO_COST + "','" + model.ENTERED_BY + "', " +
                                       "'" + model.ENTERED_DATE + "','" + model.ENTERED_TERMINAL + "')";

                        dbHelper.CmdExecute(queryDtl);
                    }
                    else
                    {
                        Int64 val = 10;
                        return val;
                    }
                }
                return 0;
            }
            else
            {
                return 1;
            }
        }


        public Int64 Update(CollDistributorModel model)
        {
            string queryMst = "UPDATE COLLECTION_DIST_MST SET BATCH_DATE=(TO_DATE('" + model.BATCH_DATE + "','dd/MM/yyyy')),BATCH_STATUS='" + model.BATCH_STATUS + "' WHERE BATCH_NO='" + model.BATCH_NO + "'";
            if (dbHelper.CmdExecute(queryMst) > 0)
            {
                if (model.GetDetailDisData.Count >0)
                {
                    foreach (var modelDtl in model.GetDetailDisData)
                    {
                        if(modelDtl.COLL_DIST_DTL_SLNO!=0)
                        {
                            string[] formattedDate = Regex.Split(modelDtl.VOUCHER_DATE, "-");
                            string year = formattedDate[0];
                            string month = formattedDate[1];
                            string day = formattedDate[2];
                            Int64 currentDay = 0;
                            if (day.Length > 2)
                            {
                                string splitDay = day.Substring(0, 2);
                                currentDay = Int64.Parse(splitDay) + 1;
                            }
                            else
                            {
                                currentDay = Int64.Parse(day);
                            }
                            string currentDate = currentDay + "/" + month + "/" + year;
                            modelDtl.VOUCHER_DATE = currentDate;

                            string queryDtl = "UPDATE COLLECTION_DIST_DTL SET CUSTOMER_CODE='" + modelDtl.CUSTOMER_CODE + "',VOUCHER_NO='" + modelDtl.VOUCHER_NO + "', " +
                                            "VOUCHER_DATE=TO_DATE('" + modelDtl.VOUCHER_DATE + "','dd/MM/yyyy'),BRANCH_CODE='" + modelDtl.BRANCH_CODE + "',INVOICE_NO='" + modelDtl.INVOICE_NO + "',COLLECTION_MODE='" + modelDtl.COLLECTION_MODE + "', " +
                                            "COLLECTION_AMT='" + modelDtl.COLLECTION_AMT + "',TDS_AMT='" + modelDtl.TDS_AMT + "',MEMO_COST='" + modelDtl.MEMO_COST + "',UPDATED_BY='" + model.UPDATED_BY + "',UPDATED_DATE='" + model.UPDATED_DATE + "'," +
                                            "UPDATED_TERMINAL='" + model.UPDATED_TERMINAL + "' WHERE COLL_DIST_DTL_SLNO='" + modelDtl.COLL_DIST_DTL_SLNO + "'";
                            dbHelper.CmdExecute(queryDtl);
                        }
                        else
                        {
                            string[] formattedDate = Regex.Split(modelDtl.VOUCHER_DATE, "-");
                            string year = formattedDate[0];
                            string month = formattedDate[1];
                            string day = formattedDate[2];
                            Int64 currentDay = 0;
                            if (day.Length > 2)
                            {
                                string splitDay = day.Substring(0, 2);
                                currentDay = Int64.Parse(splitDay);
                            }
                            else
                            {
                                currentDay = Int64.Parse(day);
                            }
                            string currentDate = currentDay + "/" + month + "/" + year;
                            modelDtl.VOUCHER_DATE = currentDate;
                            modelDtl.COLL_DIST_DTL_SLNO = idGenerated.getMAXSL("COLL_DIST_DTL_SLNO", "COLLECTION_DIST_DTL");

                            string queryDtl = "INSERT INTO COLLECTION_DIST_DTL(COLL_DIST_DTL_SLNO,COLL_DIST_MST_SLNO,CUSTOMER_CODE,VOUCHER_NO, VOUCHER_DATE, " +
                                           "BRANCH_CODE,INVOICE_NO,COLLECTION_MODE,COLLECTION_AMT,TDS_AMT,MEMO_COST,ENTERED_BY,ENTERED_DATE,ENTERED_TERMINAL) VALUES('" + modelDtl.COLL_DIST_DTL_SLNO + "', " +
                                           "'" + model.COLL_DIST_MST_SLNO + "','" + modelDtl.CUSTOMER_CODE + "','" + modelDtl.VOUCHER_NO + "',(TO_DATE('" + modelDtl.VOUCHER_DATE + "','dd/MM/yyyy')),'" + modelDtl.BRANCH_CODE + "', " +
                                           "'" + modelDtl.INVOICE_NO + "','" + modelDtl.COLLECTION_MODE + "','" + modelDtl.COLLECTION_AMT + "','" + modelDtl.TDS_AMT + "','" + modelDtl.MEMO_COST + "','" + model.ENTERED_BY + "', " +
                                           "'" + model.ENTERED_DATE + "','" + model.ENTERED_TERMINAL + "')";
                            dbHelper.CmdExecute(queryDtl);
                        }
                    }
                }
                return 0;
            }
            else
            {
                return 1;
            }
        }

        //retrive distributor master data
        public CollDistributorModel GetAllDistributorMstDataById(string batchNo)
        {
            string queryMst = "SELECT COLL_DIST_MST_SLNO,BATCH_NO,TO_CHAR(BATCH_DATE,'dd/MM/yyyy')BATCH_DATE,BATCH_STATUS,BATCH_POSTING_STATUS FROM COLLECTION_DIST_MST WHERE UPPER(BATCH_NO)='" + batchNo.ToUpper() + "'";
            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(queryMst, con);
            OracleDataReader reader = cmd.ExecuteReader();
            CollDistributorModel modelData = new CollDistributorModel();
            while (reader.Read())
            {
                modelData.COLL_DIST_MST_SLNO = reader.GetInt64(0);
                modelData.BATCH_NO = reader["BATCH_NO"].ToString();
                modelData.BATCH_DATE = reader["BATCH_DATE"].ToString();
                modelData.BATCH_STATUS = reader["BATCH_STATUS"].ToString();
                modelData.BATCH_POSTING_STATUS = reader["BATCH_POSTING_STATUS"].ToString();
            }
            con.Close();
            return modelData;
        }

        //Method For retrive details retailer data
        public List<CollDistributorDtlModel> GetAllDistributorDtlDataById(CollDistributorModel model)
        {
            string queryMst = "SELECT rd.COLL_DIST_DTL_SLNO,rd.COLL_DIST_MST_SLNO,rd.CUSTOMER_CODE,r.CUSTOMER_NAME,r.CUSTOMER_ADDRESS, " +
                            "rd.VOUCHER_NO,TO_CHAR(rd.VOUCHER_DATE,'yyyy-MM-dd')VOUCHER_DATE,rd.BRANCH_CODE,BI.BRANCH_NAME, rd.INVOICE_NO,rd.COLLECTION_MODE,rd.COLLECTION_AMT, " +
                            "rd.TDS_AMT,rd.MEMO_COST FROM COLLECTION_DIST_DTL RD, CUSTOMER_INFO r, BRANCH_INFO BI " +
                            "WHERE RD.CUSTOMER_CODE=R.CUSTOMER_CODE AND RD.BRANCH_CODE=BI.BRANCH_CODE AND RD.COLL_DIST_MST_SLNO='" + model.COLL_DIST_MST_SLNO + "'";
            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(queryMst, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<CollDistributorDtlModel> getId = new List<CollDistributorDtlModel>();
            while (reader.Read())
            {
                CollDistributorDtlModel modelData = new CollDistributorDtlModel();
                modelData.COLL_DIST_DTL_SLNO = reader.GetInt64(0);
                modelData.COLL_DIST_MST_SLNO = reader.GetInt64(1);
                modelData.CUSTOMER_CODE = reader["CUSTOMER_CODE"].ToString();
                modelData.CUSTOMER_NAME = reader["CUSTOMER_NAME"].ToString();
                modelData.CUSTOMER_ADDRESS = reader["CUSTOMER_ADDRESS"].ToString();
                modelData.VOUCHER_NO = reader["VOUCHER_NO"].ToString();
                modelData.VOUCHER_DATE = reader["VOUCHER_DATE"].ToString();
                modelData.BRANCH_CODE = reader["BRANCH_CODE"].ToString();
                modelData.BRANCH_NAME = reader["BRANCH_NAME"].ToString();
                modelData.INVOICE_NO = reader["INVOICE_NO"].ToString();
                modelData.COLLECTION_MODE = reader["COLLECTION_MODE"].ToString();
                if (!reader.IsDBNull(11))
                {
                    modelData.COLLECTION_AMT = reader.GetDecimal(11);
                }
                else
                {
                    modelData.COLLECTION_AMT = 0;
                }
                if (!reader.IsDBNull(12))
                {
                    modelData.TDS_AMT = reader.GetDecimal(12);
                }
                else
                {
                    modelData.TDS_AMT = 0;
                }
                if (!reader.IsDBNull(13))
                {
                    modelData.MEMO_COST = reader.GetDecimal(13);
                }
                else
                {
                    modelData.MEMO_COST = 0;
                }
                getId.Add(modelData);
            }
            con.Close();
            return getId;
        }

        //Id wise delete function
        public Int64 DeleteByDtlId(Int64 dtlSlNo)
        {
            string query = "DELETE FROM COLLECTION_DIST_DTL WHERE COLL_DIST_DTL_SLNO='" + dtlSlNo + "'";
            if (dbHelper.CmdExecute(query) > 0)
            {
                return 0;
            }
            else
            {
                return 1;
            }
        }

        //Delete All Data
        public Int64 Delete(CollDistributorModel model)
        {
            var detailData = GetAllDistributorDtlDataById(model);
            if (detailData.Count > 0 || model.COLL_DIST_MST_SLNO > 0)
            {
                foreach (var data in detailData)
                {
                    string queryDtl = "DELETE FROM COLLECTION_DIST_DTL WHERE COLL_DIST_MST_SLNO='" + model.COLL_DIST_MST_SLNO + "'";
                    dbHelper.CmdExecute(queryDtl);
                }
            }

            string queryMst = "DELETE FROM COLLECTION_DIST_MST WHERE COLL_DIST_MST_SLNO='" + model.COLL_DIST_MST_SLNO + "'";
            if (dbHelper.CmdExecute(queryMst) > 0)
            {
                return 0;
            }
            else
            {
                return 1;
            }
        }

        //Function Batch Posting Status
        public Int64 UpdatePostingStatus(CollDistributorModel model)
        {
            model.BATCH_POSTING_STATUS = "Y";
            string query = "UPDATE COLLECTION_DIST_MST SET BATCH_POSTING_STATUS='" + model.BATCH_POSTING_STATUS + "' WHERE BATCH_NO='" + model.BATCH_NO + "'";
            if (dbHelper.CmdExecute(query) > 0)
            {
                return 0;
            }
            else
            {
                return 1;
            }
        }
    }

}