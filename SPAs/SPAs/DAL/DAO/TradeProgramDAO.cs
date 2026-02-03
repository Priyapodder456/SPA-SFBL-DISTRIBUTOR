using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using SPAs.Models;
using SPAs.DAL.Gateway;
using SPAs.DAL.Common;
using System.Data.OracleClient;

namespace SPAs.DAL.DAO
{
    public class TradeProgramDAO
    {
        DBHelper dbHelper = new DBHelper();
        IDGenerated idGenerate = new IDGenerated();
        DBConnection dbCon = new DBConnection();
        public Int64 Save(TradeProgramModel model)
        {
            model.TRADE_MSL_SLNO = idGenerate.getMAXSL("TRADE_MSL_SLNO", "PRODUCT_TRADE_PROGRAM");
            string query = "INSERT INTO PRODUCT_TRADE_PROGRAM(TRADE_MSL_SLNO,PRODUCT_CODE,EFFECT_FROM_DATE,EFFECT_TO_DATE,PAYMENT_MODE,PAYMENT_TYPE,SLAB_ENTRY_DATE, " +
                         "SLAB_AMOUNT,SLAB_DISCOUNT_AMOUNT,SLAB_STATUS,REMARKS) VALUES('" + model.TRADE_MSL_SLNO + "','" + model.PRODUCT_CODE + "',(TO_DATE('" + model.EFFECT_FROM_DATE + "','dd/MM/yyyy')), " +
                         "(TO_DATE('" + model.EFFECT_TO_DATE + "','dd/MM/yyyy')), '" + model.PAYMENT_MODE + "','" + model.PAYMENT_TYPE + "',(TO_DATE('" + model.SLAB_ENTRY_DATE + "','dd/MM/yyyy')), " +
                         "'" + model.SLAB_AMOUNT + "','" + model.SLAB_DISCOUNT_AMOUNT + "','" + model.SLAB_STATUS + "','" + model.REMARKS + "')";

            if(dbHelper.CmdExecute(query)>0)
            {
                return 0;
            }
            else
            {
                return 1;
            }
        }

        public Int64 Update(TradeProgramModel model)
        {
            string query = "UPDATE PRODUCT_TRADE_PROGRAM SET PRODUCT_CODE='" + model.PRODUCT_CODE + "',EFFECT_FROM_DATE=TO_DATE('" + model.EFFECT_FROM_DATE + "','dd/MM/yyyy'),EFFECT_TO_DATE=TO_DATE('" + model.EFFECT_TO_DATE + "','dd/MM/yyyy'), " +
                        "PAYMENT_MODE='" + model.PAYMENT_MODE + "',PAYMENT_TYPE='" + model.PAYMENT_TYPE + "',SLAB_ENTRY_DATE=TO_DATE('" + model.SLAB_ENTRY_DATE + "','dd/MM/yyyy'),SLAB_AMOUNT='" + model.SLAB_AMOUNT + "', " +
                        "SLAB_DISCOUNT_AMOUNT='" + model.SLAB_DISCOUNT_AMOUNT + "',SLAB_STATUS='" + model.SLAB_STATUS + "',REMARKS='" + model.REMARKS + "' WHERE TRADE_MSL_SLNO='" + model.TRADE_MSL_SLNO + "'";

            if(dbHelper.CmdExecute(query)>0)
            {
                return 0;
            }
            else
            {
                return 1;
            }
        }

        public List<TradeProgramModel> GetSlabDateWiseData(string slabDate)
        {
            string query = "SELECT TP.TRADE_MSL_SLNO,TP.PRODUCT_CODE,PI.PRODUCT_NAME,PI.PACK_SIZE,TO_CHAR(TP.EFFECT_FROM_DATE,'dd/MM/yyyy')EFFECT_FROM_DATE, " +
                         "TO_CHAR(TP.EFFECT_TO_DATE,'dd/MM/yyyy')EFFECT_TO_DATE,TP.PAYMENT_MODE,TP.PAYMENT_TYPE,TO_CHAR(TP.SLAB_ENTRY_DATE,'dd/MM/yyyy')SLAB_ENTRY_DATE,TP.SLAB_AMOUNT,TP.SLAB_DISCOUNT_AMOUNT,TP.SLAB_STATUS, " +
                         "TP.REMARKS FROM PRODUCT_TRADE_PROGRAM TP,PRODUCT_INFO PI WHERE TP.PRODUCT_CODE=PI.PRODUCT_CODE AND TO_CHAR(TP.SLAB_ENTRY_DATE,'dd/MM/yyyy')='" + slabDate + "'";

            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(query, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<TradeProgramModel> getId = new List<TradeProgramModel>();
            while (reader.Read())
            {
                TradeProgramModel modelData = new TradeProgramModel();
                modelData.TRADE_MSL_SLNO = reader.GetInt32(0);
                modelData.PRODUCT_CODE = reader["PRODUCT_CODE"].ToString();
                modelData.PRODUCT_NAME = reader["PRODUCT_NAME"].ToString();
                modelData.PACK_SIZE = reader["PACK_SIZE"].ToString();
                modelData.EFFECT_FROM_DATE = reader["EFFECT_FROM_DATE"].ToString();
                modelData.EFFECT_TO_DATE = reader["EFFECT_TO_DATE"].ToString();
                modelData.PAYMENT_MODE = reader["PAYMENT_MODE"].ToString();
                modelData.PAYMENT_TYPE = reader["PAYMENT_TYPE"].ToString();
                modelData.SLAB_ENTRY_DATE = reader["SLAB_ENTRY_DATE"].ToString();

                if (!reader.IsDBNull(9))
                {
                    modelData.SLAB_AMOUNT = reader.GetDecimal(9);
                }
                else
                {
                    modelData.SLAB_AMOUNT = 0;
                }
                if (!reader.IsDBNull(10))
                {
                    modelData.SLAB_DISCOUNT_AMOUNT = reader.GetDecimal(10);
                }
                else
                {
                    modelData.SLAB_DISCOUNT_AMOUNT = 0;
                }
                modelData.SLAB_STATUS = reader["SLAB_STATUS"].ToString();
                modelData.REMARKS = reader["REMARKS"].ToString();
                getId.Add(modelData);
            }
            con.Close();
            return getId;
            
        }

        public Int64 Delete(Int64 slNo, string productCode)
        {
            string query = "DELETE FROM PRODUCT_TRADE_PROGRAM WHERE PRODUCT_CODE='" + productCode + "' AND TRADE_MSL_SLNO='" + slNo + "'";
            if(dbHelper.CmdExecute(query)>0)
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