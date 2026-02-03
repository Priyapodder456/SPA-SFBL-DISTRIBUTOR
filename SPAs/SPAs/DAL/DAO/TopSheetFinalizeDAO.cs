using SPAs.DAL.Common;
using SPAs.DAL.Gateway;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace SPAs.DAL.DAO
{
    public class TopSheetFinalizeDAO
    {
        IDGenerated idGenerated = new IDGenerated();
        DBHelper dbHelper = new DBHelper();
        DBConnection dbConnection = new DBConnection();
        public string maxID { get; set; }
      

        string CntDate = DateTime.Now.ToString("dd/MM/yyyy");
        DateFormate dateFormate = new DateFormate();
        public List<TopSheetFinalizeModel> GetDefaultDataForTopSheetFinalize(string DistributorCode, string CauseTypeCode, string ChallanDate)
        {
            //add AND  CAUSE_TYPE = '" + CauseTypeCode + "'
            string Qry = " SELECT  MST_SL_NO,TO_CHAR(SEND_FAC_DATE,'dd/MM/yyyy') SEND_FAC_DATE,TERRITORY_CODE, TERRITORY_NAME, CUSTOMER_CODE, CUSTOMER_NAME,  DB_LOCATION, MARKET_CODE_NAME, CHALLAN_NUMBER, TO_CHAR(CHALLAN_DATE,'dd/MM/yyyy') CHALLAN_DATE, CAUSE_TYPE, CAUSE_TYPE_NAME, CUST_CONTACT_PERSON, CUSTOMER_CONTACT_NO,TSO_CODE, TSO_NAME, TSO_CONTACT_NO,NVL(SEND_CARTON_QTY,0)SEND_CARTON_QTY, NVL(SEND_BAG_QTY,0) SEND_BAG_QTY, DRIVER_CODE, DRIVER_NAME, DRIVER_CONTACT_NO, VEHICLE_NO" +
                " FROM REPLACE_TOP_SHEET_FINALIZE  WHERE  CUSTOMER_CODE = '" + DistributorCode + "' AND  CAUSE_TYPE = '" + CauseTypeCode + "' AND  TO_CHAR(CHALLAN_DATE,'dd/MM/yyyy') ='" + ChallanDate + "' ";

            DataTable dt = dbHelper.GetDataTable(Qry);
            if(dt.Rows.Count<=0)
            {
                 Qry = " SELECT  TERRITORY_CODE, TERRITORY_NAME, CUSTOMER_CODE, CUSTOMER_NAME, CUSTOMER_ADDRESS, DB_LOCATION, MARKET_CODE_NAME, CHALLAN_NUMBER, TO_CHAR(CHALLAN_DATE,'dd/MM/yyyy') CHALLAN_DATE, CAUSE_TYPE, CAUSE_TYPE_NAME, CUST_CONTACT_PERSON, CUSTOMER_CONTACT_NO,TSO_CODE, TSO_NAME, TSO_CONTACT_NO," +
                       " '' MST_SL_NO, 0 SEND_CARTON_QTY,0 SEND_BAG_QTY,'' DRIVER_CODE,'' DRIVER_NAME,'' DRIVER_CONTACT_NO,'' VEHICLE_NO" +
                       " FROM VW_REPLACE_TOP_SHEET_FINALIZE  WHERE  CUSTOMER_CODE = '" + DistributorCode + "'  AND  CAUSE_TYPE = '" + CauseTypeCode + "' AND  TO_CHAR(CHALLAN_DATE,'dd/MM/yyyy') ='" + ChallanDate + "' ";

                DataTable dtTemp = dbHelper.GetDataTable(Qry);
                dt = dtTemp;
            }
       
         
            List<TopSheetFinalizeModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new TopSheetFinalizeModel
                    {
                        SendDate = CntDate,
                        TerritoryCode = row["TERRITORY_CODE"].ToString(),
                        TerritoryName = row["TERRITORY_NAME"].ToString(),
                        TSOCode = row["TSO_CODE"].ToString(),
                        TSOName = row["TSO_NAME"].ToString(),
                        TSOContactNo = row["TSO_CONTACT_NO"].ToString(),
                        DistributorCode = row["CUSTOMER_CODE"].ToString(),
                        DistributorName = row["CUSTOMER_NAME"].ToString(),
                        DBLocation = row["DB_LOCATION"].ToString(),
                        DistributorsContactPerson = row["CUST_CONTACT_PERSON"].ToString(),
                        DistributorsContactPersonNo = row["CUSTOMER_CONTACT_NO"].ToString(),
                        ChallanDate = row["CHALLAN_DATE"].ToString(),
                        ChallanNo = row["CHALLAN_NUMBER"].ToString(),
                        Market = row["MARKET_CODE_NAME"].ToString(),
                        CauseTypeCode = row["CAUSE_TYPE"].ToString(),
                        CauseTypeName = row["CAUSE_TYPE_NAME"].ToString(),


                        //--------------

                        //DriverName = row["DRIVER_CODE"].ToString(),
                        SLNO = row["MST_SL_NO"].ToString(),
                        DriverName = row["DRIVER_NAME"].ToString(),
                        DriverContactNo = row["DRIVER_CONTACT_NO"].ToString(),
                        VehicleNo = row["VEHICLE_NO"].ToString(),
                        SendBagQty = Convert.ToInt64(row["SEND_BAG_QTY"].ToString()),
                        SendCartonQty = Convert.ToInt64(row["SEND_CARTON_QTY"].ToString()),

                    }).ToList();

            return item;
        }
      
        public List<TopSheetFinalizeModel> GetViewList()
        {


            string Qry = " SELECT  MST_SL_NO,TO_CHAR(SEND_FAC_DATE,'dd/MM/yyyy') SEND_FAC_DATE,TERRITORY_CODE, TERRITORY_NAME, CUSTOMER_CODE, CUSTOMER_NAME,  DB_LOCATION, MARKET_CODE_NAME, CHALLAN_NUMBER, TO_CHAR(CHALLAN_DATE,'dd/MM/yyyy') CHALLAN_DATE, CAUSE_TYPE, CAUSE_TYPE_NAME, CUST_CONTACT_PERSON, CUSTOMER_CONTACT_NO,TSO_CODE, TSO_NAME, TSO_CONTACT_NO,NVL(SEND_CARTON_QTY,0)SEND_CARTON_QTY, NVL(SEND_BAG_QTY,0) SEND_BAG_QTY, DRIVER_CODE, DRIVER_NAME, DRIVER_CONTACT_NO, VEHICLE_NO" +
                " FROM REPLACE_TOP_SHEET_FINALIZE  WHERE  CUSTOMER_CODE = '" + HttpContext.Current.Session["DistributorCode"].ToString() + "' ";

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<TopSheetFinalizeModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new TopSheetFinalizeModel
                    {
                        SLNO = row["MST_SL_NO"].ToString(),
                        SendDate =  row["SEND_FAC_DATE"].ToString(),
                        TerritoryCode = row["TERRITORY_CODE"].ToString(),
                        TerritoryName = row["TERRITORY_NAME"].ToString(),
                        TSOCode = row["TSO_CODE"].ToString(),
                        TSOName = row["TSO_NAME"].ToString(),
                        TSOContactNo = row["TSO_CONTACT_NO"].ToString(),
                        DistributorCode = row["CUSTOMER_CODE"].ToString(),
                        DistributorName = row["CUSTOMER_NAME"].ToString(),
                        DBLocation = row["DB_LOCATION"].ToString(),
                        DistributorsContactPerson = row["CUST_CONTACT_PERSON"].ToString(),
                        DistributorsContactPersonNo = row["CUSTOMER_CONTACT_NO"].ToString(),
                        ChallanDate = row["CHALLAN_DATE"].ToString(),
                        ChallanNo = row["CHALLAN_NUMBER"].ToString(),
                        Market = row["MARKET_CODE_NAME"].ToString(),
                        CauseTypeCode = row["CAUSE_TYPE"].ToString(),
                        CauseTypeName = row["CAUSE_TYPE_NAME"].ToString(),

                
                        //DriverName = row["DRIVER_CODE"].ToString(),
                        DriverName = row["DRIVER_NAME"].ToString(),
                        DriverContactNo = row["DRIVER_CONTACT_NO"].ToString(),
                        VehicleNo = row["VEHICLE_NO"].ToString(),
                        SendBagQty =Convert.ToInt64(row["SEND_BAG_QTY"].ToString()),
                        SendCartonQty = Convert.ToInt64(row["SEND_CARTON_QTY"].ToString()),


                    }).ToList();

            return item;
        }



        public bool Save(TopSheetFinalizeModel model)
        {
            bool isTrue = false;
            string Qry = "";       
       
            if ((model.SLNO == "") || (model.SLNO == null))
            { //For Insert  
                model.SLNO = idGenerated.getMAXSL("MST_SL_NO", "REPLACE_TOP_SHEET_FINALIZE").ToString();
                maxID = model.SLNO.ToString();

                Qry = "Insert Into REPLACE_TOP_SHEET_FINALIZE(MST_SL_NO, SEND_FAC_DATE, TERRITORY_CODE, TERRITORY_NAME, TSO_CODE, TSO_NAME, TSO_CONTACT_NO, CUSTOMER_CODE,CUSTOMER_NAME, DB_LOCATION, CUST_CONTACT_PERSON, CUSTOMER_CONTACT_NO, CAUSE_TYPE, CAUSE_TYPE_NAME, CHALLAN_DATE, CHALLAN_NUMBER, MARKET_CODE_NAME, SEND_CARTON_QTY, SEND_BAG_QTY, DRIVER_CODE, DRIVER_NAME, DRIVER_CONTACT_NO, VEHICLE_NO,FINALIZE_STATUS) "+
                    " Values(" + model.SLNO + ",To_date('" + model.SendDate + "','dd/MM/yyyy'),'" + model.TerritoryCode + "','" + model.TerritoryName + "','" + model.TSOCode + "','" + model.TSOName + "','" + model.TSOContactNo + "','" + model.DistributorCode + "','" + model.DistributorName + "','" + model.DBLocation + "','" + model.DistributorsContactPerson + "','" + model.DistributorsContactPersonNo + "'," +
                    " '" + model.CauseTypeCode + "','" + model.CauseTypeName + "',To_date('" + model.ChallanDate + "','dd-MM-yyyy'),'" + model.ChallanNo + "','" + model.Market + "'," + model.SendCartonQty + "," + model.SendBagQty + ",'','" + model.DriverName + "','" + model.DriverContactNo + "','" + model.VehicleNo + "','APPROVED')";

                if (dbHelper.CmdExecute(Qry) > 0)
                {
                    isTrue = true;
                }
            }
            else
            {  //For Update 
                maxID = model.SLNO.ToString();
               Qry = "Update REPLACE_TOP_SHEET_FINALIZE Set SEND_CARTON_QTY=" + model.SendCartonQty + ", SEND_BAG_QTY=" + model.SendBagQty + ", DRIVER_CODE='" + model.DriverName + "', DRIVER_NAME='" + model.DriverName + "', DRIVER_CONTACT_NO='" + model.DriverContactNo + "', VEHICLE_NO='" + model.VehicleNo + "'" +
                    " Where MST_SL_NO=" + model.SLNO + " ";


                if (dbHelper.CmdExecute(Qry) > 0)
                {
                    isTrue = true;
                }

            }

            return isTrue;
        }



        public bool SaveFromDamage(TopSheetFinalizeModel model)
        {
            bool isTrue = false;
            string Qry = "";

            if ((model.SLNO == "") || (model.SLNO == null))
            { //For Insert  
                model.SLNO = idGenerated.getMAXSL("MST_SL_NO", "DAMAGE_TRANSFER_SHEET_FINALIZE").ToString();
                maxID = model.SLNO.ToString();

                Qry = "Insert Into DAMAGE_TRANSFER_SHEET_FINALIZE (MST_SL_NO, SEND_FAC_DATE, TERRITORY_CODE, TERRITORY_NAME, TSO_CODE, TSO_NAME, TSO_CONTACT_NO, CUSTOMER_CODE,CUSTOMER_NAME, DB_LOCATION, CUST_CONTACT_PERSON, CUSTOMER_CONTACT_NO, CAUSE_TYPE, CAUSE_TYPE_NAME, CHALLAN_DATE, CHALLAN_NUMBER, MARKET_CODE_NAME, SEND_CARTON_QTY, SEND_BAG_QTY, DRIVER_CODE, DRIVER_NAME, DRIVER_CONTACT_NO, VEHICLE_NO,FINALIZE_STATUS) " +
                    " Values(" + model.SLNO + ",To_date('" + model.SendDate + "','dd/MM/yyyy'),'" + model.TerritoryCode + "','" + model.TerritoryName + "','" + model.TSOCode + "','" + model.TSOName + "','" + model.TSOContactNo + "','" + model.DistributorCode + "','" + model.DistributorName + "','" + model.DBLocation + "','" + model.DistributorsContactPerson + "','" + model.DistributorsContactPersonNo + "'," +
                    " '" + model.CauseTypeCode + "','" + model.CauseTypeName + "',To_date('" + model.ChallanDate + "','dd-MM-yyyy'),'" + model.ChallanNo + "','" + model.Market + "'," + model.SendCartonQty + "," + model.SendBagQty + ",'','" + model.DriverName + "','" + model.DriverContactNo + "','" + model.VehicleNo + "','APPROVED')";

                if (dbHelper.CmdExecute(Qry) > 0)
                {
                    isTrue = true;
                }
            }
            else
            {  //For Update 
                maxID = model.SLNO.ToString();
                Qry = "Update DAMAGE_TRANSFER_SHEET_FINALIZE  Set SEND_CARTON_QTY=" + model.SendCartonQty + ", SEND_BAG_QTY=" + model.SendBagQty + ", DRIVER_CODE='" + model.DriverName + "', DRIVER_NAME='" + model.DriverName + "', DRIVER_CONTACT_NO='" + model.DriverContactNo + "', VEHICLE_NO='" + model.VehicleNo + "'" +
                     " Where MST_SL_NO=" + model.SLNO + " ";


                if (dbHelper.CmdExecute(Qry) > 0)
                {
                    isTrue = true;
                }

            }

            return isTrue;
        }
        public List<TopSheetFinalizeModel> GetDefaultDataForTopSheetFinalizeFromDamage(string DistributorCode, string CauseTypeCode, string ChallanDate)
        {
            string Qry = " SELECT  MST_SL_NO,TO_CHAR(SEND_FAC_DATE,'dd/MM/yyyy') SEND_FAC_DATE,TERRITORY_CODE, TERRITORY_NAME, CUSTOMER_CODE, CUSTOMER_NAME,  DB_LOCATION, MARKET_CODE_NAME, CHALLAN_NUMBER, TO_CHAR(CHALLAN_DATE,'dd/MM/yyyy') CHALLAN_DATE, CAUSE_TYPE, CAUSE_TYPE_NAME, CUST_CONTACT_PERSON, CUSTOMER_CONTACT_NO,TSO_CODE, TSO_NAME, TSO_CONTACT_NO,NVL(SEND_CARTON_QTY,0)SEND_CARTON_QTY, NVL(SEND_BAG_QTY,0) SEND_BAG_QTY, DRIVER_CODE, DRIVER_NAME, DRIVER_CONTACT_NO, VEHICLE_NO" +
                         " FROM DAMAGE_TRANSFER_SHEET_FINALIZE  WHERE CUSTOMER_CODE = '" + DistributorCode + "'  AND   TO_CHAR(CHALLAN_DATE ,'dd/MM/yyyy') ='" + ChallanDate + "' ";

            DataTable dt = dbHelper.GetDataTable(Qry);
            if (dt.Rows.Count <= 0)
            {
                Qry = " SELECT  TERRITORY_CODE, TERRITORY_NAME, CUSTOMER_CODE, CUSTOMER_NAME, CUSTOMER_ADDRESS, DB_LOCATION, MARKET_CODE_NAME, CHALLAN_NUMBER, TO_CHAR(CHALLAN_DATE,'dd/MM/yyyy') CHALLAN_DATE, CAUSE_TYPE, CAUSE_TYPE_NAME, CUST_CONTACT_PERSON, CUSTOMER_CONTACT_NO,TSO_CODE, TSO_NAME, TSO_CONTACT_NO," +
                      " ''MST_SL_NO,0 SEND_CARTON_QTY,0 SEND_BAG_QTY,'' DRIVER_NAME,'' DRIVER_CONTACT_NO,'' VEHICLE_NO" +
                      " FROM VW_DAMAGE_TRNS_SHEET_FINALIZE  WHERE  CUSTOMER_CODE = '" + DistributorCode + "'  AND   TO_CHAR(CHALLAN_DATE ,'dd/MM/yyyy') ='" + ChallanDate + "' ";

                DataTable dtTemp = dbHelper.GetDataTable(Qry);
                dt = dtTemp;
            }



            List<TopSheetFinalizeModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new TopSheetFinalizeModel
                    {
                        SendDate = CntDate,
                        SLNO = row["MST_SL_NO"].ToString(),
                        TerritoryCode = row["TERRITORY_CODE"].ToString(),
                        TerritoryName = row["TERRITORY_NAME"].ToString(),
                        TSOCode = row["TSO_CODE"].ToString(),
                        TSOName = row["TSO_NAME"].ToString(),
                        TSOContactNo = row["TSO_CONTACT_NO"].ToString(),
                        DistributorCode = row["CUSTOMER_CODE"].ToString(),
                        DistributorName = row["CUSTOMER_NAME"].ToString(),
                        DBLocation = row["DB_LOCATION"].ToString(),
                        DistributorsContactPerson = row["CUST_CONTACT_PERSON"].ToString(),
                        DistributorsContactPersonNo = row["CUSTOMER_CONTACT_NO"].ToString(),
                        ChallanDate = row["CHALLAN_DATE"].ToString(),
                        ChallanNo = row["CHALLAN_NUMBER"].ToString(),
                        Market = row["MARKET_CODE_NAME"].ToString(),
                        CauseTypeCode = row["CAUSE_TYPE"].ToString(),
                        CauseTypeName = row["CAUSE_TYPE_NAME"].ToString(),

                        //--------------
                        //DriverName = row["DRIVER_CODE"].ToString(),
                        DriverName = row["DRIVER_NAME"].ToString(),
                        DriverContactNo = row["DRIVER_CONTACT_NO"].ToString(),
                        VehicleNo = row["VEHICLE_NO"].ToString(),
                        SendBagQty = Convert.ToInt64(row["SEND_BAG_QTY"].ToString()),
                        SendCartonQty = Convert.ToInt64(row["SEND_CARTON_QTY"].ToString()),


                    }).ToList();

            return item;
        }
        public List<TopSheetFinalizeModel> GetViewListFromDamage()
        {
            string Qry = " SELECT  MST_SL_NO,TO_CHAR(SEND_FAC_DATE,'dd/MM/yyyy') SEND_FAC_DATE,TERRITORY_CODE, TERRITORY_NAME, CUSTOMER_CODE, CUSTOMER_NAME,  DB_LOCATION, MARKET_CODE_NAME, CHALLAN_NUMBER, TO_CHAR(CHALLAN_DATE,'dd/MM/yyyy') CHALLAN_DATE, CAUSE_TYPE, CAUSE_TYPE_NAME, CUST_CONTACT_PERSON, CUSTOMER_CONTACT_NO,TSO_CODE, TSO_NAME, TSO_CONTACT_NO,NVL(SEND_CARTON_QTY,0)SEND_CARTON_QTY, NVL(SEND_BAG_QTY,0) SEND_BAG_QTY, DRIVER_CODE, DRIVER_NAME, DRIVER_CONTACT_NO, VEHICLE_NO" +
               " FROM DAMAGE_TRANSFER_SHEET_FINALIZE  WHERE  CUSTOMER_CODE = '" + HttpContext.Current.Session["DistributorCode"].ToString() + "' ";

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<TopSheetFinalizeModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new TopSheetFinalizeModel
                    {
                        SLNO = row["MST_SL_NO"].ToString(),
                        SendDate = row["SEND_FAC_DATE"].ToString(),
                        TerritoryCode = row["TERRITORY_CODE"].ToString(),
                        TerritoryName = row["TERRITORY_NAME"].ToString(),
                        TSOCode = row["TSO_CODE"].ToString(),
                        TSOName = row["TSO_NAME"].ToString(),
                        TSOContactNo = row["TSO_CONTACT_NO"].ToString(),
                        DistributorCode = row["CUSTOMER_CODE"].ToString(),
                        DistributorName = row["CUSTOMER_NAME"].ToString(),
                        DBLocation = row["DB_LOCATION"].ToString(),
                        DistributorsContactPerson = row["CUST_CONTACT_PERSON"].ToString(),
                        DistributorsContactPersonNo = row["CUSTOMER_CONTACT_NO"].ToString(),
                        ChallanDate = row["CHALLAN_DATE"].ToString(),
                        ChallanNo = row["CHALLAN_NUMBER"].ToString(),
                        Market = row["MARKET_CODE_NAME"].ToString(),
                        CauseTypeCode = row["CAUSE_TYPE"].ToString(),
                        CauseTypeName = row["CAUSE_TYPE_NAME"].ToString(),


                        //DriverName = row["DRIVER_CODE"].ToString(),
                        DriverName = row["DRIVER_NAME"].ToString(),
                        DriverContactNo = row["DRIVER_CONTACT_NO"].ToString(),
                        VehicleNo = row["VEHICLE_NO"].ToString(),
                        SendBagQty = Convert.ToInt64(row["SEND_BAG_QTY"].ToString()),
                        SendCartonQty = Convert.ToInt64(row["SEND_CARTON_QTY"].ToString()),


                    }).ToList();

            return item;
        }
    }
}