using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using SPAs.Models;
using SPAs.DAL.Gateway;
using System.Data.OracleClient;

namespace SPAs.DAL.DAO
{
    public class DistributorInfoDAO
    {
        DBHelper dbHelper = new DBHelper();
        DBConnection dbCon = new DBConnection();
        IDGenerated idGenerated = new IDGenerated();
        public List<DistributorInfoModel> GetDistributor()
        {
            string Qry = "SELECT * FROM CUSTOMER_INFO";
            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(Qry, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<DistributorInfoModel> getId = new List<DistributorInfoModel>();
            while (reader.Read())
            {
                DistributorInfoModel modelData = new DistributorInfoModel();
                modelData.CUSTOMER_CODE = reader["CUSTOMER_CODE"].ToString();
                modelData.CUSTOMER_NAME = reader["CUSTOMER_NAME"].ToString();
                modelData.VAT_REG_NO = reader["VAT_REG_NO"].ToString();
                modelData.CUSTOMER_ADDRESS = reader["CUSTOMER_ADDRESS"].ToString();
                modelData.CUSTOMER_CONTACT = reader["CUSTOMER_CONTACT"].ToString();
                modelData.CUSTOMER_EMAIL = reader["CUSTOMER_EMAIL"].ToString();
                modelData.CUSTOMER_PROPTR = reader["CUSTOMER_PROPTR"].ToString();
                modelData.CUSTOMER_STATUS = reader["CUSTOMER_STATUS"].ToString();
                modelData.CUSTOMER_TYPE = reader["CUSTOMER_TYPE"].ToString();
                modelData.PRICE_TYPE = reader["PRICE_TYPE"].ToString();
                if (!reader.IsDBNull(10))
                {
                    modelData.CUSTOMER_COMMISSION = reader.GetInt64(10);
                }
                else
                {
                    modelData.CUSTOMER_COMMISSION = 0;
                }
                if (!reader.IsDBNull(11))
                {
                    modelData.CUSTOMER_ADD_COMMISSION = reader.GetDecimal(11);
                }
                else
                {
                    modelData.CUSTOMER_ADD_COMMISSION = 0;
                }
                modelData.CUSTOMER_REMARKS = reader["CUSTOMER_REMARKS"].ToString();
                getId.Add(modelData);
            }
            con.Close();
            return getId;
        }

        public Int64 Save(DistributorInfoModel model)
        {
            model.CUSTOMER_CODE = idGenerated.getMAXSL("To_Number(CUSTOMER_CODE)", "CUSTOMER_INFO").ToString();

            string query = "INSERT INTO CUSTOMER_INFO(CUSTOMER_CODE,CUSTOMER_NAME,VAT_REG_NO,CUSTOMER_ADDRESS,CUSTOMER_CONTACT,CUSTOMER_EMAIL,CUSTOMER_PROPTR,CUSTOMER_STATUS, " +
            "CUSTOMER_TYPE,PRICE_TYPE,CUSTOMER_COMMISSION,CUSTOMER_ADD_COMMISSION,CUSTOMER_REMARKS) " +
            "VALUES('" + model.CUSTOMER_CODE + "','" + model.CUSTOMER_NAME + "','" + model.VAT_REG_NO + "','" + model.CUSTOMER_ADDRESS + "','" + model.CUSTOMER_CONTACT + "','" + model.CUSTOMER_EMAIL + "', " +
            "'" + model.CUSTOMER_PROPTR + "','" + model.CUSTOMER_STATUS + "','" + model.CUSTOMER_TYPE + "','" + model.PRICE_TYPE + "','" + model.CUSTOMER_COMMISSION + "','" + model.CUSTOMER_ADD_COMMISSION + "', " +
            "'" + model.CUSTOMER_REMARKS + "')";

            if(dbHelper.CmdExecute(query)>0)
            {
                return 0;
            }
            else
            {
                return 1;
            }
        }

        public Int64 Update(DistributorInfoModel model)
        {
            string query = "UPDATE CUSTOMER_INFO SET CUSTOMER_NAME='" + model.CUSTOMER_NAME + "',VAT_REG_NO='" + model.VAT_REG_NO + "',CUSTOMER_ADDRESS='" + model.CUSTOMER_ADDRESS + "', " +
            "CUSTOMER_CONTACT='" + model.CUSTOMER_CONTACT + "',CUSTOMER_EMAIL='" + model.CUSTOMER_EMAIL + "',CUSTOMER_PROPTR='" + model.CUSTOMER_PROPTR + "',CUSTOMER_STATUS='" + model.CUSTOMER_STATUS + "', " +
            "CUSTOMER_TYPE='" + model.CUSTOMER_TYPE + "',PRICE_TYPE='" + model.PRICE_TYPE + "',CUSTOMER_COMMISSION='" + model.CUSTOMER_COMMISSION + "',CUSTOMER_ADD_COMMISSION='" + model.CUSTOMER_ADD_COMMISSION + "', " +
            "CUSTOMER_REMARKS='" + model.CUSTOMER_REMARKS + "'" +
            "WHERE CUSTOMER_CODE='" + model.CUSTOMER_CODE + "'";

            if(dbHelper.CmdExecute(query)>0)
            {
                return 0;
            }
            else
            {
                return 1;
            }
        }

        public Int64 Delete(List<string> listData)
        {
            string query = "";
            foreach (var distributorIds in listData)
            {
                query = "DELETE FROM CUSTOMER_INFO WHERE CUSTOMER_CODE ='" + distributorIds + "'";
                dbHelper.CmdExecute(query);
            }

            if (listData.Count() > 0)
            {
                return 0;
            }
            else
            {
                return 1;
            }
        }

        public Int64 DeleteById(string code)
        {
            string query = "DELETE FROM CUSTOMER_INFO WHERE CUSTOMER_CODE ='" + code + "'";
            if(dbHelper.CmdExecute(query)>0)
            {
                return 0; 
            }
            else
            { return 1; }
        }
    }
}