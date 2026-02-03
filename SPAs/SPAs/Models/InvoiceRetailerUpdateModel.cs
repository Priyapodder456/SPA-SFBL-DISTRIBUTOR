using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class InvoiceRetailerUpdateModel
    {

        public Int64? SLNO { get; set; }
        public string ReturnNo { get; set; }
        public string ReturnDate { get; set; }
        public string InvoiceReturnType { get; set; }
        public string InvoiceNo { get; set; }
        public string RetailerCode { get; set; }
        public string RetailerName { get; set; }
        public string Status { get; set; }


        IList<InvoiceRetailerUpdateDTL> _dtLlistDTL = new List<InvoiceRetailerUpdateDTL>();
        public IList<InvoiceRetailerUpdateDTL> dtListDTL
        {
            get { return _dtLlistDTL; }
            set { _dtLlistDTL = value; }
        }

        IList<InvoiceRetailerUpdateIssueDTL> _dtListIssue = new List<InvoiceRetailerUpdateIssueDTL>();
        public IList<InvoiceRetailerUpdateIssueDTL> dtListIssue
        {
            get { return _dtListIssue; }
            set { _dtListIssue = value; }
        }

        IList<InvoiceRetailerUpdateBonusDTL> _dtLlistBonus = new List<InvoiceRetailerUpdateBonusDTL>();
        public IList<InvoiceRetailerUpdateBonusDTL> dtListBonus
        {
            get { return _dtLlistBonus; }
            set { _dtLlistBonus = value; }
        }

        public virtual ICollection<InvoiceRetailerUpdateDTL> detailsList { get; set; }
        public virtual ICollection<InvoiceRetailerUpdateIssueDTL> issueDetailsList { get; set; }
        public virtual ICollection<InvoiceRetailerUpdateBonusDTL> bonusDetailsList { get; set; }
    }
    public class InvoiceRetailerUpdateDTL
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


        IList<InvoiceRetailerUpdateIssueDTL> _dtListIssue = new List<InvoiceRetailerUpdateIssueDTL>();
        public IList<InvoiceRetailerUpdateIssueDTL> dtListIssue
        {
            get { return _dtListIssue; }
            set { _dtListIssue = value; }
        }

        IList<InvoiceRetailerUpdateBonusDTL> _dtLlistBonus = new List<InvoiceRetailerUpdateBonusDTL>();
        public IList<InvoiceRetailerUpdateBonusDTL> dtListBonus
        {
            get { return _dtLlistBonus; }
            set { _dtLlistBonus = value; }
        }

    }

    public class InvoiceRetailerUpdateIssueDTL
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

    public class InvoiceRetailerUpdateBonusDTL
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