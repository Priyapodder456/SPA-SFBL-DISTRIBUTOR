using SPAs.DAL.Common;
using SPAs.DAL.Gateway;
using SPAs.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.OracleClient;
using System.Globalization;
using System.Linq;
using System.Web;

namespace SPAs.DAL.DAO
{
    public class ProductBonusMappingDAO
    {
        IDGenerated idGenerated = new IDGenerated();
        DBHelper dbHelper = new DBHelper();        
        DBConnection dbConnection = new DBConnection();
        DateFormate dateFormate = new DateFormate();
        public string maxID { get; set; }
        public List<ProductBonusMappingModel> GetProductList()
        {
            string Qry = "Select PRODUCT_CODE,PRODUCT_NAME, PACK_SIZE from PRODUCT_INFO Where STATUS='A' Order by rtrim(ltrim(PRODUCT_NAME)) ASC";     
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<ProductBonusMappingModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new ProductBonusMappingModel
                    {                        
                        ProductCode = row["PRODUCT_CODE"].ToString(),
                        ProductName = row["PRODUCT_NAME"].ToString(),
                        PackSize = row["PACK_SIZE"].ToString()                    

                    }).ToList();

            return item;
        }
        public List<ProductBonusMappingModel> GetProductListNameWise(string LocationType,string ProductName)
        {//UPPER('" + ItemName + "%')";
            string Qry = "Select PRODUCT_CODE,PRODUCT_NAME, PACK_SIZE from PRODUCT_INFO where  STATUS='A' and UPPER(PRODUCT_NAME) LIKE UPPER('" + ProductName + "%') Order by rtrim(ltrim(PRODUCT_NAME)) ASC";   
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<ProductBonusMappingModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new ProductBonusMappingModel
                    {
                        ProductCode = row["PRODUCT_CODE"].ToString(),
                        ProductName = row["PRODUCT_NAME"].ToString(),
                        PackSize = row["PACK_SIZE"].ToString()

                    }).ToList();

