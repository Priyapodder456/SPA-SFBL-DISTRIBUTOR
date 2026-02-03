using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class TopSheetFinalizeModel
    {

        public string SLNO { get; set; }
        public string SendDate { get; set; }
        public string TerritoryCode { get; set; }
        public string TerritoryName { get; set; }
        public string TSOName { get; set; }
        public string TSOCode { get; set; }
        public string TSOContactNo { get; set; }
        public string DistributorCode { get; set; }
        public string DistributorName { get; set; }
        public string DBLocation { get; set; }
        public string DistributorsContactPerson { get; set; }
        public string DistributorsContactPersonNo { get; set; }
        public string ChallanDate { get; set; }
        public string ChallanNo { get; set; }
        public string Market { get; set; }
        public string CauseTypeCode { get; set; }
        public string CauseTypeName { get; set; }


        public string DriverName { get; set; }
        public string DriverContactNo { get; set; }
        public string VehicleNo { get; set; }
        public Int64 SendBagQty { get; set; }
        public Int64 SendCartonQty { get; set; }
      
    }
}