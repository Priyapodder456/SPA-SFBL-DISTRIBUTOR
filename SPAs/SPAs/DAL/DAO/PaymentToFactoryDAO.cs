using SPAs.DAL.Gateway;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Data.OracleClient;
using System.Linq;
using System.Web;

namespace SPAs.DAL.DAO
{
    public class PaymentToFactoryDAO
    {
        DBConnection dbCon = new DBConnection();
        DBHelper dbHelper = new DBHelper();
        public bool Save(PaymentToFactoryModel model)
        {
            bool isTrue = true;
            string query = "INSERT INTO DISTRIBUTOR_PAYMENT(PAYMENT_SLNO,DISTRIBUTOR_CODE,PAYMENT_DATE,PAYMENT_MODE,TRANSIT_MODE,DOCUMENT_NO,MATURITY_DATE,DESTINATION,DEPOSITE_DATE,ISSUE_BANK, " +
                         "ISSUE_SLIP_NO,DRAWN_BANK,MEMO_CHARGE,PAYMENT_AMT,OTHER_CHARGE) VALUES('" + model.SlNo + "','" + model.DistributorCode + "',TO_DATE('" + model.PaymentDate + "','dd/MM/yyyy'), " +
                         "'" + model.PaymentMode + "','" + model.TransitMode + "','" + model.DocumentNo + "',TO_DATE('" + model.MaturityDate + "','dd/MM/yyyy'),'" + model.Destination + "', " +
                         "TO_DATE('" + model.DepositDate + "','dd/MM/yyyy'),'" + model.IssueBank + "','" + model.IssueSlipNo + "','" + model.DrawnBank + "','" + model.MemoCharge + "', " +
                         "'" + model.PaymentAmount + "','" + model.OtherCharge + "')";


            if(dbHelper.CmdExecute(query)>0)
            {
                return isTrue;
            }
            return false;
        }

        public bool Update(PaymentToFactoryModel model)
        {
            string query = "UPDATE DISTRIBUTOR_PAYMENT SET PAYMENT_DATE=TO_DATE('" + model.PaymentDate + "','dd/MM/yyyy'),PAYMENT_MODE='" + model.PaymentMode + "',TRANSIT_MODE='" + model.TransitMode + "', DOCUMENT_NO='" + model.DocumentNo + "', " +
                         "MATURITY_DATE=TO_DATE('" + model.MaturityDate + "','dd/MM/yyyy'),DESTINATION='" + model.Destination + "',DEPOSITE_DATE=TO_DATE('" + model.DepositDate + "','dd/MM/yyyy'),ISSUE_BANK='" + model.IssueBank + "',ISSUE_SLIP_NO='" + model.IssueSlipNo + "', " +
                         "DRAWN_BANK='" + model.DrawnBank + "',MEMO_CHARGE='" + model.MemoCharge + "',PAYMENT_AMT='" + model.PaymentAmount + "',OTHER_CHARGE='" + model.OtherCharge + "' " +
                         "WHERE PAYMENT_SLNO='" + model.SlNo + "' AND DISTRIBUTOR_CODE='" + model.DistributorCode + "'";

            if (dbHelper.CmdExecute(query)>0)
            {
                return true;
            }
            return false;
        }

        public bool Delete(Int64? slNo)
        {
            string query = "DELETE FROM DISTRIBUTOR_PAYMENT WHERE PAYMENT_SLNO='" + slNo + "'";
            if(dbHelper.CmdExecute(query)>0)
            {
                return true;
            }
            return false;
        }

        public List<PaymentToFactoryModel> PaymentList(string customerCode,string payDate)
        {
            string query = "SELECT PAYMENT_SLNO,DISTRIBUTOR_CODE,TO_CHAR(PAYMENT_DATE,'dd/MM/yyyy')PAYMENT_DATE,PAYMENT_MODE,TRANSIT_MODE,DOCUMENT_NO,TO_CHAR(MATURITY_DATE,'dd/MM/yyyy')MATURITY_DATE ,DESTINATION, " +
                          "TO_CHAR(DEPOSITE_DATE,'dd/MM/yyyy')DEPOSITE_DATE ,ISSUE_BANK,ISSUE_SLIP_NO,DRAWN_BANK,MEMO_CHARGE,PAYMENT_AMT,OTHER_CHARGE FROM DISTRIBUTOR_PAYMENT WHERE " +
                          " DISTRIBUTOR_CODE='" + customerCode + "' AND TO_CHAR(PAYMENT_DATE,'dd/MM/yyyy')='" +payDate + "'";

            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(query, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<PaymentToFactoryModel> getId = new List<PaymentToFactoryModel>();

            while(reader.Read())
            {
                PaymentToFactoryModel model = new PaymentToFactoryModel();
                model.SlNo = reader.GetInt64(0);
                model.DistributorCode = reader["DISTRIBUTOR_CODE"].ToString();
                model.PaymentDate = reader["PAYMENT_DATE"].ToString();
                model.PaymentMode = reader["PAYMENT_MODE"].ToString();
                model.TransitMode = reader["TRANSIT_MODE"].ToString();
                model.DocumentNo = reader["DOCUMENT_NO"].ToString();
                model.MaturityDate = reader["MATURITY_DATE"].ToString();
                model.Destination = reader["DESTINATION"].ToString();
                model.DepositDate = reader["DEPOSITE_DATE"].ToString();
                model.IssueBank = reader["ISSUE_BANK"].ToString();
                model.IssueSlipNo = reader["ISSUE_SLIP_NO"].ToString();
                model.DrawnBank = reader["DRAWN_BANK"].ToString();
                model.MemoCharge = reader.GetDecimal(12);
                model.PaymentAmount = reader.GetDecimal(13);
                model.OtherCharge = reader.GetDecimal(14);

                getId.Add(model);
            }
            con.Close();
            return getId;
        }
        //List Of Bank-Branch Information
        public List<BranchInfoModel> BranchInfo()
        {
            string query = "SELECT BRANCH_CODE,(BANK_NAME||' | ' || BRANCH_NAME) BRANCH_NAME FROM BRANCH_INFO BR, BANK_INFO BA WHERE BR.BANK_CODE = BA.BANK_CODE";
            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(query, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<BranchInfoModel> getId = new List<BranchInfoModel>();
            while(reader.Read())
            {
                BranchInfoModel model = new BranchInfoModel();
                model.BRANCH_CODE = reader["BRANCH_CODE"].ToString();
                model.BRANCH_NAME = reader["BRANCH_NAME"].ToString();
                getId.Add(model);
            }
            con.Close();
            return getId;
        }
    }
}