            return item;
        }
        public List<ProductBonusMappingModel> GetProductList(string ProductCode)
        {
            string Qry = "Select PRODUCT_CODE,PRODUCT_NAME, PACK_SIZE from PRODUCT_INFO Where STATUS='A' and PRODUCT_CODE='" + ProductCode + "' Order by rtrim(ltrim(PRODUCT_NAME)) ASC";   
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<ProductBonusMappingModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new ProductBonusMappingModel
                    {
                        ProductCode = row["PRODUCT_CODE"].ToString(),
                        ProductName = row["PRODUCT_NAME"].ToString(),
                        PackSize = row["PACK_SIZE"].ToString()

                    }).ToList();

            return item;
        }


        public List<ProductBonusDiscountDTL> GetLocationList(string LocationType)
        {
            string Qry = "";
            if (LocationType == "Zone")
            {
              //  Qry = "Select ZONE_CODE,ZONE_NAME from ZONE_INFO Where ZONE_STATUS='A' Order by ZONE_NAME";
                Qry = "Select ZONE_CODE,ZONE_NAME from VW_ZONE_INFO Where ZONE_STATUS='A' Order by ZONE_NAME";
            }
            if (LocationType == "Area")
            {
              //  Qry = "Select AREA_CODE,AREA_NAME from AREA_INFO Where AREA_STATUS='A' Order by AREA_NAME";
                Qry = "Select AREA_CODE,AREA_NAME from VW_AREA_INFO Where AREA_STATUS='A' Order by AREA_NAME";
            }
            if (LocationType == "Belt")
            {
              //  Qry = "Select BELT_CODE,BELT_NAME from BELT_INFO Where BELT_STATUS='A' Order by BELT_NAME";
                Qry = "Select BELT_CODE,BELT_NAME from VW_BELT_INFO Where BELT_STATUS='A' Order by BELT_NAME";
            }
            if (LocationType == "Territory")
            {
              //  Qry = "Select TERRITORY_CODE,TERRITORY_NAME from TERRITORY_INFO Where TERRITORY_STATUS='A' Order by TERRITORY_NAME";
                Qry = "Select TERRITORY_CODE,TERRITORY_NAME from VW_TERRITORY_INFO Where TERRITORY_STATUS='A' Order by TERRITORY_NAME";
            }
            if (LocationType == "Market")
            {
              //  Qry = "Select MARKET_CODE,MARKET_NAME from MARKET_INFO Where MARKET_STATUS='A' Order by MARKET_NAME";
                Qry = "Select MARKET_CODE,MARKET_NAME from VW_MARKET_INFO Where MARKET_STATUS='A' Order by MARKET_NAME";
            }
            //if (LocationType == "Route")
            //{
            //    //Qry = "Select ROUTE_CODE,ROUTE_NAME from ROUTE_INFO  Order by ROUTE_NAME";
            //    Qry = "Select ROUTE_CODE,ROUTE_NAME from VW_ROUTE_INFO  Order by ROUTE_NAME";
            //}
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<ProductBonusDiscountDTL> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new ProductBonusDiscountDTL
                    {
                        LocationCode = row[0].ToString(),
                        LocationName = row[1].ToString()
                     
                    }).ToList();

            return item;
        }

        public bool Update(ProductBonusMappingModel master)
        {
            bool isTrue = false;
           
            try
            {
                if (master != null)
                {
                    string Qry = "Update PRODUCT_BONUS_MST Set BONUS_EFFECT_FROM=To_date('" + master.BonusEffectFrom + "','dd/MM/yyyy'),BONUS_EFFECT_TO=To_date('" + master.BonusEffectTo + "','dd/MM/yyyy') "+
                        " Where PRO_BONUS_MST_SLNO="+master.BonusSL+" and PRODUCT_CODE='"+ master.ProductCode+"' ";

                  
                    if (dbHelper.CmdExecute(Qry) > 0)
                    {

                        if (master.locationDTLList != null)
                        {
                            foreach (ProductBonusLocationDTL detailsModel in master.locationDTLList)
                            {

                               
                                string Active = detailsModel.Status == "Active" ? "A" : "I";
                                string Qrydtl = "Update PRODUCT_BONUS_DTL Set BONUS_SLAB_QTY=" + detailsModel.SlabQty + ",BONUS_PRD_QTY=" + detailsModel.Qty + ",LOCATION_CODE='" + detailsModel.LocationCode + "',BONUS_STATUS='" + Active + "' " +
                                    " Where PRO_BONUS_MST_SLNO=" + master.BonusSL + " and PRODUCT_CODE='" + detailsModel.ProductCode + "'";
                                if (dbHelper.CmdExecute(Qrydtl) > 0)
                                {
                                    isTrue = true;
                                }

                            }
                        }
                        if (master.discountDTLList != null)
                        {

                            foreach (ProductBonusDiscountDTL discountModel in master.discountDTLList)
                            {
                                string Active = discountModel.Status == "Active" ? "A" : "I";
                                string QrypriceDisCount = " Update PRODUCT_BONUS_PRICE_DIS Set SALES_QTY=" + discountModel.DisQty + ",PRICE_DISCOUNT" + discountModel.PriceDiscount + ",PRICE_STATUS='" + Active + "' " +
                                " Where PRO_BONUS_MST_SLNO=" + master.BonusSL + " and LOCATION_CODE='" + discountModel.LocationCode + "' ";
                                if (dbHelper.CmdExecute(QrypriceDisCount) > 0)
                                {
                                    isTrue = true;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
           
            return isTrue;
        }


        public bool Save(ProductBonusMappingModel master)
        {
            bool isTrue = false;
       
            try
            {
                if (master != null)
                {
                    Int64 mstSL = idGenerated.getMAXSL("PRO_BONUS_MST_SLNO", "PRODUCT_BONUS_MST");
                    maxID = mstSL.ToString();
                    string dt24 = DateTime.Now.ToString("HH:mm:ss", CultureInfo.CurrentCulture);
                    string dt = DateTime.Now.ToString("hh:mm tt", CultureInfo.CurrentCulture);//String.Format("{0:t tt}",          dt); 
                    string Qry = "Insert into PRODUCT_BONUS_MST (PRO_BONUS_MST_SLNO,PRODUCT_CODE,BONUS_EFFECT_FROM,BONUS_EFFECT_TO,FROM_TIME,TO_TIME,PRD_LOCATION_TYPE,PRICE_LOCATION_TYPE) Values (" + mstSL + ",'" + master.ProductCode + "',To_date('" + master.BonusEffectFrom + "','dd/MM/yyyy'),To_date('" + master.BonusEffectTo + "','dd/MM/yyyy'),'" + dt + "','" + dt + "','" + master.BonusLocation.Substring(0, 1) + "','" + master.PriceDiscountLocation.Substring(0, 1) + "' ) ";

                
                    if (dbHelper.CmdExecute(Qry) > 0)
                    {
                        if (master.locationDTLList != null)
                        {
                            foreach (ProductBonusLocationDTL detailsModel in master.locationDTLList)
                            {
                                Int64 dtlSL = idGenerated.getMAXSL("PRO_BONUS_DTL_SLNO", "PRODUCT_BONUS_DTL");
                                string Active = detailsModel.Status == "Active" ? "A" : "I";
                                string Qrydtl = "Insert into PRODUCT_BONUS_DTL(PRO_BONUS_DTL_SLNO,PRO_BONUS_MST_SLNO,PRODUCT_CODE,BONUS_SLAB_QTY,BONUS_PRD_QTY,LOCATION_CODE,BONUS_STATUS) Values (" + dtlSL + "," + mstSL + ",'" + detailsModel.ProductCode + "'," + detailsModel.SlabQty + "," + detailsModel.Qty + ",'" + detailsModel.LocationCode + "','" + Active + "' )";
                                if (dbHelper.CmdExecute(Qrydtl) > 0)
                                {
                                    isTrue = true;
                                }

                            }
                        }
                        if (master.discountDTLList != null)
                        {

                            foreach (ProductBonusDiscountDTL discountModel in master.discountDTLList)
                            {
                                string Active = discountModel.Status == "Active" ? "A" : "I";
                                Int64 dtlSL = idGenerated.getMAXSL("PRD_BNS_PRC_DIS_SLNO", "PRODUCT_BONUS_PRICE_DIS");
                                string QrypriceDisCount = "Insert into PRODUCT_BONUS_PRICE_DIS(PRD_BNS_PRC_DIS_SLNO,PRO_BONUS_MST_SLNO,SALES_QTY,PRICE_DISCOUNT,LOCATION_CODE,PRICE_STATUS) Values (" + dtlSL + "," + mstSL + "," + discountModel.DisQty + "," + discountModel.PriceDiscount + ",'" + discountModel.LocationCode + "','" + Active + "' ) ";
                                if (dbHelper.CmdExecute(QrypriceDisCount) > 0)
                                { 
                                isTrue = true;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
           
            return isTrue;
        }

        public List<ProductBonusMappingModel> GetMasterDataList(string BonusID)
        {
            string Qry = "Select PRO_BONUS_MST_SLNO,PRODUCT_CODE,FN_PRODUCT_NAME(PRODUCT_CODE) PRODUCT_NAME,FN_PACK_SIZE(PRODUCT_CODE) PACK_SIZE, TO_CHAR (BONUS_EFFECT_FROM, 'DD/MM/YYYY') BONUS_EFFECT_FROM, TO_CHAR (BONUS_EFFECT_TO, 'DD/MM/YYYY') BONUS_EFFECT_TO, " +
            " (CASE PRD_LOCATION_TYPE  WHEN 'Z' THEN 'Zone'  WHEN 'A' THEN 'Area' WHEN 'B' THEN 'Belt' WHEN 'T' THEN 'Territory'  WHEN 'M' THEN 'Market' WHEN 'R' THEN 'Route'  ELSE '0' END) PRD_LOCATION_TYPE," +
            " (CASE PRICE_LOCATION_TYPE  WHEN 'Z' THEN 'Zone'  WHEN 'A' THEN 'Area' WHEN 'B' THEN 'Belt' WHEN 'T' THEN 'Territory'  WHEN 'M' THEN 'Market' WHEN 'R' THEN 'Route'  ELSE '0' END) PRICE_LOCATION_TYPE " +
            " from PRODUCT_BONUS_MST " +
            " Where PRO_BONUS_MST_SLNO=" + BonusID + " ";
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<ProductBonusMappingModel> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new ProductBonusMappingModel
                    {
                        BonusSL = row["PRO_BONUS_MST_SLNO"].ToString(),
                        ProductCode = row["PRODUCT_CODE"].ToString(),
                        ProductName = row["PRODUCT_NAME"].ToString(),
                        PackSize = row["PACK_SIZE"].ToString(),
                        BonusEffectFrom = row["BONUS_EFFECT_FROM"].ToString(),
                        BonusEffectTo = row["BONUS_EFFECT_TO"].ToString(),
                        BonusLocation = row["PRD_LOCATION_TYPE"].ToString(),
                        PriceDiscountLocation = row["PRICE_LOCATION_TYPE"].ToString()
                    }).ToList();

            return item;
        }

        public ProductBonusMappingModel GetProductDetailsObject(List<ProductBonusMappingModel> list)
        {
             ProductBonusMappingModel model = new ProductBonusMappingModel();
            if (list != null)
            {
                foreach (ProductBonusMappingModel nList in list)
                {
                    model.BonusSL = nList.BonusSL;
                    model.ProductCode = nList.ProductCode;
                    model.ProductName = nList.ProductName;
                    model.PackSize = nList.PackSize;
                    model.BonusEffectFrom = nList.BonusEffectFrom;
                    model.BonusEffectTo = nList.BonusEffectTo;
                    model.BonusLocation = nList.BonusLocation;
                    model.PriceDiscountLocation = nList.PriceDiscountLocation;                     
                }

            }

            return model;
        }
        
        public IList<ProductBonusLocationDTL> GetBonusLocationList(string BonusID)
        {
            bool isTrue=false;
            string Qry = "Select  PRO_BONUS_DTL_SLNO,PRODUCT_CODE,FN_PRODUCT_NAME(PRODUCT_CODE) PRODUCT_NAME,FN_PACK_SIZE(PRODUCT_CODE) PACK_SIZE,LOCATION_CODE, FN_LOCATION_NAME(LOCATION_CODE,(Select  PRD_LOCATION_TYPE from PRODUCT_BONUS_MST Where PRO_BONUS_MST_SLNO=" + BonusID + ")) LOCATION_NAME,NVL(BONUS_SLAB_QTY,0) BONUS_SLAB_QTY,NVL(BONUS_PRD_QTY,0) BONUS_PRD_QTY,BONUS_STATUS " +
                " from PRODUCT_BONUS_DTL Where PRO_BONUS_MST_SLNO=" + BonusID + " ";
            DataTable dt = dbHelper.GetDataTable(Qry);          
            List<ProductBonusLocationDTL> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new ProductBonusLocationDTL
                    {
                        ProductCode = row["PRODUCT_CODE"].ToString(),
                        ProductName = row["PRODUCT_NAME"].ToString(),
                        PackSize = row["PACK_SIZE"].ToString(),
                        Qty = Convert.ToInt64(row["BONUS_PRD_QTY"].ToString()),
                        SlabQty = Convert.ToInt64(row["BONUS_SLAB_QTY"].ToString()),
                        LocationCode = row["LOCATION_CODE"].ToString(),
                        LocationName = row["LOCATION_NAME"].ToString(),
                        Status = row["BONUS_STATUS"].ToString() == "A" ? "Active" : "Inactive",
                    }).ToList();

            
            return item;
        }
        public IList<ProductBonusDiscountDTL> GetBonusDiscountList(string BonusID)
        {
            string Qry = "Select PRD_BNS_PRC_DIS_SLNO,LOCATION_CODE,FN_LOCATION_NAME(LOCATION_CODE,(Select  PRICE_LOCATION_TYPE	 from PRODUCT_BONUS_MST Where PRO_BONUS_MST_SLNO=" + BonusID + ")) LOCATION_NAME,NVL(SALES_QTY,0) SALES_QTY,NVL(PRICE_DISCOUNT,0) PRICE_DISCOUNT,PRICE_STATUS from PRODUCT_BONUS_PRICE_DIS Where PRO_BONUS_MST_SLNO=" + BonusID + " ";
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<ProductBonusDiscountDTL> item;          
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new ProductBonusDiscountDTL
                    {
                        LocationCode = row["LOCATION_CODE"].ToString(),
                        LocationName = row["LOCATION_NAME"].ToString(),
                        DisQty = Convert.ToDecimal(row["SALES_QTY"].ToString()),
                        PriceDiscount = Convert.ToDecimal(row["PRICE_DISCOUNT"].ToString()),
                        Status = row["PRICE_STATUS"].ToString() == "A" ? "Active" : "Inactive",
                    }).ToList();

            return item;
        }



        public bool IsExists(ProductBonusMappingModel master)
        {
            bool isTrue = false;
            string BonusEffectFrom=dateFormate.StringDateDdMonYYYY(master.BonusEffectFrom);
            string BonusEffectTo=dateFormate.StringDateDdMonYYYY(master.BonusEffectTo);
            //string Qry = " Select * from PRODUCT_BONUS_MST Where PRODUCT_CODE='" + master.ProductCode + "' and (BONUS_EFFECT_FROM>='" + BonusEffectFrom + "' OR BONUS_EFFECT_TO<='" + BonusEffectTo + "')";
            string Qry = " Select * from PRODUCT_BONUS_MST Where PRODUCT_CODE='" + master.ProductCode + "' and (BONUS_EFFECT_FROM between '" + BonusEffectFrom + "' and '" + BonusEffectTo + "' OR BONUS_EFFECT_TO between '" + BonusEffectFrom + "' and '" + BonusEffectTo + "')";
           
            DataTable dt = dbHelper.GetDataTable(Qry);

            if (dt.Rows.Count>0)
            {
                isTrue = true;
            }

            return isTrue;
        }

        public bool DeleteData(string BonusID)
        {
            bool isTrue = false;
            OracleConnection oracleConnection = new OracleConnection(dbConnection.StringRead());
            try
            {          
                    OracleCommand oracleCommand = new OracleCommand();
                    oracleCommand.Connection = oracleConnection;
                    oracleCommand.CommandText = "PRC_DELETE_BONUS_BY_MSTSLNO";
                    oracleCommand.CommandType = CommandType.StoredProcedure;
                    oracleCommand.Parameters.Add("vMST_SLNO", OracleType.Number).Value = BonusID;               
                    oracleConnection.Open();

                    if (oracleCommand.ExecuteNonQuery() > 0)
                    {
                        isTrue = true;
                    }
           
             }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            oracleConnection.Close();
        }

            return isTrue;
        }
    }
}