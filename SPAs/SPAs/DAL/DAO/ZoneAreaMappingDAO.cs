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
    public class ZoneAreaMappingDAO
    {
        IDGenerated idGenerated = new IDGenerated();
        DBHelper dbHelper = new DBHelper();
        DBConnection dbConnection = new DBConnection();
        public string maxID { get; set; }
        public List<ZoneAreaMappingModel> GetZoneDataList(string ZoneCode)
        {
            string Qry = "Select ZONE_CODE ,ZONE_NAME , ZONE_ADDRESS ,ZONE_REMARKS ,ZONE_STATUS  from ZONE_INFO " +
                    " Where ZONE_STATUS = 'A' ";
                if (ZoneCode != "" && ZoneCode != null)
                {
                    Qry = Qry + " And UPPER(ZONE_NAME) Like UPPER('" + ZoneCode + "%')";
                }
                Qry = Qry + " Order by ZONE_NAME";         
            

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<ZoneAreaMappingModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new ZoneAreaMappingModel
                    {
                        ZoneCode = row["ZONE_CODE"].ToString(),
                        ZoneName = row["ZONE_NAME"].ToString()

                    }).ToList();

            return item;
        }






        public Int64 GetMstSLNO(string ZoneCode)
        {
            Int64 SL = 0;
            string Qry = "Select ZONE_AREA_MST_SLNO from ZONE_AREA_MST Where ZONE_CODE='" + ZoneCode + "'";
            DataTable dt = dbHelper.GetDataTable(Qry);
            if (dt.Rows.Count > 0)
            {
               SL=Convert.ToInt64(dt.Rows[0][0].ToString());
            }

            return SL;
        }

        public bool Save(ZoneAreaMappingModel master)
        {
            bool isTrue = false;
            string Qry = "";
            Int64? MstSL;


            if (IsMSTExitsByZoneCode(master.ZoneCode))  //For Update 
            {

                MstSL = GetMstSLNO(master.ZoneCode);
                maxID = MstSL.ToString();
                Qry = "Update ZONE_AREA_MST Set ZONE_CODE='" + master.ZoneCode + "' Where ZONE_AREA_MST_SLNO=" + MstSL + "";


                if (dbHelper.CmdExecute(Qry) > 0)
                {
                    if (master.detailsList != null)
                    {
                        foreach (ZoneAreaMappingDTL model in master.detailsList)
                        {

                            if ((IsMSTExits(MstSL)) && (IsDTLExits(model.AreaCode, MstSL)))
                            {
                                string Status = model.Status == "Active" ? "A" : "I";
                       
                                string QrySaleQty = "Update ZONE_AREA_DTL Set AREA_STATUS='" + Status + "' Where AREA_CODE=" + model.AreaCode + " and ZONE_AREA_MST_SLNO=" + MstSL + "";
                                if (dbHelper.CmdExecute(QrySaleQty) > 0)
                                {
                                    isTrue = true;
                                }
                            }
                            else
                            {
                                string Status = model.Status == "Active" ? "A" : "I";

                                Int64 SLNo = idGenerated.getMAXSL("ZONE_AREA_DTL_SLNO", "ZONE_AREA_DTL");
                                string QrySaleQty = "Insert into ZONE_AREA_DTL(ZONE_AREA_DTL_SLNO,ZONE_AREA_MST_SLNO,AREA_CODE,AREA_STATUS) Values (" + SLNo + "," + MstSL + ",'" + model.AreaCode + "','" + Status + "')";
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
                master.SLNo = idGenerated.getMAXSL("ZONE_AREA_MST_SLNO", "ZONE_AREA_MST");
                maxID = master.SLNo.ToString();
                Qry = "Insert Into ZONE_AREA_MST(ZONE_AREA_MST_SLNO,ZONE_CODE) Values(" + master.SLNo + ",'" + master.ZoneCode + "')";

                if (dbHelper.CmdExecute(Qry) > 0)
                {
                    if (master.detailsList != null)
                    {
                        foreach (ZoneAreaMappingDTL qtyModel in master.detailsList)
                        {
                            string Status = qtyModel.Status == "Active" ? "A" : "I";

                            Int64 DtlSL = idGenerated.getMAXSL("ZONE_AREA_DTL_SLNO", "ZONE_AREA_DTL");
                            string QrySaleQty = "Insert into ZONE_AREA_DTL(ZONE_AREA_DTL_SLNO,ZONE_AREA_MST_SLNO,AREA_CODE,AREA_STATUS) Values (" + DtlSL + "," + master.SLNo + ",'" + qtyModel.AreaCode + "','" + Status + "')";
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

        private bool IsMSTExitsByZoneCode(string ZoneCode)
        {
            bool isTrue = false;
            string Qry = "SELECT * FROM ZONE_AREA_MST WHERE ZONE_CODE = '" + ZoneCode + "'";
            DataTable dt = dbHelper.GetDataTable(Qry);
            if (dt.Rows.Count > 0)
            {
                isTrue = true;
            }

            return isTrue;  
        }

        private bool IsDTLExits(string AreaCode, Int64? MstSL)
        {
            bool isTrue = false;
            string Qry = "SELECT * FROM ZONE_AREA_DTL WHERE AREA_CODE = '" + AreaCode + "' and ZONE_AREA_MST_SLNO =" + MstSL + "";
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
            string Qry = "SELECT * FROM ZONE_AREA_MST WHERE ZONE_AREA_MST_SLNO = " + SLNo + "";
            DataTable dt = dbHelper.GetDataTable(Qry);
            if (dt.Rows.Count > 0)
            {
                isTrue = true;
            }

            return isTrue;   
        }




    
        public List<ZoneAreaMappingModel> GetDataList(string ZoneCode)
        {

            string Qry =  "Select distinct m.ZONE_AREA_MST_SLNO,m.ZONE_CODE,a.ZONE_NAME " +
                          " from ZONE_AREA_MST m ,ZONE_AREA_DTL d ,ZONE_INFO a,AREA_INFO b " +
                          " Where M.ZONE_AREA_MST_SLNO=D.ZONE_AREA_MST_SLNO " +
                          " and m.ZONE_CODE=a.ZONE_CODE and d.AREA_CODE=b.AREA_CODE ";

            if ((ZoneCode != "") && (ZoneCode != null))
            {
                Qry = Qry + " And UPPER(m.ZONE_CODE) Like UPPER('" + ZoneCode + "')";
                
            }

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<ZoneAreaMappingModel> item;           
            item = (from DataRow row in dt.Rows
                    select new ZoneAreaMappingModel
                    {
                        SLNo = Convert.ToInt64(row["ZONE_AREA_MST_SLNO"].ToString()),
                        ZoneCode = row["ZONE_CODE"].ToString(),
                        ZoneName = row["ZONE_NAME"].ToString()

                    }).ToList();

            return item;

        }

        public ZoneAreaMappingModel GetDetaultObject(List<ZoneAreaMappingModel> list)
        {
            ZoneAreaMappingModel model = new ZoneAreaMappingModel();
            if (list != null)
            {
                foreach (ZoneAreaMappingModel nList in list)
                {
                    model.SLNo = nList.SLNo;
                    model.ZoneCode = nList.ZoneCode;
                    model.ZoneName = nList.ZoneName;
                }

            }

            return model;
        }

        public List<ZoneAreaMappingDTL> GetDetailsList(string ZoneCode)
        {
            string Qry =  " Select  m.ZONE_AREA_MST_SLNO,m.ZONE_CODE,a.ZONE_NAME,d.ZONE_AREA_DTL_SLNO,d.AREA_CODE,b.AREA_NAME,d.AREA_STATUS " +
                          " from ZONE_AREA_MST m ,ZONE_AREA_DTL d ,ZONE_INFO a,AREA_INFO b " +
                          " Where M.ZONE_AREA_MST_SLNO=D.ZONE_AREA_MST_SLNO " +
                          " and m.ZONE_CODE=a.ZONE_CODE and d.AREA_CODE=b.AREA_CODE ";

            if ((ZoneCode != "") && (ZoneCode != null))
            {
                Qry = Qry + " And UPPER(m.ZONE_CODE) Like UPPER('" + ZoneCode + "')";               
            }
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<ZoneAreaMappingDTL> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new ZoneAreaMappingDTL
                    {
                        SLNo = Convert.ToInt64(row["ZONE_AREA_DTL_SLNO"].ToString()),
                        AreaCode = row["AREA_CODE"].ToString(),
                        AreaName = row["AREA_NAME"].ToString(),
                        Status = row["AREA_STATUS"].ToString() == "A" ? "Active" : "Inactive"

                    }).ToList();

            return item;

        }



        public bool DetailsDeleteData(string DetailCode)
        {
            bool isTrue = false;
            string Qry = "Delete from ZONE_AREA_DTL Where AREA_CODE='" + DetailCode + "'";
            if (dbHelper.CmdExecute(Qry) > 0)
            {
                isTrue = true;
            }
            return isTrue;
        }

        public List<ZoneAreaMappingDTL> GetAreaDataList(string AreaCode)
        {        
            string Qry = "Select AREA_CODE ,AREA_NAME , AREA_ADDRESS ,AREA_REMARKS ,AREA_STATUS  from AREA_INFO  ";
            if (AreaCode != "" && AreaCode != null)
            {
                Qry = Qry + " Where UPPER(AREA_NAME) Like UPPER('" + AreaCode + "%')";
            }
            Qry = Qry + " Order by AREA_CODE desc";
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<ZoneAreaMappingDTL> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new ZoneAreaMappingDTL
                    {
                        AreaCode = row["AREA_CODE"].ToString(),
                        AreaName = row["AREA_NAME"].ToString(),
                        Status = row["AREA_STATUS"].ToString() == "A" ? "Active" : "Inactive"

                    }).ToList();

            return item;
        }

    }
}