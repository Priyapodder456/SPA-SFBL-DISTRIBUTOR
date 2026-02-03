using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class InvoiceReportProviderModel
    {    
        public string ReportType { get; set; }
        public string chkInvoiceNo { get; set; }      
        public string InvoiceNo { get; set; }
        public string chkInvoiceDate { get; set; }
        public string InvoiceDate { get; set; }
        public string rdbName { get; set; }
        public string chkFromInvoice { get; set; }
        public string FromInvoiceNo { get; set; }
        public string ToInvoiceNo { get; set; }
        public string ChkSR { get; set; }
        public string EMPLOYEE_CODE { get; set; }
        public string chkDeliveryDate { get; set; }
        public string DeliveryDate { get; set; }


        public string TypeCode { get; set; }

        public string ProgramNo { get; set; }
    }

    public class OrderReportProviderModel
    {
        public string ReportType { get; set; }      
        public string chkOrderDate { get; set; }
        public string chkSRName { get; set; }
        public string OrderFromDate { get; set; }
        public string OrderToDate { get; set; }
        public string rdbName { get; set; }
        public string SRCode { get; set; }
        public string SRName { get; set; }

    }

    public class TradeProgram
    {
        public string ProgramNo { get; set; }
        public string ProgramTitle { get; set; }
        public string TypeCode { get; set; }
        public string TypeName { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }

    }
}