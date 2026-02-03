using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class DeliverySlipReportModel
    {
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public string FromInvoiceNo { get; set; }
        public string ToInvoiceNo { get; set; }
        public string RetailerCode { get; set; }
        public string RetailerName { get; set; }
        public string ReportType { get; set; }
        public string Date { get; set; }
        public Int64 checkDistributor { get; set; }
        public string ReportGroup { get; set; }
    }
}