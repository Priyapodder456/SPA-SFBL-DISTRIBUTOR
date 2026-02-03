using SPAs.DAL.Common;
using SPAs.DAL.Gateway;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Data.OracleClient;
using System.Linq;
using System.Web;

namespace SPAs.DAL.DAO
{
    public class LoginRegistrationDAO
    {

        DBHelper dbHelper = new DBHelper();
        DBConnection dbConnection = new DBConnection();


        public List<LoginRegistrationModel> CheckAuthirizedUser()
        {

            string query = @"Select u.MENU_TERMINAL_CODE,c.CUSTOMER_NAME,u.USER_ID,c.CUSTOMER_ADDRESS,u.PASSWORD,u.OLD_PASSWORD,u.Type_CODE,c.Type_NAME,u.ROLE_ID,D.ROLE_NAME 
                            FROM SA_USER u INNER JOIN VW_ALL_USER_INFO c 
                            ON u.MENU_TERMINAL_CODE=c.CUSTOMER_CODE AND U.TYPE_CODE=c.Type  AND u.IS_ACTIVE='True'
                            INNER JOIN SA_ROLE d ON u.ROLE_ID=d.ROLE_ID";


            OracleConnection con = new OracleConnection(dbConnection.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(query, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<LoginRegistrationModel> getId = new List<LoginRegistrationModel>();
            while (reader.Read())
            {
                LoginRegistrationModel modelData = new LoginRegistrationModel();
                modelData.UserID = reader["USER_ID"].ToString();
                modelData.Password = reader["PASSWORD"].ToString();             
                modelData.CustomerCode = reader["MENU_TERMINAL_CODE"].ToString();
                modelData.CustomerName = reader["CUSTOMER_NAME"].ToString();
                modelData.Address = reader["CUSTOMER_ADDRESS"].ToString();
                modelData.TypeCode = reader["Type_CODE"].ToString();
                modelData.TypeName = reader["Type_NAME"].ToString();
                modelData.RoleID = reader["ROLE_ID"].ToString();


                modelData.RoleName = reader["ROLE_NAME"].ToString();

                getId.Add(modelData);
            }
            con.Close();
            return getId;
        }

        public string ForgotPassword(string CustomerCode, string UserID)
        {
            string query = "Select Password from Sa_User Where MENU_TERMINAL_CODE='" + CustomerCode + "' and User_ID='" + EncryptorDecryptor.Encrypt(UserID) + "'";
            OracleConnection con = new OracleConnection(dbConnection.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(query, con);
            OracleDataReader reader = cmd.ExecuteReader();
            string retrivedPassword = "";
            while (reader.Read())
            {
                retrivedPassword = EncryptorDecryptor.Decrypt(reader["Password"].ToString());
            }
            con.Close();
            return retrivedPassword;
        }
    }
}