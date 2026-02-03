using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class ProductReceiveModel
    {
        public Int64? SLNO { get; set; }
        public string ReceiveNo { get; set; }
        public string ReceiveDate { get; set; }
        public Int64? LotNo { get; set; }
        public string InvoiceNo { get; set; }

        public string DestinationName { get; set; }   
        public string Status { get; set; }

        public string DistributorCode { get; set; }
        public string DistributorName { get; set; }

        public virtual ICollection<ProductReceiveDTL> detailsList { get; set; }

        public List<ProductReceiveDTL> dtDetailsList { get; set; }
    }

    public class ProductReceiveDTL
    {
        public Int64? SLNO { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string PackSize { get; set; }
        public decimal TP { get; set; }
        public decimal Qty { get; set; }
        public decimal Amt { get; set; }
    }


}