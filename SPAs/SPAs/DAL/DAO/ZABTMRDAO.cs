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
    public class ZABTMRDAO
    {
        IDGenerated idGenerated = new IDGenerated();
        DBHelper dbHelper = new DBHelper();
        DBConnection dbConnection = new DBConnection();
      
        public string maxID{get;set;}
        public List<Master> GetZoneList(string Mode,string Code)
        {
            string Qry ="";
            if (Mode=="Zone")
            {
                Qry = "Select ZONE_CODE Code,ZONE_NAME Name, ZONE_ADDRESS Address,ZONE_REMARKS Remarks,ZONE_STATUS Status from ZONE_INFO " ;
                if (Code != "" && Code != null)
                {
                    Qry = Qry + " Where UPPER(ZONE_NAME) Like UPPER('" + Code + "%')";
                }
                Qry = Qry + " Order by ZONE_NAME";
            }
            if (Mode == "Area")
            {
                Qry = "Select AREA_CODE Code,AREA_NAME Name, AREA_ADDRESS Address,AREA_REMARKS Remarks,AREA_STATUS Status from AREA_INFO  ";
                if (Code != "" && Code!=null )
                {
                    Qry = Qry + " Where UPPER(AREA_NAME) Like UPPER('" + Code + "%')";
                }
                Qry = Qry + " Order by AREA_NAME";
            }
            if (Mode == "Belt")
            {
                Qry = "Select BELT_CODE Code,BELT_NAME Name, BELT_ADDRESS Address,BELT_REMARKS Remarks,BELT_STATUS Status from BELT_INFO  ";
                if (Code != "" && Code != null)
                {
                    Qry = Qry + " Where UPPER(BELT_NAME) Like UPPER('" + Code + "%')";
                }
                Qry = Qry + " Order by BELT_NAME";
            }
            if (Mode == "Territory")
            {
                Qry = "Select TERRITORY_CODE Code,TERRITORY_NAME Name, TERRITORY_ADDRESS Address,TERRITORY_REMARKS Remarks,TERRITORY_STATUS Status from TERRITORY_INFO  ";
                if (Code != "" && Code != null)
                {
                    Qry = Qry +  " Where UPPER(TERRITORY_NAME) Like UPPER('" + Code + "%')";
                }
                Qry = Qry + " Order by TERRITORY_NAME";
            }
            if (Mode == "Market")
            {
                Qry = "Select MARKET_CODE Code,MARKET_NAME Name, MARKET_ADDRESS Address,MARKET_REMARKS Remarks,MARKET_STATUS Status from MARKET_INFO  ";
                if (Code != "" && Code != null)
                {
                    Qry = Qry + " Where UPPER(MARKET_NAME) Like UPPER('" + Code + "%')";
                }
                Qry = Qry + " Order by MARKET_NAME";
            }
            if (Mode == "Route")
            {
                Qry = "Select ROUTE_Code Code,ROUTE_NAME Name, ROUTE_DESC Address,REMARKS Remarks,'A' Status from ROUTE_INFO ";
                if (Code != "" && Code != null)
                {
                    Qry = Qry + " Where UPPER(ROUTE_NAME) Like UPPER('" + Code + "%')";
                }
                Qry = Qry + " Order by ROUTE_NAME";
            }
            
            DataTable dt = dbHelper.GetDataTable(Qry);
            List<Master> item;
            //using lamdaexpression
            item = (from DataRow row in dt.Rows
                    select new Master
                    {
                        Code = row["Code"].ToString(),
                        Name = row["Name"].ToString(),
                        Address = row["Address"].ToString(),                      
                        Remarks = row["Remarks"].ToString(),
                        Status = row["Status"].ToString()                                     

                    }).ToList();

            return item;
        }

        public Boolean Save(Master master)
        {
            bool isTrue = false;
             string Qry="";
            master.Status= master.Status =="Active" ? "A" : "I";
            if (master.DataMode == "Zone")
            {
                string chkQry = "Select * from ZONE_INFO Where ZONE_CODE='" + master.Code + "'";
                if (IsExits(chkQry))
                {
                    Qry = " Update ZONE_INFO set " +
                                       " ZONE_NAME='" + master.Name + "'," +
                                       " ZONE_ADDRESS='" + master.Address + "'," +
                                       " ZONE_REMARKS='" + master.Remarks + "'," +
                                       " ZONE_STATUS='" + master.Status + "' Where ZONE_CODE='" + master.Code + "'";
                }
              else
                {
                    //master.Code = idGenerated.getMAXID("ZONE_CODE", "ZONE_INFO", "2");                    
                    Qry = "Insert Into ZONE_INFO(ZONE_CODE,ZONE_NAME,ZONE_ADDRESS,ZONE_REMARKS,ZONE_STATUS) Values('" + master.Code + "','" + master.Name + "','" + master.Address + "','" + master.Remarks + "','" + master.Status + "')";
               
                }
                
            }
            if (master.DataMode == "Area")
            {
                string chkQry = "Select * from AREA_INFO Where AREA_CODE='" + master.Code + "'"; 
                if((master.Code =="")||(master.Code==null))
                {

                    master.Code = idGenerated.getMAXID("TO_NUMBER(AREA_CODE)", "AREA_INFO", "fm00");                          
                Qry = "Insert Into AREA_INFO(AREA_CODE,AREA_NAME,AREA_ADDRESS,AREA_REMARKS,AREA_STATUS) Values('" + master.Code + "','" + master.Name + "','" + master.Address + "','" + master.Remarks + "','" + master.Status + "')";
               }
                else
                {
                    Qry = " Update AREA_INFO set " +
                    " AREA_NAME='" + master.Name + "'," +
                    " AREA_ADDRESS='" + master.Address + "'," +
                    " AREA_REMARKS='" + master.Remarks + "'," +
                    " AREA_STATUS='" + master.Status + "' Where AREA_CODE='" + master.Code + "'";

                }
            }
            if (master.DataMode == "Belt")
            {
                string chkQry = "Select * from BELT_INFO Where BELT_CODE='" + master.Code + "'"; 
                if ((master.Code == "") || (master.Code == null))
                {
                    master.Code = idGenerated.getMAXID("TO_NUMBER(BELT_CODE)", "BELT_INFO", "fm00");                   
                Qry = "Insert Into BELT_INFO(BELT_CODE,BELT_NAME, BELT_ADDRESS,BELT_REMARKS,BELT_STATUS) Values('" + master.Code + "','" + master.Name + "','" + master.Address + "','" + master.Remarks + "','" + master.Status + "')";
                }
                else
                {
                    Qry = " Update BELT_INFO set " +
                    " BELT_NAME='" + master.Name + "'," +
                    " BELT_ADDRESS='" + master.Address + "'," +
                    " BELT_REMARKS='" + master.Remarks + "'," +
                    " BELT_STATUS='" + master.Status + "' Where BELT_CODE='" + master.Code + "'";
                }
            }
            if (master.DataMode == "Territory")
            {
                if ((master.Code == "") || (master.Code == null))
                {
                    master.Code = idGenerated.getMAXID("TO_NUMBER(TERRITORY_CODE)", "TERRITORY_INFO", "fm000");                    
                Qry = "Insert Into TERRITORY_INFO(TERRITORY_CODE,TERRITORY_NAME,TERRITORY_ADDRESS,TERRITORY_REMARKS,TERRITORY_STATUS) Values('" + master.Code + "','" + master.Name + "','" + master.Address + "','" + master.Remarks + "','" + master.Status + "')";
                }
                else
                {
                    Qry = " Update TERRITORY_INFO set " +
                   " TERRITORY_NAME='" + master.Name + "'," +
                   " TERRITORY_ADDRESS='" + master.Address + "'," +
                   " TERRITORY_REMARKS='" + master.Remarks + "'," +
                   " TERRITORY_STATUS='" + master.Status + "' Where TERRITORY_CODE='" + master.Code + "'";
                }
            }
            if (master.DataMode == "Market")
            {
                if ((master.Code == "") || (master.Code == null))
                {
                    master.Code = idGenerated.getMAXID("TO_NUMBER(MARKET_CODE)", "MARKET_INFO", "fm0000");                   
                Qry = "Insert Into MARKET_INFO(MARKET_CODE,MARKET_NAME,MARKET_ADDRESS,MARKET_REMARKS,MARKET_STATUS) Values('" + master.Code + "','" + master.Name + "','" + master.Address + "','" + master.Remarks + "','" + master.Status + "')";
                }
                else
                {
                    Qry = " Update MARKET_INFO set " +
                       " MARKET_NAME='" + master.Name + "'," +
                       " MARKET_ADDRESS='" + master.Address + "'," +
                       " MARKET_REMARKS='" + master.Remarks + "'," +
                       " MARKET_STATUS='" + master.Status + "' Where MARKET_CODE='" + master.Code + "'";
                }
            }
            if (master.DataMode == "Route")
            {
                if ((master.Code == "") || (master.Code == null))
                {
                    master.Code = idGenerated.getMAXID("TO_NUMBER(ROUTE_Code)", "ROUTE_INFO", "fm000000");                  
                Qry = "Insert Into ROUTE_INFO(ROUTE_Code,ROUTE_NAME, ROUTE_DESC,REMARKS) Values('" + master.Code + "','" + master.Name + "','" + master.Address + "','" + master.Remarks + "')";
               }
                else
                {
                    Qry = " Update ROUTE_INFO set " +
                      " ROUTE_NAME='" + master.Name + "'," +
                      " ROUTE_DESC='" + master.Address + "'," +
                      " REMARKS='" + master.Remarks + "'" +
                      " Where ROUTE_Code='" + master.Code + "'";
                }
               
            }
              maxID = master.Code;  
             
              try
              {
                  if (dbHelper.CmdExecute(Qry) > 0)
                  {
                      isTrue = true;
                  }
              
              }
              catch (Exception ex)
              {
                  throw ex;
              }
              
            return isTrue;
           
        }

        private bool IsExits(string Qry)
        {
            bool isTrue = false;
            DataTable dt=  dbHelper.GetDataTable(Qry);
            if(dt.Rows.Count>0)
            {
                isTrue = true;
            }
            return isTrue;
          
        }

    }
}