using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using SPAs.Models;
using SPAs.DAL.Gateway;
using System.Data.OracleClient;
using System.Data;

namespace SPAs.DAL.DAO
{
    public class RetailerInfoDAO
    {
        DBConnection dbCon = new DBConnection();
        DBHelper dbHelper = new DBHelper();
        public List<RetailerInfoModel> GetAllRetailerInfo()
        {
            string Qry = "   SELECT  A.RETAILER_CODE ,A.RETAILER_NAME , A.ADDRESS , A.STATUS   FROM RETAILER_INFO A   "+
                " WHERE A.RETAILER_CODE  IN (SELECT RETAILER_CODE FROM VW_CUST_SR_RET_RELATION WHERE CUSTOMER_CODE ='" + HttpContext.Current.Session["DistributorCode"].ToString() + "')";

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<RetailerInfoModel> item;
            item = (from DataRow row in dt.Rows
                    select new RetailerInfoModel
                    {
                        RETAILER_CODE = row["RETAILER_CODE"].ToString(),
                        RETAILER_NAME = row["RETAILER_NAME"].ToString(),
                        ADDRESS = row["ADDRESS"].ToString()
                    }).ToList();

            return item;



            //OracleConnection con = new OracleConnection(dbCon.StringRead());
            //con.Open();
            //OracleDataReader reader = null;
         
            //    OracleCommand cmd = new OracleCommand(Qry, con);
            //    reader = cmd.ExecuteReader();
         
            
            //List<RetailerInfoModel> getId = new List<RetailerInfoModel>();
            //while (reader.Read())
            //{
            //    RetailerInfoModel modelData = new RetailerInfoModel();
            //    modelData.RETAILER_CODE = reader["RETAILER_CODE"].ToString();
            //    modelData.RETAILER_NAME = reader["RETAILER_NAME"].ToString();
            //    modelData.ADDRESS = reader["ADDRESS"].ToString();
            //    modelData.CONTACT_NO = reader["CONTACT_NO"].ToString();
            //    modelData.EMAIL = reader["EMAIL"].ToString();
            //    modelData.RETAILER_CATEGORY = reader["RETAILER_CATEGORY"].ToString();
            //    modelData.RETAILER_TYPE = reader["RETAILER_TYPE"].ToString();
            //    modelData.WORKSTATION = reader["WORKSTATION"].ToString();
            //    if (!reader.IsDBNull(8))
            //    {
            //        modelData.DISTANCE = reader.GetDecimal(8);
            //    }
            //    if(!reader.IsDBNull(9))
            //    {
            //        modelData.MONTHLE_AVG_SALES = reader.GetDecimal(9);
            //    }
            //    if (!reader.IsDBNull(10))
            //    {
            //        modelData.CONTRIBUTION = reader.GetDecimal(10);
            //    }
            //    modelData.BASE_EXCHQ = reader["BASE_EXCHQ"].ToString();
            //    modelData.SPEC_DISCOUNT = reader["SPEC_DISCOUNT"].ToString();
            //    modelData.PRICE_TYPE = reader["PRICE_TYPE"].ToString();
            //    if(!reader.IsDBNull(14))
            //    {
            //        modelData.DISCOUNT_VAL = reader.GetDecimal(14);
            //    }
            //    if(!reader.IsDBNull(15))
            //    {
            //        modelData.CREDIT_LIMIT_AMOUNT = reader.GetDecimal(15);
            //    }
            //    if (!reader.IsDBNull(16))
            //    {
            //        modelData.CREDIT_LIMIT_DAY = reader.GetInt32(16);
            //    }
            //    modelData.REMARKS = reader["REMARKS"].ToString();
            //    modelData.STATUS = reader["STATUS"].ToString();
            //    if (!reader.IsDBNull(19))
            //    {
            //        modelData.RETAILER_VERSION = reader.GetInt32(19);
            //    }
            //    getId.Add(modelData);
            //}
            //con.Close();
            //return getId;
        }
        public List<RetailerInfoModel> GetRetailerDetail(string RetailerCode)
        {
            string Qry = " SELECT  RETAILER_CODE, RETAILER_NAME, ADDRESS,CONTACT_PERSON, CONTACT_NO, EMAIL, RETAILER_CATEGORY, RETAILER_TYPE, WORKSTATION, DISTANCE, MONTHLE_AVG_SALES, CONTRIBUTION," +
                " BASE_EXCHQ, SPEC_DISCOUNT, PRICE_TYPE, DISCOUNT_VAL, CREDIT_LIMIT_AMOUNT, CREDIT_LIMIT_DAY, REMARKS, STATUS, RETAILER_VERSION, RETAILER_LAT, RETAILER_LONG,"+
                " RETAILER_NAME_BN, RETAILER_ADDRESS_BN, RETAILER_TYPE_NEW, RETAIL_CHANNEL, LOCATION_TYPE, MONTHLY_AVG, CONTACT_PERSON FROM RETAILER_INFO Where RETAILER_CODE='" + RetailerCode + "' ";
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<RetailerInfoModel> item;
            item = (from DataRow row in dt.Rows
                    select new RetailerInfoModel
                    {
                        RETAILER_CODE = row["RETAILER_CODE"].ToString(),
                        RETAILER_NAME = row["RETAILER_NAME"].ToString(),
                        ADDRESS = row["ADDRESS"].ToString(),
                        CONTACT_NO = row["CONTACT_NO"].ToString(),
                   
                        EMAIL = row["EMAIL"].ToString(),
                        RETAILER_CATEGORY = row["RETAILER_CATEGORY"].ToString(),
                        RETAILER_TYPE = row["RETAILER_TYPE"].ToString(),
                        WORKSTATION = row["WORKSTATION"].ToString(),
                        DISTANCE = row["DISTANCE"].ToString(),
                        MONTHLE_AVG_SALES = row["MONTHLE_AVG_SALES"].ToString(),
                        CONTRIBUTION = row["CONTRIBUTION"].ToString(),
                        BASE_EXCHQ = row["BASE_EXCHQ"].ToString(),
                        SPEC_DISCOUNT = row["SPEC_DISCOUNT"].ToString(),
                        PRICE_TYPE = row["PRICE_TYPE"].ToString(),
                        DISCOUNT_VAL = row["DISCOUNT_VAL"].ToString(),
                        CREDIT_LIMIT_AMOUNT = row["CREDIT_LIMIT_AMOUNT"].ToString(),
                        CREDIT_LIMIT_DAY = row["CREDIT_LIMIT_DAY"].ToString(),
                        REMARKS = row["REMARKS"].ToString(),
                        STATUS = row["STATUS"].ToString(),
                        RETAILER_VERSION = row["RETAILER_VERSION"].ToString(),
      
                        RETAILER_NAME_BANGLA = row["RETAILER_NAME_BN"].ToString(),
                        AddressBangla = row["RETAILER_ADDRESS_BN"].ToString(),
                        RETAILER_TYPE_NEW = row["RETAILER_TYPE_NEW"].ToString(),
                        RETAIL_CHANNEL = row["RETAIL_CHANNEL"].ToString(),
                        RetailerLocation = row["LOCATION_TYPE"].ToString(),
                        MONTHLY_AVG = row["MONTHLY_AVG"].ToString(),
                        CONTACT_PERSON = row["CONTACT_PERSON"].ToString(),
                        
                    }).ToList();

            return item;
        }

    
        public List<string> GetRetailerName(string retailerName)
        {
            string Qry = "SELECT RETAILER_NAME FROM RETAILER_INFO  WHERE UPPER(RETAILER_NAME) LIKE '%" + retailerName.ToUpper() + "%'";
            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(Qry, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<string> getId = new List<string>();
            while(reader.Read())
            {
               
                getId.Add(reader.GetString(0));
            }
            con.Close();
            return getId;
        }

        public List<RetailerInfoModel> GetRetailerByName(string name)
        {
            
            string Qry = "SELECT RETAILER_CODE, RETAILER_NAME,ADDRESS FROM RETAILER_INFO WHERE UPPER(RETAILER_NAME) LIKE '%" + name.ToUpper() + "%'";
            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(Qry, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<RetailerInfoModel> getId = new List<RetailerInfoModel>();
            while (reader.Read())
            {
                RetailerInfoModel modelData = new RetailerInfoModel();
                modelData.RETAILER_CODE = reader["RETAILER_CODE"].ToString();
                modelData.RETAILER_NAME = reader["RETAILER_NAME"].ToString();
                modelData.ADDRESS = reader["ADDRESS"].ToString();
                getId.Add(modelData);
            }
            con.Close();
            return getId;
        }
        public bool Save(RetailerInfoModel model)
        {
            model.STATUS = "A";
            bool status =false;
            model.RETAILER_NAME_BANGLA = (model.RETAILER_NAME_BANGLA == "" || model.RETAILER_NAME_BANGLA == null) ? "0" : model.RETAILER_NAME_BANGLA;
            model.AddressBangla = (model.AddressBangla == "" || model.AddressBangla == null) ? "0" : model.AddressBangla;

            model.RETAILER_VERSION = GetVersion();
            string Qry = "INSERT INTO RETAILER_INFO(RETAILER_CODE,RETAILER_NAME,ADDRESS,LOCATION_TYPE,CONTACT_PERSON,CONTACT_NO,EMAIL,RETAILER_CATEGORY,RETAILER_TYPE,WORKSTATION,DISTANCE,MONTHLE_AVG_SALES, " +
                         "CONTRIBUTION,BASE_EXCHQ,SPEC_DISCOUNT,PRICE_TYPE,DISCOUNT_VAL,CREDIT_LIMIT_AMOUNT,CREDIT_LIMIT_DAY,REMARKS,STATUS,RETAILER_VERSION) " +
                         "VALUES('" + model.RETAILER_CODE + "','" + model.RETAILER_NAME + "','" + model.ADDRESS + "','" + model.RetailerLocation + "','" + model.CONTACT_PERSON + "','" + model.CONTACT_NO + "','" + model.EMAIL + "','" + model.RETAILER_CATEGORY + "', " +
                         "'" + model.RETAILER_TYPE + "','" + model.WORKSTATION + "','" + model.DISTANCE + "','" + model.MONTHLE_AVG_SALES + "','" + model.CONTRIBUTION + "','" + model.BASE_EXCHQ + "', " +
                         "'" + model.SPEC_DISCOUNT + "','" + model.PRICE_TYPE + "','" + model.DISCOUNT_VAL + "','" + model.CREDIT_LIMIT_AMOUNT + "','" + model.CREDIT_LIMIT_DAY + "','" + model.REMARKS + "', " +
                         "'" + model.STATUS + "','" + model.RETAILER_VERSION + "')";

            OracleConnection oracleConnection = new OracleConnection(dbCon.StringRead());
            oracleConnection.Open();

            OracleCommand oracleCommand = new OracleCommand(Qry, oracleConnection);    
            int n = oracleCommand.ExecuteNonQuery();
            if (n > 0)
            {
                SaveUp(model);
                status = true;
            }
            oracleConnection.Close();
            return status;
        }


        public bool SaveUp(RetailerInfoModel model)
        {
           bool status = false;

           model.RETAILER_NAME_BANGLA = (model.RETAILER_NAME_BANGLA == "" || model.RETAILER_NAME_BANGLA == null) ? "0" : model.RETAILER_NAME_BANGLA;
           model.AddressBangla = (model.AddressBangla == "" || model.AddressBangla == null) ? "0" : model.AddressBangla;

            string Qry = "Update RETAILER_INFO Set RETAILER_NAME_BN=:RETAILER_NAME_BN,RETAILER_ADDRESS_BN=:RETAILER_ADDRESS_BN WHERE RETAILER_CODE='" + model.RETAILER_CODE + "'";
            OracleConnection oracleConnection = new OracleConnection(dbCon.StringRead());
            oracleConnection.Open();

            OracleParameter blobParameter1 = new OracleParameter();
            blobParameter1.OracleType = OracleType.NChar;
            blobParameter1.ParameterName = "RETAILER_NAME_BN";
            blobParameter1.Value = model.RETAILER_NAME_BANGLA;



            OracleParameter blobParameter2 = new OracleParameter();
            blobParameter2.OracleType = OracleType.NChar;
            blobParameter2.ParameterName = "RETAILER_ADDRESS_BN";
            blobParameter2.Value = model.AddressBangla;


            OracleCommand oracleCommand = new OracleCommand(Qry, oracleConnection);
            oracleCommand.Parameters.Add(blobParameter1);
            oracleCommand.Parameters.Add(blobParameter2);
            int n = oracleCommand.ExecuteNonQuery();
            if (n > 0)
            {
                status = true;
            }
            oracleConnection.Close();
            return status;
        }
        public bool Update(RetailerInfoModel model)
        {
            model.STATUS = "A";
            bool status = false;
            model.RETAILER_VERSION = GetVersion();
            string Qry = "UPDATE RETAILER_INFO SET RETAILER_NAME='" + model.RETAILER_NAME + "',ADDRESS='" + model.ADDRESS + "',LOCATION_TYPE='" + model.RetailerLocation + "',CONTACT_PERSON='" + model.CONTACT_PERSON + "',CONTACT_NO='" + model.CONTACT_NO + "',EMAIL='" + model.EMAIL + "', " +
                "RETAILER_CATEGORY='" + model.RETAILER_CATEGORY + "',RETAILER_TYPE='" + model.RETAILER_TYPE + "',WORKSTATION='" + model.WORKSTATION + "',DISTANCE='" + model.DISTANCE + "', " +
                "MONTHLE_AVG_SALES='" + model.MONTHLE_AVG_SALES + "',CONTRIBUTION='" + model.CONTRIBUTION + "',BASE_EXCHQ='" + model.BASE_EXCHQ + "',SPEC_DISCOUNT='" + model.SPEC_DISCOUNT + "'," +
                "PRICE_TYPE='" + model.PRICE_TYPE + "',DISCOUNT_VAL='" + model.DISCOUNT_VAL + "',CREDIT_LIMIT_AMOUNT='" + model.CREDIT_LIMIT_AMOUNT + "',CREDIT_LIMIT_DAY='" + model.CREDIT_LIMIT_DAY + "'," +
                "REMARKS='" + model.REMARKS + "',STATUS='" + model.STATUS + "', RETAILER_VERSION='" + model.RETAILER_VERSION + "'," +
                 "RETAILER_NAME_BN=:RETAILER_NAME_BN,RETAILER_ADDRESS_BN=:RETAILER_ADDRESS_BN" +
                " WHERE RETAILER_CODE='" + model.RETAILER_CODE + "'";





            model.RETAILER_NAME_BANGLA = (model.RETAILER_NAME_BANGLA == "" || model.RETAILER_NAME_BANGLA == null) ? "0" : model.RETAILER_NAME_BANGLA;
            model.AddressBangla = (model.AddressBangla == "" || model.AddressBangla == null) ? "0" : model.AddressBangla;

   
       
            OracleConnection oracleConnection = new OracleConnection(dbCon.StringRead());
            oracleConnection.Open();

            OracleParameter blobParameter1 = new OracleParameter();
            blobParameter1.OracleType = OracleType.NChar;
            blobParameter1.ParameterName = "RETAILER_NAME_BN";
            blobParameter1.Value = model.RETAILER_NAME_BANGLA;



            OracleParameter blobParameter2 = new OracleParameter();
            blobParameter2.OracleType = OracleType.NChar;
            blobParameter2.ParameterName = "RETAILER_ADDRESS_BN";
            blobParameter2.Value = model.AddressBangla;


            OracleCommand oracleCommand = new OracleCommand(Qry, oracleConnection);
            oracleCommand.Parameters.Add(blobParameter1);
            oracleCommand.Parameters.Add(blobParameter2);


            int n = oracleCommand.ExecuteNonQuery();
            if (n > 0)
            {
                status =true;
            }
            oracleConnection.Close();
            return status;
        }

        public Int64 Delete(string code)
        {
            string query = "DELETE FROM RETAILER_INFO WHERE RETAILER_CODE='" + code + "'";
            if(dbHelper.CmdExecute(query)>0)
            {
                return 0;
            }
            else
            {
                return 1;
            }
        }

        //Get Version_No
        public string GetVersion()
        {
            string Qry = "";
            string versionNo = "";
            Qry = "select  GET_VERSION_NO from dual ";
            DataTable dt = dbHelper.GetDataTable(Qry);
            versionNo = dt.Rows[0][0].ToString();
            return versionNo;
        }



        public List<RetailerInfoModel> GetCategory(string TypeCode)
        {
            string Qry = "SELECT RETAILER_CATEGORY_CODE,RETAILER_CATEGORY_DETAILS FROM RETAILER_CATEGORY_INFO";
            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(Qry, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<RetailerInfoModel> getId = new List<RetailerInfoModel>();
            while (reader.Read())
            {
                RetailerInfoModel modelData = new RetailerInfoModel();
                modelData.RETAILER_CATEGORY = reader["RETAILER_CATEGORY_CODE"].ToString();
                modelData.RETAILER_CATEGORY_NAME = reader["RETAILER_CATEGORY_DETAILS"].ToString();
              
                getId.Add(modelData);
            }
            con.Close();
            return getId;
        }
    }
}