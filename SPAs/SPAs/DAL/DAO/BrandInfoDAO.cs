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
    public class BrandInfoDAO
    {
         IDGenerated idGenerated = new IDGenerated();
        DBConnection dbCon = new DBConnection();
        DBHelper dbHelper = new DBHelper();
        public string maxID { get; set; }
        public List<BrandInfoModel> GetDataList(string BrandCode)
        {

            string Qry = "";
            Qry = "SELECT BRAND_CODE, BRAND_NAME, BRAND_TYPE, BRAND_STATUS, BRAND_REMARKS FROM BRAND_INFO ";
            if (BrandCode != "" && BrandCode != null)
            {
                Qry = Qry + " Where UPPER(BRAND_NAME) Like UPPER('" + BrandCode + "%')";
            }
            Qry = Qry + " Order by BRAND_CODE";


            DataTable dt = dbHelper.GetDataTable(Qry);
            List<BrandInfoModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new BrandInfoModel
                    {
                        BrandCode = row["BRAND_CODE"].ToString(),
                        BrandName = row["BRAND_NAME"].ToString(),
                        BrandType = row["BRAND_TYPE"].ToString(),
                        BrandStatus = row["BRAND_STATUS"].ToString() == "A" ? "Active" : "Inactive",
                        BrandRemarks = row["BRAND_REMARKS"].ToString()
                    }).ToList();

            return item;
        }

        public Int64 Save(BrandInfoModel model)
        {


            if ((model.BrandCode == "") || (model.BrandCode == null))
            {
                string BrandStatus = model.BrandStatus == "Active" ? "A" : "I";
                string getID = idGenerated.getMAXID("SUBSTR(BRAND_CODE,-3,3)", "BRAND_INFO", "fm000");
                getID = "BN" + getID;
                model.BrandCode = getID;
                maxID = model.BrandCode;
                string query = "Insert Into BRAND_INFO(BRAND_CODE,BRAND_NAME,BRAND_TYPE,BRAND_STATUS,BRAND_REMARKS) values('" + model.BrandCode + "','" + model.BrandName + "','" + model.BrandType + "','"+BrandStatus+"','"+model.BrandRemarks+"')";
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
                string BrandStatus = model.BrandStatus == "Active" ? "A" : "I";
                maxID = model.BrandCode;
                string query = "UPDATE BRAND_INFO SET BRAND_NAME ='" + model.BrandName + "', BRAND_TYPE = '" + model.BrandType + "', BRAND_STATUS = '" + BrandStatus + "', BRAND_REMARKS = '" + model.BrandRemarks + "' WHERE BRAND_CODE = '" + model.BrandCode + "'";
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



        public List<BrandInfoModel> GetAllUserData()
        {
            string query = "SELECT BRAND_CODE,BRAND_NAME,BRAND_TYPE,BRAND_STATUS,BRAND_REMARKS FROM BRAND_INFO ";
            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(query, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<BrandInfoModel> list = new List<BrandInfoModel>();
            while (reader.Read())
            {
                BrandInfoModel modelData = new BrandInfoModel();
                modelData.BrandCode = reader["BRAND_CODE"].ToString();
                modelData.BrandName = reader["BRAND_NAME"].ToString();
                modelData.BrandType = reader["BRAND_TYPE"].ToString();
                modelData.BrandStatus = reader["BRAND_STATUS"].ToString() == "A" ? "Active" : "Inactive";
                modelData.BrandRemarks = reader["BRAND_REMARKS"].ToString() ;
                //modelData.Password = reader["PASSWORD"].ToString();
                //modelData.OldPassword = reader["OLD_PASSWORD"].ToString();
                list.Add(modelData);
            }
            con.Close();
            return list;
        }


        public Int64 DeleteData(string BrandCode)
        {
            string query = "Delete from BRAND_INFO where BRAND_CODE = '" + BrandCode + "'";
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
    