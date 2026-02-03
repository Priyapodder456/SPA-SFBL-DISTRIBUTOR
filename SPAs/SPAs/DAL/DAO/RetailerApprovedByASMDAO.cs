using SPAs.DAL.DAO;
using SPAs.DAL.Gateway;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OracleClient;
using System.Globalization;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class RetailerApprovedByASMDAO
    {
        IDGenerated idGenerated = new IDGenerated();
        DBHelper dbHelper = new DBHelper();
        DBConnection dbConnection = new DBConnection();
        string CntDateTime = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss", CultureInfo.CurrentCulture);
        public string maxID { get; set; }



        public List<RetailerApprovedByASMModel> GetTerritoryList(string AreaCode)
        {
           

            string Qry = "SELECT distinct DISTRIBUTOR_CODE, DISTRIBUTOR_NAME FROM (" +
" SELECT DISTINCT CUSTOMER_CODE DISTRIBUTOR_CODE,CUSTOMER_NAME DISTRIBUTOR_NAME,2 SLNO  FROM VW_LOCATION_RELATION " +
" WHERE TERRITORY_CODE='" + AreaCode + "' ORDER BY SLNO)";

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<RetailerApprovedByASMModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new RetailerApprovedByASMModel
                    {
                        TerritoryCode = row["DISTRIBUTOR_CODE"].ToString(),
                        TerritoryName = row["DISTRIBUTOR_NAME"].ToString()

                    }).ToList();
            return item;
        }


        public List<RetailerApprovedByASMModel> GetTerritoryList()
        {
           string AreaCode = HttpContext.Current.Session["DistributorCode"].ToString();

            string Qry = "SELECT distinct DISTRIBUTOR_CODE, DISTRIBUTOR_NAME FROM (" +

" SELECT DISTINCT CUSTOMER_CODE DISTRIBUTOR_CODE,CUSTOMER_NAME DISTRIBUTOR_NAME,2 SLNO  FROM VW_LOCATION_RELATION " +
" WHERE TERRITORY_CODE='" + AreaCode + "' ORDER BY SLNO)";

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<RetailerApprovedByASMModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new RetailerApprovedByASMModel
                    {
                        TerritoryCode = row["DISTRIBUTOR_CODE"].ToString(),
                        TerritoryName = row["DISTRIBUTOR_NAME"].ToString()

                    }).ToList();
            return item;
        }


        public List<RetailerApprovedByASMModel> GetDistributorList(string TerritoryCode)
        {
           

            string Qry =" SELECT distinct DISTRIBUTOR_CODE, DISTRIBUTOR_NAME||' | '||DISTRIBUTOR_CODE|| ' | '||DB_LOCATION DISTRIBUTOR_NAME, DB_LOCATION FROM (" +          
                        " SELECT DISTINCT CUSTOMER_CODE DISTRIBUTOR_CODE,CUSTOMER_NAME DISTRIBUTOR_NAME, DB_LOCATION, 2 SLNO  FROM VW_LOCATION_RELATION " +
                        " WHERE TERRITORY_CODE='" + TerritoryCode + "' ORDER BY SLNO)";

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<RetailerApprovedByASMModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new RetailerApprovedByASMModel
                    {
                        DistributorCode = row["DISTRIBUTOR_CODE"].ToString(),
                        DistributorName = row["DISTRIBUTOR_NAME"].ToString()

                    }).ToList();
            return item;
        }

        public List<RetailerApprovedByASMModel> GetMarketList(string DistributorCode)
        {
            string Qry = " SELECT distinct MARKET_CODE, MARKET_NAME|| ' | ' ||MARKET_CODE MARKET_NAME FROM ( " +           
                         " SELECT  MARKET_CODE, MARKET_NAME,2 SLNO  FROM VW_LOCATION_RELATION " +
                         " WHERE CUSTOMER_CODE='" + DistributorCode + "' ORDER BY SLNO) ";


            DataTable dt = dbHelper.GetDataTable(Qry);
            List<RetailerApprovedByASMModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new RetailerApprovedByASMModel
                    {
                        MarketCode = row["MARKET_CODE"].ToString(),
                        MarketName = row["MARKET_NAME"].ToString()

                    }).ToList();
            return item;
        }
        public List<RetailerApprovedByASMModel> GetRouteList(string MarketCode)
        {
            string Qry = "SELECT distinct ROUTE_CODE, ROUTE_NAME||' | '||ROUTE_CODE ROUTE_NAME FROM ( " +
      
" SELECT  ROUTE_CODE, ROUTE_NAME,2 SLNO  FROM VW_ALL_LOCATION_RELATION " +
" WHERE MARKET_CODE= '" + MarketCode + "' ORDER BY SLNO)";





            DataTable dt = dbHelper.GetDataTable(Qry);
            List<RetailerApprovedByASMModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new RetailerApprovedByASMModel
                    {
                        RouteCode = row["ROUTE_CODE"].ToString(),
                        RouteName = row["ROUTE_NAME"].ToString()

                    }).ToList();
            return item;
        }


        public List<RetailerApprovedByASMModel> GetPendingList(string AreaCode, string MarketCode, string DistributorCode, string TerritoryCode, string RouteCode)
        {
            string Qry = " SELECT  A.RETAILER_CODE, " +
                        " A.RETAILER_NAME , " +
                        " B.ADDRESS RETAILER_ADDRESS, " +
                        " B.CONTACT_PERSON, " +
                        " B.CONTACT_NO,  " +
                        " DECODE (B.RETAILER_TYPE,'R', 'Retailer','W', 'Wholesale','B', 'Both')RETAILER_TYPE,  " +
                        " D.RETAILER_CATEGORY_DETAILS RETAILER_CATEGORY,  " +
                        " DECODE (B.LOCATION_TYPE,'R', 'Rular','UM', 'Urban/Metro','SU', 'Semi-Urban')LOCATION_TYPE, " +
                        " A.ROUTE_NAME , " +
                        " A.MARKET_NAME, " +
                        " C.CUSTOMER_CODE DISTRIBUTOR_CODE, " +
                        " C.CUSTOMER_NAME DISTRIBUTOR_NAME, " +
                        " C.DB_LOCATION, " +
                        " A.RETAILER_ENTRY_DATE, " +
                        " A.CHECK_STATUS, " +
                        " A.APPROVED_STATUS, " +
                        " TO_CHAR(A.APPROVED_DATE,'dd/MM/yyyy') APPROVED_DATE " +
                        " FROM VW_ALL_LOCATION_RELATION A, RETAILER_INFO B,VW_LOCATION_RELATION C,RETAILER_CATEGORY_INFO D " +
                        " WHERE  A.RETAILER_CODE=B.RETAILER_CODE " +
                        " AND  A.MARKET_CODE=c.MARKET_CODE " +
                        " AND   B.RETAILER_CATEGORY = D.RETAILER_CATEGORY_CODE(+) " +
                        " AND   A.CHECK_STATUS ='A'  " +
                        " AND   A.APPROVED_STATUS='P' ";
                         //AND  (A.BELT_CODE        = :P_AREA_CODE   OR   :P_AREA_CODE ='ALL')
                         //       AND  (A.TERRITORY_CODE   = :P_TERRITORY_CODE   OR   :P_TERRITORY_CODE ='ALL')
                         //       AND  (C.CUSTOMER_CODE    = :P_DISTRIBUTOR_CODE OR   :P_DISTRIBUTOR_CODE ='ALL')
                         //       AND  (A.MARKET_CODE      = :P_MARKET_CODE      OR   :P_MARKET_CODE ='ALL' )
                         //       AND  (A.ROUTE_CODE       = :P_ROUTE_CODE       OR   :P_ROUTE_CODE  ='ALL')

            if (AreaCode != "" && AreaCode != null)
            {
                Qry = Qry + " AND A.BELT_CODE   = '" + AreaCode + "'";
            }

            if (TerritoryCode != "" && TerritoryCode != null)
            {
                Qry = Qry + " AND A.TERRITORY_CODE   = '" + TerritoryCode + "'";
            }

            if (DistributorCode != "" && DistributorCode != null)
            {
                Qry = Qry + " AND C.CUSTOMER_CODE    = '" + DistributorCode + "' ";
            }
            if (MarketCode != "" && MarketCode != null)
            {
                Qry = Qry + " AND A.MARKET_CODE = '" + MarketCode + "'";
            }
            if (RouteCode != "" && RouteCode != null)
            {
                Qry = Qry + " AND A.ROUTE_CODE   = '" + RouteCode + "'";
            }

            Qry = Qry + " ORDER BY RETAILER_CODE";

            OracleConnection con = new OracleConnection(dbConnection.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(Qry, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<RetailerApprovedByASMModel> items = new List<RetailerApprovedByASMModel>();

            while (reader.Read())
            {
                RetailerApprovedByASMModel modelData = new RetailerApprovedByASMModel();

                modelData.RetailerCode = reader["RETAILER_CODE"].ToString();
                modelData.RetailerName = reader["RETAILER_NAME"].ToString();
                modelData.RetailerAddress = reader["RETAILER_ADDRESS"].ToString();
                modelData.ContactPerson = reader["CONTACT_PERSON"].ToString();
                modelData.ContactNo = reader["CONTACT_NO"].ToString();
                modelData.RetailerType = reader["RETAILER_TYPE"].ToString();
                modelData.RetailerCategory = reader["RETAILER_CATEGORY"].ToString();
                modelData.RetailerLocation = reader["LOCATION_TYPE"].ToString();
                modelData.Route = reader["ROUTE_NAME"].ToString();
                modelData.Market = reader["MARKET_NAME"].ToString();
                modelData.DBLocation = reader["DB_LOCATION"].ToString();
                modelData.Status = reader["APPROVED_STATUS"].ToString();
                modelData.ApprovedDate = reader["APPROVED_DATE"].ToString();
                if (modelData.Status == "P")
                {
                    modelData.Status = "Pending";
                }
                if (modelData.Status == "A")
                {
                    modelData.Status = "Approved";
                }
                if (modelData.Status == "C")
                {
                    modelData.Status = "Cancel";
                }
                items.Add(modelData);
            }
            con.Close();
            return items;

        }
        public List<RetailerApprovedByASMModel> GetCancelList(string AreaCode, string MarketCode, string DistributorCode, string TerritoryCode, string RouteCode)
        {
            string Qry = "SELECT  A.RETAILER_CODE, " +
                        " A.RETAILER_NAME , " +
                        " B.ADDRESS RETAILER_ADDRESS, " +
                        " B.CONTACT_PERSON, " +
                        " B.CONTACT_NO, " +
                        " DECODE (B.RETAILER_TYPE,'R', 'Retailer','W', 'Wholesale','B', 'Both')RETAILER_TYPE, " +
                        " D.RETAILER_CATEGORY_DETAILS RETAILER_CATEGORY,  " +
                        " DECODE (B.LOCATION_TYPE,'R', 'Rular','UM', 'Urban/Metro','SU', 'Semi-Urban')LOCATION_TYPE, " +
                        " A.ROUTE_NAME , " +
                        " A.MARKET_NAME,  " +
                        " C.CUSTOMER_CODE DISTRIBUTOR_CODE, " +
                        " C.CUSTOMER_NAME DISTRIBUTOR_NAME, " +
                        " C.DB_LOCATION, " +
                        " A.RETAILER_ENTRY_DATE, " +
                        " A.CHECK_STATUS, " +
                        " A.APPROVED_STATUS, " +
                         " TO_CHAR(A.APPROVED_DATE,'dd/MM/yyyy') APPROVED_DATE " +
                        " FROM VW_ALL_LOCATION_RELATION A, RETAILER_INFO B,VW_LOCATION_RELATION C,RETAILER_CATEGORY_INFO D " +
                        "        WHERE A.RETAILER_CODE=B.RETAILER_CODE " +
                        "        AND  A.MARKET_CODE=c.MARKET_CODE " +
                        "        AND   B.RETAILER_CATEGORY = D.RETAILER_CATEGORY_CODE(+) " +
                        "         AND   A.CHECK_STATUS ='A' " +
                        "        AND   A.APPROVED_STATUS='C' ";
                               

            if (AreaCode != "" && AreaCode != null)
            {
                Qry = Qry + " AND A.BELT_CODE   = '" + AreaCode + "'";
            }

            if (TerritoryCode != "" && TerritoryCode != null)
            {
                Qry = Qry + " AND A.TERRITORY_CODE   = '" + TerritoryCode + "'";
            }

            if (DistributorCode != "" && DistributorCode != null)
            {
                Qry = Qry + " AND C.CUSTOMER_CODE    = '" + DistributorCode + "' ";
            }
            if (MarketCode != "" && MarketCode != null)
            {
                Qry = Qry + " AND A.MARKET_CODE = '" + MarketCode + "'";
            }
            if (RouteCode != "" && RouteCode != null)
            {
                Qry = Qry + " AND A.ROUTE_CODE   = '" + RouteCode + "'";
            }
            Qry = Qry + " ORDER BY RETAILER_CODE";




            OracleConnection con = new OracleConnection(dbConnection.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(Qry, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<RetailerApprovedByASMModel> items = new List<RetailerApprovedByASMModel>();

            while (reader.Read())
            {
                RetailerApprovedByASMModel modelData = new RetailerApprovedByASMModel();

                modelData.RetailerCode = reader["RETAILER_CODE"].ToString();
                modelData.RetailerName = reader["RETAILER_NAME"].ToString();
                modelData.RetailerAddress = reader["RETAILER_ADDRESS"].ToString();
                modelData.ContactPerson = reader["CONTACT_PERSON"].ToString();
                modelData.ContactNo = reader["CONTACT_NO"].ToString();
                modelData.RetailerType = reader["RETAILER_TYPE"].ToString();
                modelData.RetailerCategory = reader["RETAILER_CATEGORY"].ToString();
                modelData.RetailerLocation = reader["LOCATION_TYPE"].ToString();
                modelData.Route = reader["ROUTE_NAME"].ToString();
                modelData.Market = reader["MARKET_NAME"].ToString();
                modelData.DBLocation = reader["DB_LOCATION"].ToString();
                modelData.Status = reader["APPROVED_STATUS"].ToString();
                modelData.ApprovedDate = reader["APPROVED_DATE"].ToString();
                if (modelData.Status == "P")
                {
                    modelData.Status = "Pending";
                }
                if (modelData.Status == "A")
                {
                    modelData.Status = "Approved";
                }
                if (modelData.Status == "C")
                {
                    modelData.Status = "Cancel";
                }
                items.Add(modelData);
            }
            con.Close();
            return items;
        }
        public List<RetailerApprovedByASMModel> GetRecommendList(string AreaCode, string MarketCode, string DistributorCode, string TerritoryCode, string RouteCode)
        {
            string Qry = "SELECT  A.RETAILER_CODE, "+
                        " A.RETAILER_NAME , "+
                        " B.ADDRESS RETAILER_ADDRESS, "+
                        " B.CONTACT_PERSON, "+
                        " B.CONTACT_NO, "+
                        " DECODE (B.RETAILER_TYPE,'R', 'Retailer','W', 'Wholesale','B', 'Both')RETAILER_TYPE, "+
                        " D.RETAILER_CATEGORY_DETAILS RETAILER_CATEGORY,  "+
                        " DECODE (B.LOCATION_TYPE,'R', 'Rular','UM', 'Urban/Metro','SU', 'Semi-Urban')LOCATION_TYPE, "+
                        " A.ROUTE_NAME , "+
                        " A.MARKET_NAME,  "+
                        " C.CUSTOMER_CODE DISTRIBUTOR_CODE, "+
                        " C.CUSTOMER_NAME DISTRIBUTOR_NAME, "+
                        " C.DB_LOCATION, "+
                        " A.RETAILER_ENTRY_DATE, "+
                        " A.CHECK_STATUS,  "+
                        " A.APPROVED_STATUS, "+
                        " TO_CHAR(A.APPROVED_DATE,'dd/MM/yyyy') APPROVED_DATE " +
                        " FROM VW_ALL_LOCATION_RELATION A, RETAILER_INFO B,VW_LOCATION_RELATION C,RETAILER_CATEGORY_INFO D "+
                        "        WHERE A.RETAILER_CODE=B.RETAILER_CODE "+
                        "        AND  A.MARKET_CODE=c.MARKET_CODE "+
                        "        AND   B.RETAILER_CATEGORY = D.RETAILER_CATEGORY_CODE(+) "+
                        "         AND   A.CHECK_STATUS ='A' "+
                        "        AND   A.APPROVED_STATUS='A' ";

            if (AreaCode != "" && AreaCode != null)
            {
                Qry = Qry + " AND A.BELT_CODE   = '" + AreaCode + "'";
            }
            if (TerritoryCode != "" && TerritoryCode != null)
            {
                Qry = Qry + " AND A.TERRITORY_CODE   = '" + TerritoryCode + "'";
            }

            if (DistributorCode != "" && DistributorCode != null)
            {
                Qry = Qry + " AND C.CUSTOMER_CODE    = '" + DistributorCode + "' ";
            }
            if (MarketCode != "" && MarketCode != null)
            {
                Qry = Qry + " AND A.MARKET_CODE = '" + MarketCode + "'";
            }
            if (RouteCode != "" && RouteCode != null)
            {
                Qry = Qry + " AND A.ROUTE_CODE   = '" + RouteCode + "'";
            }
            Qry = Qry + " ORDER BY RETAILER_CODE";


            OracleConnection con = new OracleConnection(dbConnection.StringRead());
            con.Open();
            OracleCommand cmd = new OracleCommand(Qry, con);
            OracleDataReader reader = cmd.ExecuteReader();
            List<RetailerApprovedByASMModel> items = new List<RetailerApprovedByASMModel>();

            while (reader.Read())
            {
                RetailerApprovedByASMModel modelData = new RetailerApprovedByASMModel();

                modelData.RetailerCode = reader["RETAILER_CODE"].ToString();
                modelData.RetailerName = reader["RETAILER_NAME"].ToString();
                modelData.RetailerAddress = reader["RETAILER_ADDRESS"].ToString();
                modelData.ContactPerson = reader["CONTACT_PERSON"].ToString();
                modelData.ContactNo = reader["CONTACT_NO"].ToString();
                modelData.RetailerType = reader["RETAILER_TYPE"].ToString();
                modelData.RetailerCategory = reader["RETAILER_CATEGORY"].ToString();
                modelData.RetailerLocation = reader["LOCATION_TYPE"].ToString();
                modelData.Route = reader["ROUTE_NAME"].ToString();
                modelData.Market = reader["MARKET_NAME"].ToString();
                modelData.DBLocation = reader["DB_LOCATION"].ToString();
                modelData.Status = reader["APPROVED_STATUS"].ToString();
                modelData.ApprovedDate = reader["APPROVED_DATE"].ToString();
                if (modelData.Status == "P")
                {
                    modelData.Status = "Pending";
                }
                if (modelData.Status == "A")
                {
                    modelData.Status = "Approved";
                }
                if (modelData.Status == "C")
                {
                    modelData.Status = "Cancel";
                }
                items.Add(modelData);
            }
            con.Close();
            return items;
        }


        public bool Save(RetailerApprovedByASMModel master)
        {
            bool isTrue = false;
            string Qry = "";
            string month = DateTime.Now.Month.ToString().Length == 1 ? "0" + DateTime.Now.Month.ToString() : DateTime.Now.Month.ToString();
            string year = DateTime.Now.Year.ToString().Substring(2, 2);
   
            if ((master.AreaCode == "") || (master.AreaCode == null))
            { 
            }
            else
            {  //For Update 
                
                if (master.detailsList != null)
                {
                    foreach (RetailerApprovedByASMModel detailmodel in master.detailsList)
                    {
                        string date = DateTime.Now.ToString("dd/MM/yyyy");        
                        string status = "";
                        if (detailmodel.Status == "Pending")
                        {
                            status = "P";
                        }
                        if (detailmodel.Status == "Approved")
                        {
                            status = "A";
                        }
                        if (detailmodel.Status == "Cancel")
                        {
                            status = "C";
                        }
                      
                        if (detailmodel.Status == "Pending" && GetRetalierCode(detailmodel.RetailerCode, status))
                        {
                            Qry = " UPDATE RETAILER_INFO SET RETAILER_NAME  = '" + detailmodel.RetailerName + "', ADDRESS = '" + detailmodel.RetailerAddress + "', " +
                                " CONTACT_PERSON = '" + detailmodel.ContactPerson + "', CONTACT_NO = '" + detailmodel.ContactNo + "', APPROVED_STATUS = '" + status + "',APPROVED_BY = '" + HttpContext.Current.Session["DistributorCode"].ToString() + "',APPROVED_DATE = To_date('" + CntDateTime + "','dd/MM/yyyy HH24:MI:SS') WHERE RETAILER_CODE = '" + detailmodel.RetailerCode + "'";
                        }
                        else if (detailmodel.Status == "Approved" && GetRetalierCode(detailmodel.RetailerCode, status))
                        {
                            Qry = " UPDATE RETAILER_INFO SET RETAILER_NAME  = '" + detailmodel.RetailerName + "', ADDRESS = '" + detailmodel.RetailerAddress + "', " +
                                " CONTACT_PERSON = '" + detailmodel.ContactPerson + "', CONTACT_NO = '" + detailmodel.ContactNo + "', APPROVED_STATUS = '" + status + "',APPROVED_BY = '" + HttpContext.Current.Session["DistributorCode"].ToString() + "',APPROVED_DATE = To_date('" + CntDateTime + "','dd/MM/yyyy HH24:MI:SS') WHERE RETAILER_CODE = '" + detailmodel.RetailerCode + "'";
                        }
                        else if (detailmodel.Status == "Cancel" && GetRetalierCode(detailmodel.RetailerCode, status))
                        {
                            Qry = " UPDATE RETAILER_INFO SET RETAILER_NAME  = '" + detailmodel.RetailerName + "', ADDRESS = '" + detailmodel.RetailerAddress + "', " +
                                " CONTACT_PERSON = '" + detailmodel.ContactPerson + "', CONTACT_NO = '" + detailmodel.ContactNo + "', APPROVED_STATUS = '" + status + "',APPROVED_BY = '" + HttpContext.Current.Session["DistributorCode"].ToString() + "',APPROVED_DATE = To_date('" + CntDateTime + "','dd/MM/yyyy HH24:MI:SS') WHERE RETAILER_CODE = '" + detailmodel.RetailerCode + "'";
                        }
                        else
                        {
                          Qry = " UPDATE RETAILER_INFO SET RETAILER_NAME  = '" + detailmodel.RetailerName + "', ADDRESS = '" + detailmodel.RetailerAddress + "', " +
                                " CONTACT_PERSON = '" + detailmodel.ContactPerson + "', CONTACT_NO = '" + detailmodel.ContactNo + "', APPROVED_STATUS = '" + status + "',APPROVED_BY = '" + HttpContext.Current.Session["DistributorCode"].ToString() + "',APPROVED_DATE = TO_Date('" + CntDateTime + "','dd/mm/yyyy HH24:MI:SS') WHERE RETAILER_CODE = '" + detailmodel.RetailerCode + "'";
                        }
                       
                        if (dbHelper.CmdExecute(Qry) > 0)
                        {
                            isTrue = true;
                        }
                    }
                }                
            }

            return isTrue;
        }


        private bool GetRetalierCode(string retailerCode, string status)
        {
            bool isTrue = false;
            string Qry = "SELECT RETAILER_CODE, CHECK_STATUS FROM RETAILER_INFO WHERE  RETAILER_CODE= '" + retailerCode + "' AND APPROVED_STATUS = '" + status + "'";
            DataTable dt = dbHelper.GetDataTable(Qry);
            if (dt.Rows.Count > 0)
            {
                isTrue = true;
            }

            return isTrue;
        }



        public DataTable AllRetailerExcel(RetailerApprovedByASMModel model)
        {

            DataTable dt = new DataTable();
            string Qry = " SELECT  A.RETAILER_CODE, " +
                        " A.RETAILER_NAME , " +
                        " B.RETAILER_NAME_BN, " +
                        " B.ADDRESS RETAILER_ADDRESS, " +
                        " B.RETAILER_ADDRESS_BN, " +
                        " B.CONTACT_PERSON, " +
                        " B.CONTACT_NO, " +
                        " B.EMAIL CONTACT_E_MAIL, " +
                        " B.RETAILER_TYPE RETAILER_TYPE, " +
                        " DECODE (B.RETAILER_TYPE,'R', 'Retailer','W', 'Wholesale','B', 'Both')RETAILER_TYPE_DESC, " +
                        " B.RETAILER_CATEGORY RETAILER_CATEGORY, " +
                        " D.RETAILER_CATEGORY_DETAILS RETAILER_CATEGORY_DESC, " +
                        " B.LOCATION_TYPE , " +
                        " DECODE (B.LOCATION_TYPE,'R', 'Rular','UM', 'Urban/Metro','SU', 'Semi-Urban')LOCATION_TYPE_DESC, " +
                        " B.STATUS, " +
                        " DECODE (B.STATUS,'A', 'Active','I', 'Inactive')STATUS_DESC, " +
                        " B.MONTHLY_AVG, " +
                        " A.ROUTE_CODE , " +
                        " A.ROUTE_NAME , " +
                        " A.MARKET_CODE, " +
                        " A.MARKET_NAME, " +
                        " C.CUSTOMER_CODE DISTRIBUTOR_CODE, " +
                        " C.CUSTOMER_NAME DISTRIBUTOR_NAME, " +
                        " A.TERRITORY_CODE, " +
                        " A.TERRITORY_NAME , " +
                        " C.DB_LOCATION, " +
                        " A.RETAILER_ENTRY_DATE, " +
                        " A.CHECK_STATUS RECOMMEND_STATUS," +
                        " DECODE (A.CHECK_STATUS,'P', 'Pending','C', 'Cancel','A', 'Recommend')RECOMMEND_STATUS_DESC, " +
                        " A.CHECK_BY RECOMMEND_BY, " +
                        " A.CHECK_DATE RECOMMEND_DATE, " +
                        " A.APPROVED_STATUS, " +
                        " DECODE (A.APPROVED_STATUS,'P', 'Pending','C', 'Cancel','A', 'Approved')APPROVED_STATUS_DESC," +
                        " A.APPROVED_BY, " +
                        " A.APPROVED_DATE " +
                        " FROM VW_ALL_LOCATION_RELATION A, RETAILER_INFO B,VW_LOCATION_RELATION C,RETAILER_CATEGORY_INFO D " +
                        "        WHERE A.RETAILER_CODE=B.RETAILER_CODE " +
                        "        AND  A.MARKET_CODE=c.MARKET_CODE " +
                        "        AND   B.RETAILER_CATEGORY = D.RETAILER_CATEGORY_CODE(+)";

            if (model.AreaCode != "" && model.AreaCode != null)
            {
                Qry = Qry + " AND A.BELT_CODE   = '" + model.AreaCode + "'";
            }
            if (model.TerritoryCode != "" && model.TerritoryCode != null)
            {
                Qry = Qry + " AND A.TERRITORY_CODE   = '" + model.TerritoryCode + "'";
            }
            if (model.DistributorCode != "" && model.DistributorCode != null)
            {
                Qry = Qry + " AND C.CUSTOMER_CODE    = '" + model.DistributorCode + "' ";
            }
            if (model.MarketCode != "" && model.MarketCode != null)
            {
                Qry = Qry + " AND A.MARKET_CODE = '" + model.MarketCode + "'";
            }
            if (model.RouteCode != "" && model.RouteCode != null)
            {
                Qry = Qry + " AND A.ROUTE_CODE   = '" + model.RouteCode + "'";
            }

            Qry = Qry + "  ORDER BY RETAILER_CODE,A.ROUTE_CODE,A.MARKET_CODE,C.CUSTOMER_CODE,A.TERRITORY_CODE";

            
            dt = dbHelper.GetDataTable(Qry);
            return dt;
        }

    }
}