using SPAs.DAL.Gateway;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace SPAs.DAL.DAO
{
    public class BankInfoDAO
    {
        IDGenerated idGenerated = new IDGenerated();
        DBConnection dbCon = new DBConnection();
        DBHelper dbHelper = new DBHelper();

        public string maxID { get; set; }

        public List<BankInfoModel> GetDataList(string bankCode) 
        {
            string Qry ="";
            Qry = "SELECT BANK_CODE ,BANK_NAME FROM BANK_INFO "; 

            if(bankCode != "" && bankCode != null)
            {
                Qry = Qry + "WHERE UPPER(BANK_NAME) LIKE UPPER('" + bankCode + "%')"; 
            }

            Qry = Qry + "ORDER BY BANK_CODE";

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<BankInfoModel> item;
            item = (from DataRow row in dt.Rows select new BankInfoModel
           {
               BankCode = row["BANK_CODE"].ToString(),
               BankName = row["BANK_NAME"].ToString()
           }).ToList();

            return item;
        }

        public Int64 Save(BankInfoModel bankInfoModel)
        {
            if ((bankInfoModel.BankCode == "")||(bankInfoModel.BankCode == null))
            {
                string getId = idGenerated.getMAXID("SUBSTR(BANK_CODE,-4,6)","BANK_INFO","fm0000");
                getId = "BA" + getId;
                bankInfoModel.BankCode = getId;
                maxID = bankInfoModel.BankCode;
                string qry = "INSERT INTO BANK_INFO (BANK_CODE,BANK_NAME) VALUES('" + bankInfoModel.BankCode + "', '" + bankInfoModel.BankName + "')";
                if(dbHelper.CmdExecute(qry) > 0)
                {
                    return 0;
                }
                else 
                {
                    return 1;
                }
            }
            else 
            {
                maxID = bankInfoModel.BankCode;
                string qry = "UPDATE BANK_INFO SET BANK_NAME = '" + bankInfoModel.BankName + "' WHERE BANK_CODE = '" + bankInfoModel.BankCode + "'";
                if(dbHelper.CmdExecute(qry)>0)
                {
                    return 0;
                }
                else
                {
                    return 1;
                }
            }
        }

        public Int64 DeleteRow(string bankCode)
        {
            string qry = "DELETE FROM BANK_INFO WHERE BANK_CODE = '" + bankCode + "' ";
            if(dbHelper.CmdExecute(qry)>0)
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