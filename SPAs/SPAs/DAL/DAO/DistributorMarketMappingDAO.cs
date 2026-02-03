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
    public class DistributorMarketMappingDAO
    {
        IDGenerated idGenerated = new IDGenerated();
        DBHelper dbHelper = new DBHelper();
        DBConnection dbConnection = new DBConnection();
        public string maxID { get; set; }
        public List<DistributorMarketMappingModel> GetDistributorDataList(string DistributorCode)
        {
            string Qry = "";
                Qry = "Select CUSTOMER_CODE ,CUSTOMER_NAME , CUSTOMER_ADDRESS ,CUSTOMER_STATUS from CUSTOMER_INFO " +
                    " Where CUSTOMER_STATUS='A'";
                if (DistributorCode != "" && DistributorCode != null)
                {
                    Qry = Qry + " And UPPER(CUSTOMER_NAME) Like UPPER('" + DistributorCode + "%')";
                }
                Qry = Qry + " Order by CUSTOMER_CODE";      

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<DistributorMarketMappingModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new DistributorMarketMappingModel
                    {
                        DistributorCode1 = row["CUSTOMER_CODE"].ToString(),
                        DistributorName1 = row["CUSTOMER_NAME"].ToString()

                    }).ToList();

            return item;
        }



        public List<DistributorMarketMappingDTL> GetMarketDataList(string MarketCode)
        {
            string Qry = "";
                Qry = "Select MARKET_CODE ,MARKET_NAME , MARKET_ADDRESS ,MARKET_REMARKS ,MARKET_STATUS from MARKET_INFO  ";
                if (MarketCode != "" && MarketCode != null)
                {
                    Qry = Qry + " Where UPPER(MARKET_NAME) Like UPPER('" + MarketCode + "%')";
                }
                Qry = Qry + " Order by MARKET_CODE desc";

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<DistributorMarketMappingDTL> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new DistributorMarketMappingDTL
                    {
                        MarketCode = row["MARKET_CODE"].ToString(),
                        MarketName = row["MARKET_NAME"].ToString(),
                        Status = row["MARKET_STATUS"].ToString() == "A" ? "Active" : "Inactive"

                    }).ToList();

            return item;
        }




        public Int64 GetMstSLNO(string DistributorCode)
        {
            Int64 SL = 0;
            string Qry = "Select CUST_MKT_MST_SLNO from CUSTOMER_MKT_MST Where CUSTOMER_CODE='" + DistributorCode + "'";
            DataTable dt = dbHelper.GetDataTable(Qry);
            if (dt.Rows.Count > 0)
            {
                SL = Convert.ToInt64(dt.Rows[0][0].ToString());
            }

            return SL;
        }

        public bool Save( DistributorMarketMappingModel master)
        {
            bool isTrue = false;
            string Qry = "";
            Int64? MstSL;
           

            if (IsMSTExitsByAreaCode(master.DistributorCode1))  //For Update 
            {

                MstSL = GetMstSLNO(master.DistributorCode1);
                maxID = MstSL.ToString();
                Qry = "Update CUSTOMER_MKT_MST Set CUSTOMER_CODE='" + master.DistributorCode1 + "' Where CUST_MKT_MST_SLNO =" + MstSL + "";

               if (dbHelper.CmdExecute(Qry) > 0)
                { 
                if (master.detailsList != null)
                {
                    foreach (DistributorMarketMappingDTL model in master.detailsList)
                    {

                        if ((IsMSTExits(MstSL)) && (IsDTLExits(model.MarketCode, MstSL)))
                        {
                            string Status = model.Status == "Active" ? "A" : "I";
                     
                            string QrySaleQty = "Update CUSTOMER_MKT_DTL Set MARKET_STATUS='" + Status + "' Where MARKET_CODE=" + model.MarketCode + " and CUST_MKT_MST_SLNO=" + MstSL + "";
                            if (dbHelper.CmdExecute(QrySaleQty) > 0)
                            {
                                isTrue = true;
                            }
                        }
                        else
                        {
                            string Status = model.Status == "Active" ? "A" : "I";

                            Int64 SLNo = idGenerated.getMAXSL("CUST_MKT_DTL_SLNO", "CUSTOMER_MKT_DTL");
                            string QrySaleQty = "Insert into CUSTOMER_MKT_DTL(CUST_MKT_DTL_SLNO,CUST_MKT_MST_SLNO,MARKET_CODE,MARKET_STATUS) Values (" + SLNo + "," + MstSL + ",'" + model.MarketCode + "','" + Status + "')";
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
                master.SLNo = idGenerated.getMAXSL("CUST_MKT_MST_SLNO", "CUSTOMER_MKT_MST");
                maxID = master.SLNo.ToString();
                Qry = "Insert Into CUSTOMER_MKT_MST(CUST_MKT_MST_SLNO,CUSTOMER_CODE) Values(" + master.SLNo + ",'" + master.DistributorCode1 + "')";

                if (dbHelper.CmdExecute(Qry) > 0)
                { 
                    if (master.detailsList != null)
                    {
                        foreach (DistributorMarketMappingDTL qtyModel in master.detailsList)
                        {
                            string Status = qtyModel.Status == "Active" ? "A" : "I";
                            //qtyModel.Status = master.Status == "Active" ? "A" : "I";
                            Int64 DtlSL = idGenerated.getMAXSL("CUST_MKT_DTL_SLNO", "CUSTOMER_MKT_DTL");
                            string QrySaleQty = "Insert into CUSTOMER_MKT_DTL(CUST_MKT_DTL_SLNO,CUST_MKT_MST_SLNO,MARKET_CODE,MARKET_STATUS) Values (" + DtlSL + "," + master.SLNo + ",'" + qtyModel.MarketCode + "','" + Status + "')";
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

        private bool IsMSTExitsByAreaCode(string DistributorCode)
        {
            bool isTrue = false;
            string Qry = "SELECT * FROM CUSTOMER_MKT_MST WHERE CUSTOMER_CODE = '" + DistributorCode + "'";
            DataTable dt = dbHelper.GetDataTable(Qry);
            if (dt.Rows.Count > 0)
            {
                isTrue = true;
            }

            return isTrue;
        }

        private bool IsDTLExits(string MarketCode, Int64? MstSL)
        {
            bool isTrue = false;
            string Qry = "SELECT * FROM CUSTOMER_MKT_DTL WHERE MARKET_CODE = '" + MarketCode + "' and CUST_MKT_MST_SLNO =" + MstSL + "";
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
            string Qry = "SELECT * FROM CUSTOMER_MKT_MST WHERE CUST_MKT_MST_SLNO = " + SLNo + "";
            DataTable dt = dbHelper.GetDataTable(Qry);
            if (dt.Rows.Count > 0)
            {
                isTrue = true;
            }

            return isTrue;
        }





        public List<DistributorMarketMappingModel> GetDataList(string DistributorCode1)
        {

            string Qry = "Select distinct m.CUST_MKT_MST_SLNO,m.CUSTOMER_CODE,a.CUSTOMER_NAME " +
  " from CUSTOMER_MKT_MST m ,CUSTOMER_MKT_DTL d ,CUSTOMER_INFO a,MARKET_INFO b " +
  " Where M.CUST_MKT_MST_SLNO=D.CUST_MKT_MST_SLNO " +
  " and m.CUSTOMER_CODE=a.CUSTOMER_CODE and d.MARKET_CODE=b.MARKET_CODE ";

            if ((DistributorCode1 != "") && (DistributorCode1 != null))
            {
                Qry = Qry + " and UPPER(m.CUSTOMER_CODE) = UPPER('" + DistributorCode1 + "') ";
            }

            Qry = Qry + " Order by m.CUSTOMER_CODE desc"; 

            DataTable dt = dbHelper.GetDataTable(Qry);

            List<DistributorMarketMappingModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new DistributorMarketMappingModel
                    {
                        SLNo = Convert.ToInt64(row["CUST_MKT_MST_SLNO"].ToString()),
                        DistributorCode1 = row["CUSTOMER_CODE"].ToString(),
                        DistributorName1 = row["CUSTOMER_NAME"].ToString()

                    }).ToList();

            return item;

        }

        public DistributorMarketMappingModel GetDetaultObject(List<DistributorMarketMappingModel> list)
        {
            DistributorMarketMappingModel model = new DistributorMarketMappingModel();
            if (list != null)
            {
                foreach (DistributorMarketMappingModel nList in list)
                {
                    model.SLNo = nList.SLNo;
                    model.DistributorCode1 = nList.DistributorCode1;
                    model.DistributorName1 = nList.DistributorName1;

                }

            }

            return model;
        }

        public List<DistributorMarketMappingDTL> GetDetailsList(string DistributorCode1)
        {

            string Qry = "Select  m.CUST_MKT_MST_SLNO,m.CUSTOMER_CODE,a.CUSTOMER_NAME,d.CUST_MKT_DTL_SLNO,d.MARKET_CODE,b.MARKET_NAME,d.MARKET_STATUS " +
  " from CUSTOMER_MKT_MST m ,CUSTOMER_MKT_DTL d ,CUSTOMER_INFO a,MARKET_INFO b " +
  " Where M.CUST_MKT_MST_SLNO=D.CUST_MKT_MST_SLNO " +
  " and m.CUSTOMER_CODE=a.CUSTOMER_CODE and d.MARKET_CODE=b.MARKET_CODE ";

            if ((DistributorCode1 != "") && (DistributorCode1 != null))
            {
                Qry = Qry + " and UPPER(m.CUSTOMER_CODE) = UPPER('" + DistributorCode1 + "')";
            }

            DataTable dt = dbHelper.GetDataTable(Qry);

            List<DistributorMarketMappingDTL> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new DistributorMarketMappingDTL
                    {
                        SLNo = Convert.ToInt64(row["CUST_MKT_DTL_SLNO"].ToString()),
                        MarketCode = row["MARKET_CODE"].ToString(),
                        MarketName = row["MARKET_NAME"].ToString(),
                        Status = row["MARKET_STATUS"].ToString() == "A" ? "Active" : "Inactive"

                    }).ToList();

            return item;

        }



        public bool DetailsDeleteData(string DetailCode)
        {
            bool isTrue = false;
            string Qry = "Delete from CUSTOMER_MKT_DTL Where MARKET_CODE='" + DetailCode + "'";

            if (dbHelper.CmdExecute(Qry) > 0)
            {
                isTrue = true;
            }
            return isTrue;
        }

        
    }
}