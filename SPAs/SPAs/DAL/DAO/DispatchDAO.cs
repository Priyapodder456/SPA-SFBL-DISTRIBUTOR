using SPAs.DAL.Common;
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
    public class DispatchDAO
    {
        DBConnection dbCon = new DBConnection();
        DBHelper dbHelper = new DBHelper();
        IDGenerated idGenerated = new IDGenerated();
        DateFormate dateFormate = new DateFormate();
        public string GetmstID { set; get; }
        
        public bool Save(DispatchMstModel model)
        {
            bool isTrue = false;

            if (IsExistsMST(model.DispatchDate, model.Employee))
            {
                if (model.DispatchDetails != null)
                {
                    foreach (var details in model.DispatchDetails)
                    {
                        if (Convert.ToDecimal(details.TotalQty) > 0)
                        {
                            model.DispatchMstSlNo = GetmstID;

                            if (IsExistsDTL(GetmstID, details.ProductCode))
                            {//IMS_SALES_QTY,IMS_BONUS_QTY
                                string queryDtl = "Update DISPATCH_DTL Set DISPATCH_QTY=" + details.TotalQty + ",IMS_SALES_QTY=" + details.IMSQtyWithoutBonus + ", IMS_BONUS_QTY=" + details.IMSBonusQty + " Where DISPATCH_MST_SLNO=" + GetmstID + " And PRODUCT_CODE='" + details.ProductCode + "'";
                                dbHelper.CmdExecute(queryDtl);
                                isTrue = true;
                            }
                            else
                            {
                                details.DispatchDtlSlNo = idGenerated.getMAXSL("DISPATCH_DTL_SLNO", "DISPATCH_DTL").ToString();
                                string queryDtl = "INSERT INTO DISPATCH_DTL(DISPATCH_DTL_SLNO,DISPATCH_MST_SLNO,PRODUCT_CODE,DISPATCH_QTY,IMS_SALES_QTY,IMS_BONUS_QTY) " +
                                    " VALUES(" + details.DispatchDtlSlNo + "," + GetmstID + ",'" + details.ProductCode + "'," + details.TotalQty + "," + details.IMSQtyWithoutBonus + "," + details.IMSBonusQty + ")";
                                dbHelper.CmdExecute(queryDtl);
                                isTrue = true;
                            }
                           
                        
                        }
                    }
                }
            }
            else
            {
   
    
                model.DispatchMstSlNo = idGenerated.getMAXSL("DISPATCH_MST_SLNO", "DISPATCH_MST").ToString();
                string queryMst = "INSERT INTO DISPATCH_MST(DISPATCH_MST_SLNO,DISPATCH_DATE,CUSTOMER_CODE,REMARKS,EMPLOYEE_CODE,ROUTE_CODE) VALUES(" + model.DispatchMstSlNo + ",TO_DATE('" + model.DispatchDate + "','dd/MM/yyyy'),'" + HttpContext.Current.Session["DistributorCode"].ToString() + "','" + model.Remarks + "','" + model.Employee + "','" + model.RouteCode + "')";

                if (model.DispatchDetails != null)
                {
                    dbHelper.CmdExecute(queryMst);
                    foreach (var details in model.DispatchDetails)
                    {
                        if (Convert.ToDecimal(details.TotalQty) > 0)
                        {
                            details.DispatchDtlSlNo = idGenerated.getMAXSL("DISPATCH_DTL_SLNO", "DISPATCH_DTL").ToString();
                            string queryDtl = "INSERT INTO DISPATCH_DTL(DISPATCH_DTL_SLNO,DISPATCH_MST_SLNO,PRODUCT_CODE,DISPATCH_QTY,IMS_SALES_QTY,IMS_BONUS_QTY) " +
                                " VALUES(" + details.DispatchDtlSlNo + ", " + model.DispatchMstSlNo + ",'" + details.ProductCode + "'," + details.TotalQty + "," + details.IMSQtyWithoutBonus + "," + details.IMSBonusQty + ")";
                            dbHelper.CmdExecute(queryDtl);
                            isTrue = true;
                        }
                    }
                }

            }

            return isTrue;
        }

        private bool IsExistsDTL(string GetmstID, string ProductCode)
        {
            bool isTrue = false;
            string Qry = "Select * from DISPATCH_DTL Where DISPATCH_MST_SLNO=" + GetmstID + " AND PRODUCT_CODE='" + ProductCode + "'";
            DataTable dt = dbHelper.GetDataTable(Qry);
            if (dt.Rows.Count > 0)
            {              
                isTrue = true;
            }
            return isTrue;
        }
        private bool IsExistsMST(string DispatchDate, string SRCode)
        {
            bool isTrue = false;
            string Qry = "Select DISPATCH_MST_SLNO from DISPATCH_MST Where dispatch_date='" + dateFormate.StringDateDdMonYYYY(DispatchDate) + "' AND EMPLOYEE_CODE='" + SRCode + "'";
            DataTable dt = dbHelper.GetDataTable(Qry);
            if (dt.Rows.Count > 0)
            {
                GetmstID = dt.Rows[0][0].ToString();
                isTrue = true;
            }
            return isTrue;
        }
        public bool CheckDispatch(DispatchMstModel model)
        {
            foreach (var detail in model.DispatchDetails)
            {
                string Qry = "select * from DISPATCH_ISSUE where product_code ='" + detail.ProductCode + "' and CUSTOMER_CODE ='" + HttpContext.Current.Session["DistributorCode"].ToString() + "' and dispatch_date='" + dateFormate.StringDateDdMonYYYY(model.DispatchDate) + "'";

                DataTable dt = dbHelper.GetDataTable(Qry);
                if(dt.Rows.Count>0)
                {
                    return true;
                }
               
            }
            return false;
        }

        public DispatchMstModel GetCustomerDatewiseDispatchData(string DispatchDate, string SRCode)
        {
            string query = "SELECT DISPATCH_MST_SLNO,REMARKS,EMPLOYEE_CODE,ROUTE_CODE FROM DISPATCH_MST WHERE CUSTOMER_CODE = '" + HttpContext.Current.Session["DistributorCode"].ToString() + "' AND DISPATCH_DATE='" + dateFormate.StringDateDdMonYYYY(DispatchDate) + "' AND EMPLOYEE_CODE='" + SRCode + "'";
            OracleConnection con = new OracleConnection(dbCon.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(query, con);
            OracleDataReader reader = cmd.ExecuteReader();
            DispatchMstModel model = new DispatchMstModel();
            while (reader.Read())
            {
                model.DispatchMstSlNo = reader["DISPATCH_MST_SLNO"].ToString();
                model.Remarks = reader["REMARKS"].ToString();
                model.Employee = reader["EMPLOYEE_CODE"].ToString();
                model.RouteCode = reader["ROUTE_CODE"].ToString();
                model.DispatchDetails = new List<DispatchDtlModel>();

                var dispatchDetails = GetDispatchDetails(model.DispatchMstSlNo);

                foreach(var detail in dispatchDetails)
                {
                    DispatchDtlModel modeldtl = new DispatchDtlModel();
                    modeldtl.DispatchDtlSlNo = detail.DispatchDtlSlNo;
                    modeldtl.ProductCode = detail.ProductCode;
                    modeldtl.ProductName = detail.ProductName;
                    modeldtl.PackSize = detail.PackSize;
                    modeldtl.IMSBonusQty = detail.IMSBonusQty;
                    modeldtl.IMSQtyWithoutBonus = detail.IMSQtyWithoutBonus;
                    modeldtl.TotalQty = detail.TotalQty;
                    model.DispatchDetails.Add(modeldtl);
                }
            }
            return model;
        }

        private List<DispatchDtlModel> GetDispatchDetails(string slNo)
        {
            string Qry = "SELECT DISPATCH_DTL_SLNO,DISPATCH_DTL.PRODUCT_CODE,PRODUCT_NAME,PACK_SIZE,DISPATCH_QTY,IMS_SALES_QTY,IMS_BONUS_QTY " +
                             "FROM DISPATCH_DTL " +
                            "JOIN PRODUCT_INFO ON DISPATCH_DTL.PRODUCT_CODE=PRODUCT_INFO.PRODUCT_CODE " +
                            "WHERE DISPATCH_MST_SLNO=" + slNo + "";

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<DispatchDtlModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new DispatchDtlModel
                    {
                        DispatchDtlSlNo = row["DISPATCH_DTL_SLNO"].ToString(),
                        ProductCode = row["PRODUCT_CODE"].ToString(),
                        ProductName = row["PRODUCT_NAME"].ToString(),
                        PackSize = row["PACK_SIZE"].ToString(),
                        IMSQtyWithoutBonus = Convert.ToInt64(row["IMS_SALES_QTY"].ToString()),
                        IMSBonusQty = Convert.ToInt64(row["IMS_BONUS_QTY"].ToString()),
                        TotalQty = Convert.ToInt64(row["DISPATCH_QTY"].ToString()),
           
                    }).ToList();

            return item;

        }

        public bool DeleteDispatchById(string ProductCode,string mstID)
        {
            string query = "DELETE FROM DISPATCH_DTL WHERE PRODUCT_CODE='" + ProductCode + "' AND DISPATCH_MST_SLNO=" + mstID + "";
            dbHelper.CmdExecute(query);
            return true;
        }

        public bool Edit(DispatchMstModel model)
        {
            string query = "UPDATE DISPATCH_MST SET REMARKS='" + model.Remarks + "',EMPLOYEE_CODE='" + model.Employee + "',ROUTE_CODE='" + model.RouteCode + "' WHERE DISPATCH_MST_SLNO=" + model.DispatchMstSlNo + "";
            dbHelper.CmdExecute(query);
            if (model.DispatchDetails != null)
            {
                foreach(var detail in model.DispatchDetails)
                {
                    if (detail.DispatchDtlSlNo != "" && detail.DispatchDtlSlNo != null)
                    {
                        string queryDtlUpdate = "UPDATE DISPATCH_DTL SET DISPATCH_QTY=" + detail.TotalQty + ",IMS_SALES_QTY=" + detail.IMSQtyWithoutBonus + ",IMS_BONUS_QTY=" + detail.IMSBonusQty + " WHERE DISPATCH_DTL_SLNO=" + detail.DispatchDtlSlNo + "";
                        dbHelper.CmdExecute(queryDtlUpdate);
                    }
                    else
                    {
                        detail.DispatchDtlSlNo = idGenerated.getMAXID("DISPATCH_DTL_SLNO", "DISPATCH_DTL","fm0");
                        string quryDtlInsert = "INSERT INTO DISPATCH_DTL(DISPATCH_DTL_SLNO,DISPATCH_MST_SLNO,PRODUCT_CODE,DISPATCH_QTY,IMS_SALES_QTY,IMS_BONUS_QTY) " +
                            " VALUES(" + detail.DispatchDtlSlNo + ", " + model.DispatchMstSlNo + ",'" + detail.ProductCode + "'," + detail.TotalQty + "," + detail.IMSQtyWithoutBonus + "," + detail.IMSBonusQty + ")";
                        dbHelper.CmdExecute(quryDtlInsert);
                    }
                }
                return true;
            }
            return false;
        }

        public List<EmployeeInfoModel> GetAllSR()
        {
            
            string Qry = "SELECT distinct EMP_CODE,EMP_NAME||' | '||EMP_CODE EMP_NAME FROM VW_CUST_SR_RET_RELATION Where CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "' ORDER BY EMP_NAME ";
            DataTable dt = dbHelper.GetDataTable(Qry);

       
            List<EmployeeInfoModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new EmployeeInfoModel
                    {
                        EMPLOYEE_CODE = row["EMP_CODE"].ToString(),
                        EMPLOYEE_NAME = row["EMP_NAME"].ToString(),                

                    }).ToList();

            return item;


           
        }
        public List<EmployeeInfoModel> GetRoute(string EmployeeCode, string DispatchDate)
        {

            string DayName =Convert.ToDateTime(DispatchDate).ToString("dddd");

           // Select distinct ROUTE_CODE,ROUTE_NAME from VW_SR_DAY_SCHEDULE Where EMPLOYEE_CODE='00001865' and UPPER(DAY)='MONDAY'
            string Qry = "SELECT distinct ROUTE_CODE,ROUTE_NAME||' | '||ROUTE_CODE ROUTE_NAME FROM VW_CUST_SR_RET_RELATION Where EMP_CODE='" + EmployeeCode + "' ";
            DataTable dt = dbHelper.GetDataTable(Qry);

       
            List<EmployeeInfoModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new EmployeeInfoModel
                    {
                        RouteCode = row["ROUTE_CODE"].ToString(),
                        RouteName = row["ROUTE_NAME"].ToString(),                

                    }).ToList();

            return item;


           
        }

        

        public List<DispatchDtlModel> GetProductList()
        {
            string Qry = "Select PRODUCT_CODE,PRODUCT_NAME,PACK_SIZE,NVL(UNIT_TP,0) UNIT_TP from PRODUCT_PRICE Where STATUS='A' Order by ltrim(rtrim(PRODUCT_CODE))";
           
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<DispatchDtlModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new DispatchDtlModel
                    {
                        ProductCode = row["PRODUCT_CODE"].ToString(),
                        ProductName = row["PRODUCT_NAME"].ToString(),
                        PackSize = row["PACK_SIZE"].ToString(),
                        IMSQtyWithoutBonus = 0,
                        IMSBonusQty = 0,
                        TotalQty = 0,
                    }).ToList();

            return item;
        }
    }
}