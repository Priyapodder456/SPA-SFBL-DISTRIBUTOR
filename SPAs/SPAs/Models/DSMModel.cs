using CompulsoryLimb.Thread;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class DSMModel:BaseModel
    {
        public string TypeCode { get; set; }
        public string TypeName { get; set; }
        public string UserCode { get; set; }
        public string RegionCode { get; set; }
        public string RegionName { get; set; }
        public string AreaCode { get; set; }
        public string AreaName { get; set; }
        public string TerritoryCode { get; set; }
        public string CategoryCode { get; set; }
        public string CategoryName { get; set; }
        public string TerritoryName { get; set; }
        public string DivisionCode { get; set; }
        public string DivisionName { get; set; }

        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string ReportType { get; set; }



        public string chkDSM { get; set; }
        public string chkRSM { get; set; }
        public string chkASM { get; set; }
        public string chkTSO { get; set; }
        public string chkCategory { get; set; }

        public string rdbName { get; set; }
    }
}