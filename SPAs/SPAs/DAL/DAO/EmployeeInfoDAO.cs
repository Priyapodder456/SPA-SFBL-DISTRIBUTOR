using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using SPAs.DAL.DAO;
using SPAs.DAL.Gateway;
using SPAs.Models;
using System.Data.OracleClient;

namespace SPAs.DAL.DAO
{
    public class EmployeeInfoDAO
    {
        DBConnection dbCon = new DBConnection();
        DBHelper dbHelper = new DBHelper();
        IDGenerated idGenerated = new IDGenerated();
        public List<EmployeeInfoModel> GetAllEmployee()
        {
            string Qry = "SELECT EMPLOYEE_CODE,EMPLOYEE_NAME,FATHER_NAME,PRESENT_ADD,PERMANENT_ADD,TO_CHAR(JOINING_DATE,'dd/MM/yyyy')JOINING_DATE, " +
                         "DESIGNATION,CONTACT_NO,EMAIL,REMARKS,(CASE WHEN Status ='A' THEN 'Active' ELSE 'InActive' End) STATUS FROM EMPLOYEE_INFO ORDER BY EMPLOYEE_CODE DESC";
            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(Qry, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<EmployeeInfoModel> getId = new List<EmployeeInfoModel>();
            while (reader.Read())
            {
                EmployeeInfoModel modelData = new EmployeeInfoModel();
                modelData.EMPLOYEE_CODE = reader["EMPLOYEE_CODE"].ToString();
                modelData.EMPLOYEE_NAME = reader["EMPLOYEE_NAME"].ToString();
                modelData.FATHER_NAME = reader["FATHER_NAME"].ToString();
                modelData.PRESENT_ADD = reader["PRESENT_ADD"].ToString();
                modelData.PERMANENT_ADD = reader["PERMANENT_ADD"].ToString();
                modelData.JOINING_DATE = reader["JOINING_DATE"].ToString();
                modelData.DESIGNATION = reader["DESIGNATION"].ToString();
                modelData.CONTACT_NO = reader["CONTACT_NO"].ToString();
                modelData.EMAIL = reader["EMAIL"].ToString();
                modelData.REMARKS = reader["REMARKS"].ToString();
                modelData.STATUS = reader["STATUS"].ToString();
                getId.Add(modelData);
            }
            con.Close();
            return getId;
        }

        public Int64 Save(EmployeeInfoModel model)
        {
            model.EMPLOYEE_CODE = idGenerated.getMAXID("EMPLOYEE_CODE", "EMPLOYEE_INFO", "fm00000000");
            string query = "INSERT INTO EMPLOYEE_INFO(EMPLOYEE_CODE,EMPLOYEE_NAME,FATHER_NAME,PRESENT_ADD,PERMANENT_ADD,JOINING_DATE,DESIGNATION,CONTACT_NO,EMAIL,REMARKS,STATUS) " +
                         "VALUES('" + model.EMPLOYEE_CODE + "','" + model.EMPLOYEE_NAME + "','" + model.FATHER_NAME + "','" + model.PRESENT_ADD + "','" + model.PERMANENT_ADD + "',(TO_DATE('" + model.JOINING_DATE + "','dd/MM/yyyy')), " +
                         "'" + model.DESIGNATION + "','" + model.CONTACT_NO + "','" + model.EMAIL + "','" + model.REMARKS + "','" + model.STATUS + "')";

            if(dbHelper.CmdExecute(query)>0)
            {
                return 0;
            }
            else
            {
                return 1;
            }
        }

        public Int64 Update(EmployeeInfoModel model)
        {
            string query = "UPDATE EMPLOYEE_INFO SET EMPLOYEE_NAME='" + model.EMPLOYEE_NAME + "',FATHER_NAME='" + model.FATHER_NAME + "',PRESENT_ADD='" + model.PRESENT_ADD + "'," +
                           "PERMANENT_ADD='" + model.PERMANENT_ADD + "',JOINING_DATE=(TO_DATE('" + model.JOINING_DATE + "','dd/MM/yyyy')),DESIGNATION='" + model.DESIGNATION + "'," +
                           "CONTACT_NO='" + model.CONTACT_NO + "',EMAIL='" + model.EMAIL + "',REMARKS='" + model.REMARKS + "',STATUS='" + model.STATUS + "' where EMPLOYEE_CODE='"+model.EMPLOYEE_CODE+"'";
            if(dbHelper.CmdExecute(query)>0)
            {
                return 0;
            }
            else
            {
                return 1;
            }
        }

        public Int64 Delete(string employeeCode)
        {
            string query = "DELETE FROM EMPLOYEE_INFO WHERE EMPLOYEE_CODE='" + employeeCode + "'";
            if(dbHelper.CmdExecute(query)>0)
            {
                return 0;
            }
            else
            {
                return 1;
            }
        }

        public Int64 DeleteById(List<string> employeeCode)
        {
            string query = "";
            foreach (var employeeIds in employeeCode)
            {
                query = "DELETE FROM EMPLOYEE_INFO WHERE EMPLOYEE_CODE ='" + employeeIds + "'";
                dbHelper.CmdExecute(query); 
            }

            if (employeeCode.Count()>0)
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