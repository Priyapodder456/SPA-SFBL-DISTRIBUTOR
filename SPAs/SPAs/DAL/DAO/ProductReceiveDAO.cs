using SPAs.DAL.Common;
using SPAs.DAL.Gateway;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace SPAs.DAL.DAO
{
    public class ProductReceiveDAO
    {
        DateFormate dateFormate = new DateFormate();
        IDGenerated idGenerated = new IDGenerated();
        DBHelper dbHelper = new DBHelper();
        DBConnection dbConnection = new DBConnection();
        public string maxID { get; set; }
        public string ReceiveNo { get; set; }
        public Boolean Save(ProductReceiveModel master)
        {
            bool isTrue = false;
            string Qry = "";
            string month = DateTime.Now.Month.ToString().Length == 1 ? "0" + DateTime.Now.Month.ToString() : DateTime.Now.Month.ToString();
            string year = DateTime.Now.Year.ToString().Substring(2, 2);
            string YM = "M" + year + month;

            if ((master.SLNO.ToString() == "") || (master.SLNO == null))
            { //For Insert  
                master.SLNO = idGenerated.getMAXSL("RECEIVE_MST_SLNO", "REQUISITION_RECEIVE_MST");
                maxID = master.SLNO.ToString();
                string DistributorCode = master.DistributorCode.PadLeft(4, '0');
                //master.ReceiveNo = idGenerated.getRequisitionMAXID("SUBSTR(REQUISITION_NO,-3,3)", "REQUISITION_RECEIVE_MST  Where SUBSTR(REQUISITION_NO,0,4)='" + year + month + "' and SUBSTR(REQUISITION_NO,5,4)='" + HttpContext.Current.Session["DistributorCode"].ToString().PadLeft(4, '0') + "' ", "fm000");
                //master.ReceiveNo = year + month + HttpContext.Current.Session["DistributorCode"].ToString().PadLeft(4, '0') + master.ReceiveNo;

                string SL = idGenerated.getRequisitionMAXID("SUBSTR(REQUISITION_NO,-3,3)", "REQUISITION_RECEIVE_MST  Where SUBSTR(REQUISITION_NO,0,5)='" + YM + "' and SUBSTR(REQUISITION_NO,6,4)='" + DistributorCode + "' ", "fm000");
                master.ReceiveNo = YM + DistributorCode + SL;
                ReceiveNo = YM + " " + DistributorCode + " " + SL;//master.RequisitionNo;
                master.LotNo = idGenerated.getMAXSL("LOT_NO", "REQUISITION_RECEIVE_MST");
                master.InvoiceNo = year + month + SL;
                string status = "C";// master.Status == "Active" ? "A" : "I";
                Qry = "Insert Into REQUISITION_RECEIVE_MST(RECEIVE_MST_SLNO,REQUISITION_NO,RECEIVE_DATE,CUSTOMER_CODE,LOT_NO,INVOICE_NO,INVOICE_FACTORY,RECEIVE_STATUS,INV_TYPE_CODE) Values(" + master.SLNO + ",'" + master.ReceiveNo + "',To_date('" + master.ReceiveDate + "','dd/MM/yyyy'),'" + master.DistributorCode + "','" + master.LotNo + "','" + master.InvoiceNo + "','99','" + status + "','INV001')";



                if (dbHelper.CmdExecute(Qry) > 0)
                {
                    if (master.detailsList != null)
                    {
                        foreach (ProductReceiveDTL qtyModel in master.detailsList)
                        {
                            if (qtyModel.Qty >0)
                            {
                                Int64 DtlSL = idGenerated.getMAXSL("RECEIVE_ORDER_SLNO", "REQUISITION_RECEIVE_DTL");
                                string QrySaleQty = "Insert into REQUISITION_RECEIVE_DTL(RECEIVE_ORDER_SLNO,RECEIVE_MST_SLNO,PRODUCT_CODE,PRODUCT_PRICE,RECEIVE_QTY) Values (" + DtlSL + "," + master.SLNO + ",'" + qtyModel.ProductCode + "'," + qtyModel.TP + "," + qtyModel.Qty + ")";

                                if (dbHelper.CmdExecute(QrySaleQty) > 0)
                                {
                                    isTrue = true;
                                } 
                            }

                           
                        }
                    }
                }
            }


            return isTrue;
        }

        public List<ProductReceiveModel> GetReceiveList(string ReceiveDate)
        {
            // Select  m.RECEIVE_MST_SLNO,m.REQUISITION_NO,m.CUSTOMER_CODE, m.LOT_NO,m.INVOICE_NO,m.INVOICE_FACTORY,m.RECEIVE_DATE,m.RECEIVE_STATUS, d.RECEIVE_ORDER_SLNO,d.RECEIVE_MST_SLNO,  d.PRODUCT_CODE,d.PRODUCT_PRICE,d.RECEIVE_QTY 
            //from REQUISITION_RECEIVE_MST m,REQUISITION_RECEIVE_DTL d Where M.RECEIVE_MST_SLNO=D.RECEIVE_MST_SLNO
            string Qry = "Select distinct m.RECEIVE_MST_SLNO,m.REQUISITION_NO,To_Char(m.RECEIVE_DATE,'dd/MM/yyyy') RECEIVE_DATE from REQUISITION_RECEIVE_MST m,REQUISITION_RECEIVE_DTL d Where M.RECEIVE_MST_SLNO=D.RECEIVE_MST_SLNO and m.RECEIVE_DATE='" + dateFormate.StringDateDdMonYYYY(ReceiveDate) + "' Order By m.REQUISITION_NO";

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<ProductReceiveModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new ProductReceiveModel
                    {
                        SLNO = Convert.ToInt64(row["RECEIVE_MST_SLNO"].ToString()),
                        ReceiveNo = row["REQUISITION_NO"].ToString(),
                        ReceiveDate = row["RECEIVE_DATE"].ToString()

                    }).ToList();

            return item;
        }



        public List<ProductReceiveModel> GetCmbDataList()
        {

            string Qry = "select CUSTOMER_CODE,CUSTOMER_NAME,CUSTOMER_ADDRESS from customer_info Where CUSTOMER_STATUS='A' Order by customer_name ";
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<ProductReceiveModel> item;
            item = (from DataRow row in dt.Rows
                    select new ProductReceiveModel
                    {
                        DistributorCode = row["CUSTOMER_CODE"].ToString(),
                        DistributorName = row["CUSTOMER_NAME"].ToString(),

                    }).ToList();
            return item;
        }

        public List<ProductReceiveModel> GetReceiveMasterList(string RequisitionNo)
        {
            string Qry = "Select distinct RECEIVE_MST_SLNO,REQUISITION_NO,To_Char(RECEIVE_DATE,'dd/MM/yyyy') RECEIVE_DATE,CUSTOMER_CODE,Fn_CUSTOMER_NAME(CUSTOMER_CODE) CUSTOMER_NAME from REQUISITION_RECEIVE_MST Where REQUISITION_NO='" + RequisitionNo + "'";

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<ProductReceiveModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new ProductReceiveModel
                    {
                        SLNO = Convert.ToInt64(row["RECEIVE_MST_SLNO"].ToString()),
                        ReceiveNo = row["REQUISITION_NO"].ToString(),
                        ReceiveDate = row["RECEIVE_DATE"].ToString(),
                        DistributorName = row["CUSTOMER_NAME"].ToString(),
                        DistributorCode = row["CUSTOMER_CODE"].ToString()

                    }).ToList();

            return item;
        }

        public ProductReceiveModel GetReceiveObject(List<ProductReceiveModel> list)
        {
            ProductReceiveModel model = new ProductReceiveModel();
            if (list != null)
            {
                foreach (ProductReceiveModel nList in list)
                {
                    model.SLNO = nList.SLNO;
                    model.ReceiveNo = nList.ReceiveNo;
                    model.ReceiveDate = nList.ReceiveDate;
                    model.DistributorCode = nList.DistributorCode;
                    model.DistributorName = nList.DistributorName;

                }

            }

            return model;
        }

        public List<ProductReceiveDTL> GetReceiveListDetails(string RequisitionNo)
        {
            string Qry = "Select  m.RECEIVE_MST_SLNO,m.REQUISITION_NO,m.CUSTOMER_CODE, m.LOT_NO,m.INVOICE_NO,m.INVOICE_FACTORY,To_Char(m.RECEIVE_DATE,'dd/MM/yyyy') RECEIVE_DATE ,m.RECEIVE_STATUS, d.RECEIVE_ORDER_SLNO,d.RECEIVE_MST_SLNO,  d.PRODUCT_CODE,FN_PRODUCT_NAME(d.PRODUCT_CODE) PRODUCT_NAME,FN_PACK_SIZE(d.PRODUCT_CODE) PACK_SIZE,d.PRODUCT_PRICE,d.RECEIVE_QTY " +
            " from REQUISITION_RECEIVE_MST m,REQUISITION_RECEIVE_DTL d Where M.RECEIVE_MST_SLNO=D.RECEIVE_MST_SLNO and ltrim(rtrim(m.REQUISITION_NO))='" + RequisitionNo + "'";
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<ProductReceiveDTL> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new ProductReceiveDTL
                    {
                        SLNO = Convert.ToInt64(row["RECEIVE_ORDER_SLNO"].ToString()),
                        ProductCode = row["PRODUCT_CODE"].ToString(),
                        ProductName = row["PRODUCT_NAME"].ToString(),
                        PackSize = row["PACK_SIZE"].ToString(),
                        TP = Convert.ToDecimal(row["PRODUCT_PRICE"].ToString()),
                        Qty = Convert.ToDecimal(row["RECEIVE_QTY"].ToString()),
                        Amt = Convert.ToDecimal(row["PRODUCT_PRICE"].ToString()) * Convert.ToDecimal(row["RECEIVE_QTY"].ToString()),


                    }).ToList();

            return item;
        }

        //created by -Ashiq
        public List<RequisitionToFactoryDTL> GetAllProductReceiveList()
        {
            string Qry = "Select PRODUCT_CODE,PRODUCT_NAME,PACK_SIZE,NVL(UNIT_TP,0) UNIT_TP from PRODUCT_PRICE Where STATUS='A'";
            Qry = Qry + " Order by ltrim(rtrim(PRODUCT_NAME))";

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<RequisitionToFactoryDTL> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new RequisitionToFactoryDTL
                    {
                        ProductCode = row["PRODUCT_CODE"].ToString(),
                        ProductName = row["PRODUCT_NAME"].ToString(),
                        PackSize = row["PACK_SIZE"].ToString(),
                        TP = Convert.ToDecimal(row["UNIT_TP"].ToString())

                    }).ToList();

            return item;
        }
    }
}