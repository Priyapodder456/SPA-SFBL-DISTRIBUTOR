using SPAs.DAL.Gateway;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace SPAs.DAL.DAO
{
    public class MarketRetailerMappingDAO
    {
        IDGenerated idGenerated = new IDGenerated();
        DBConnection dbCon = new DBConnection();
        DBHelper dbHelper = new DBHelper();

        public List<MarketRetailerMappingModel> GetMarketDataList(string Code, string Mode )
        {
            string Qry = "";

            if (Mode == "Market")
            {
                Qry = "SELECT MARKET_CODE, MARKET_NAME, MARKET_ADDRESS, MARKET_STATUS, MARKET_REMARKS FROM MARKET_INFO ";
                if (Code != "" && Code != null)
                {
                    Qry = Qry + " Where UPPER(MARKET_NAME) Like UPPER('" + Code + "%')";
                }
                Qry = Qry + " Order by MARKET_CODE";
            }

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<MarketRetailerMappingModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new MarketRetailerMappingModel
                    {
                        MarketCode = row["MARKET_CODE"].ToString(),
                        MarketName = row["MARKET_NAME"].ToString()
                    }).ToList();

            return item;
        }
        public List<MarketRetailerMappingModel> GetRouteDataList(string Code, string Mode)
        {
            string Qry = "";

            if (Mode == "Route")
            {
                Qry = "SELECT ROUTE_CODE, ROUTE_NAME FROM ROUTE_INFO ";
                if (Code != "" && Code != null)
                {
                    Qry = Qry + " Where UPPER(ROUTE_NAME) Like UPPER('" + Code + "%')";
                }
                Qry = Qry + " Order by ROUTE_CODE";
            }

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<MarketRetailerMappingModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new MarketRetailerMappingModel
                    {
                        RouteCode = row["ROUTE_CODE"].ToString(),
                        RouteName = row["ROUTE_NAME"].ToString()
                    }).ToList();

            return item;
        }


        public List<MarketRetailerMappingModel> GetRetailerDataList(string Code, string Mode)
        {
            string Qry = "";

            if (Mode == "Retailer")
            {
                Qry = "SELECT RETAILER_CODE, RETAILER_NAME, RETAILER_CATEGORY, RETAILER_TYPE, ADDRESS, CONTACT_NO, EMAIL, NVL(DISTANCE, 0) DISTANCE, NVL(MONTHLE_AVG_SALES , 0) MONTHLE_AVG_SALES, NVL(CONTRIBUTION , 0) CONTRIBUTION, SPEC_DISCOUNT, NVL(DISCOUNT_VAL, 0) DISCOUNT_VAL, NVL(CREDIT_LIMIT_AMOUNT, 0) CREDIT_LIMIT_AMOUNT, NVL(CREDIT_LIMIT_DAY, 0) CREDIT_LIMIT_DAY, BASE_EXCHQ, REMARKS, STATUS  FROM RETAILER_INFO WHERE RETAILER_CODE BETWEEN '022812' AND '300000'";
                //Qry = "SELECT RETAILER_CODE, RETAILER_NAME, ADDRESS, CONTACT_NO, EMAIL, NVL(DISTANCE, 0) DISTANCE, NVL(MONTHLE_AVG_SALES , 0) MONTHLE_AVG_SALES, NVL(CONTRIBUTION , 0) CONTRIBUTION, SPEC_DISCOUNT, NVL(DISCOUNT_VAL, 0) DISCOUNT_VAL, NVL(CREDIT_LIMIT_AMOUNT, 0) CREDIT_LIMIT_AMOUNT, NVL(CREDIT_LIMIT_DAY, 0) CREDIT_LIMIT_DAY, REMARKS, STATUS  FROM RETAILER_INFO  where RETAILER_CODE BETWEEN '023001' AND '023010' ";
                if (Code != "" && Code != null)
                {
                    Qry = Qry + " AND UPPER(RETAILER_NAME) Like UPPER('" + Code + "%')";
                }
                Qry = Qry + " Order by RETAILER_CODE";
            }

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<MarketRetailerMappingModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new MarketRetailerMappingModel
                    {
                        RetailerCode = row["RETAILER_CODE"].ToString(),
                        RetailerName = row["RETAILER_NAME"].ToString(),
                        RetailerCategory = row["RETAILER_CATEGORY"].ToString(),
                        RetailerType = row["RETAILER_TYPE"].ToString(),
                        Address = row["ADDRESS"].ToString(),
                        SpecialDiscount = row["SPEC_DISCOUNT"].ToString(),
                        ContactNo = row["CONTACT_NO"].ToString(),

                        MonthlyAvgSales = Convert.ToInt64(row["MONTHLE_AVG_SALES"].ToString()),
                        Contribution = Convert.ToInt64(row["CONTRIBUTION"].ToString()),
                        Email = row["EMAIL"].ToString(),
                        Discount = Convert.ToInt64(row["DISCOUNT_VAL"].ToString()),
                        Status = row["STATUS"].ToString(),
                        BaseExHq = row["BASE_EXCHQ"].ToString(),
                        CreLimitAmmount = Convert.ToInt64(row["CREDIT_LIMIT_AMOUNT"].ToString()),
                        CreditLimitDays = Convert.ToInt64(row["CREDIT_LIMIT_DAY"].ToString()),
                        Distance = Convert.ToInt64(row["DISTANCE"].ToString()),
                        Remarks = row["REMARKS"].ToString()


                    }).ToList();

            return item;
        
        }

        public Int64 Save(MarketRetailerMappingModel model)
        {

             string  Status = model.Status == "Active" ? "A" : "I";
            string SpecialDiscount = model.SpecialDiscount == "Yes" ? "Y" : "N";
                //string Status = model.Status == "Active" ? "A" : "I";
                string query = "INSERT INTO RETAILER_MKT_INFO(MARKET_CODE, MARKET_NAME, ROUTE_CODE, ROUTE_NAME, RETAILER_CODE,RETAILER_NAME,ADDRESS,CONTACT_NO,EMAIL,RETAILER_CATEGORY,RETAILER_TYPE,DISTANCE,MONTHLE_AVG_SALES, " +
                         "CONTRIBUTION,BASE_EXCHQ,SPEC_DISCOUNT,DISCOUNT_VAL,CREDIT_LIMIT_AMOUNT,CREDIT_LIMIT_DAY,REMARKS,STATUS) " +
                         "VALUES('" + model.MarketCode + "','" + model.MarketName + "','" + model.RouteCode + "','" + model.RouteName + "','" + model.RetailerCode + "','" + model.RetailerName + "', " +
                         "'" + model.Address + "','" + model.ContactNo + "','" + model.Email + "','" + model.RetailerCategory + "','" + model.RetailerType + "','" + model.Distance + "', " +
                         "'" + model.MonthlyAvgSales + "','" + model.Contribution + "','" + model.BaseExHq + "','" + SpecialDiscount + "','" + model.Discount + "','" + model.CreLimitAmmount + "', " +
                         "'" + model.CreditLimitDays + "','" + model.Remarks + "','" + Status + "')";
                if (dbHelper.CmdExecute(query) > 0)
                {
                    return 0;
                }
                else
                {
                    return 1;
                }
        }
            
        public Int64 Update( MarketRetailerMappingModel model)
             {
                 
                 //model.Status = model.Status == "A" ? "Active" : "Inactive";
                 string Status = model.Status == "Active" ? "A" : "I";
                 string SpecialDiscount = model.SpecialDiscount == "Yes" ? "Y" : "N";
                 
                string query = "UPDATE RETAILER_MKT_INFO SET RETAILER_CODE='" + model.RetailerCode + "',MARKET_NAME='" + model.MarketName + "',ROUTE_CODE='" + model.RouteCode + "',ROUTE_NAME='" + model.RouteName + "', " +
                "RETAILER_NAME='" + model.RetailerName + "',ADDRESS='" + model.Address + "',CONTACT_NO='" + model.ContactNo + "',EMAIL='" + model.Email + "', " +
                "RETAILER_CATEGORY='" + model.RetailerCategory + "',RETAILER_TYPE='" + model.RetailerType + "',DISTANCE='" + model.Distance + "',MONTHLE_AVG_SALES='" + model.MonthlyAvgSales + "'," +
                "CONTRIBUTION='" + model.Contribution + "',BASE_EXCHQ='" + model.BaseExHq + "',SPEC_DISCOUNT='" + SpecialDiscount + "',DISCOUNT_VAL='" + model.Discount + "'," +
                "CREDIT_LIMIT_AMOUNT='" + model.CreLimitAmmount + "',CREDIT_LIMIT_DAY='" + model.CreditLimitDays + "',REMARKS='" + model.Remarks + "',STATUS='" + Status + "' WHERE MARKET_CODE = '" + model.MarketCode + "'";
                if (dbHelper.CmdExecute(query) > 0)
                {
                    return 0;
                }
                else
                {
                    return 1;
                }
            
             }


        public bool IsExist(string marketCode)
        {
            bool isTrue = false;
            string Qry = "SELECT * FROM RETAILER_MKT_INFO WHERE MARKET_CODE = '" + marketCode + "'";
            DataTable dt = dbHelper.GetDataTable(Qry);
            if(dt.Rows.Count>0)
            {
                isTrue = true;
            }

            return isTrue;
        }

        public object GetMarketAllDataList(string Code, string Mode)
        {
            string Qry = "";

            if (Mode == "Market")
            {
 
                Qry = "SELECT MARKET_CODE, MARKET_NAME, ROUTE_CODE, ROUTE_NAME, RETAILER_CODE, RETAILER_NAME, ADDRESS, CONTACT_NO, EMAIL, NVL(DISTANCE, 0) DISTANCE, NVL(MONTHLE_AVG_SALES , 0) MONTHLE_AVG_SALES, NVL(CONTRIBUTION , 0) CONTRIBUTION, SPEC_DISCOUNT, NVL(DISCOUNT_VAL, 0) DISCOUNT_VAL, NVL(CREDIT_LIMIT_AMOUNT, 0) CREDIT_LIMIT_AMOUNT, NVL(CREDIT_LIMIT_DAY, 0) CREDIT_LIMIT_DAY, REMARKS, RETAILER_CATEGORY, RETAILER_TYPE, BASE_EXCHQ, STATUS  FROM RETAILER_MKT_INFO WHERE MARKET_CODE BETWEEN '3647' AND '3655' ";
                if ((Code != "" && Code != null))
                {
                    Qry = Qry + " and UPPER(MARKET_NAME) Like UPPER('" + Code + "%')";
                }
                Qry = Qry + " Order by MARKET_CODE";
            }

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<MarketRetailerMappingModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new MarketRetailerMappingModel
                    {
                        MarketCode = row["MARKET_CODE"].ToString(),
                        MarketName = row["MARKET_NAME"].ToString(),
                        RouteCode = row["ROUTE_CODE"].ToString(),
                        RouteName = row["ROUTE_NAME"].ToString(),
                        RetailerCode = row["RETAILER_CODE"].ToString(),
                        RetailerName = row["RETAILER_NAME"].ToString(),
                        RetailerCategory = row["RETAILER_CATEGORY"].ToString(),
                        RetailerType = row["RETAILER_TYPE"].ToString(),
                        Address = row["ADDRESS"].ToString(),
                        SpecialDiscount = row["SPEC_DISCOUNT"].ToString(),
                        ContactNo = row["CONTACT_NO"].ToString(),
                        MonthlyAvgSales = Convert.ToInt64(row["MONTHLE_AVG_SALES"].ToString()),
                        Contribution = Convert.ToInt64(row["CONTRIBUTION"].ToString()),
                        Email = row["EMAIL"].ToString(),
                        Discount = Convert.ToInt64(row["DISCOUNT_VAL"].ToString()),
                        Status = row["STATUS"].ToString(),
                        BaseExHq = row["BASE_EXCHQ"].ToString(),
                        CreLimitAmmount = Convert.ToInt64(row["CREDIT_LIMIT_AMOUNT"].ToString()),
                        CreditLimitDays = Convert.ToInt64(row["CREDIT_LIMIT_DAY"].ToString()),
                        Distance = Convert.ToInt64(row["DISTANCE"].ToString()),
                        Remarks = row["REMARKS"].ToString()


                    }).ToList();

            return item;
        }
    }
 }