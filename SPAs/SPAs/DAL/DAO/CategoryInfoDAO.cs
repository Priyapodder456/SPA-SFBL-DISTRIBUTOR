using SPAs.DAL.Gateway;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OracleClient;
using System.Linq;
using System.Web;

namespace SPAs.DAL.DAO
{
    public class CategoryInfoDAO
    {
        IDGenerated idGenerated = new IDGenerated();
        DBConnection dbCon = new DBConnection();
        DBHelper dbHelper = new DBHelper();
        public string maxID { get; set; }
        public List<CategoryInfoModel> GetDataList(string CategoryCode)
        {

            string Qry = "";
            Qry = "SELECT CATEGORY_CODE ,CATEGORY_NAME, CATEGORY_REMARKS FROM CATEGORY_INFO ";
            if (CategoryCode != "" && CategoryCode != null)
            {
                Qry = Qry + " Where UPPER(CATEGORY_NAME) Like UPPER('" + CategoryCode + "%')";
            }
            Qry = Qry + " Order by CATEGORY_CODE";


            DataTable dt = dbHelper.GetDataTable(Qry);
            List<CategoryInfoModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new CategoryInfoModel
                    {
                        CategoryCode = row["CATEGORY_CODE"].ToString(),
                        CategoryName = row["CATEGORY_NAME"].ToString(),
                        CategoryRemarks = row["CATEGORY_REMARKS"].ToString()
                    }).ToList();

            return item;
        }

        public Int64 Save(CategoryInfoModel model)
        {
            if ((model.CategoryCode == "") || (model.CategoryCode == null))
            {
                string getID = idGenerated.getMAXID("SUBSTR(CATEGORY_CODE,-3,3)", "CATEGORY_INFO", "fm000");
                getID = "PC" + getID;
                model.CategoryCode = getID;
                maxID = model.CategoryCode;
                string query = "Insert Into CATEGORY_INFO(CATEGORY_CODE,CATEGORY_NAME,CATEGORY_REMARKS) values('" + model.CategoryCode + "','" + model.CategoryName + "','" + model.CategoryRemarks + "')";
                if (dbHelper.CmdExecute(query) > 0)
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
                maxID = model.CategoryCode;
                string query = "UPDATE CATEGORY_INFO SET CATEGORY_NAME ='" + model.CategoryName + "', CATEGORY_REMARKS = '" + model.CategoryRemarks + "' WHERE CATEGORY_CODE = '" + model.CategoryCode + "'";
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



        public List<CategoryInfoModel> GetAllUserData()
        {
            string query = "SELECT CATEGORY_CODE,CATEGORY_NAME,CATEGORY_REMARKS FROM CATEGORY_INFO";
            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(query, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<CategoryInfoModel> list = new List<CategoryInfoModel>();
            while (reader.Read())
            {
                CategoryInfoModel modelData = new CategoryInfoModel();
                modelData.CategoryCode = reader["CATEGORY_CODE"].ToString();
                modelData.CategoryName = reader["CATEGORY_NAME"].ToString();
                modelData.CategoryRemarks = reader["CATEGORY_REMARKS"].ToString();
                //modelData.Password = reader["PASSWORD"].ToString();
                //modelData.OldPassword = reader["OLD_PASSWORD"].ToString();
                list.Add(modelData);
            }
            con.Close();
            return list;
        }


        public Int64 DeleteData(string CategoryCode)
        {
            string query = "Delete from CATEGORY_INFO where CATEGORY_CODE='" + CategoryCode + "'";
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