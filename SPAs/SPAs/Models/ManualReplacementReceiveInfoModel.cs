using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class ManualReplacementReceiveInfoModel
    {
        public string SLNO { get; set; }
        public string ReplaceNo { get; set; }
        public string ReplaceDate { get; set; }

        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }

        public string MarketCode { get; set; }
        public string MarketName { get; set; }
        public string Remarks { get; set; }
        public decimal TotalRCVQuantity { get; set; }
        public virtual ICollection<ManualReplacementReceiveInfoDTL> detailsList { get; set; }

        public List<ManualReplacementReceiveInfoDTL> dtDetailsList { get; set; }
    }

    public class ManualReplacementReceiveInfoDTL
    {
        public string DtlSLNO { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string PackSize { get; set; }
        public decimal TP { get; set; }
        public decimal Qty { get; set; }
        public decimal TOTAL_VALUE { get; set; }
    }
}