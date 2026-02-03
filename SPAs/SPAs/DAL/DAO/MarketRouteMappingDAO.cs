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
    public class MarketRouteMappingDAO
    {
        IDGenerated idGenerated = new IDGenerated();
        DBHelper dbHelper = new DBHelper();
        DBConnection dbConnection = new DBConnection();
        public string maxID { get; set; }
        public List<MarketRouteMappingModel> GetMarketDataList(string MarketCode)
        {

            string Qry = "";
                Qry = "Select MARKET_CODE ,MARKET_NAME , MARKET_ADDRESS ,MARKET_REMARKS ,MARKET_STATUS  from MARKET_INFO " +
                    " Where MARKET_CODE in (Select MARKET_CODE from TERR_MKT_DTL Where MARKET_STATUS='A') ";
                if (MarketCode != "" && MarketCode != null)
                {
                    Qry = Qry + " And UPPER(MARKET_NAME) Like UPPER('" + MarketCode + "%')";
                }
                Qry = Qry + " Order by MARKET_CODE";
            
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<MarketRouteMappingModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new MarketRouteMappingModel
                    {
                        MarketCode = row["MARKET_CODE"].ToString(),
                        MarketName = row["MARKET_NAME"].ToString()

                    }).ToList();

            return item;
        }


        public Int64 GetMstSLNO(string MarketCode)
        {
            Int64 SL = 0;
            string Qry = "Select MKT_ROUTE_MST_SLNO from MKT_ROUTE_MST Where MARKET_CODE='" + MarketCode + "'";
            DataTable dt = dbHelper.GetDataTable(Qry);
            if (dt.Rows.Count > 0)
            {
                SL = Convert.ToInt64(dt.Rows[0][0].ToString());
            }

            return SL;
        }

        public bool Save(MarketRouteMappingModel master)
        {
            bool isTrue = false;
            string Qry = "";
            Int64? MstSL;


            if (IsMSTExitsByMarketCode(master.MarketCode))  //For Update 
            {

                MstSL = GetMstSLNO(master.MarketCode);
                maxID = MstSL.ToString();
                Qry = "Update MKT_ROUTE_MST Set MARKET_CODE='" + master.MarketCode + "' Where MKT_ROUTE_MST_SLNO =" + MstSL + "";


                if (dbHelper.CmdExecute(Qry) > 0)
                {
                    if (master.detailsList != null)
                    {
                        foreach (MarketRouteMappingDTL model in master.detailsList)
                        {

                            if ((IsMSTExits(MstSL)) && (IsDTLExits(model.RouteCode, MstSL)))
                            {
                                string Status = model.Status == "Active" ? "A" : "I";                             
                                string QrySaleQty = "Update MKT_ROUTE_DTL Set ROUTE_STATUS='" + Status + "' Where ROUTE_CODE=" + model.RouteCode + " and MKT_ROUTE_MST_SLNO=" + MstSL + "";
                                if (dbHelper.CmdExecute(QrySaleQty) > 0)
                                {
                                    isTrue = true;
                                }
                            }
                            else
                            {
                                string Status = model.Status == "Active" ? "A" : "I";
                                Int64 SLNo = idGenerated.getMAXSL("MKT_ROUTE_DTL_SLNO", "MKT_ROUTE_DTL");
                                string QrySaleQty = "Insert into MKT_ROUTE_DTL(MKT_ROUTE_DTL_SLNO,MKT_ROUTE_MST_SLNO,ROUTE_CODE,ROUTE_STATUS) Values (" + SLNo + "," + MstSL + ",'" + model.RouteCode + "','" + Status + "')";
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
                master.SLNo = idGenerated.getMAXSL("MKT_ROUTE_MST_SLNO", "MKT_ROUTE_MST");
                maxID = master.SLNo.ToString();
                Qry = "Insert Into MKT_ROUTE_MST(MKT_ROUTE_MST_SLNO,MARKET_CODE) Values(" + master.SLNo + ",'" + master.MarketCode + "')";

                if (dbHelper.CmdExecute(Qry) > 0)
                { 
                    if (master.detailsList != null)
                    {
                        foreach (MarketRouteMappingDTL qtyModel in master.detailsList)
                        {
                            string Status = qtyModel.Status == "Active" ? "A" : "I";

                            Int64 DtlSL = idGenerated.getMAXSL("MKT_ROUTE_DTL_SLNO", "MKT_ROUTE_DTL");
                            string QrySaleQty = "Insert into MKT_ROUTE_DTL(MKT_ROUTE_DTL_SLNO,MKT_ROUTE_MST_SLNO,ROUTE_CODE,ROUTE_STATUS) Values (" + DtlSL + "," + master.SLNo + ",'" + qtyModel.RouteCode + "','" + Status + "')";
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

        private bool IsMSTExitsByMarketCode(string MarketCode)
        {
            bool isTrue = false;
            string Qry = "SELECT * FROM MKT_ROUTE_MST WHERE MARKET_CODE = '" + MarketCode + "'";
            DataTable dt = dbHelper.GetDataTable(Qry);
            if (dt.Rows.Count > 0)
            {
                isTrue = true;
            }

            return isTrue;
        }

        private bool IsDTLExits(string RouteCode, Int64? MstSL)
        {
            bool isTrue = false;
            string Qry = "SELECT * FROM MKT_ROUTE_DTL WHERE ROUTE_CODE = '" + RouteCode + "' and MKT_ROUTE_MST_SLNO =" + MstSL + "";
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
            string Qry = "SELECT * FROM MKT_ROUTE_MST WHERE MKT_ROUTE_MST_SLNO = " + SLNo + "";
            DataTable dt = dbHelper.GetDataTable(Qry);
            if (dt.Rows.Count > 0)
            {
                isTrue = true;
            }

            return isTrue;
        }

        

        public List<MarketRouteMappingModel> GetDataList(string MarketCode)
        {

            string Qry = "Select distinct m.MKT_ROUTE_MST_SLNO,m.MARKET_CODE,a.MARKET_NAME " +
  " from MKT_ROUTE_MST m ,MKT_ROUTE_DTL d ,MARKET_INFO a,ROUTE_INFO b " +
  " Where M.MKT_ROUTE_MST_SLNO=D.MKT_ROUTE_MST_SLNO " +
  " and m.MARKET_CODE=a.MARKET_CODE and d.ROUTE_CODE=b.ROUTE_CODE ";

            if ((MarketCode != "") && (MarketCode != null))
            {
                Qry = Qry + "  and UPPER(m.MARKET_CODE) = UPPER('" + MarketCode + "')";
            }
            DataTable dt = dbHelper.GetDataTable(Qry);

            List<MarketRouteMappingModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new MarketRouteMappingModel
                    {
                        SLNo = Convert.ToInt64(row["MKT_ROUTE_MST_SLNO"].ToString()),
                        MarketCode = row["MARKET_CODE"].ToString(),
                        MarketName = row["MARKET_NAME"].ToString()

                    }).ToList();

            return item;

        }

        public MarketRouteMappingModel GetDetaultObject(List<MarketRouteMappingModel> list)
        {
            MarketRouteMappingModel model = new MarketRouteMappingModel();
            if (list != null)
            {
                foreach (MarketRouteMappingModel nList in list)
                {
                    model.SLNo = nList.SLNo;
                    model.MarketCode = nList.MarketCode;
                    model.MarketName = nList.MarketName;

                }

            }

            return model;
        }

        public List<MarketRouteMappingDTL> GetDetailsList(string MarketCode)
        {

            string Qry = "Select  m.MKT_ROUTE_MST_SLNO,m.MARKET_CODE,a.MARKET_NAME,d.MKT_ROUTE_DTL_SLNO,d.ROUTE_CODE,b.ROUTE_NAME,d.ROUTE_STATUS " +
  " from MKT_ROUTE_MST m ,MKT_ROUTE_DTL d ,MARKET_INFO a,ROUTE_INFO b " +
  " Where M.MKT_ROUTE_MST_SLNO=D.MKT_ROUTE_MST_SLNO " +
  " and m.MARKET_CODE=a.MARKET_CODE and d.ROUTE_CODE=b.ROUTE_CODE ";

            if ((MarketCode != "") && (MarketCode != null))
            {
                Qry = Qry + " and UPPER(m.MARKET_CODE) = UPPER('" + MarketCode + "')";
            }

            DataTable dt = dbHelper.GetDataTable(Qry);

            List<MarketRouteMappingDTL> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new MarketRouteMappingDTL
                    {
                        SLNo = Convert.ToInt64(row["MKT_ROUTE_DTL_SLNO"].ToString()),
                        RouteCode = row["ROUTE_CODE"].ToString(),
                        RouteName = row["ROUTE_NAME"].ToString(),
                        Status = row["ROUTE_STATUS"].ToString() == "A" ? "Active" : "Inactive"

                    }).ToList();

            return item;

        }



        public bool DetailsDeleteData(string DetailCode)
        {
            bool isTrue = false;
            string Qry = "Delete from MKT_ROUTE_DTL Where ROUTE_CODE='" + DetailCode + "'";

            if (dbHelper.CmdExecute(Qry) > 0)
            {
                isTrue = true;
            }
            return isTrue;
        }

        public List<MarketRouteMappingDTL> GetRouteDataList(string RouteCode)
        {

                string Qry = "";
                Qry = "Select ROUTE_CODE , ROUTE_NAME  from ROUTE_INFO  ";
                if (RouteCode != "" && RouteCode != null)
                {
                    Qry = Qry + " Where UPPER(ROUTE_NAME) Like UPPER('" + RouteCode + "%')";
                }
                Qry = Qry + " Order by ROUTE_CODE desc";
            

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<MarketRouteMappingDTL> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new MarketRouteMappingDTL
                    {
                        RouteCode = row["ROUTE_CODE"].ToString(),
                        RouteName = row["ROUTE_NAME"].ToString()
                       

                    }).ToList();

            return item;
        }
    }
}