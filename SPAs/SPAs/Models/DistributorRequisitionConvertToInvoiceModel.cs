using CompulsoryLimb.Thread;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class DistributorRequisitionConvertToInvoiceModel:BaseModel
    {
        public Int64? SLNO { get; set; }
        public string InvoiceNo { get; set; }
        public string InvoiceDate { get; set; }
        public string ReceivedDate { get; set; }
        public string RequisitionNo { get; set; }   
        public string Status { get; set; }

        IList<DistributorInvoiceDTL> _dtLlistDTL = new List<DistributorInvoiceDTL>();
        public IList<DistributorInvoiceDTL> dtListDTL
        {
            get { return _dtLlistDTL; }
            set { _dtLlistDTL = value; }
        }

        IList<DistributorInvoiceIssueDTL> _dtListIssue = new List<DistributorInvoiceIssueDTL>();

        public IList<DistributorInvoiceIssueDTL> dtListIssue
        {
            get { return _dtListIssue; }
            set { _dtListIssue = value; }
        }


        IList<DistributorInvoiceBonusDTL> _dtLlistBonus = new List<DistributorInvoiceBonusDTL>();
        public IList<DistributorInvoiceBonusDTL> dtListBonus
        {
            get { return _dtLlistBonus; }
            set { _dtLlistBonus = value; }
        }


        public virtual ICollection<DistributorInvoiceDTL> detailsList { get; set; }
        public virtual ICollection<DistributorInvoiceIssueDTL> issueDetailsList { get; set; }
        public virtual ICollection<DistributorInvoiceBonusDTL> bonusDetailsList { get; set; }
    }
    public class DistributorInvoiceDTL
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


        IList<DistributorInvoiceIssueDTL> _dtListIssue = new List<DistributorInvoiceIssueDTL>();

        public IList<DistributorInvoiceIssueDTL> dtListIssue
        {
            get { return _dtListIssue; }
            set { _dtListIssue = value; }
        }


        IList<DistributorInvoiceBonusDTL> _dtLlistBonus = new List<DistributorInvoiceBonusDTL>();
        public IList<DistributorInvoiceBonusDTL> dtListBonus
        {
            get { return _dtLlistBonus; }
            set { _dtLlistBonus = value; }
        }




    }


    public class DistributorInvoiceIssueDTL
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

    public class DistributorInvoiceBonusDTL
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