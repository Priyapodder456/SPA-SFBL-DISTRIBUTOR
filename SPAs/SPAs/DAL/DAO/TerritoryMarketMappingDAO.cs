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
    public class TerritoryMarketMappingDAO
    {
        IDGenerated idGenerated = new IDGenerated();
        DBHelper dbHelper = new DBHelper();
        DBConnection dbConnection = new DBConnection();
        public string maxID { get; set; }
        public List<TerritoryMarketMappingModel> GetTerritoryDataList(string TerritoryCode)
        {
            string Qry = "";

            
            
                Qry = "Select TERRITORY_CODE ,TERRITORY_NAME , TERRITORY_ADDRESS ,TERRITORY_REMARKS ,TERRITORY_STATUS  from TERRITORY_INFO " +
                    " Where TERRITORY_CODE in (Select TERRITORY_CODE from BELT_TERR_DTL Where TERRITORY_STATUS='A') ";
                if (TerritoryCode != "" && TerritoryCode != null)
                {
                    Qry = Qry + " And UPPER(TERRITORY_NAME) Like UPPER('" + TerritoryCode + "%')";
                }
                Qry = Qry + " Order by TERRITORY_CODE";


            DataTable dt = dbHelper.GetDataTable(Qry);
            List<TerritoryMarketMappingModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new TerritoryMarketMappingModel
                    {
                        TerritoryCode = row["TERRITORY_CODE"].ToString(),
                        TerritoryName = row["TERRITORY_NAME"].ToString()

                    }).ToList();

            return item;
        }


        public List<TerritoryMarketMappingDTL> GetMarketDataList(string MarketCode)
        {

            string Qry = "";
                Qry = "Select MARKET_CODE ,MARKET_NAME , MARKET_ADDRESS ,MARKET_REMARKS ,MARKET_STATUS from MARKET_INFO  ";
                if (MarketCode != "" && MarketCode != null)
                {
                    Qry = Qry + " Where UPPER(MARKET_NAME) Like UPPER('" + MarketCode + "%')";
                }
                Qry = Qry + " Order by MARKET_CODE desc";
            


            DataTable dt = dbHelper.GetDataTable(Qry);
            List<TerritoryMarketMappingDTL> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new TerritoryMarketMappingDTL
                    {
                        MarketCode = row["MARKET_CODE"].ToString(),
                        MarketName = row["MARKET_NAME"].ToString(),
                        Status = row["MARKET_STATUS"].ToString() == "A" ? "Active" : "Inactive"

                    }).ToList();

            return item;
        }


        public Int64 GetMstSLNO(string TerritoryCode)
        {
            Int64 SL = 0;
            string Qry = "Select TERR_MKT_MST_SLNO from TERR_MKT_MST Where TERRITORY_CODE='" + TerritoryCode + "'";
            DataTable dt = dbHelper.GetDataTable(Qry);
            if (dt.Rows.Count > 0)
            {
                SL = Convert.ToInt64(dt.Rows[0][0].ToString());
            }

            return SL;
        }

        public bool Save(TerritoryMarketMappingModel master)
        {
            bool isTrue = false;
            string Qry = "";
            Int64? MstSL;


            if (IsMSTExitsByTerritoryCode(master.TerritoryCode))  //For Update 
            {

                MstSL = GetMstSLNO(master.TerritoryCode);
                maxID = MstSL.ToString();
                Qry = "Update TERR_MKT_MST Set TERRITORY_CODE='" + master.TerritoryCode + "' Where TERR_MKT_MST_SLNO =" + MstSL + "";

                if (dbHelper.CmdExecute(Qry) > 0)
                {
                    if (master.detailsList != null)
                    {
                        foreach (TerritoryMarketMappingDTL model in master.detailsList)
                        {

                            if ((IsMSTExits(MstSL)) && (IsDTLExits(model.MarketCode, MstSL)))
                            {
                                string Status = model.Status == "Active" ? "A" : "I";
                             
                                string QrySaleQty = "Update TERR_MKT_DTL Set MARKET_STATUS='" + Status + "' Where MARKET_CODE=" + model.MarketCode + " and TERR_MKT_MST_SLNO=" + MstSL + "";
                                if (dbHelper.CmdExecute(QrySaleQty) > 0)
                                {
                                    isTrue = true;
                                }
                            }
                            else
                            {
                                string Status = model.Status == "Active" ? "A" : "I";

                                Int64 SLNo = idGenerated.getMAXSL("TERR_MKT_DTL_SLNO", "TERR_MKT_DTL");
                                string QrySaleQty = "Insert into TERR_MKT_DTL(TERR_MKT_DTL_SLNO,TERR_MKT_MST_SLNO,MARKET_CODE,MARKET_STATUS) Values (" + SLNo + "," + MstSL + ",'" + model.MarketCode + "','" + Status + "')";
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
                master.SLNo = idGenerated.getMAXSL("TERR_MKT_MST_SLNO", "TERR_MKT_MST");
                maxID = master.SLNo.ToString();
                Qry = "Insert Into TERR_MKT_MST(TERR_MKT_MST_SLNO,TERRITORY_CODE) Values(" + master.SLNo + ",'" + master.TerritoryCode + "')";

                if (dbHelper.CmdExecute(Qry) > 0)
                {
                    if (master.detailsList != null)
                    {
                        foreach (TerritoryMarketMappingDTL qtyModel in master.detailsList)
                        {
                            string Status = qtyModel.Status == "Active" ? "A" : "I";

                            Int64 DtlSL = idGenerated.getMAXSL("TERR_MKT_DTL_SLNO", "TERR_MKT_DTL");
                            string QrySaleQty = "Insert into TERR_MKT_DTL(TERR_MKT_DTL_SLNO,TERR_MKT_MST_SLNO,MARKET_CODE,MARKET_STATUS) Values (" + DtlSL + "," + master.SLNo + ",'" + qtyModel.MarketCode + "','" + Status + "')";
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

        private bool IsMSTExitsByTerritoryCode(string TerritoryCode)
        {
            bool isTrue = false;
            string Qry = "SELECT * FROM TERR_MKT_MST WHERE TERRITORY_CODE = '" + TerritoryCode + "'";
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
            string Qry = "SELECT * FROM TERR_MKT_DTL WHERE MARKET_CODE = '" + MarketCode + "' and TERR_MKT_MST_SLNO =" + MstSL + "";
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
            string Qry = "SELECT * FROM TERR_MKT_MST WHERE TERR_MKT_MST_SLNO = " + SLNo + "";
            DataTable dt = dbHelper.GetDataTable(Qry);
            if (dt.Rows.Count > 0)
            {
                isTrue = true;
            }

            return isTrue;
        }


       



        public TerritoryMarketMappingModel GetDetaultObject(List<TerritoryMarketMappingModel> list)
        {
            TerritoryMarketMappingModel model = new TerritoryMarketMappingModel();
            if (list != null)
            {
                foreach (TerritoryMarketMappingModel nList in list)
                {
                    model.SLNo = nList.SLNo;
                    model.TerritoryCode = nList.TerritoryCode;
                    model.TerritoryName = nList.TerritoryName;

                }

            }

            return model;
        }

        public List<TerritoryMarketMappingDTL> GetDetailsList(string TerritoryCode)
        {

            string Qry = "Select  m.TERR_MKT_MST_SLNO,m.TERRITORY_CODE,a.TERRITORY_NAME,d.TERR_MKT_DTL_SLNO,d.MARKET_CODE,b.MARKET_NAME,d.MARKET_STATUS " +
  " from TERR_MKT_MST m ,TERR_MKT_DTL d ,TERRITORY_INFO a,MARKET_INFO b " +
  " Where M.TERR_MKT_MST_SLNO=D.TERR_MKT_MST_SLNO " +
  " and m.TERRITORY_CODE=a.TERRITORY_CODE and d.MARKET_CODE=b.MARKET_CODE ";

            if ((TerritoryCode != "") && (TerritoryCode != null))
            {
                Qry = Qry + " and UPPER(m.TERRITORY_CODE) = UPPER('" + TerritoryCode + "')";
            }

            DataTable dt = dbHelper.GetDataTable(Qry);

            List<TerritoryMarketMappingDTL> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new TerritoryMarketMappingDTL
                    {
                        SLNo = Convert.ToInt64(row["TERR_MKT_DTL_SLNO"].ToString()),
                        MarketCode = row["MARKET_CODE"].ToString(),
                        MarketName = row["MARKET_NAME"].ToString(),
                        Status = row["MARKET_STATUS"].ToString() == "A" ? "Active" : "Inactive"

                    }).ToList();

            return item;

        }



        public bool DetailsDeleteData(string DetailCode)
        {
            bool isTrue = false;
            string Qry = "Delete from TERR_MKT_DTL Where MARKET_CODE='" + DetailCode + "'";

            if (dbHelper.CmdExecute(Qry) > 0)
            {
                isTrue = true;
            }
            return isTrue;
        }



        public List<TerritoryMarketMappingModel> GetDataList(string TerritoryCode)
        {
            string Qry = "Select distinct m.TERR_MKT_MST_SLNO,m.TERRITORY_CODE,a.TERRITORY_NAME " +
  " from TERR_MKT_MST m ,TERR_MKT_DTL d ,TERRITORY_INFO a,MARKET_INFO b " +
  " Where M.TERR_MKT_MST_SLNO=D.TERR_MKT_MST_SLNO " +
  " and m.TERRITORY_CODE=a.TERRITORY_CODE and d.MARKET_CODE=b.MARKET_CODE ";

            if ((TerritoryCode != "") && (TerritoryCode != null))
            {
                Qry = Qry + " and UPPER(m.TERRITORY_CODE) = UPPER('" + TerritoryCode + "')";
            }
            DataTable dt = dbHelper.GetDataTable(Qry);

            List<TerritoryMarketMappingModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new TerritoryMarketMappingModel
                    {
                        SLNo = Convert.ToInt64(row["TERR_MKT_MST_SLNO"].ToString()),
                        TerritoryCode = row["TERRITORY_CODE"].ToString(),
                        TerritoryName = row["TERRITORY_NAME"].ToString()

                    }).ToList();

            return item;
        }
    }
}