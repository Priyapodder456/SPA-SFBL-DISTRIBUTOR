using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using SPAs.Models;
using System.Data.OracleClient;
using SPAs.DAL.Gateway;

namespace SPAs.DAL.DAO
{
    public class CollectionFromRetailerDAO
    {
        DBConnection dbCon = new DBConnection();
        DBHelper dbHelper = new DBHelper();
        IDGenerated idGenerated = new IDGenerated();

        public string maxBatchNo { get; set; }
        //Method For retrive branch information
        public List<BranchInfoModel> GetBranchName(string name)
        {
            //string Qry = "SELECT RETAILER_CODE, RETAILER_NAME,ADDRESS FROM RETAILER_INFO WHERE UPPER(RETAILER_NAME) LIKE '%" + name.ToUpper + "%'";
            string Qry = "SELECT BRANCH_CODE, BRANCH_NAME FROM BRANCH_INFO WHERE UPPER(BRANCH_NAME) LIKE '%" + name.ToUpper() + "%'";
            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(Qry, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<BranchInfoModel> getId = new List<BranchInfoModel>();
            while (reader.Read())
            {
                BranchInfoModel modelData = new BranchInfoModel();
                modelData.BRANCH_CODE = reader["BRANCH_CODE"].ToString();
                modelData.BRANCH_NAME = reader["BRANCH_NAME"].ToString();
                getId.Add(modelData);
            }
            con.Close();
            return getId;
        }

        //Method For retrive master retailer data
        public RetailerMstModel GetAllRetailerMstDataById(string batchNo)
        {
            string queryMst = "SELECT COLL_RET_MST_SLNO,BATCH_NO,TO_CHAR(BATCH_DATE,'dd/MM/yyyy')BATCH_DATE,BATCH_STATUS,BATCH_POSTING_STATUS FROM COLLECTION_RET_MST WHERE UPPER(BATCH_NO)='" + batchNo.ToUpper() + "'";
            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(queryMst, con);
            OracleDataReader reader = cmd.ExecuteReader();
            RetailerMstModel modelData = new RetailerMstModel();
            while (reader.Read())
            {               
                modelData.COLL_RET_MST_SLNO = reader.GetInt64(0);
                modelData.BATCH_NO = reader["BATCH_NO"].ToString();
                modelData.BATCH_DATE = reader["BATCH_DATE"].ToString();
                modelData.BATCH_STATUS = reader["BATCH_STATUS"].ToString();
                modelData.BATCH_POSTING_STATUS = reader["BATCH_POSTING_STATUS"].ToString();
            }
            con.Close();
            return modelData;
        }

        //Method For retrive details retailer data
        public List<RetailerDtlModel> GetAllRetailerDtlDataById(RetailerMstModel model)
        {
            string queryMst = "SELECT rd.COLL_RET_DTL_SLNO,rd.COLL_RET_MST_SLNO,rd.RETAILER_CODE,r.RETAILER_NAME,r.ADDRESS, " +
                            "rd.VOUCHER_NO,rd.VOUCHER_DATE,rd.BRANCH_CODE,BI.BRANCH_NAME, rd.INVOICE_NO,rd.COLLECTION_MODE,rd.COLLECTION_AMT, " +
                            "rd.TDS_AMT,rd.MEMO_COST FROM COLLECTION_RET_DTL rd, RETAILER_INFO r, BRANCH_INFO BI " +
                            "WHERE RD.RETAILER_CODE=R.RETAILER_CODE AND RD.BRANCH_CODE=BI.BRANCH_CODE AND RD.COLL_RET_MST_SLNO='" + model.COLL_RET_MST_SLNO + "'";
            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(queryMst, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<RetailerDtlModel> getId = new List<RetailerDtlModel>();
            while (reader.Read())
            {
                RetailerDtlModel modelData = new RetailerDtlModel();
                modelData.COLL_RET_DTL_SLNO = reader.GetInt64(0);
                modelData.COLL_RET_MST_SLNO = reader.GetInt64(1);
                modelData.RETAILER_CODE = reader["RETAILER_CODE"].ToString();
                modelData.RETAILER_NAME = reader["RETAILER_NAME"].ToString();
                modelData.ADDRESS = reader["ADDRESS"].ToString();
                modelData.VOUCHER_NO = reader["VOUCHER_NO"].ToString();
                modelData.VOUCHER_DATE = reader["VOUCHER_DATE"].ToString();
                modelData.BRANCH_CODE = reader["BRANCH_CODE"].ToString();
                modelData.BRANCH_NAME = reader["BRANCH_NAME"].ToString();
                modelData.INVOICE_NO = reader["INVOICE_NO"].ToString();
                modelData.COLLECTION_MODE = reader["COLLECTION_MODE"].ToString();
                if(!reader.IsDBNull(11))
                {
                    modelData.COLLECTION_AMT = reader.GetDecimal(11);
                }
                else
                {
                    modelData.COLLECTION_AMT = 0;
                }
                if(!reader.IsDBNull(12))
                {
                    modelData.TDS_AMT = reader.GetDecimal(12);
                }
                else
                {
                    modelData.TDS_AMT = 0;
                }
                if(!reader.IsDBNull(13))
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
        //Save Function
        public Int64 Save(RetailerMstModel model)
        {
            model.COLL_RET_MST_SLNO=idGenerated.getMAXSL("COLL_RET_MST_SLNO","COLLECTION_RET_MST");
            model.BATCH_POSTING_STATUS = "N";
            string queryMst = "INSERT INTO COLLECTION_RET_MST(COLL_RET_MST_SLNO,BATCH_NO,BATCH_DATE,BATCH_STATUS,BATCH_POSTING_STATUS) " +
                           "VALUES('" + model.COLL_RET_MST_SLNO + "','" + model.BATCH_NO + "',(TO_DATE('" + model.BATCH_DATE + "','dd/MM/yyyy')),'" + model.BATCH_STATUS + "','" + model.BATCH_POSTING_STATUS + "')";

            if (model.GetDetailRtlData!=null)
            {
                foreach (var modelDtl in model.GetDetailRtlData)
                {
                    //string[] date = modelDtl.VOUCHER_DATE.Split('-');
                    //string year = date[0];
                    //string month = date[1];
                    //string day = date[2].Substring(0,2);
                    //var voucherDate = month + "/" + day + "/" + year;
                    if ((modelDtl.RETAILER_CODE != "Press (F9)" || modelDtl.RETAILER_CODE != null) && (modelDtl.BRANCH_CODE != "Press (F9)" || modelDtl.BRANCH_CODE!=null))
                    {
                        modelDtl.VOUCHER_DATE = DateTime.Now.ToString("dd/MMM/yyyy");
                        modelDtl.COLL_RET_DTL_SLNO = idGenerated.getMAXSL("COLL_RET_DTL_SLNO", "COLLECTION_RET_DTL");
                        string queryDtl = "INSERT INTO COLLECTION_RET_DTL(COLL_RET_DTL_SLNO,COLL_RET_MST_SLNO,RETAILER_CODE,VOUCHER_NO, VOUCHER_DATE, " +
                                        "BRANCH_CODE,INVOICE_NO,COLLECTION_MODE,COLLECTION_AMT,TDS_AMT,MEMO_COST,ENTERED_BY,ENTERED_DATE,ENTERED_TERMINAL) VALUES('" + modelDtl.COLL_RET_DTL_SLNO + "', " +
                                        "'" + model.COLL_RET_MST_SLNO + "','" + modelDtl.RETAILER_CODE + "','" + modelDtl.VOUCHER_NO + "',(TO_DATE('" + modelDtl.VOUCHER_DATE + "','dd/MM/yyyy')),'" + modelDtl.BRANCH_CODE + "', " +
                                        "'" + modelDtl.INVOICE_NO + "','" + modelDtl.COLLECTION_MODE + "','" + modelDtl.COLLECTION_AMT + "','" + modelDtl.TDS_AMT + "','" + modelDtl.MEMO_COST + "','" + model.ENTERED_BY + "', " +
                                        "'" + model.ENTERED_DATE + "','" + model.ENTERED_TERMINAL + "')";
                        dbHelper.CmdExecute(queryMst);
                        dbHelper.CmdExecute(queryDtl);
                    }
                    else
                    {
                        return Convert.ToInt64("10");
                    }
                }
                return 0;
            }
            else
            { 
                return 1;
            }

        }
        //Update function & Save Function
        public Int64 Update(RetailerMstModel model)
        {
            string queryMst = "UPDATE COLLECTION_RET_MST SET BATCH_DATE=(TO_DATE('" + model.BATCH_DATE + "','dd/MM/yyyy')),BATCH_STATUS='" + model.BATCH_STATUS + "' WHERE BATCH_NO='" + model.BATCH_NO + "'";
            if(dbHelper.CmdExecute(queryMst)>0)
            {
                if(model.GetDetailRtlData.Count>0)
                {
                    foreach(var modelDtl in model.GetDetailRtlData)
                    {
                        modelDtl.VOUCHER_DATE = DateTime.Now.ToString("dd/MMM/yyyy");
                        if(modelDtl.COLL_RET_DTL_SLNO!=0)
                        {
                            //modelDtl.VOUCHER_DATE = DateTime.Now.ToString("dd/MMM/yyyy");
                            string queryDtl = "UPDATE COLLECTION_RET_DTL SET RETAILER_CODE='" + modelDtl.RETAILER_CODE + "',VOUCHER_NO='" + modelDtl.VOUCHER_NO + "', " +
                                            "VOUCHER_DATE='" + modelDtl.VOUCHER_DATE + "',BRANCH_CODE='" + modelDtl.BRANCH_CODE + "',INVOICE_NO='" + modelDtl.INVOICE_NO + "',COLLECTION_MODE='" + modelDtl.COLLECTION_MODE + "', " +
                                            "COLLECTION_AMT='" + modelDtl.COLLECTION_AMT + "',TDS_AMT='" + modelDtl.TDS_AMT + "',MEMO_COST='" + modelDtl.MEMO_COST + "',UPDATED_BY='" + model.UPDATED_BY + "',UPDATED_DATE='" + model.UPDATED_DATE + "'," +
                                            "UPDATED_TERMINAL='" + model.UPDATED_TERMINAL + "' WHERE COLL_RET_DTL_SLNO='" + modelDtl.COLL_RET_DTL_SLNO + "'";
                            dbHelper.CmdExecute(queryDtl);
                        }
                        else
                        {
                            //modelDtl.VOUCHER_DATE = DateTime.Now.ToString("dd/MMM/yyyy");
                            modelDtl.COLL_RET_DTL_SLNO = idGenerated.getMAXSL("COLL_RET_DTL_SLNO", "COLLECTION_RET_DTL");
                            string queryDtl = "INSERT INTO COLLECTION_RET_DTL(COLL_RET_DTL_SLNO,COLL_RET_MST_SLNO,RETAILER_CODE,VOUCHER_NO, VOUCHER_DATE, " +
                                            "BRANCH_CODE,INVOICE_NO,COLLECTION_MODE,COLLECTION_AMT,TDS_AMT,MEMO_COST,ENTERED_BY,ENTERED_DATE,ENTERED_TERMINAL) VALUES('" + modelDtl.COLL_RET_DTL_SLNO + "', " +
                                            "'" + model.COLL_RET_MST_SLNO + "','" + modelDtl.RETAILER_CODE + "','" + modelDtl.VOUCHER_NO + "',(TO_DATE('" + modelDtl.VOUCHER_DATE + "','dd/MM/yyyy')),'" + modelDtl.BRANCH_CODE + "', " +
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
        //Update Batch posting status
        public Int64 UpdatePostingStatus(RetailerMstModel model)
        {
            model.BATCH_POSTING_STATUS = "Y";
            string query = "UPDATE COLLECTION_RET_MST SET BATCH_POSTING_STATUS='" + model.BATCH_POSTING_STATUS + "' WHERE BATCH_NO='" + model.BATCH_NO + "'";
            if(dbHelper.CmdExecute(query)>0)
            {
                return 0;
            }
            else
            {
                return 1;
            }
        }

        //Id wise delete function
        public Int64 DeleteByDtlId(Int64 dtlSlNo)
        {
            string query = "DELETE FROM COLLECTION_RET_DTL WHERE COLL_RET_DTL_SLNO='" + dtlSlNo + "'";
            if(dbHelper.CmdExecute(query)>0)
            {
                return 0;
            }
            else
            {
                return 1;
            }
        }

        //Delete All Data
        public Int64 Delete(RetailerMstModel model)
        {
            var detailData = GetAllRetailerDtlDataById(model);
            if(detailData.Count>0 || model.COLL_RET_MST_SLNO>0)
            {
                foreach(var data in detailData)
                {
                    string queryDtl = "DELETE FROM COLLECTION_RET_DTL WHERE COLL_RET_MST_SLNO='" + model.COLL_RET_MST_SLNO + "'";
                    dbHelper.CmdExecute(queryDtl);
                }
            }

            string queryMst = "DELETE FROM COLLECTION_RET_MST WHERE COLL_RET_MST_SLNO='" + model.COLL_RET_MST_SLNO + "'";
            if(dbHelper.CmdExecute(queryMst)>0)
            {
                return 0;
            }
            else
            {
                return 1;
            }
        }

    }

    public class BranchInfoModel
    {
        public string BRANCH_CODE { get; set; }
        public string BRANCH_NAME { get; set; }
    }
}