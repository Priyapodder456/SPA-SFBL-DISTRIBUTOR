using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class PaymentToFactoryModel
    {
        public Int64 SlNo { get; set; }
        public string DistributorCode { get; set; }
        public string PaymentDate { get; set; }
        public string PaymentMode { get; set; }
        public string TransitMode { get; set;}
        public string DocumentNo { get; set; }
        public string MaturityDate { get; set; }
        public string Destination { get; set; }
        public string DepositDate { get; set; }
        public string IssueBank { get; set; }
        public string IssueSlipNo { get; set; }
        public string DrawnBank { get; set; }
        public decimal MemoCharge { get; set; }
        public decimal PaymentAmount { get; set;  }
        public decimal OtherCharge { get; set; }

    }
}