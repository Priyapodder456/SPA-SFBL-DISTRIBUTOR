using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class MISReportModel
    {
        public string ReportType { get; set; }
        public string ReportName { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string DistributorCode { get; set; }     

        public string SRCode { get; set; }
        public string chkDistributorCode { get; set; }
        public string chkDateBetween { get; set; }
        public string chkSRCode { get; set; }

        public string DistributorName { get; set; }
    }

    public class Distributor
    {
        public string DistributorCode { get; set; }
        public string DistributorName { get; set; }
    }

    public class SR
    {
        public string SRCode { get; set; }
        public string SRName { get; set; }
        public string MarketCode { get; set; }
        public string MarketName { get; set; }
    }
}