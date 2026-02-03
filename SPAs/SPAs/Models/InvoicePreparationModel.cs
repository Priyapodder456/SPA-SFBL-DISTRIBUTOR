using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class InvoicePreparationModel
    {
       public string DeliveryDate{get;set;}

        IList<InvoicePreparationDetails> _dtLlist = new List<InvoicePreparationDetails>();
        public IList<InvoicePreparationDetails> dtLlist
        {
            get { return _dtLlist; }
            set { _dtLlist = value; }
        }

        IList<InvoicePreparationSubDetails> _dtSubDetailsList = new List<InvoicePreparationSubDetails>();
        public IList<InvoicePreparationSubDetails> dtSubDetailsList
        {
            get { return _dtSubDetailsList; }
            set { _dtSubDetailsList = value; }
        }

        IList<StockReviseDetails> _dtStockRevised = new List<StockReviseDetails>();

        public IList<StockReviseDetails> dtStockRevised
        {
            get { return _dtStockRevised; }
            set { _dtStockRevised = value; }
        }

        public virtual ICollection<InvoicePreparationDetails> masterDetailsList { get; set; }
        public virtual ICollection<InvoicePreparationSubDetails> subDetailsList { get; set; }
        public virtual ICollection<StockReviseDetails> stockDetailsList { get; set; }

        public object SalesRepresentative { get; set; }
    }

    public class InvoicePreparationDetails
    {
        public Int64 SLNO { get; set; }
        public Int64 OrderNo { get; set; } 
        public string OrderDate { get; set; }
        public string RetailerCode { get; set; }
        public string RetailerName { get; set; }
        public string MarketCode { get; set; }
        public string MarketName { get; set; }
        public decimal TotalProuctQty { get; set; }       
     
    }

    public class InvoicePreparationSubDetails
    {
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string PackSize { get; set; }
        public decimal OrderQty { get; set; }
        public decimal RevisedQty { get; set; }
      
    }
    public class StockReviseDetails
    {
        public string OrderSL { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string PackSize { get; set; }
        public decimal StockQty { get; set; }
        public decimal OrderQty { get; set; }
        public decimal BonusQty { get; set; }
        public decimal TotalQty { get; set; }
        public decimal Shortage { get; set; }         
        public int RevisedQty { get; set; }
      
    }


   
}