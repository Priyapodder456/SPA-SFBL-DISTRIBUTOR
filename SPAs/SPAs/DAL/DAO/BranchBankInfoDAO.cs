using SPAs.DAL.Gateway;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace SPAs.DAL.DAO
{
    public class BranchBankInfoDAO
    {
        IDGenerated idGenerated = new IDGenerated();
        DBConnection dbCon = new DBConnection();
        DBHelper dbHelper = new DBHelper();

        public string maxID { get; set; }

        public List<BranchBankInfoModel> GetDataList(string bankCode) 
        {
            string Qry = "";
            Qry = "SELECT BANK_CODE, BANK_NAME FROM BANK_INFO ";
            if (bankCode != "" && bankCode != null)
            {
                Qry = Qry + "WHERE UPPER(BANK_NAME) LIKE UPPER('" + bankCode + "%')";
            }

            Qry = Qry + "ORDER BY BANK_NAME";

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<BranchBankInfoModel> item;
            item = (from DataRow row in dt.Rows
                    select new BranchBankInfoModel
                    {
                        BankCode = row["BANK_CODE"].ToString(),
                        BankName = row["BANK_NAME"].ToString()
                    }).ToList();

            return item;
        }

        public Int64 Save(BranchBankInfoModel model)
        {
            if ((model.BranchCode == "") || (model.BranchCode == null)) 
            {
                string Status = model.Status == "Active" ? "A" : "I";
                string getId = idGenerated.getMAXID("SUBSTR(BRANCH_CODE,-4,6)", "BRANCH_INFO", "fm0000");
                getId = "BR" + getId;
                model.BranchCode = getId;
                maxID = model.BranchCode;
                string qry = "INSERT INTO BRANCH_INFO VALUES ('" + model.BankCode + "', '" + model.BranchCode + "', '" + model.BranchName + "' , '" + model.BranchAddress + "', '" + Status + "' )";
                if (dbHelper.CmdExecute(qry) > 0) 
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
                string Status = model.Status == "Active" ? "A" : "I";
                maxID = model.BranchCode;
                string qry = "UPDATE BRANCH_INFO SET BANK_CODE = '" + model.BankCode + "', BRANCH_NAME = '" + model.BranchName + "', ADDRESS = '" + model.BranchAddress + "', STATUS = '" + Status + "' WHERE BRANCH_CODE = '"+model.BranchCode+ "'" ;
                if (dbHelper.CmdExecute(qry) > 0) 
                {
                    return 0;
                }
                else
                {
                    return 1;
                }
            }
        }

        public List<BranchBankInfoModel> GetAllDataList(string branchCode)
        {
           
            string Qry = "";
            Qry = "SELECT * FROM BRANCH_INFO ";
            if (branchCode != "" && branchCode != null)
            {
                Qry = Qry + "WHERE UPPER(BRANCH_NAME) LIKE UPPER('" + branchCode + "%') ";
            }

            Qry = Qry + "ORDER BY BRANCH_CODE ";

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<BranchBankInfoModel> item;
            item = (from DataRow row in dt.Rows
                    select new BranchBankInfoModel
                    {
                        BankCode = row["BANK_CODE"].ToString(),
                        BranchCode = row["BRANCH_CODE"].ToString(),
                        BranchName = row["BRANCH_NAME"].ToString(),
                        BranchAddress = row["ADDRESS"].ToString(),
                        Status = row["STATUS"].ToString()=="A"?"Active":"Inactive"

                    }).ToList();

            return item;
                        
        }

        public Int64 DeleteRow(string branchCode)
        {
            string Qry = "";
            Qry = "DELETE FROM BRANCH_INFO WHERE BRANCH_CODE = '" + branchCode + "'";
            if (dbHelper.CmdExecute(Qry) > 0) 
            {
                return 0;
            }
            else
            {
                return 1;
            }
        }

        public List<BranchBankInfoModel> GetLoadData()
        {
            string Qry = "";
            //Qry = "SELECT * FROM BRANCH_INFO ORDER BY BRANCH_CODE ";
            Qry = "SELECT BANK_INFO.BANK_NAME, BANK_INFO.BANK_CODE, BRANCH_INFO.BANK_CODE,BRANCH_INFO.BRANCH_CODE,BRANCH_INFO.BRANCH_NAME,BRANCH_INFO.ADDRESS,BRANCH_INFO.STATUS FROM BANK_INFO, BRANCH_INFO WHERE BANK_INFO.BANK_CODE = BRANCH_INFO.BANK_CODE ORDER BY BRANCH_INFO.BRANCH_CODE  ";
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<BranchBankInfoModel> item;
            item = (from DataRow row in dt.Rows
                    select new BranchBankInfoModel
                    {
                        BankCode = row["BANK_CODE"].ToString(),
                        BankName = row["BANK_NAME"].ToString(),
                        BranchCode = row["BRANCH_CODE"].ToString(),
                        BranchName = row["BRANCH_NAME"].ToString(),
                        BranchAddress = row["ADDRESS"].ToString(),
                        Status = row["STATUS"].ToString() == "A" ? "Active" : "Inactive"

                    }).ToList();

            return item;  
                        
        }
    }
}