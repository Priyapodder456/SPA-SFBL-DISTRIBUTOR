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
    public class RouteRetailerMappingDAO
    {
        IDGenerated idGenerated = new IDGenerated();
        DBHelper dbHelper = new DBHelper();
        DBConnection dbConnection = new DBConnection();
        public string maxID { get; set; }
        public List<RouteRetailerMappingModel> GetRouteDataList(string RouteCode)
        {
            string Qry = "";

            
                //Qry = "Select ROUTE_CODE ,ROUTE_NAME , ROUTE_DESC ,REMARKS  from ROUTE_INFO " +
                //    " Where ROUTE_CODE in (Select ROUTE_CODE from MKT_ROUTE_DTL Where ROUTE_STATUS='A') ";
                //if (RouteCode != "" && RouteCode != null)
                //{
                //    Qry = Qry + " And UPPER(ROUTE_NAME) Like UPPER('" + RouteCode + "%')";
                //}
                //Qry = Qry + " Order by ROUTE_CODE";

            Qry =" SELECT  DISTINCT A.ROUTE_CODE ,A.ROUTE_NAME , A.ROUTE_DESC ,REMARKS " +
                 " FROM ROUTE_INFO A ,MKT_ROUTE_MST  B, MKT_ROUTE_DTL C,VW_LOCATION_RELATION D " +
                 " WHERE  A.ROUTE_CODE=C.ROUTE_CODE AND    B.MKT_ROUTE_MST_SLNO = C.MKT_ROUTE_MST_SLNO  AND    B.MARKET_CODE  = D.MARKET_CODE  AND  C.ROUTE_STATUS='A' " +
                 " AND    D.CUSTOMER_CODE ='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'   ORDER BY ROUTE_NAME";


            DataTable dt = dbHelper.GetDataTable(Qry);
            List<RouteRetailerMappingModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new RouteRetailerMappingModel
                    {
                        RouteCode = row["ROUTE_CODE"].ToString(),
                        RouteName = row["ROUTE_NAME"].ToString()

                    }).ToList();

            return item;
        }



        public Int64 GetMstSLNO(string RouteCode)
        {
            Int64 SL = 0;
            string Qry = "Select ROUTE_RETAILER_MST_SLNO from ROUTE_RETAILER_MST Where ROUTE_CODE='" + RouteCode + "'";
            DataTable dt = dbHelper.GetDataTable(Qry);
            if (dt.Rows.Count > 0)
            {
                SL = Convert.ToInt64(dt.Rows[0][0].ToString());
            }

            return SL;
        }

        public bool Save(RouteRetailerMappingModel master)
        {
            bool isTrue = false;
            string Qry = "";
            Int64? MstSL;


            if (IsMSTExitsByRouteCode(master.RouteCode))  //For Update 
            {

                MstSL = GetMstSLNO(master.RouteCode);
                maxID = MstSL.ToString();
                Qry = "Update ROUTE_RETAILER_MST Set ROUTE_CODE='" + master.RouteCode + "' Where ROUTE_RETAILER_MST_SLNO =" + MstSL + "";


                if (dbHelper.CmdExecute(Qry) > 0)
                {
                    if (master.detailsList != null)
                    {
                        foreach (RouteRetailerMappingDTL model in master.detailsList)
                        {

                            if ((IsMSTExits(MstSL)) && (IsDTLExits(model.RetailerCode, MstSL)))
                            {
                                string Status = model.Status == "Active" ? "A" : "I";
                                //qtyModel.Status = master.Status == "Active" ? "A" : "I";
                                string QrySaleQty = "Update ROUTE_RETAILER_DTL Set RETAILER_STATUS='" + Status + "' Where RETAILER_CODE=" + model.RetailerCode + " and ROUTE_RETAILER_MST_SLNO=" + MstSL + "";
                                if (dbHelper.CmdExecute(QrySaleQty) > 0)
                                {
                                    isTrue = true;
                                }
                            }
                            else
                            {
                                string Status = model.Status == "Active" ? "A" : "I";
                                //qtyModel.Status = master.Status == "Active" ? "A" : "I";
                                //qtyModel.SLNo = idGenerated.getMAXSL("ZONE_AREA_DTL_SLNO", "ZONE_AREA_DTL");
                                Int64 SLNo = idGenerated.getMAXSL("ROUTE_RETAILER_DTL_SLNO", "ROUTE_RETAILER_DTL");
                                string QrySaleQty = "Insert into ROUTE_RETAILER_DTL(ROUTE_RETAILER_DTL_SLNO,ROUTE_RETAILER_MST_SLNO,RETAILER_CODE,RETAILER_STATUS) Values (" + SLNo + "," + MstSL + ",'" + model.RetailerCode + "','" + Status + "')";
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
                master.SLNo = idGenerated.getMAXSL("ROUTE_RETAILER_MST_SLNO", "ROUTE_RETAILER_MST");
                maxID = master.SLNo.ToString();
                Qry = "Insert Into ROUTE_RETAILER_MST(ROUTE_RETAILER_MST_SLNO,ROUTE_CODE) Values(" + master.SLNo + ",'" + master.RouteCode + "')";

                if (dbHelper.CmdExecute(Qry) > 0)
                {
                    if (master.detailsList != null)
                    {
                        foreach (RouteRetailerMappingDTL qtyModel in master.detailsList)
                        {
                            string Status = qtyModel.Status == "Active" ? "A" : "I";
                            Int64 DtlSL = idGenerated.getMAXSL("ROUTE_RETAILER_DTL_SLNO", "ROUTE_RETAILER_DTL");
                            string QrySaleQty = "Insert into ROUTE_RETAILER_DTL(ROUTE_RETAILER_DTL_SLNO,ROUTE_RETAILER_MST_SLNO,RETAILER_CODE,RETAILER_STATUS) Values (" + DtlSL + "," + master.SLNo + ",'" + qtyModel.RetailerCode + "','" + Status + "')";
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

        private bool IsMSTExitsByRouteCode(string RouteCode)
        {
            bool isTrue = false;
            string Qry = "SELECT * FROM ROUTE_RETAILER_MST WHERE ROUTE_CODE = '" + RouteCode + "'";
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
            string Qry = "SELECT * FROM ROUTE_RETAILER_DTL WHERE RETAILER_CODE = '" + RetailerCode + "' and ROUTE_RETAILER_MST_SLNO =" + MstSL + "";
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
            string Qry = "SELECT * FROM ROUTE_RETAILER_MST WHERE ROUTE_RETAILER_MST_SLNO = " + SLNo + "";
            DataTable dt = dbHelper.GetDataTable(Qry);
            if (dt.Rows.Count > 0)
            {
                isTrue = true;
            }

            return isTrue;
        }






        public RouteRetailerMappingModel GetDetaultObject(List<RouteRetailerMappingModel> list)
        {
            RouteRetailerMappingModel model = new RouteRetailerMappingModel();
            if (list != null)
            {
                foreach (RouteRetailerMappingModel nList in list)
                {
                    model.SLNo = nList.SLNo;
                    model.RouteCode = nList.RouteCode;
                    model.RouteName = nList.RouteName;

                }

            }

            return model;
        }

        public List<RouteRetailerMappingDTL> GetDetailsList(string CodeDate)
        {

            string Qry = "Select  m.ROUTE_RETAILER_MST_SLNO,m.ROUTE_CODE,a.ROUTE_NAME,d.ROUTE_RETAILER_DTL_SLNO,d.RETAILER_CODE,b.RETAILER_NAME,d.RETAILER_STATUS " +
  " from ROUTE_RETAILER_MST m ,ROUTE_RETAILER_DTL d ,ROUTE_INFO a,RETAILER_INFO b " +
  " Where M.ROUTE_RETAILER_MST_SLNO=D.ROUTE_RETAILER_MST_SLNO " +
  " and m.ROUTE_CODE=a.ROUTE_CODE and d.RETAILER_CODE=b.RETAILER_CODE ";

            if ((CodeDate != "") && (CodeDate != null))
            {
                Qry = Qry + " and UPPER(m.ROUTE_CODE) = UPPER('" + CodeDate + "')";
            }
            Qry = Qry + "Order By m.ROUTE_CODE";
            DataTable dt = dbHelper.GetDataTable(Qry);

            List<RouteRetailerMappingDTL> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new RouteRetailerMappingDTL
                    {
                        SLNo = Convert.ToInt64(row["ROUTE_RETAILER_DTL_SLNO"].ToString()),
                        RetailerCode = row["RETAILER_CODE"].ToString(),
                        RetailerName = row["RETAILER_NAME"].ToString(),
                        Status = row["RETAILER_STATUS"].ToString() == "A" ? "Active" : "Inactive"

                    }).ToList();

            return item;

        }



        public bool DetailsDeleteData(string DetailCode)
        {
            bool isTrue = false;
            string Qry = "Delete from ROUTE_RETAILER_DTL Where RETAILER_CODE='" + DetailCode + "'";

            if (dbHelper.CmdExecute(Qry) > 0)
            {
                isTrue = true;
            }
            return isTrue;
        }

        public List<RouteRetailerMappingDTL> GetRetailerDataList()
        {
            string Qry = " SELECT   A.RETAILER_CODE ,A.RETAILER_NAME , A.ADDRESS , A.STATUS " +
            " FROM RETAILER_INFO A " +
            "  WHERE  A.STATUS='A' and A.RETAILER_CODE NOT IN (SELECT RETAILER_CODE FROM ROUTE_RETAILER_DTL)  ORDER BY A.RETAILER_CODE DESC ";
           
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<RouteRetailerMappingDTL> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new RouteRetailerMappingDTL
                    {
                        RetailerCode = row["RETAILER_CODE"].ToString(),
                        RetailerName = row["RETAILER_NAME"].ToString(),
                        Address = row["ADDRESS"].ToString(),
                        Status = row["STATUS"].ToString() == "A" ? "Active" : "Inactive"

                    }).ToList();

            return item;
        }


        public List<RouteRetailerMappingModel> GetDataList(string RouteCode)
        {



            //string Qry = " SELECT  DISTINCT  A.ROUTE_CODE ,A.ROUTE_NAME , A.ROUTE_DESC ,REMARKS " +
            //" FROM ROUTE_INFO A ,MKT_ROUTE_MST  B, MKT_ROUTE_DTL C,VW_LOCATION_RELATION D " +
            //" WHERE  A.ROUTE_CODE=C.ROUTE_CODE AND    B.MKT_ROUTE_MST_SLNO = C.MKT_ROUTE_MST_SLNO  AND    B.MARKET_CODE  = D.MARKET_CODE  AND  C.ROUTE_STATUS='A' " +
            //" AND    D.CUSTOMER_CODE ='" + HttpContext.Current.Session["DistributorCode"].ToString() + "'   ORDER BY ROUTE_NAME";



            //string Qry = "Select distinct m.ROUTE_RETAILER_MST_SLNO,m.ROUTE_CODE,a.ROUTE_NAME " +
            //            " from ROUTE_RETAILER_MST m ,ROUTE_RETAILER_DTL d ,ROUTE_INFO a,RETAILER_INFO b " +
            //            " Where M.ROUTE_RETAILER_MST_SLNO=D.ROUTE_RETAILER_MST_SLNO " +
            //            " and m.ROUTE_CODE=a.ROUTE_CODE and d.RETAILER_CODE=b.RETAILER_CODE ";

            string Qry = " Select distinct m.ROUTE_RETAILER_MST_SLNO,m.ROUTE_CODE,a.ROUTE_NAME " +
                          "from ROUTE_RETAILER_MST m ,ROUTE_RETAILER_DTL d ,ROUTE_INFO a " +
                         " Where M.ROUTE_RETAILER_MST_SLNO=D.ROUTE_RETAILER_MST_SLNO " +
                         " and m.ROUTE_CODE=a.ROUTE_CODE   and m.ROUTE_CODE IN (   SELECT  DISTINCT  A.ROUTE_CODE " +
                                                 " FROM ROUTE_INFO A ,MKT_ROUTE_MST  B, MKT_ROUTE_DTL C,VW_LOCATION_RELATION D " +
                                                 " WHERE  A.ROUTE_CODE=C.ROUTE_CODE " +
                                                 " AND    B.MKT_ROUTE_MST_SLNO = C.MKT_ROUTE_MST_SLNO  " +
                                                "  AND    B.MARKET_CODE  = D.MARKET_CODE" +
                                                 " AND  C.ROUTE_STATUS='A'" +
                                                 " AND    D.CUSTOMER_CODE ='" + HttpContext.Current.Session["DistributorCode"].ToString() + "')";

            //Change
            if ((RouteCode != "") && (RouteCode != null))
            {
                Qry = Qry + " and UPPER(m.ROUTE_CODE) = UPPER('" + RouteCode + "') ";
            }
            DataTable dt = dbHelper.GetDataTable(Qry);

            List<RouteRetailerMappingModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new RouteRetailerMappingModel
                    {
                        SLNo = Convert.ToInt64(row["ROUTE_RETAILER_MST_SLNO"].ToString()),
                        RouteCode = row["ROUTE_CODE"].ToString(),
                        RouteName = row["ROUTE_NAME"].ToString()

                    }).ToList();

            return item;
        }
    }
}