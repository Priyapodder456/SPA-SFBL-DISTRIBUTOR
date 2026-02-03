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
    public class AreaBeltMappingDAO
    {
        IDGenerated idGenerated = new IDGenerated();
        DBHelper dbHelper = new DBHelper();
        DBConnection dbConnection = new DBConnection();
        public string maxID { get; set; }
        public List<AreaBeltMappingModel> GetAreaDataList(string AreaCode)
        {
            string Qry = "";

                Qry = "Select AREA_CODE ,AREA_NAME , AREA_ADDRESS ,AREA_REMARKS ,AREA_STATUS from AREA_INFO "+
                    " Where AREA_CODE in (Select AREA_CODE from ZONE_AREA_DTL Where AREA_STATUS='A') ";
                if (AreaCode != "" && AreaCode != null)
                {
                    Qry = Qry + " And UPPER(AREA_NAME) Like UPPER('" + AreaCode + "%')";
                }
                Qry = Qry + " Order by AREA_CODE";
           
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<AreaBeltMappingModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new AreaBeltMappingModel
                    {
                        AreaCode = row["AREA_CODE"].ToString(),
                        AreaName = row["AREA_NAME"].ToString()                       

                    }).ToList();

            return item;
        }



        public List<AreaBeltMappingDTL> GetBeltDataList(string BeltCode)
        {
            string Qry = "";
            
                Qry = "Select BELT_CODE ,BELT_NAME , BELT_ADDRESS ,BELT_REMARKS ,BELT_STATUS  from BELT_INFO  ";
                if (BeltCode != "" && BeltCode != null)
                {
                    Qry = Qry + " Where UPPER(BELT_NAME) Like UPPER('" + BeltCode + "%')";
                }
                Qry = Qry + " Order by BELT_CODE desc";
            


            DataTable dt = dbHelper.GetDataTable(Qry);
            List<AreaBeltMappingDTL> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new AreaBeltMappingDTL
                    {
                        BeltCode = row["BELT_CODE"].ToString(),
                        BeltName = row["BELT_NAME"].ToString(),
                        Status = row["BELT_STATUS"].ToString() == "A" ? "Active" : "Inactive"

                    }).ToList();

            return item;
        }




        public Int64 GetMstSLNO(string AreaCode)
        {
            Int64 SL = 0;
            string Qry = "Select AREA_BELT_MST_SLNO from AREA_BELT_MST Where AREA_CODE='" + AreaCode + "'";
            DataTable dt = dbHelper.GetDataTable(Qry);
            if (dt.Rows.Count > 0)
            {
                SL = Convert.ToInt64(dt.Rows[0][0].ToString());
            }

            return SL;
        }

        public bool Save(AreaBeltMappingModel master)
        {
            bool isTrue = false;
            string Qry = "";
            Int64? MstSL;
        

            if (IsMSTExitsByAreaCode(master.AreaCode))  //For Update 
            {

                MstSL = GetMstSLNO(master.AreaCode);
                maxID = MstSL.ToString();
                Qry = "Update AREA_BELT_MST Set AREA_CODE='" + master.AreaCode + "' Where AREA_BELT_MST_SLNO =" + MstSL + "";


                if (dbHelper.CmdExecute(Qry) > 0)
                {
                if (master.detailsList != null)
                {
                    foreach (AreaBeltMappingDTL model in master.detailsList)
                    {

                        if ((IsMSTExits(MstSL)) && (IsDTLExits(model.BeltCode, MstSL)))
                        {
                            string Status = model.Status == "Active" ? "A" : "I";
                            //qtyModel.Status = master.Status == "Active" ? "A" : "I";
                            string QrySaleQty = "Update AREA_BELT_DTL Set BELT_STATUS='" + Status + "' Where BELT_CODE=" + model.BeltCode + " and AREA_BELT_MST_SLNO=" + MstSL + "";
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
                            Int64 SLNo = idGenerated.getMAXSL("AREA_BELT_DTL_SLNO", "AREA_BELT_DTL");
                            string QrySaleQty = "Insert into AREA_BELT_DTL(AREA_BELT_DTL_SLNO,AREA_BELT_MST_SLNO,BELT_CODE,BELT_STATUS) Values (" + SLNo + "," + MstSL + ",'" + model.BeltCode + "','" + Status + "')";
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
                master.SLNo = idGenerated.getMAXSL("AREA_BELT_MST_SLNO", "AREA_BELT_MST");
                maxID = master.SLNo.ToString();
                Qry = "Insert Into AREA_BELT_MST(AREA_BELT_MST_SLNO,AREA_CODE) Values(" + master.SLNo + ",'" + master.AreaCode + "')";

                if (dbHelper.CmdExecute(Qry) > 0)
                {
                    if (master.detailsList != null)
                    {
                        foreach (AreaBeltMappingDTL qtyModel in master.detailsList)
                        {
                            string Status = qtyModel.Status == "Active" ? "A" : "I";
                            //qtyModel.Status = master.Status == "Active" ? "A" : "I";
                            Int64 DtlSL = idGenerated.getMAXSL("AREA_BELT_DTL_SLNO", "AREA_BELT_DTL");
                            string QrySaleQty = "Insert into AREA_BELT_DTL(AREA_BELT_DTL_SLNO,AREA_BELT_MST_SLNO,BELT_CODE,BELT_STATUS) Values (" + DtlSL + "," + master.SLNo + ",'" + qtyModel.BeltCode + "','" + Status + "')";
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

        private bool IsMSTExitsByAreaCode(string AreaCode)
        {
            bool isTrue = false;
            string Qry = "SELECT * FROM AREA_BELT_MST WHERE AREA_CODE = '" + AreaCode + "'";
            DataTable dt = dbHelper.GetDataTable(Qry);
            if (dt.Rows.Count > 0)
            {
                isTrue = true;
            }

            return isTrue;
        }

        private bool IsDTLExits(string BeltCode, Int64? MstSL)
        {
            bool isTrue = false;
            string Qry = "SELECT * FROM AREA_BELT_DTL WHERE BELT_CODE = '" + BeltCode + "' and AREA_BELT_MST_SLNO =" + MstSL + "";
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
            string Qry = "SELECT * FROM AREA_BELT_MST WHERE AREA_BELT_MST_SLNO = " + SLNo + "";
            DataTable dt = dbHelper.GetDataTable(Qry);
            if (dt.Rows.Count > 0)
            {
                isTrue = true;
            }

            return isTrue;
        }



        public List<AreaBeltMappingModel> GetDataList(string AreaCode)
        {

            string Qry = "Select distinct m.AREA_BELT_MST_SLNo,m.AREA_CODE,a.AREA_NAME,d.AREA_BELT_DTL_SLNo,d.BELT_CODE,b.BELT_NAME,d.BELT_STATUS " +
  " from AREA_BELT_MST m ,AREA_BELT_DTL d ,AREA_INFO a,BELT_INFO b "+
  " Where M.AREA_BELT_MST_SLNo=D.AREA_BELT_MST_SLNo "+
  " and m.AREA_CODE=a.AREA_CODE and d.BELT_CODE=b.BELT_CODE ";

            if ((AreaCode != "") && (AreaCode != null))
            {
                Qry = Qry + " and UPPER(m.AREA_CODE) = UPPER('" + AreaCode + "')";
            }
            DataTable dt = dbHelper.GetDataTable(Qry);

            List<AreaBeltMappingModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new AreaBeltMappingModel
                    {
                        SLNo = Convert.ToInt64(row["AREA_BELT_MST_SLNo"].ToString()),
                        AreaCode = row["AREA_CODE"].ToString(),
                        AreaName = row["AREA_NAME"].ToString()

                    }).ToList();

            return item;
          
        }

        public AreaBeltMappingModel GetDetaultObject(List<AreaBeltMappingModel> list)
        {
            AreaBeltMappingModel model = new AreaBeltMappingModel();
            if (list != null)
            {
                foreach (AreaBeltMappingModel nList in list)
                {
                    model.SLNo = nList.SLNo;
                    model.AreaCode = nList.AreaCode;
                    model.AreaName = nList.AreaName;
                 
                }

            }
           
            return model;
        }

        public List<AreaBeltMappingDTL> GetDetailsList(string AreaCode)
        {

            string Qry = "Select  m.AREA_BELT_MST_SLNo,m.AREA_CODE,a.AREA_NAME,d.AREA_BELT_DTL_SLNo,d.BELT_CODE,b.BELT_NAME,d.BELT_STATUS " +
  " from AREA_BELT_MST m ,AREA_BELT_DTL d ,AREA_INFO a,BELT_INFO b " +
  " Where M.AREA_BELT_MST_SLNo=D.AREA_BELT_MST_SLNo " +
  " and m.AREA_CODE=a.AREA_CODE and d.BELT_CODE=b.BELT_CODE ";

            if ((AreaCode != "") && (AreaCode != null))
            {
                Qry = Qry + " and UPPER(m.AREA_CODE) Like UPPER('" + AreaCode + "')";
            }
            DataTable dt = dbHelper.GetDataTable(Qry);

            List<AreaBeltMappingDTL> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new AreaBeltMappingDTL
                    {
                        SLNo = Convert.ToInt64(row["AREA_BELT_DTL_SLNo"].ToString()),
                        BeltCode = row["BELT_CODE"].ToString(),
                        BeltName = row["BELT_NAME"].ToString(),
                        Status = row["BELT_STATUS"].ToString() == "A" ? "Active" : "Inactive"

                    }).ToList();

            return item;
          
        }



        public bool DetailsDeleteData(string DetailCode)
        {
            bool isTrue = false;
            string Qry = "Delete from AREA_BELT_DTL Where BELT_CODE='" + DetailCode + "'";

            if (dbHelper.CmdExecute(Qry) > 0)
            {
                isTrue = true;
            }
            return isTrue;
        }

    }
}