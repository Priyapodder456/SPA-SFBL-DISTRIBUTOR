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
    public class EmployeeRetailerMappingDAO
    {
        IDGenerated idGenerated = new IDGenerated();
        DBHelper dbHelper = new DBHelper();
        DBConnection dbConnection = new DBConnection();
        public string maxID { get; set; }


        public List<EmployeeRetailerMappingModel> GetEmployeeData(string EmployeeCode)
        {
            string Qry = "";

            Qry = "Select EMPLOYEE_CODE ,EMPLOYEE_NAME, REMARKS  from EMPLOYEE_INFO " +
                    " Where  STATUS='A' ";
                if (EmployeeCode != "" && EmployeeCode != null)
                {
                    Qry = Qry + " And UPPER(EMPLOYEE_NAME) Like UPPER('" + EmployeeCode + "%')";
                }
                Qry = Qry + " Order by EMPLOYEE_CODE";

                DataTable dt = dbHelper.GetDataTable(Qry);
                List<EmployeeRetailerMappingModel> item;
                //using lamdaexpression
                item = (from DataRow row in dt.Rows
                        select new EmployeeRetailerMappingModel
                        {
                            EmployeeCode = row["EMPLOYEE_CODE"].ToString(),
                            EmployeeName = row["EMPLOYEE_NAME"].ToString()

                        }).ToList();

                return item;
            
        }

        public List<EmployeeRetailerMappingDTL> GetRetailerData(string RetailerCode)
        {

            string Qry = "";
                 Qry = "Select RETAILER_CODE , RETAILER_NAME, ADDRESS , STATUS  from RETAILER_INFO  ";
                 if (RetailerCode != "" && RetailerCode != null)
                 {
                     Qry = Qry + " Where UPPER(RETAILER_NAME) Like UPPER('" + RetailerCode + "%')";
                 }
                 Qry = Qry + " Order by RETAILER_CODE desc";
             


             DataTable dt = dbHelper.GetDataTable(Qry);
             List<EmployeeRetailerMappingDTL> item;
             //using lamdaexpression
             item = (from DataRow row in dt.Rows
                     select new EmployeeRetailerMappingDTL
                     {
                         RetailerCode = row["RETAILER_CODE"].ToString(),
                         RetailerName = row["RETAILER_NAME"].ToString(),
                         Status = row["STATUS"].ToString() == "A" ? "Active" : "Inactive"

                     }).ToList();

             return item;
        }





        public Int64 GetMstSLNO(string EmployeeCode)
        {
            Int64 SL = 0;
            string Qry = "Select EMP_RETAILER_MST_SLNO from EMP_RETAILER_MST Where EMP_CODE='" + EmployeeCode + "'";
            DataTable dt = dbHelper.GetDataTable(Qry);
            if (dt.Rows.Count > 0)
            {
                SL = Convert.ToInt64(dt.Rows[0][0].ToString());
            }

            return SL;
        }

        public bool Save(EmployeeRetailerMappingModel master)
        {
            bool isTrue = false;
            string Qry = "";
            Int64? MstSL;
           

            if (IsMSTExitsByEmployeeCode(master.EmployeeCode))  //For Update 
            {

                MstSL = GetMstSLNO(master.EmployeeCode);
                maxID = MstSL.ToString();
                Qry = "Update EMP_RETAILER_MST Set EMP_CODE='" + master.EmployeeCode + "' Where EMP_RETAILER_MST_SLNO =" + MstSL + "";


         if (dbHelper.CmdExecute(Qry) > 0)
                { 
                if (master.detailsList != null)
                {
                    foreach (EmployeeRetailerMappingDTL model in master.detailsList)
                    {

                        if ((IsMSTExits(MstSL)) && (IsDTLExits(model.RetailerCode, MstSL)))
                        {
                            string Status = model.Status == "Active" ? "A" : "I";
                  
                            string QrySaleQty = "Update EMP_RETAILER_DTL Set RETAILER_STATUS='" + Status + "' Where RETAILER_CODE=" + model.RetailerCode + " and EMP_RETAILER_MST_SLNO=" + MstSL + "";
                            if (dbHelper.CmdExecute(QrySaleQty) > 0)
                            {
                                isTrue = true;
                            }
                        }
                        else
                        {
                            string Status = model.Status == "Active" ? "A" : "I";

                            Int64 SLNo = idGenerated.getMAXSL("EMP_RETAILER_DTL_SLNO", "EMP_RETAILER_DTL");
                            string QrySaleQty = "Insert into EMP_RETAILER_DTL(EMP_RETAILER_DTL_SLNO,EMP_RETAILER_MST_SLNO,RETAILER_CODE,RETAILER_STATUS) Values (" + SLNo + "," + MstSL + ",'" + model.RetailerCode + "','" + Status + "')";
                            if (dbHelper.CmdExecute(QrySaleQty) > 0)
                            {
                                isTrue = true;
                            }
                        }
                    }
                    }
                }
            }

            else
            { //For Insert  
                master.SLNo = idGenerated.getMAXSL("EMP_RETAILER_MST_SLNO", "EMP_RETAILER_MST");
                maxID = master.SLNo.ToString();
                Qry = "Insert Into EMP_RETAILER_MST(EMP_RETAILER_MST_SLNO,EMP_CODE) Values(" + master.SLNo + ",'" + master.EmployeeCode + "')";

                if (dbHelper.CmdExecute(Qry) > 0)
                { 
                    if (master.detailsList != null)
                    {
                        foreach (EmployeeRetailerMappingDTL qtyModel in master.detailsList)
                        {
                            string Status = qtyModel.Status == "Active" ? "A" : "I";

                            Int64 DtlSL = idGenerated.getMAXSL("EMP_RETAILER_DTL_SLNO", "EMP_RETAILER_DTL");
                            string QrySaleQty = "Insert into EMP_RETAILER_DTL(EMP_RETAILER_DTL_SLNO,EMP_RETAILER_MST_SLNO,RETAILER_CODE,RETAILER_STATUS) Values (" + DtlSL + "," + master.SLNo + ",'" + qtyModel.RetailerCode + "','" + Status + "')";
                            if (dbHelper.CmdExecute(Qry) > 0)
                            {
                                isTrue = true;
                            }
                        }
                    }
                }
            }

            return isTrue;
        }

        private bool IsMSTExitsByEmployeeCode(string EmployeeCode)
        {
            bool isTrue = false;
            string Qry = "SELECT * FROM EMP_RETAILER_MST WHERE EMP_CODE = '" + EmployeeCode + "'";
            DataTable dt = dbHelper.GetDataTable(Qry);
            if (dt.Rows.Count > 0)
            {
                isTrue = true;
            }

            return isTrue;
        }

        private bool IsDTLExits(string RetailerCode, Int64? MstSL)
        {
            bool isTrue = false;
            string Qry = "SELECT * FROM EMP_RETAILER_DTL WHERE RETAILER_CODE = '" + RetailerCode + "' and EMP_RETAILER_MST_SLNO =" + MstSL + "";
            DataTable dt = dbHelper.GetDataTable(Qry);
            if (dt.Rows.Count > 0)
            {
                isTrue = true;
            }

            return isTrue;
        }

        public bool IsMSTExits(Int64? SLNo)
        {
            bool isTrue = false;
            string Qry = "SELECT * FROM EMP_RETAILER_MST WHERE EMP_RETAILER_MST_SLNO = " + SLNo + "";
            DataTable dt = dbHelper.GetDataTable(Qry);
            if (dt.Rows.Count > 0)
            {
                isTrue = true;
            }

            return isTrue;
        }





      



        public EmployeeRetailerMappingModel GetDetaultObject(List<EmployeeRetailerMappingModel> list)
        {
            EmployeeRetailerMappingModel model = new EmployeeRetailerMappingModel();
            if (list != null)
            {
                foreach (EmployeeRetailerMappingModel nList in list)
                {
                    model.SLNo = nList.SLNo;
                    model.EmployeeCode = nList.EmployeeCode;
                    model.EmployeeName = nList.EmployeeName;

                }

            }

            return model;
        }

        public List<EmployeeRetailerMappingDTL> GetDetailsList(string EmployeeCode)
        {

            string Qry = "Select  m.EMP_RETAILER_MST_SLNO,m.EMP_CODE,a.EMPLOYEE_NAME,d.EMP_RETAILER_DTL_SLNO,d.RETAILER_CODE,b.RETAILER_NAME,d.RETAILER_STATUS " +
  " from EMP_RETAILER_MST m ,EMP_RETAILER_DTL d ,EMPLOYEE_INFO a,RETAILER_INFO b " +
  " Where M.EMP_RETAILER_MST_SLNO=D.EMP_RETAILER_MST_SLNO " +
  " and m.EMP_CODE=a.EMPLOYEE_CODE and d.RETAILER_CODE=b.RETAILER_CODE ";

            if ((EmployeeCode != "") && (EmployeeCode != null))
            {
                Qry = Qry + " and UPPER(m.EMP_CODE) = UPPER('" + EmployeeCode + "')";
            }

            DataTable dt = dbHelper.GetDataTable(Qry);

            List<EmployeeRetailerMappingDTL> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new EmployeeRetailerMappingDTL
                    {
                        SLNo = Convert.ToInt64(row["EMP_RETAILER_DTL_SLNO"].ToString()),
                        RetailerCode = row["RETAILER_CODE"].ToString(),
                        RetailerName = row["RETAILER_NAME"].ToString(),
                        Status = row["RETAILER_STATUS"].ToString() == "A" ? "Active" : "Inactive"

                    }).ToList();

            return item;

        }



        public bool DetailsDeleteData(string DetailCode)
        {
            bool isTrue = false;
            string Qry = "Delete from EMP_RETAILER_DTL Where RETAILER_CODE='" + DetailCode + "'";

            if (dbHelper.CmdExecute(Qry) > 0)
            {
                isTrue = true;
            }
            return isTrue;
        }


        public List<EmployeeRetailerMappingModel> GetListData(string EmployeeCode)
        {
            string Qry = "Select distinct m.EMP_RETAILER_MST_SLNO,m.EMP_CODE,a.EMPLOYEE_NAME " +
 " from EMP_RETAILER_MST m ,EMP_RETAILER_DTL d ,EMPLOYEE_INFO a,RETAILER_INFO b " +
 " Where M.EMP_RETAILER_MST_SLNO=D.EMP_RETAILER_MST_SLNO " +
 " and m.EMP_CODE=a.EMPLOYEE_CODE and d.RETAILER_CODE=b.RETAILER_CODE ";

            if ((EmployeeCode != "") && (EmployeeCode != null))
            {
                Qry = Qry + " and UPPER(m.EMP_CODE) = UPPER('" + EmployeeCode + "')";
            }
            DataTable dt = dbHelper.GetDataTable(Qry);

            List<EmployeeRetailerMappingModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new EmployeeRetailerMappingModel
                    {
                        SLNo = Convert.ToInt64(row["EMP_RETAILER_MST_SLNO"].ToString()),
                        EmployeeCode = row["EMP_CODE"].ToString(),
                        EmployeeName = row["EMPLOYEE_NAME"].ToString()

                    }).ToList();

            return item;
        }
    }
}