using SPAs.DAL.Common;
using SPAs.DAL.Gateway;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Data.OracleClient;
using System.Linq;
using System.Web;

namespace SPAs.DAL.DAO
{

    public class UserCreationDAO
    {

        DBConnection dbCon = new DBConnection();
        DBHelper dbHelper = new DBHelper();
        string code = string.Empty;

        public string Code()
        {
            return code;
        }

        public List<UserCreationVM> GetCustomer(string TypeCode)
        {
            TypeCode = (TypeCode == null || TypeCode=="") ? HttpContext.Current.Session["TypeCode"].ToString() : TypeCode;


            string Qry1 = " Select ' ' CUSTOMER_CODE,'0' CUSTOMER_NAME,'0' CUSTOMER_ADDRESS,'0' TYPE,'0' TYPE_NAME from dual";
            string Qry2 = "Select CUSTOMER_CODE,CUSTOMER_NAME||' | '|| CUSTOMER_CODE CUSTOMER_NAME,CUSTOMER_ADDRESS, TYPE,TYPE_NAME  from VW_ALL_USER_INFO ";
            if (HttpContext.Current.Session["TypeCode"].ToString() == "D")
            {
                Qry2 = Qry2 + " Where TYPE='" + HttpContext.Current.Session["TypeCode"].ToString() + "' And CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'";
            }
            else if (HttpContext.Current.Session["TypeCode"].ToString() != "D" && TypeCode != null)
            {
                Qry2 = Qry2 + "  Where TYPE='" + TypeCode + "' ";
            }
            string Qry = "Select a.CUSTOMER_CODE,a.CUSTOMER_NAME,a.CUSTOMER_ADDRESS,a.TYPE,a.TYPE_NAME from (" + Qry1 + " Union all " + Qry2 + ") a Order by CASE WHEN a.Type='0' THEN 1 ELSE 2 END";
            
            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(Qry, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<UserCreationVM> getId = new List<UserCreationVM>();
            while (reader.Read())
            {
                UserCreationVM modelData = new UserCreationVM();
                modelData.CustomerCode = reader["CUSTOMER_CODE"].ToString();
                modelData.CustomerName = reader["CUSTOMER_NAME"].ToString();
                modelData.Address = reader["CUSTOMER_ADDRESS"].ToString();
                getId.Add(modelData);
            }
            con.Close();
            return getId;
        }
        public List<UserCreationVM> GetAllCustomer()
        {

            string Qry = "Select CUSTOMER_CODE,CUSTOMER_NAME||' | '|| CUSTOMER_CODE CUSTOMER_NAME,CUSTOMER_ADDRESS, TYPE,TYPE_NAME  from VW_ALL_USER_INFO   Order by customer_name ";
            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(Qry, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<UserCreationVM> getId = new List<UserCreationVM>();
            while (reader.Read())
            {
                UserCreationVM modelData = new UserCreationVM();
                modelData.CustomerCode = reader["CUSTOMER_CODE"].ToString();
                modelData.CustomerName = reader["CUSTOMER_NAME"].ToString();
                modelData.Address = reader["CUSTOMER_ADDRESS"].ToString();
                getId.Add(modelData);
            }
            con.Close();
            return getId;
        }

        public Int64 SaveUpdateData(UserCreationVM model)
        {
            Int64 saveStaus = 0;
            string RoleQry = "Select ROLE_ID from SA_ROLE Where ROLE_NAME='" + model.TypeCode + "' ";
            string DistributorRole = model.TypeCode == "D" ? "30" : dbHelper.GetValue(RoleQry);

            string RoleID = (model.TypeCode == "Z" || model.TypeCode == "A" || model.TypeCode == "R" || model.TypeCode == "T") ? "10" : DistributorRole;
           
            if (model.OldPassword == null)
            {
                string query = "Insert Into SA_USER(USER_ID,PASSWORD,OLD_PASSWORD,IS_ACTIVE,ROLE_ID,MENU_TERMINAL_CODE,TYPE_CODE,USER_ACT,PASS_ACT) values('" + EncryptorDecryptor.Encrypt(model.UserID) + "','" + EncryptorDecryptor.Encrypt(model.Password) + "','','True','" + RoleID + "','" + model.CustomerCode + "','" + model.TypeCode + "','" +model.UserID + "','" + model.Password + "')";
                if(dbHelper.CmdExecute(query)>0)
                {
                    return 0;
                }
            }
            else
            {
                string query = "Update SA_USER set PASSWORD='" + EncryptorDecryptor.Encrypt(model.Password) + "',OLD_PASSWORD='" + EncryptorDecryptor.Encrypt(model.OldPassword) + "',IS_ACTIVE='" + model.Status + "' Where  MENU_TERMINAL_CODE='" + model.CustomerCode + "' and USER_ID='" + EncryptorDecryptor.Encrypt(model.UserID) + "' and TYPE_CODE='" + model.TypeCode + "'";
                if(dbHelper.CmdExecute(query)>0)
                {
                    return 0;
                }
            }
            return saveStaus;
        }

     


        public Int64 DeleteUser(string userId)
        {
            Int64 deleteStatus = 0;
            string query = "Delete from SA_USER where USER_ID='" + EncryptorDecryptor.Encrypt(userId) + "'";

            string pv = EncryptorDecryptor.Decrypt("xZfdiQnn4mx3s2V3+0b+GA==");

            if (dbHelper.CmdExecute(query) > 0)
            {
                return 0;
            }
            return deleteStatus;
        }

        public string ForgotPassword(string customerCode, string userId)
        {
            string query = "Select PASSWORD from user_login_info where  CUSTOMER_CODE='" + customerCode + "' and user_id='" + EncryptorDecryptor.Encrypt(userId) + "'";
            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(query, con);
            OracleDataReader reader = cmd.ExecuteReader();
            string retrivedPassword = "";
            while (reader.Read())
            {
                retrivedPassword =EncryptorDecryptor.Decrypt(reader["PASSWORD"].ToString());
            }
            con.Close();
            return retrivedPassword;
        }

      
        public List<UserCreationVM> GetUserData()
        {
            string query = "Select u.MENU_TERMINAL_CODE,c.customer_name,u.USER_ID,c.CUSTOMER_ADDRESS,u.PASSWORD,u.old_password,u.Type_Code,c.Type_NAME,u.ROLE_ID, u.IS_ACTIVE ,u.USER_ACT,u.PASS_ACT FROM SA_USER u,VW_ALL_USER_INFO c Where u.MENU_TERMINAL_CODE=c.CUSTOMER_CODE(+) and u.Type_Code=c.Type(+) ";

            if (HttpContext.Current.Session["TypeCode"].ToString() == "D")
            {
                query = query + " and u.MENU_TERMINAL_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "' and IS_ACTIVE='True'";
            }
            if (HttpContext.Current.Session["TypeCode"].ToString() == "UM")
            {
                query = query + " and u.MENU_TERMINAL_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "' and IS_ACTIVE='True'";
            }  
            else
            {
                query = query + " and u.ROLE_ID >=" + HttpContext.Current.Session["RoleID"].ToString() + "";
            }
            query = query + " Order by To_Number(u.ROLE_ID),u.MENU_TERMINAL_CODE";


            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(query, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<UserCreationVM> getId = new List<UserCreationVM>();
            while (reader.Read())
            {
                UserCreationVM modelData = new UserCreationVM();
                modelData.TypeCode = reader["Type_Code"].ToString();
                modelData.TypeName = reader["Type_NAME"].ToString();
                modelData.CustomerCode = reader["MENU_TERMINAL_CODE"].ToString();
                modelData.CustomerName = reader["CUSTOMER_NAME"].ToString();
                modelData.Address = reader["CUSTOMER_ADDRESS"].ToString();
                modelData.UserID = EncryptorDecryptor.Decrypt(reader["USER_ID"].ToString());
                modelData.Password = EncryptorDecryptor.Decrypt(reader["PASSWORD"].ToString());
                modelData.OldPassword = reader["OLD_PASSWORD"].ToString();
                modelData.RoleID = reader["ROLE_ID"].ToString();
                modelData.Status = reader["IS_ACTIVE"].ToString();
                   if (modelData.Status == "True")
                    { modelData.Status = "Active"; }
                else { modelData.Status = "Inactive"; }
                modelData.USER_ACT = reader["USER_ACT"].ToString();
                modelData.PASS_ACT = reader["PASS_ACT"].ToString();

                getId.Add(modelData);
            }
            con.Close();
            return getId;
        }
       




        public List<UserCreationVM> GetTypeList()
        {
            string Qry = "Select distinct TYPE,TYPE_NAME  from VW_ALL_USER_INFO";

            if (HttpContext.Current.Session["TypeCode"].ToString() == "D")
            {
                Qry = Qry + " Where TYPE='" + HttpContext.Current.Session["TypeCode"].ToString() + "'";
            }
           
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<UserCreationVM> item;

            item = (from DataRow row in dt.Rows
                    select new UserCreationVM
                    {
                        TypeCode = row["TYPE"].ToString(),
                        TypeName = row["TYPE_NAME"].ToString(),                       

                    }).ToList();
            return item;
        }





    }
}      