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
    public class BeltTerritoryMappingDAO
    {
        IDGenerated idGenerated = new IDGenerated();
        DBHelper dbHelper = new DBHelper();
        DBConnection dbConnection = new DBConnection();
        public string maxID { get; set; }
        public List<BeltTerritoryMappingModel> GetBeltDataList(string BeltCode)
        {
            string Qry = "";
            {
                Qry = "Select BELT_CODE ,BELT_NAME , BELT_ADDRESS ,BELT_REMARKS ,BELT_STATUS  from BELT_INFO " +
                    " Where BELT_CODE in (Select BELT_CODE from AREA_BELT_DTL Where BELT_STATUS='A') ";
                if (BeltCode != "" && BeltCode != null)
                {
                    Qry = Qry + " And UPPER(BELT_NAME) Like UPPER('" + BeltCode + "%')";
                }
                Qry = Qry + " Order by BELT_CODE";
            }
            //if (Mode == "Territory")
            //{
            //    Qry = "Select TERRITORY_CODE Code,TERRITORY_NAME Name, TERRITORY_ADDRESS Address,TERRITORY_REMARKS Remarks,TERRITORY_STATUS Status from TERRITORY_INFO  ";
            //    if (Code != "" && Code != null)
            //    {
            //        Qry = Qry + " Where UPPER(TERRITORY_NAME) Like UPPER('" + Code + "%')";
            //    }
            //    Qry = Qry + " Order by TERRITORY_CODE desc";
            //}


            DataTable dt = dbHelper.GetDataTable(Qry);
            List<BeltTerritoryMappingModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new BeltTerritoryMappingModel
                    {
                        BeltCode = row["BELT_CODE"].ToString(),
                        BeltName = row["BELT_NAME"].ToString()

                    }).ToList();

            return item;
        }



        public List<BeltTerritoryMappingDTL> GetTerritoryDataList(string TerritoryCode)
        {

            string Qry = "";
                Qry = "Select TERRITORY_CODE ,TERRITORY_NAME , TERRITORY_ADDRESS ,TERRITORY_REMARKS ,TERRITORY_STATUS  from TERRITORY_INFO  ";
                if (TerritoryCode != "" && TerritoryCode != null)
                {
                    Qry = Qry + " Where UPPER(TERRITORY_NAME) Like UPPER('" + TerritoryCode + "%')";
                }
                Qry = Qry + " Order by TERRITORY_CODE desc";
            
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<BeltTerritoryMappingDTL> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new BeltTerritoryMappingDTL
                    {
                        TerritoryCode = row["TERRITORY_CODE"].ToString(),
                        TerritoryName = row["TERRITORY_NAME"].ToString(),
                        Status = row["TERRITORY_STATUS"].ToString() == "A" ? "Active" : "Inactive"

                    }).ToList();

            return item;
        }




        public Int64 GetMstSLNO(string BeltCode)
        {
            Int64 SL = 0;
            string Qry = "Select BELT_TERR_MST_SLNO from BELT_TERR_MST Where BELT_CODE='" + BeltCode + "'";
            DataTable dt = dbHelper.GetDataTable(Qry);
            if (dt.Rows.Count > 0)
            {
                SL = Convert.ToInt64(dt.Rows[0][0].ToString());
            }

            return SL;
        }

        public bool Save(BeltTerritoryMappingModel master)
        {
            bool isTrue = false;
            string Qry = "";
            Int64? MstSL;
          

            if (IsMSTExitsByBeltCode(master.BeltCode))  //For Update 
            {

                MstSL = GetMstSLNO(master.BeltCode);
                maxID = MstSL.ToString();
                Qry = "Update BELT_TERR_MST Set BELT_CODE='" + master.BeltCode + "' Where BELT_TERR_MST_SLNO =" + MstSL + "";


                if (dbHelper.CmdExecute(Qry) > 0)
                {
                    if (master.detailsList != null)
                    {
                        foreach (BeltTerritoryMappingDTL model in master.detailsList)
                        {

                            if ((IsMSTExits(MstSL)) && (IsDTLExits(model.TerritoryCode, MstSL)))
                            {
                                string Status = model.Status == "Active" ? "A" : "I";                                
                                string QrySaleQty = "Update BELT_TERR_DTL Set TERRITORY_STATUS='" + Status + "' Where TERRITORY_CODE=" + model.TerritoryCode + " and BELT_TERR_MST_SLNO=" + MstSL + "";
                                if (dbHelper.CmdExecute(QrySaleQty) > 0)
                                {
                                    isTrue = true;
                                }
                            }
                            else
                            {
                                string Status = model.Status == "Active" ? "A" : "I";
                                Int64 SLNo = idGenerated.getMAXSL("BELT_TERR_DTL_SLNO", "BELT_TERR_DTL");
                                string QrySaleQty = "Insert into BELT_TERR_DTL(BELT_TERR_DTL_SLNO,BELT_TERR_MST_SLNO,TERRITORY_CODE,TERRITORY_STATUS) Values (" + SLNo + "," + MstSL + ",'" + model.TerritoryCode + "','" + Status + "')";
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
                master.SLNo = idGenerated.getMAXSL("BELT_TERR_MST_SLNO", "BELT_TERR_MST");
                maxID = master.SLNo.ToString();
                Qry = "Insert Into BELT_TERR_MST(BELT_TERR_MST_SLNO,BELT_CODE) Values(" + master.SLNo + ",'" + master.BeltCode + "')";

                if (dbHelper.CmdExecute(Qry) > 0)
                { 
                    if (master.detailsList != null)
                    {
                        foreach (BeltTerritoryMappingDTL qtyModel in master.detailsList)
                        {
                            string Status = qtyModel.Status == "Active" ? "A" : "I";
                            //qtyModel.Status = master.Status == "Active" ? "A" : "I";
                            Int64 DtlSL = idGenerated.getMAXSL("BELT_TERR_DTL_SLNO", "BELT_TERR_DTL");
                            string QrySaleQty = "Insert into BELT_TERR_DTL(BELT_TERR_DTL_SLNO,BELT_TERR_MST_SLNO,TERRITORY_CODE,TERRITORY_STATUS) Values (" + DtlSL + "," + master.SLNo + ",'" + qtyModel.TerritoryCode + "','" + Status + "')";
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

        private bool IsMSTExitsByBeltCode(string BeltCode)
        {
            bool isTrue = false;
            string Qry = "SELECT * FROM BELT_TERR_MST WHERE BELT_CODE = '" + BeltCode + "'";
            DataTable dt = dbHelper.GetDataTable(Qry);
            if (dt.Rows.Count > 0)
            {
                isTrue = true;
            }

            return isTrue;
        }

        private bool IsDTLExits(string TerritoryCode, Int64? mstSL)
        {
            bool isTrue = false;
            string Qry = "SELECT * FROM BELT_TERR_DTL WHERE TERRITORY_CODE = '" + TerritoryCode + "' and BELT_TERR_MST_SLNO=" + mstSL + "";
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
            string Qry = "SELECT * FROM BELT_TERR_MST WHERE BELT_TERR_MST_SLNO = " + SLNo + "";
            DataTable dt = dbHelper.GetDataTable(Qry);
            if (dt.Rows.Count > 0)
            {
                isTrue = true;
            }

            return isTrue;
        }





      

        public List<BeltTerritoryMappingModel> GetDataList(string BeltCode)
        {

            string Qry = "Select distinct m.BELT_TERR_MST_SLNO,m.BELT_CODE,a.BELT_NAME " +
  " from BELT_TERR_MST m ,BELT_TERR_DTL d ,BELT_INFO a,TERRITORY_INFO b " +
  " Where M.BELT_TERR_MST_SLNO=D.BELT_TERR_MST_SLNO " +
  " and m.BELT_CODE=a.BELT_CODE and d.TERRITORY_CODE=b.TERRITORY_CODE ";

            if ((BeltCode != "") && (BeltCode != null))
            {
                Qry = Qry + " and UPPER(m.BELT_CODE) = UPPER('" + BeltCode + "')";
             }
            DataTable dt = dbHelper.GetDataTable(Qry);

            List<BeltTerritoryMappingModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new BeltTerritoryMappingModel
                    {
                        SLNo = Convert.ToInt64(row["BELT_TERR_MST_SLNO"].ToString()),
                        BeltCode = row["BELT_CODE"].ToString(),
                        BeltName = row["BELT_NAME"].ToString()

                    }).ToList();

            return item;

        }

        public BeltTerritoryMappingModel GetDetaultObject(List<BeltTerritoryMappingModel> list)
        {
            BeltTerritoryMappingModel model = new BeltTerritoryMappingModel();
            if (list != null)
            {
                foreach (BeltTerritoryMappingModel nList in list)
                {
                    model.SLNo = nList.SLNo;
                    model.BeltCode = nList.BeltCode;
                    model.BeltName = nList.BeltName;

                }

            }

            return model;
        }

        public List<BeltTerritoryMappingDTL> GetDetailsList(string BeltCode)
        {

            string Qry = "Select  m.BELT_TERR_MST_SLNO,m.BELT_CODE,a.BELT_NAME,d.BELT_TERR_DTL_SLNO,d.TERRITORY_CODE,b.TERRITORY_NAME,d.TERRITORY_STATUS " +
  " from BELT_TERR_MST m ,BELT_TERR_DTL d ,BELT_INFO a,TERRITORY_INFO b " +
  " Where M.BELT_TERR_MST_SLNO=D.BELT_TERR_MST_SLNO " +
  " and m.BELT_CODE=a.BELT_CODE and d.TERRITORY_CODE=b.TERRITORY_CODE ";

            if ((BeltCode != "") && (BeltCode != null))
            {
                Qry = Qry + " and UPPER(m.BELT_CODE) = UPPER('" + BeltCode + "')";
            }
            
            DataTable dt = dbHelper.GetDataTable(Qry);

            List<BeltTerritoryMappingDTL> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new BeltTerritoryMappingDTL
                    {
                        SLNo = Convert.ToInt64(row["BELT_TERR_DTL_SLNO"].ToString()),
                        TerritoryCode = row["TERRITORY_CODE"].ToString(),
                        TerritoryName = row["TERRITORY_NAME"].ToString(),
                        Status = row["TERRITORY_STATUS"].ToString() == "A" ? "Active" : "Inactive"

                    }).ToList();

            return item;

        }



        public bool DetailsDeleteData(string DetailCode)
        {
            bool isTrue = false;
            string Qry = "Delete from BELT_TERR_DTL Where TERRITORY_CODE='" + DetailCode + "'";

            if (dbHelper.CmdExecute(Qry) > 0)
            {
                isTrue = true;
            }
            return isTrue;
        }

        
    }
}