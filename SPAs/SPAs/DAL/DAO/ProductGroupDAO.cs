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
    public class ProductGroupDAO
    {
        IDGenerated idGenerated = new IDGenerated();
        DBConnection dbCon = new DBConnection();
        DBHelper dbHelper = new DBHelper();

        public string maxID { get; set; }


        public List<ProductGroupModel> GetDataList(string GroupCode)
        {

            string Qry = "";
            Qry = "SELECT GROUP_CODE, GROUP_NAME, GROUP_TYPE, GROUP_STATUS, GROUP_REMARKS FROM GROUP_INFO ";
            if (GroupCode != "" && GroupCode != null)
            {
                Qry = Qry + " Where UPPER(GROUP_NAME) Like UPPER('" + GroupCode + "%')";
            }
            Qry = Qry + " Order by GROUP_CODE";


            DataTable dt = dbHelper.GetDataTable(Qry);
            List<ProductGroupModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new ProductGroupModel
                    {
                        GroupCode = row["GROUP_CODE"].ToString(),
                        GroupName = row["GROUP_NAME"].ToString(),
                        GroupType = row["GROUP_TYPE"].ToString(),
                        GroupStatus = row["GROUP_STATUS"].ToString() == "A" ? "Active" : "Inactive",
                        GroupRemarks = row["GROUP_REMARKS"].ToString()
                    }).ToList();

            return item;
        }


        public Int64 Save(ProductGroupModel model)
        {


            if ((model.GroupCode == "") || (model.GroupCode == null))
            {
                string GroupStatus = model.GroupStatus == "Active" ? "A" : "I";
                string getID = idGenerated.getMAXID("SUBSTR(GROUP_CODE,-3,3)", "GROUP_INFO", "fm000");
                getID = "GR" + getID;
                model.GroupCode = getID;
                maxID = model.GroupCode;
                string query = "Insert Into GROUP_INFO(GROUP_CODE,GROUP_NAME,GROUP_TYPE,GROUP_STATUS,GROUP_REMARKS) values('" + model.GroupCode + "','" + model.GroupName + "','" + model.GroupType + "','" + GroupStatus + "','" + model.GroupRemarks + "')";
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
                string GroupStatus = model.GroupStatus == "Active" ? "A" : "I";
                maxID = model.GroupCode;
                string query = "UPDATE GROUP_INFO SET GROUP_NAME ='" + model.GroupName + "', GROUP_TYPE = '" + model.GroupType + "', GROUP_STATUS = '" + GroupStatus + "', GROUP_REMARKS = '" + model.GroupRemarks + "' WHERE GROUP_CODE = '" + model.GroupCode + "'";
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

        public List<ProductGroupModel> GetAllUserData()
        {
            string query = "SELECT GROUP_CODE,GROUP_NAME,GROUP_TYPE,GROUP_STATUS,GROUP_REMARKS FROM GROUP_INFO ";
            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(query, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<ProductGroupModel> list = new List<ProductGroupModel>();
            while (reader.Read())
            {
                ProductGroupModel modelData = new ProductGroupModel();
                modelData.GroupCode = reader["GROUP_CODE"].ToString();
                modelData.GroupName = reader["GROUP_NAME"].ToString();
                modelData.GroupType = reader["GROUP_TYPE"].ToString();
                modelData.GroupStatus = reader["GROUP_STATUS"].ToString() == "A" ? "Active" : "Inactive";
                modelData.GroupRemarks = reader["GROUP_REMARKS"].ToString();
                //modelData.Password = reader["PASSWORD"].ToString();
                //modelData.OldPassword = reader["OLD_PASSWORD"].ToString();
                list.Add(modelData);
            }
            con.Close();
            return list;
        }



        public Int64 DeleteData(string GroupCode)
        {
            string query = "Delete from GROUP_INFO where GROUP_CODE = '" + GroupCode + "'";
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