using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class InvoiceDisplayModel 
    {
        public string DeliveryDate { get; set; }

        IList<InvoiceDisplayDetails> _dtLlist = new List<InvoiceDisplayDetails>();
        public IList<InvoiceDisplayDetails> dtLlist
        {
            get { return _dtLlist; }
            set { _dtLlist = value; }
        }

        IList<InvoiceDisplaySubDetails> _dtSubDetailsList = new List<InvoiceDisplaySubDetails>();
        public IList<InvoiceDisplaySubDetails> dtSubDetailsList
        {
            get { return _dtSubDetailsList; }
            set { _dtSubDetailsList = value; }
        }

        IList<InvoiceDisplaySubDetails3> _dtSubDetailsList3 = new List<InvoiceDisplaySubDetails3>();

        public IList<InvoiceDisplaySubDetails3> dtSubDetailsList3
        {
            get { return _dtSubDetailsList3; }
            set { _dtSubDetailsList3 = value; }
        }
        IList<InvoiceDisplaySubDetails4> _dtSubDetailsList4 = new List<InvoiceDisplaySubDetails4>();

        public IList<InvoiceDisplaySubDetails4> dtSubDetailsList4
        {
            get { return _dtSubDetailsList4; }
            set { _dtSubDetailsList4 = value; }
        }
        //public virtual ICollection<InvoiceDisplayDetails> masterDetailsList { get; set; }
        //public virtual ICollection<InvoiceDisplaySubDetails> subDetailsList { get; set; }
    }

    public class InvoiceDisplayDetails
    {
       // public string DeliveryDate { get; set; }
        public string InvoiceNo { get; set; }
        public string InvType { get; set; }
        public string RetailerCode { get; set; }
        public string RetailerName { get; set; }
        public string MarketCode { get; set; }
        public string MarketName { get; set; }
        public decimal SlabAdjustment { get; set; }
        public decimal InvoiceValue { get; set; }

    }

    public class InvoiceDisplaySubDetails
    {
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string PackSize { get; set; }
      
        public decimal TP { get; set; }
        public decimal Qty { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal RTLDiscount { get; set; }
        public decimal RTLDiscValue { get; set; }
        public decimal ProductDisc { get; set; }
        public decimal ProductDiscValue { get; set; }
        public decimal BonusPriceDiscount { get; set; }
     
        public decimal NetValue { get; set; }
    }

    public class InvoiceDisplaySubDetails3
    {
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string PackSize { get; set; }
        public string BatchNo { get; set; }
        public decimal IssueQty { get; set; }
        public decimal IssueLOT { get; set; }

    }


    public class InvoiceDisplaySubDetails4
    {
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string PackSize { get; set; }
        public string BatchNo { get; set; }
        public decimal BonusQty { get; set; }
        public decimal BonusLOT { get; set; }

    }
}