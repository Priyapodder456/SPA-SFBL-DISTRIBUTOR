using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using SPAs.Models;
using SPAs.DAL.Gateway;
using System.Data.OracleClient;
using System.Data;
using System.Data.OleDb;

namespace SPAs.DAL.DAO
{
    public class ProductInfoDAO
    {
        string code = string.Empty;
        public string Code()
        {
            return code;
        }
        DBHelper dbHelper=new DBHelper();
        DBConnection dbCon = new DBConnection();
        public List<ProductInfoModel> GetAllProduct()
        {
            //string Qry = "select PRODUCT_CODE,PRODUCT_NAME,PACK_SIZE,GROUP_CODE,PRODUCT_CATEGORY,BRAND_CODE,BONUS_ALLOW,DISCOUNT_ALLOW,DISCOUNT_TYPE,DISCOUNT_VAL,SHIPPER_QTY,STATUS,PRODUCT_VERSION from PRODUCT_INFO ";

            string Qry = "select PRODUCT_CODE,PRODUCT_NAME,PACK_SIZE,PRODUCT_INFO.GROUP_CODE,GROUP_NAME,PRODUCT_CATEGORY,BRAND_CODE,BONUS_ALLOW, " +
                         "DISCOUNT_ALLOW,DISCOUNT_TYPE,DISCOUNT_VAL,SHIPPER_QTY,STATUS,PRODUCT_VERSION  " +
                         "from PRODUCT_INFO LEFT OUTER JOIN GROUP_INFO " +
                         "ON   PRODUCT_INFO.GROUP_CODE = GROUP_INFO.GROUP_CODE";

            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(Qry, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<ProductInfoModel> getId = new List<ProductInfoModel>();
            while (reader.Read())
            {
                ProductInfoModel modelData = new ProductInfoModel();
                modelData.PRODUCT_CODE = reader["PRODUCT_CODE"].ToString();
                modelData.PRODUCT_NAME = reader["PRODUCT_NAME"].ToString();
                modelData.PACK_SIZE = reader["PACK_SIZE"].ToString();
                modelData.GROUP_CODE = reader["GROUP_CODE"].ToString();
                modelData.GROUP_NAME = reader["GROUP_NAME"].ToString();
                modelData.PRODUCT_CATEGORY = reader["PRODUCT_CATEGORY"].ToString();
                modelData.BRAND_CODE = reader["BRAND_CODE"].ToString();
                modelData.BONUS_ALLOW = reader["BONUS_ALLOW"].ToString();
                modelData.DISCOUNT_ALLOW = reader["DISCOUNT_ALLOW"].ToString();
                modelData.DISCOUNT_TYPE = reader["DISCOUNT_TYPE"].ToString();
                if (!reader.IsDBNull(10))
                {
                    modelData.DISCOUNT_VAL = reader.GetDecimal(10);
                }
                else
                {
                    modelData.DISCOUNT_VAL = 0;
                }
                if(!reader.IsDBNull(11))
                {
                    modelData.SHIPPER_QTY = reader.GetInt32(11);
                }
                else
                {
                    modelData.SHIPPER_QTY = 0;
                }
                //modelData.SHIPPER_QTY = Convert.ToInt64(reader["SHIPPER_QTY"].ToString());
                modelData.STATUS = reader["STATUS"].ToString();
                //modelData.PRODUCT_VERSION = reader["PRODUCT_VERSION"].ToString();
                getId.Add(modelData);
            }
            con.Close();
            return getId;
        }

        public List<ProductInfoModel> GetProductById(string productCode)
        {
            string Qry = "select PRODUCT_CODE,PRODUCT_NAME,PACK_SIZE from PRODUCT_INFO where PRODUCT_CODE='" + productCode + "'";
            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(Qry, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<ProductInfoModel> getId = new List<ProductInfoModel>();
            while (reader.Read())
            {
                ProductInfoModel modelData = new ProductInfoModel();
                modelData.PRODUCT_CODE = reader["PRODUCT_CODE"].ToString();
                modelData.PRODUCT_NAME = reader["PRODUCT_NAME"].ToString();
                modelData.PACK_SIZE = reader["PACK_SIZE"].ToString();
                getId.Add(modelData);
            }
            con.Close();
            return getId;
        }

        public List<ProductInfoModel> GetProducts()
        {
            string Qry = "select PRODUCT_CODE,PRODUCT_NAME,PACK_SIZE from PRODUCT_INFO";
            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(Qry, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<ProductInfoModel> getId = new List<ProductInfoModel>();
            while (reader.Read())
            {
                ProductInfoModel modelData = new ProductInfoModel();
                modelData.PRODUCT_CODE = reader["PRODUCT_CODE"].ToString();
                modelData.PRODUCT_NAME = reader["PRODUCT_NAME"].ToString();
                modelData.PACK_SIZE = reader["PACK_SIZE"].ToString();
                getId.Add(modelData);
            }
            con.Close();
            return getId;
        }

        public List<ProductInfoModel> GetProductByName(string productName)
        {
            string Qry = "SELECT PRODUCT_CODE,PRODUCT_NAME,PACK_SIZE FROM PRODUCT_INFO WHERE UPPER(PRODUCT_NAME) LIKE '%" + productName.ToUpper() + "%'";
            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(Qry, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<ProductInfoModel> getId = new List<ProductInfoModel>();
            while (reader.Read())
            {
                ProductInfoModel modelData = new ProductInfoModel();
                modelData.PRODUCT_CODE = reader["PRODUCT_CODE"].ToString();
                modelData.PRODUCT_NAME = reader["PRODUCT_NAME"].ToString();
                modelData.PACK_SIZE = reader["PACK_SIZE"].ToString();
                getId.Add(modelData);
            }
            con.Close();
            return getId;
        }

        public Int64 SaveData(ProductInfoModel model, bool isInsert)
        {
            model.PRODUCT_VERSION = GetVersion();
            string query = "Insert Into PRODUCT_INFO(PRODUCT_CODE,PRODUCT_NAME,PACK_SIZE,GROUP_CODE,PRODUCT_CATEGORY,BRAND_CODE,BONUS_ALLOW,DISCOUNT_ALLOW,DISCOUNT_TYPE," +
            "DISCOUNT_VAL,SHIPPER_QTY,STATUS,PRODUCT_VERSION) " +
            "values('" + model.PRODUCT_CODE + "','" + model.PRODUCT_NAME + "','" + model.PACK_SIZE + "','" + model.GROUP_CODE + "','" + model.PRODUCT_CATEGORY + "','" + model.BRAND_CODE + "'," +
            "'" + model.BONUS_ALLOW + "','" + model.DISCOUNT_ALLOW + "','" + model.DISCOUNT_TYPE + "','" + model.DISCOUNT_VAL + "','" + model.SHIPPER_QTY + "','" + model.STATUS + "', " +
            "'" + model.PRODUCT_VERSION + "')";
            if (dbHelper.CmdExecute(query) > 0)
            {
                return 0;
            }
            else
            {
                return 1;
            }
        }
        public Int64 Update(ProductInfoModel model,bool isInsert)
        {
            model.PRODUCT_VERSION = GetVersion();
            string query = "UPDATE PRODUCT_INFO SET PRODUCT_NAME='" + model.PRODUCT_NAME + "',PACK_SIZE='" + model.PACK_SIZE + "',GROUP_CODE='" + model.GROUP_CODE + "',PRODUCT_CATEGORY='" + model.PRODUCT_CATEGORY + "'," +
                            "BRAND_CODE='" + model.BRAND_CODE + "',BONUS_ALLOW='" + model.BONUS_ALLOW + "',DISCOUNT_ALLOW='" + model.DISCOUNT_ALLOW + "',DISCOUNT_TYPE='" + model.DISCOUNT_TYPE + "'," +
                            "DISCOUNT_VAL='" + model.DISCOUNT_VAL + "',SHIPPER_QTY='" + model.SHIPPER_QTY + "',STATUS='" + model.STATUS + "', PRODUCT_VERSION='" + model.PRODUCT_VERSION + "'" +
                            "WHERE PRODUCT_CODE='" + model.PRODUCT_CODE + "'";
            if (dbHelper.CmdExecute(query) > 0)
            {
                return 0;
            }
            else
            {
                return 1;
            }
        }

        public Int64 Delete(string id)
        {
            string query = "DELETE FROM PRODUCT_INFO WHERE PRODUCT_CODE='" + id + "'";
            if(dbHelper.CmdExecute(query)>0)
            {
                return 0;
            }
            else
            { return 1; }
        }

        //Load Brand Info
        public List<BrandInfoModel> BrandList()
        {
            string Qry = "SELECT BRAND_CODE,BRAND_NAME FROM BRAND_INFO Order by BRAND_NAME";
            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(Qry, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<BrandInfoModel> getId = new List<BrandInfoModel>();
            while (reader.Read())
            {
                BrandInfoModel modelData = new BrandInfoModel();
                modelData.BrandCode = reader["BRAND_CODE"].ToString();
                modelData.BrandName = reader["BRAND_NAME"].ToString();
                getId.Add(modelData);
            }
            con.Close();
            return getId;
        }

        //Load Category Info
        public List<CategoryInfoModel> CategoryList()
        {
            string Qry = "SELECT substr(CATEGORY_CODE,3)CATEGORY_CODE,CATEGORY_NAME FROM CATEGORY_INFO Order by CATEGORY_NAME";
            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(Qry, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<CategoryInfoModel> getId = new List<CategoryInfoModel>();
            while (reader.Read())
            {
                CategoryInfoModel modelData = new CategoryInfoModel();
                modelData.CategoryCode = reader["CATEGORY_CODE"].ToString();
                modelData.CategoryName = reader["CATEGORY_NAME"].ToString();
                getId.Add(modelData);
            }
            con.Close();
            return getId;
        }

        //Load Category Info
        public List<CategoryInfoModel> Category()
        {
            string Qry = "SELECT CATEGORY_CODE,CATEGORY_NAME FROM CATEGORY_INFO Order by CATEGORY_NAME";
            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(Qry, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<CategoryInfoModel> getId = new List<CategoryInfoModel>();
            while (reader.Read())
            {
                CategoryInfoModel modelData = new CategoryInfoModel();
                modelData.CategoryCode = reader["CATEGORY_CODE"].ToString();
                modelData.CategoryName = reader["CATEGORY_NAME"].ToString();
                getId.Add(modelData);
            }
            con.Close();
            return getId;
        }

        //Load Pack Info
        public List<PackSizeInfoModel> PackList()
        {
            string Qry = "SELECT P_CODE,P_NAME FROM PACK_SIZE Order by P_CODE Desc, P_NAME";
            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(Qry, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<PackSizeInfoModel> getId = new List<PackSizeInfoModel>();
            while (reader.Read())
            {
                PackSizeInfoModel modelData = new PackSizeInfoModel();
                modelData.PackCode = reader["P_CODE"].ToString();
                modelData.PackName = reader["P_NAME"].ToString();
                getId.Add(modelData);
            }
            con.Close();
            return getId;
        }

        public List<ProductInfoModel> GroupList()
        {
            string Qry = "SELECT GROUP_CODE,GROUP_NAME FROM GROUP_INFO Order by GROUP_NAME";
            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(Qry, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<ProductInfoModel> getId = new List<ProductInfoModel>();
            while (reader.Read())
            {
                ProductInfoModel modelData = new ProductInfoModel();
                modelData.GROUP_CODE = reader["GROUP_CODE"].ToString();
                modelData.GROUP_NAME = reader["GROUP_NAME"].ToString();
                getId.Add(modelData);
            }
            con.Close();
            return getId;
        }

        //Get Version_No
        public Int64 GetVersion()
        {
            string Qry = "";
            Int64 versionNo = 0;
            Qry = "select  GET_VERSION_NO from dual ";
            DataTable dt = dbHelper.GetDataTable(Qry);
            versionNo = Int64.Parse(dt.Rows[0][0].ToString());
            return versionNo;
        }
    }
}