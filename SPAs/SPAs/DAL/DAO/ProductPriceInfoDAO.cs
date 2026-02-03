using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using SPAs.DAL.DAO;
using SPAs.Models;
using SPAs.DAL.Gateway;
using System.Data.OracleClient;

namespace SPAs.DAL.DAO
{
    public class ProductPriceInfoDAO
    {
        string code = string.Empty;
        public string Code()
        {
            return code;
        }
        DBHelper dbHelper = new DBHelper();
        DBConnection dbCon = new DBConnection();
        IDGenerated objAutoId = new IDGenerated();
        ProductInfoDAO products = new ProductInfoDAO();
        public List<ProductPriceInfoModel> GetPriceInfo()
        {
            string Qry = "select  pp.PRD_PRICE_SLNO,TO_CHAR(pp.PRICE_DATE,'dd/MM/yyyy') PRICE_DATE,PI.PRODUCT_CODE,pi.Product_Name,PI.PACK_SIZE,PP.UNIT_TP,PP.UNIT_VAT, " +
                         "PP.SUPP_TAX,PP.MRP,PP.EMPLOYEE_PRICE,PP.SPECIAL_PRICE,PP.GROSS_PROFIT from Product_Price_Info pp " +
                         "join Product_Info pi on pp.product_Code=pi.Product_Code order by pp.PRD_PRICE_SLNO";
            //TO_CHAR (M.Invoice_Date, 'DD/MM/YYYY') Invoice_Date,
            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(Qry, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<ProductPriceInfoModel> getId = new List<ProductPriceInfoModel>();
            while (reader.Read())
            {
                ProductPriceInfoModel modelData = new ProductPriceInfoModel();
                modelData.PRD_PRICE_SLNO = Convert.ToInt64(reader["PRD_PRICE_SLNO"].ToString());
                modelData.PRICE_DATE = reader["PRICE_DATE"].ToString();
                modelData.PRODUCT_CODE = reader["PRODUCT_CODE"].ToString();
                modelData.PRODUCT_NAME = reader["PRODUCT_NAME"].ToString();
                modelData.PACK_SIZE = reader["PACK_SIZE"].ToString();
                if(!reader.IsDBNull(5))
                {
                    modelData.UNIT_TP=reader.GetDecimal(5);
                }
                else
                { modelData.UNIT_TP = 0; }
                if (!reader.IsDBNull(6))
                {
                    modelData.UNIT_VAT = reader.GetDecimal(6);
                }
                else { modelData.UNIT_VAT = 0; }
                if(!reader.IsDBNull(7))
                {
                    modelData.SUPP_TAX =reader.GetDecimal(7);
                }
                else { modelData.SUPP_TAX = 0; }
                if(!reader.IsDBNull(8))
                {
                    modelData.MRP = reader.GetDecimal(8);
                }
                else { modelData.MRP = 0; }
                if(!reader.IsDBNull(9))
                {
                    modelData.EMPLOYEE_PRICE = reader.GetDecimal(9);
                }
                else { modelData.EMPLOYEE_PRICE = 0; }
                if(!reader.IsDBNull(10))
                {
                    modelData.SPECIAL_PRICE = reader.GetDecimal(10);
                }
                else { modelData.SPECIAL_PRICE = 0; }
                if (!reader.IsDBNull(11))
                {
                    modelData.GROSS_PROFIT = reader.GetDecimal(11);
                }
                else { modelData.GROSS_PROFIT = 0; }
                getId.Add(modelData);
            }
            con.Close();
            return getId;
        }

        public Int64 Delete(string slNo)
        {
            string query = "DELETE FROM PRODUCT_PRICE_INFO WHERE PRD_PRICE_SLNO='" + slNo + "'";
            if (dbHelper.CmdExecute(query) > 0)
            {
                return 0;
            }
            else
            { return 1; }
        }

        public Int64 SaveData(ProductPriceInfoModel model, bool isInsert)
        {
            Int64 maxSlNo = objAutoId.getMAXSL("PRD_PRICE_SLNO", "PRODUCT_PRICE_INFO");

            string query = "INSERT INTO PRODUCT_PRICE_INFO(PRD_PRICE_SLNO,PRICE_DATE,PRODUCT_CODE,UNIT_TP,UNIT_VAT,SUPP_TAX,MRP,EMPLOYEE_PRICE,SPECIAL_PRICE,GROSS_PROFIT " +
                         ") values('" + maxSlNo + "',(TO_DATE('" + model.PRICE_DATE + "','dd/MM/yyyy')),'" + model.PRODUCT_CODE + "','" + model.UNIT_TP + "', " +
                         "'" + model.UNIT_VAT + "','" + model.SUPP_TAX + "','" + model.MRP + "','" + model.EMPLOYEE_PRICE + "','" + model.SPECIAL_PRICE + "','" + model.GROSS_PROFIT + "')";
            if(dbHelper.CmdExecute(query)>0)
            {
                model.PRODUCT_VERSION = products.GetVersion();
                string Qry = "Update Product_Info set PRODUCT_VERSION='" + model.PRODUCT_VERSION + "' where PRODUCT_CODE='" + model.PRODUCT_CODE + "'";
                dbHelper.CmdExecute(Qry);
                return 0;
            }
            else
            {
                return 1;
            }
        }

        public Int64 Update(ProductPriceInfoModel model, bool isInsert)
        {
            string query = "UPDATE PRODUCT_PRICE_INFO SET  PRICE_DATE=(TO_DATE('" + model.PRICE_DATE + "','dd/MM/yyyy')),PRODUCT_CODE='" + model.PRODUCT_CODE + "',UNIT_TP='" + model.UNIT_TP + "'," +
                           "UNIT_VAT='" + model.UNIT_VAT + "',SUPP_TAX='" + model.SUPP_TAX + "',MRP='" + model.MRP + "',EMPLOYEE_PRICE='" + model.EMPLOYEE_PRICE + "'," +
                           "SPECIAL_PRICE='" + model.SPECIAL_PRICE + "',GROSS_PROFIT='" + model.GROSS_PROFIT + "' WHERE PRD_PRICE_SLNO='" + model.PRD_PRICE_SLNO + "'";
            if (dbHelper.CmdExecute(query) > 0)
            {
                model.PRODUCT_VERSION = products.GetVersion();
                string Qry = "Update Product_Info set PRODUCT_VERSION='" + model.PRODUCT_VERSION + "' where PRODUCT_CODE='" + model.PRODUCT_CODE + "'";
                dbHelper.CmdExecute(Qry);
                return 0;
            }
            else
            {
                return 1;
            }
        }
    }
}