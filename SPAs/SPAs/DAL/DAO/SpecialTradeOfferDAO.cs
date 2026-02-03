using SPAs.DAL.Common;
using SPAs.DAL.Gateway;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OracleClient;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace SPAs.DAL.DAO
{
    public class SpecialTradeOfferDAO
    {
        IDGenerated idGenerated = new IDGenerated();
        DBHelper dbHelper = new DBHelper();
        DBConnection dbConnection = new DBConnection();
        DateFormate dateFormate = new DateFormate();
        public string maxID { get; set; }
        public List<SpecialTradeProductModel> GetProductList(string productCode)
        {
            string Qry = "";


            Qry = " Select PRODUCT_CODE ,PRODUCT_NAME , PACK_SIZE from PRODUCT_INFO ";
            if (productCode != "" && productCode != null)
            {
                Qry = Qry + " Where UPPER(PRODUCT_NAME) Like UPPER('" + productCode + "%') ";
            }
            Qry = Qry + " Order by PRODUCT_NAME ";




            DataTable dt = dbHelper.GetDataTable(Qry);
            List<SpecialTradeProductModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new SpecialTradeProductModel
                    {
                        ProductCode = row["PRODUCT_CODE"].ToString(),
                        ProductName = row["PRODUCT_NAME"].ToString(),
                        PackSize = row["PACK_SIZE"].ToString()

                    }).ToList();

            return item;
        }

        public bool Save(SpecialTradeOfferModel model)
        {
            {
                bool isTrue = false;
                string Qry = "";

             
                if ((model.SLNo.ToString() == "") || (model.SLNo == null))
                { //For Insert  
                    model.SLNo = idGenerated.getMAXSL("SPEC_TRADE_MST_SLNO", "SPECIAL_TRADE_MST");
                    maxID = model.SLNo.ToString();
                    string TradeStatus = model.TradeStatus == "Active" ? "A" : "I";
                    Qry = "Insert Into SPECIAL_TRADE_MST(SPEC_TRADE_MST_SLNO,SPEC_TRADE_STATUS,SPEC_TRADE_SALES_TARGET,SPEC_TRADE_DESC,SPEC_TRADE_REMARKS) Values(" + model.SLNo + ",'" + TradeStatus + "','" + model.SalesTarget + "','" + model.Description + "','" + model.Remarks + "')";

                    if (dbHelper.CmdExecute(Qry) > 0)
                    {
                        if (model.detailsList != null)
                        {
                            foreach (SpecialTradeProductModel qtyModel in model.detailsList)
                            {

                                Int64 DtlSL = idGenerated.getMAXSL("SPECIAL_TRADE_PRODUCT_SLNO", "SPECIAL_TRADE_PRODUCT");
                                string QrySaleQty = "Insert into SPECIAL_TRADE_PRODUCT(SPECIAL_TRADE_PRODUCT_SLNO,SPEC_TRADE_MST_SLNO,PRODUCT_CODE) Values (" + DtlSL + "," + model.SLNo + ",'" + qtyModel.ProductCode + "')";
                                if (dbHelper.CmdExecute(QrySaleQty) > 0)
                                {
                                    isTrue = true;
                                }
                            }
                        }

                        if (model.conditionList != null)
                        {
                            foreach (SpecialTradeCondition qtyCon in model.conditionList)
                            {
                                string fromDate = dateFormate.StringDateYYYYmmDD(qtyCon.FromDate.Substring(0, 10));
                                string toDate = dateFormate.StringDateYYYYmmDD(qtyCon.ToDate.Substring(0, 10));
                                Int64 ConSL = idGenerated.getMAXSL("SPECIAL_TRADE_COND_SLNO", "SPECIAL_TRADE_CONDITION");
                                string QrySaleQty = "Insert into SPECIAL_TRADE_CONDITION(SPECIAL_TRADE_COND_SLNO,SPEC_TRADE_MST_SLNO,From_DATE,TO_DATE,TARGET) Values (" + ConSL + "," + model.SLNo + ",TO_DATE('" + fromDate + "','dd/MM/yyyy'),TO_DATE('" + toDate + "','dd/MM/yyyy'),'" + qtyCon.Target + "' )";
                                if (dbHelper.CmdExecute(QrySaleQty) > 0)
                                {
                                    isTrue = true;
                                }
                            }
                        }
                    }
                }
                else
                {  //For Update 
                    maxID = model.SLNo.ToString();
                    string TradeStatus = model.TradeStatus == "Active" ? "A" : "I";
                    Qry = "Update SPECIAL_TRADE_MST Set SPEC_TRADE_STATUS='" + TradeStatus + "', SPEC_TRADE_SALES_TARGET='" + model.SalesTarget + "', SPEC_TRADE_DESC='" + model.Description + "' , SPEC_TRADE_REMARKS='" + model.Remarks + "' Where SPEC_TRADE_MST_SLNO=" + model.SLNo + "";

                    if (dbHelper.CmdExecute(Qry) > 0)
                    {
                        if (model.detailsList != null)
                        {
                            foreach (SpecialTradeProductModel qtyModel in model.detailsList)
                            {
                               
                                string QrySaleQty = "Update SPECIAL_TRADE_PRODUCT Set PRODUCT_CODE='" + qtyModel.ProductCode + "' Where SPECIAL_TRADE_PRODUCT_SLNO=" + qtyModel.SLNo + " and SPEC_TRADE_MST_SLNO=" + model.SLNo + "";
                                if (dbHelper.CmdExecute(QrySaleQty) > 0)
                                {
                                    isTrue = true;
                                }
                            }
                        }

                        if (model.conditionList != null)
                        {
                            foreach (SpecialTradeCondition qtyCon in model.conditionList)
                            {
                                string fromDate = "";
                                string toDate = "";
                                if (qtyCon.FromDate.Length > 10)
                                {
                                    fromDate = dateFormate.StringOneDateAdd(qtyCon.FromDate.Substring(0, 10));
                                }
                                else
                                {
                                    fromDate = dateFormate.StringDateYYYYmmDD(qtyCon.FromDate.Substring(0, 10));
                                }
                                if (qtyCon.ToDate.Length > 10)
                                {
                                    toDate = dateFormate.StringOneDateAdd(qtyCon.ToDate.Substring(0, 10));
                                }
                                else
                                {
                                    toDate = dateFormate.StringDateYYYYmmDD(qtyCon.ToDate.Substring(0, 10));
                                }

                                string QrySaleQty = "Update SPECIAL_TRADE_CONDITION Set FROM_DATE= TO_DATE('" + fromDate + "','dd/MM/yyyy'),TO_DATE = TO_DATE('" + toDate + "','dd/MM/yyyy'), TARGET = '" + qtyCon.Target + "' Where SPECIAL_TRADE_COND_SLNO = " + qtyCon.SLNo + " and SPEC_TRADE_MST_SLNO = " + model.SLNo + "";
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
        }

        public bool DetailsDeleteData(string productCode)
        {
            bool isTrue = false;
            string Qry = "Delete from SPECIAL_TRADE_PRODUCT Where PRODUCT_CODE='" + productCode + "'";

            if (dbHelper.CmdExecute(Qry) > 0)
            {
                isTrue = true;
            }
            return isTrue;
        }


        public bool ConDeleteData(Int64 SLNo)
        {
            bool isTrue = false;
            string Qry = "Delete from SPECIAL_TRADE_CONDITION Where SPECIAL_TRADE_COND_SLNO = '"+SLNo+"'";

            if (dbHelper.CmdExecute(Qry) > 0)
            {
                isTrue = true;
            }
            return isTrue;
        }

        public SpecialTradeOfferModel GetDetaultObject(List<SpecialTradeOfferModel> list)
        {
            SpecialTradeOfferModel model = new SpecialTradeOfferModel();
            if (list != null)
            {
                foreach (SpecialTradeOfferModel nList in list)
                {
                    model.SLNo = nList.SLNo;
                    model.TradeStatus = nList.TradeStatus;
                    model.SalesTarget = nList.SalesTarget;
                    model.Description = nList.Description;
                    model.Remarks = nList.Remarks;

                }

            }

            return model;
        }

              

        public List<SpecialTradeOfferModel> GetDataList()
        {
            string Qry = "Select SPEC_TRADE_MST_SLNO,SPEC_TRADE_STATUS,SPEC_TRADE_SALES_TARGET,SPEC_TRADE_DESC,SPEC_TRADE_REMARKS from SPECIAL_TRADE_MST  ";
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<SpecialTradeOfferModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new SpecialTradeOfferModel
                    {
                        SLNo = Convert.ToInt64(row["SPEC_TRADE_MST_SLNO"].ToString()),
                        TradeStatus = row["SPEC_TRADE_STATUS"].ToString(),
                        SalesTarget = Convert.ToInt64(row["SPEC_TRADE_SALES_TARGET"].ToString()),
                        Description = row["SPEC_TRADE_DESC"].ToString(),
                        Remarks = row["SPEC_TRADE_REMARKS"].ToString(),
                        
                    }).ToList();

            return item;
        }

        public List<SpecialTradeOfferModel> GetMasterDataList(string BonusID)
        {
            string Qry = " Select SPEC_TRADE_MST_SLNO,SPEC_TRADE_STATUS,SPEC_TRADE_SALES_TARGET,SPEC_TRADE_DESC,SPEC_TRADE_REMARKS from SPECIAL_TRADE_MST Where SPEC_TRADE_MST_SLNO = " +BonusID+ "  ";
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<SpecialTradeOfferModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new SpecialTradeOfferModel
                    {
                        SLNo = Convert.ToInt64(row["SPEC_TRADE_MST_SLNO"].ToString()),
                        TradeStatus = row["SPEC_TRADE_STATUS"].ToString(),
                        SalesTarget = Convert.ToInt64(row["SPEC_TRADE_SALES_TARGET"].ToString()),
                        Description = row["SPEC_TRADE_DESC"].ToString(),
                        Remarks = row["SPEC_TRADE_REMARKS"].ToString()

                    }).ToList();

            return item;
        }

        public IList<SpecialTradeProductModel> GetDetailsList(string BonusID)
        {

            string Qry = " Select m.SPEC_TRADE_MST_SLNO,d.SPECIAL_TRADE_PRODUCT_SLNO,d.PRODUCT_CODE,a.PRODUCT_NAME,a.PACK_SIZE " +
                " From SPECIAL_TRADE_MST m, SPECIAL_TRADE_PRODUCT d, PRODUCT_INFO a " +
                " Where M.SPEC_TRADE_MST_SLNO = D.SPEC_TRADE_MST_SLNO " +
                " And d.PRODUCT_CODE=a.PRODUCT_CODE "+
                "And m.SPEC_TRADE_MST_SLNO = " + BonusID + "";
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<SpecialTradeProductModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new SpecialTradeProductModel
                    {
                        SLNo = Convert.ToInt64(row["SPECIAL_TRADE_PRODUCT_SLNO"].ToString()),
                        ProductCode = row["PRODUCT_CODE"].ToString(),
                        ProductName = row["PRODUCT_NAME"].ToString(),
                        PackSize = row["PACK_SIZE"].ToString()
                    }).ToList();

            return item;
        }

        public IList<SpecialTradeCondition> GetConditionList(string BonusID)
        {
            string Qry = " Select m.SPEC_TRADE_MST_SLNO,d.SPECIAL_TRADE_COND_SLNO,To_Char(d.FROM_DATE,'YYYY-MM-DD') FROM_DATE,To_Char(d.TO_DATE,'YYYY-MM-DD') TO_DATE,d.TARGET " +
                 " From SPECIAL_TRADE_MST m, SPECIAL_TRADE_CONDITION d " +
                 " Where M.SPEC_TRADE_MST_SLNO = D.SPEC_TRADE_MST_SLNO "+
                 " And m.SPEC_TRADE_MST_SLNO = " + BonusID + "";
                 
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<SpecialTradeCondition> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new SpecialTradeCondition
                    {
                        SLNo = Convert.ToInt64(row["SPECIAL_TRADE_COND_SLNO"].ToString()),
                        FromDate = row["FROM_DATE"].ToString(),
                        ToDate = row["TO_DATE"].ToString(),
                        Target = Convert.ToInt64(row["TARGET"].ToString())
                        
                    }).ToList();

            return item;
        }

       
    }
}