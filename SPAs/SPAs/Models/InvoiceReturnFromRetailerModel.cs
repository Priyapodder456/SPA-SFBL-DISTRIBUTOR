using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class InvoiceReturnFromRetailerModel
    {
        public Int64? SLNO { get; set; }
        public string ReturnNo { get; set; }
        public string ReturnDate { get; set; }
        public string InvoiceReturnType { get; set; }
        public string InvoiceNo { get; set; }     
        public string RetailerCode { get; set; }
        public string RetailerName { get; set; }       
        public string Status { get; set; }

        public string Mode { get; set; }

        IList<InvoiceReturnFromRetailerDTL> _dtLlistDTL = new List<InvoiceReturnFromRetailerDTL>();
        public IList<InvoiceReturnFromRetailerDTL> dtListDTL
        {
            get { return _dtLlistDTL; }
            set { _dtLlistDTL = value; }
        }

        IList<InvoiceReturnFromRetailerIssueDTL> _dtListIssue = new List<InvoiceReturnFromRetailerIssueDTL>();

        public IList<InvoiceReturnFromRetailerIssueDTL> dtListIssue
        {
            get { return _dtListIssue; }
            set { _dtListIssue = value; }
        }


        IList<InvoiceReturnFromRetailerBonusDTL> _dtLlistBonus = new List<InvoiceReturnFromRetailerBonusDTL>();
        public IList<InvoiceReturnFromRetailerBonusDTL> dtListBonus
        {
            get { return _dtLlistBonus; }
            set { _dtLlistBonus = value; }
        }


        public virtual ICollection<InvoiceReturnFromRetailerDTL> detailsList { get; set; }
        public virtual ICollection<InvoiceReturnFromRetailerIssueDTL> issueDetailsList { get; set; }
        public virtual ICollection<InvoiceReturnFromRetailerBonusDTL> bonusDetailsList { get; set; }

        public string Type { get; set; }
    }
    public class InvoiceReturnFromRetailerDTL
    {
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string PackSize { get; set; }
        public decimal TP { get; set; }
        public decimal Qty { get; set; }
        public decimal BonusQty { get; set; }
        public decimal IssueQty { get; set; }
        public decimal ReturnQty { get; set; }
        public decimal RTLDisPercentage { get; set; }        
        public decimal DiscountValue { get; set; }
        public decimal BonusDiscount { get; set; }
        public decimal AdjustmentValue { get; set; }
        public decimal ReturnValue { get; set; }


        IList<InvoiceReturnFromRetailerIssueDTL> _dtListIssue = new List<InvoiceReturnFromRetailerIssueDTL>();
        public IList<InvoiceReturnFromRetailerIssueDTL> dtListIssue
        {
            get { return _dtListIssue; }
            set { _dtListIssue = value; }
        }      

        IList<InvoiceReturnFromRetailerBonusDTL> _dtLlistBonus = new List<InvoiceReturnFromRetailerBonusDTL>();
        public IList<InvoiceReturnFromRetailerBonusDTL> dtListBonus
        {
            get { return _dtLlistBonus; }
            set { _dtLlistBonus = value; }
        }

    }


    public class InvoiceReturnFromRetailerIssueDTL
    {
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string PackSize { get; set; }
        public string BatchNo { get; set; }
        public string LotNo { get; set; }
        public decimal TP { get; set; }
        public decimal Qty { get; set; }
        public decimal Value { get; set; }
       
    }

    public class InvoiceReturnFromRetailerBonusDTL
    {
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string PackSize { get; set; }
        public string BatchNo { get; set; }
        public string LotNo { get; set; }
        public decimal TP { get; set; }
        public decimal Qty { get; set; }
        public decimal Value { get; set; }
    }
}