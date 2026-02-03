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
    public class ShortProductsDAO
    {
        IDGenerated idGenerated = new IDGenerated();
        DBHelper dbHelper = new DBHelper();
        DBConnection dbConnection = new DBConnection();
        public string maxID { get; set; }
        public Int64 GetMstSLNO(string SRCode)
        {
            Int64 SL = 0;
            string Qry = "Select SHORT_PRD_MST_SLNO from SHORT_PRODUCT_MST Where EMPLOYEE_CODE='" + SRCode + "'";
            DataTable dt = dbHelper.GetDataTable(Qry);
            if (dt.Rows.Count > 0)
            {
                SL = Convert.ToInt64(dt.Rows[0][0].ToString());
            }

            return SL;
        }


        public bool Save(ShortProductsModel master)
        {
            bool isTrue = false;
            string Qry = "";
            Int64? MstSL;


            if (IsMSTExitsByAreaCode(master.SRCode))  //For Update 
            {

                MstSL = GetMstSLNO(master.SRCode);
                maxID = MstSL.ToString();
                Qry = "Update SHORT_PRODUCT_MST Set EMPLOYEE_CODE='" + master.SRCode + "',SHORT_PRD_DATE= To_date('" + master.SysDate + "','dd/MM/yyyy') Where SHORT_PRD_MST_SLNO =" + MstSL + "";


                if (dbHelper.CmdExecute(Qry) > 0)
                {
                    if (master.detailsList != null)
                    {
                        foreach (ShortProductsDetails model in master.detailsList)
                        {

                            if ((IsMSTExits(MstSL)) && (IsDTLExits(model.ProductCode, MstSL)))
                            {
                               
                                string QrySaleQty = "Update SHORT_PRODUCT_DTL Set SALE_QTY=" + model.Qty + " Where PRODUCT_CODE='" + model.ProductCode + "'and SHORT_PRD_MST_SLNO=" + MstSL + "";
                                if (dbHelper.CmdExecute(QrySaleQty) > 0)
                                {
                                    isTrue = true;
                                }
                            }
                            else
                            {

                                Int64 SLNo = idGenerated.getMAXSL("SHORT_PRD_DTL_SLNO", "SHORT_PRODUCT_DTL");
                                string QrySaleQty = "Insert into SHORT_PRODUCT_DTL(SHORT_PRD_DTL_SLNO,SHORT_PRD_MST_SLNO,PRODUCT_CODE,SALE_QTY) Values (" + SLNo + "," + MstSL + ",'" + model.ProductCode + "','" + model.Qty + "')";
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
                master.SLNO = idGenerated.getMAXSL("SHORT_PRD_MST_SLNO", "SHORT_PRODUCT_MST");
                maxID = master.SLNO.ToString();
                Qry = "Insert Into SHORT_PRODUCT_MST(SHORT_PRD_MST_SLNO,SHORT_PRD_DATE,EMPLOYEE_CODE,DISTRIBUTOR_CODE) Values(" + master.SLNO + ",To_date('" + master.SysDate + "','dd/MM/yyyy'),'" + master.SRCode + "','" + HttpContext.Current.Session["DistributorCode"].ToString() + "')";

                if (dbHelper.CmdExecute(Qry) > 0)
                {
                    if (master.detailsList != null)
                    {
                        foreach (ShortProductsDetails qtyModel in master.detailsList)
                        {

                            Int64 DtlSL = idGenerated.getMAXSL("SHORT_PRD_DTL_SLNO", "SHORT_PRODUCT_DTL");
                            string QrySaleQty = "Insert into SHORT_PRODUCT_DTL(SHORT_PRD_DTL_SLNO,SHORT_PRD_MST_SLNO,PRODUCT_CODE,SALE_QTY) Values (" + DtlSL + "," + master.SLNO + ",'" + qtyModel.ProductCode + "','" + qtyModel.Qty + "')";
                            if (dbHelper.CmdExecute(QrySaleQty) > 0)
                            {
                                isTrue = true;
                            }
                        }
                    }
                }
            }

            return isTrue;
        }



        private bool IsMSTExitsByAreaCode(string SRCode)
        {
            bool isTrue = false;
            string Qry = "SELECT * FROM SHORT_PRODUCT_MST WHERE EMPLOYEE_CODE = '" + SRCode + "'";
            DataTable dt = dbHelper.GetDataTable(Qry);
            if (dt.Rows.Count > 0)
            {
                isTrue = true;
            }

            return isTrue;
        }


        private bool IsDTLExits(string ProductCode, Int64? MstSL)
        {
            bool isTrue = false;
            string Qry = "SELECT * FROM SHORT_PRODUCT_DTL WHERE PRODUCT_CODE = '" + ProductCode + "' and SHORT_PRD_MST_SLNO =" + MstSL + "";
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
            string Qry = "SELECT * FROM SHORT_PRODUCT_MST WHERE SHORT_PRD_MST_SLNO = " + SLNo + "";
            DataTable dt = dbHelper.GetDataTable(Qry);
            if (dt.Rows.Count > 0)
            {
                isTrue = true;
            }

            return isTrue;
        }





        public List<ShortProductsModel> GetDataList(string SysDate)
        {
                 string Qry = " Select  distinct EMPLOYEE_CODE,EMPLOYEE_NAME from  V_SHORT_PRODUCTS "+
                                " Where DISTRIBUTOR_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "' and F_SHORT_PRD_DATE='" + SysDate + "' "+
                                " Order by EMPLOYEE_NAME";


            DataTable dt = dbHelper.GetDataTable(Qry);
            List<ShortProductsModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new ShortProductsModel
                    {
                        SRCode = row["EMPLOYEE_CODE"].ToString(),
                        SRName = row["EMPLOYEE_NAME"].ToString(),
                        //PackSize = row["PACK_SIZE"].ToString()

                    }).ToList();

            return item;
        }
        public List<ShortProductsModel> GetDataListBySRCode(string SysDate)
        {
            string Qry = " Select  distinct SHORT_PRD_MST_SLNO,EMPLOYEE_CODE,F_SHORT_PRD_DATE,EMPLOYEE_NAME from  V_SHORT_PRODUCTS " +
                           " Where DISTRIBUTOR_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "' and EMPLOYEE_CODE='" + SysDate + "' " +
                           " Order by EMPLOYEE_NAME";


            DataTable dt = dbHelper.GetDataTable(Qry);
            List<ShortProductsModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new ShortProductsModel
                    {
                        SLNO =Convert.ToInt64(row["SHORT_PRD_MST_SLNO"].ToString()),
                        SysDate = row["F_SHORT_PRD_DATE"].ToString(),
                        SRCode = row["EMPLOYEE_CODE"].ToString(),
                        SRName = row["EMPLOYEE_NAME"].ToString(),
                        //PackSize = row["PACK_SIZE"].ToString()

                    }).ToList();

            return item;
        }

        public List<ShortProductsModel> GetCmbDataListForSR()
        {
            string Qry = "SELECT distinct EMP_CODE,EMP_NAME||' | '||EMP_CODE EMP_NAME FROM VW_CUST_SR_RET_RELATION Where CUSTOMER_CODE='" + HttpContext.Current.Session["DistributorCode"].ToString() + "' ORDER BY EMP_NAME ";

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<ShortProductsModel> item;
            item = (from DataRow row in dt.Rows
                    select new ShortProductsModel
                    {
                        SRCode = row["EMP_CODE"].ToString(),
                        SRName = row["EMP_NAME"].ToString()
                    }).ToList();

            return item;
        }


        public ShortProductsModel GetDetaultObject(List<ShortProductsModel> list)
        {
            ShortProductsModel model = new ShortProductsModel();
            if (list != null)
            {
                foreach (ShortProductsModel nList in list)
                {
                    model.SLNO = nList.SLNO;
                    model.SysDate = nList.SysDate;
                    model.SRCode = nList.SRCode;
                    model.SRName = nList.SRName;

                }

            }

            return model;
        }

        public IList<ShortProductsDetails> GetDetailsList(string SRCode)
        {

            string Qry = "select * from V_SHORT_PRODUCTS";

       
            DataTable dt = dbHelper.GetDataTable(Qry);

            List<ShortProductsDetails> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new ShortProductsDetails
                    {
                        SLNO = Convert.ToInt64(row["SHORT_PRD_DTL_SLNO"].ToString()),
                        ProductCode = row["PRODUCT_CODE"].ToString(),
                        ProductName = row["PRODUCT_NAME"].ToString(),
                        PackSize = row["PACK_SIZE"].ToString(),
                        Qty = Convert.ToDecimal(row["SALE_QTY"].ToString())

                    }).ToList();

            return item;
        }

        public List<ShortProductsDetails> GetProductDataList(string ProductCode)
        {
            string Qry = " Select * from  PRODUCT_INFO ";
           DataTable dt = dbHelper.GetDataTable(Qry);

           List<ShortProductsDetails> item;
           //using lamdaexpression
           item = (from DataRow row in dt.Rows
                   select new ShortProductsDetails
                   {
                      
                       ProductCode = row["PRODUCT_CODE"].ToString(),
                       ProductName = row["PRODUCT_NAME"].ToString(),
                       PackSize = row["PACK_SIZE"].ToString(),
               

                   }).ToList();

           return item;
        }
    }
}