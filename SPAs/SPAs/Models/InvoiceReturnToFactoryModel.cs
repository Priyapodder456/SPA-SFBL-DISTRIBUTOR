using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class InvoiceReturnToFactoryModel
    {
        public Int64? SLNO { get; set; }
        public string ReturnNo { get; set; }
        public string ReturnDate { get; set; }
        public string InvoiceReturnType { get; set; }
        public string InvoiceNo { get; set; }     
        public string Destination { get; set; }
        public string DestinationName { get; set; }
        
        IList<InvoiceReturnToFactoryDTL> _detailsList = new List<InvoiceReturnToFactoryDTL>();
        public IList<InvoiceReturnToFactoryDTL> detailsList
        {
            get { return _detailsList; }
            set { _detailsList = value; }
        }

      


        //public virtual ICollection<InvoiceReturnFromRetailerDTL> detailsList { get; set; }
        //public virtual ICollection<InvoiceReturnFromRetailerIssueDTL> issueDetailsList { get; set; }
        //public virtual ICollection<InvoiceReturnFromRetailerBonusDTL> bonusDetailsList { get; set; }

    }

    public class InvoiceReturnToFactoryDTL
    {
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string PackSize { get; set; }
        public decimal TP { get; set; }
        public decimal ReceivedQty { get; set; }     
        public decimal ReturnQty { get; set; }      
        public decimal ReturnValue { get; set; }
    }

}