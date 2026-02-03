using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using SPAs.Models;
using SPAs.DAL.Common;
using SPAs.DAL.Gateway;
using System.Data.OracleClient;

namespace SPAs.DAL.DAO
{
    public class ProductPriorityInfoDAO
    {
        DBHelper dbHelper = new DBHelper();
        IDGenerated idGenerated = new IDGenerated();
        DBConnection dbCon = new DBConnection();
        public Int64 Save(PriorityProductMstModel model)
        {
            model.PRIO_PRO_MST_SLNO = idGenerated.getMAXSL("PRIO_PRO_MST_SLNO", "PRIORITY_PROD_MST");

            string queryMst = "INSERT INTO PRIORITY_PROD_MST(PRIO_PRO_MST_SLNO,EFFECT_START_DATE,EFFECT_END_DATE,REMARKS) VALUES('" + model.PRIO_PRO_MST_SLNO + "', " +
                         "(TO_DATE('" + model.EFFECT_START_DATE + "','dd/MM/yyyy')),(TO_DATE('" + model.EFFECT_END_DATE + "','dd/MM/yyyy')),'" + model.MST_REMARKS + "')";

            if (model.PriorityDetails != null)
            {
                if (CheckProduct(model) == false)
                {
                    dbHelper.CmdExecute(queryMst);
                    foreach (var detailData in model.PriorityDetails)
                    {
                        detailData.PRIO_PRO_DTL_SLNO = idGenerated.getMAXSL("PRIO_PRO_DTL_SLNO", "PRIORITY_PROD_DTL");

                        string queryDtl = "INSERT INTO PRIORITY_PROD_DTL(PRIO_PRO_DTL_SLNO,PRIO_PRO_MST_SLNO,PRODUCT_CODE,STATUS,REMARKS) VALUES('" + detailData.PRIO_PRO_DTL_SLNO + "', " +
                                        "'" + model.PRIO_PRO_MST_SLNO + "','" + detailData.PRODUCT_CODE + "','" + detailData.STATUS + "','" + detailData.REMARKS + "')";

                        dbHelper.CmdExecute(queryDtl);
                    }
                    return 0;
                }
            }
            return 1;
        }

        public Int64 Update(PriorityProductMstModel model)
        {
            string queryMst = "UPDATE PRIORITY_PROD_MST SET EFFECT_START_DATE=TO_DATE('" + model.EFFECT_START_DATE + "','dd/MM/yyyy'),EFFECT_END_DATE=TO_DATE('" + model.EFFECT_END_DATE + "','dd/MM/yyyy') " +
                            ",REMARKS='" + model.MST_REMARKS + "' WHERE PRIO_PRO_MST_SLNO='" + model.PRIO_PRO_MST_SLNO + "'";
            if(dbHelper.CmdExecute(queryMst)>0)
            {
                if (model.PriorityDetails != null)
                {
                    foreach (var detailData in model.PriorityDetails)
                    {
                        string queryDtl = "UPDATE PRIORITY_PROD_DTL SET STATUS='" + detailData.STATUS + "',REMARKS='" + detailData.REMARKS + "' WHERE PRIO_PRO_DTL_SLNO='" + detailData.PRIO_PRO_DTL_SLNO + "'";
                        dbHelper.CmdExecute(queryDtl);
                    }
                }
                return 0;
            }
            return 1;
            
        }

        public List<PriorityProductDtlModel> GetProductByDate(string startDate, string endDate)
        {
            string query = "SELECT PD.PRIO_PRO_DTL_SLNO,PD.PRIO_PRO_MST_SLNO, PD.PRODUCT_CODE,TO_CHAR(PM.EFFECT_START_DATE,'dd/MM/yyyy')EFFECT_START_DATE,TO_CHAR(PM.EFFECT_END_DATE,'dd/MM/yyyy')EFFECT_END_DATE,PM.REMARKS MST_REMARKS," +
                         "PI.PRODUCT_NAME,PI.PACK_SIZE, PD.STATUS, PD.REMARKS FROM PRIORITY_PROD_DTL PD,PRIORITY_PROD_MST PM , PRODUCT_INFO PI WHERE PD.PRIO_PRO_MST_SLNO=PM.PRIO_PRO_MST_SLNO AND PD.PRODUCT_CODE=PI.PRODUCT_CODE " +
                         "AND TO_CHAR(PM.EFFECT_START_DATE,'dd/MM/yyyy') >= '" + startDate + "' AND TO_CHAR(PM.EFFECT_END_DATE,'dd/MM/yyyy')<='" + endDate + "'";

            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(query, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<PriorityProductDtlModel> getId = new List<PriorityProductDtlModel>();
            while (reader.Read())
            {
                PriorityProductDtlModel modelData = new PriorityProductDtlModel();
                //modelData.PriorityMaster = new PriorityProductMstModel();
                //modelData.PriorityMst = new PriorityProductMstModel();
                modelData.PRIO_PRO_DTL_SLNO = reader.GetInt32(0);
                modelData.PRIO_PRO_MST_SLNO = reader.GetInt32(1);
                modelData.PRODUCT_CODE = reader["PRODUCT_CODE"].ToString();
                modelData.PRODUCT_NAME = reader["PRODUCT_NAME"].ToString();
                modelData.PACK_SIZE = reader["PACK_SIZE"].ToString();
                modelData.EFFECT_START_DATE = reader["EFFECT_START_DATE"].ToString();
                modelData.EFFECT_END_DATE = reader["EFFECT_END_DATE"].ToString();
                modelData.STATUS = reader["STATUS"].ToString();
                modelData.REMARKS = reader["REMARKS"].ToString();
                modelData.MST_REMARKS = reader["MST_REMARKS"].ToString();
                getId.Add(modelData);
            }
            con.Close();
            return getId;
            
        }

        private bool CheckProduct(PriorityProductMstModel model)
        {
            foreach(var detailData in model.PriorityDetails)
            {
                string query = "SELECT PRODUCT_CODE FROM PRIORITY_PROD_DTL WHERE PRODUCT_CODE='" + detailData.PRODUCT_CODE + "'";
                OracleConnection con = new OracleConnection(dbCon.StringRead());
                con.Open();
                OracleCommand cmd = new OracleCommand(query, con);
                OracleDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    return true;
                }
                con.Close();
            }
            return false;
        }
    }
}