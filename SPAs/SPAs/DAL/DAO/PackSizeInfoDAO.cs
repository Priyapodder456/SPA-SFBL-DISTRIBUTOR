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
    public class PackSizeInfoDAO
    {
        IDGenerated idGenerated = new IDGenerated();
        DBConnection dbCon = new DBConnection();
        DBHelper dbHelper = new DBHelper();
       

        public string maxID { get; set; }


        public List<PackSizeInfoModel> GetDataList( string PackCode)
        {
           
            string Qry = "";
            Qry = "SELECT P_CODE ,P_NAME, Remarks FROM PACK_SIZE ";
            if (PackCode != "" && PackCode != null)
            {
                Qry = Qry + " Where UPPER(P_NAME) Like UPPER('" + PackCode + "%')";
            }
            Qry = Qry + " Order by P_CODE";


            DataTable dt = dbHelper.GetDataTable(Qry);
            List<PackSizeInfoModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new PackSizeInfoModel
                    {
                        PackCode = row["P_CODE"].ToString(),
                        PackName = row["P_NAME"].ToString(),
                        Remarks = row["Remarks"].ToString()
                    }).ToList();

            return item;
        }

        public Int64 Save(PackSizeInfoModel model)
        {


            if ((model.PackCode == "") || (model.PackCode == null))
            {
                string getID = idGenerated.getMAXID("SUBSTR(P_CODE,-3,3)", "PACK_SIZE", "fm000");
                getID = "PS" + getID;
                model.PackCode = getID;
                maxID = model.PackCode;
                string query = "Insert Into PACK_SIZE(P_CODE,P_NAME,Remarks) values('" + model.PackCode + "','" + model.PackName + "','" + model.Remarks + "')";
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
                maxID = model.PackCode;
                string query = "UPDATE PACK_SIZE SET P_NAME ='" + model.PackName + "', Remarks = '" + model.Remarks + "' WHERE P_CODE = '" + model.PackCode + "'";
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
       
 



        public List<PackSizeInfoModel> GetAllUserData()
        {
            string query = "SELECT P_CODE,P_NAME,Remarks FROM PACK_SIZE";
            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(query, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<PackSizeInfoModel> list = new List<PackSizeInfoModel>();
            while (reader.Read())
            {
                PackSizeInfoModel modelData = new PackSizeInfoModel();
                modelData.PackCode = reader["P_CODE"].ToString();
                modelData.PackName = reader["P_NAME"].ToString();
                modelData.Remarks = reader["Remarks"].ToString();
                //modelData.Password = reader["PASSWORD"].ToString();
                //modelData.OldPassword = reader["OLD_PASSWORD"].ToString();
                list.Add(modelData);
            }
            con.Close();
            return list;
        }


        public Int64 DeleteData(string packCode)
        {
            string query = "Delete from PACK_SIZE where P_CODE='" + packCode + "'";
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