using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class DispatchMstModel 
    {
        public string DispatchMstSlNo { get; set; }
        public string DispatchDate { get; set; }
        //public string CustomerCode { get; set; }
        public string Remarks { get; set; }
        public string Employee { get; set; }
        public List<DispatchDtlModel> DispatchDetails{get; set;}

        public string RouteCode { get; set; }
    }

    public class DispatchDtlModel
    {
        public string DispatchDtlSlNo { get; set; }
        public string DispatchMstSlNo { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string PackSize { get; set; }

        public Int64 IMSQtyWithoutBonus { get; set; }
        public Int64 IMSBonusQty { get; set; }
        public Int64 TotalQty { get; set; }
        public DispatchMstModel DistpatchMst { get; set; }
    }
}