using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class RetailerInvoiceModel
    {
        public Int64 InvMstSl { get; set; }
        public string InvoiceDate { get; set; }
        public string DeliveryDate { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string PackSize { get; set; }
        public decimal TP { get; set; }
        public Int64 Qty { get; set; }
        public decimal DiscountVal { get; set; }
        public decimal BonusDiscount { get; set; }
        public decimal AdjustmentVal { get; set; }
        public decimal ReturnVal { get; set; }
        public string Details { get; set; }
    }

    public class IssueModel
    {
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string PackSize { get; set; }
        public string BatchNo { get; set; }
        public Int64 LotNo { get; set; }
        public Int64 IssueQty { get; set; }
        public decimal Value { get; set; }
    }

    public class BonusModel
    {
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string PackSize { get; set; }
        public string BatchNo { get; set; }
        public Int64 LotNo { get; set; }
        public Int64 BonusQty { get; set; }
        public Int64 Value { get; set; }
    }

    public class InvoiceMstModel
    {
        public Int64 InvMstSl { get; set; }
        public string InvoiceDate { get; set; }
        public string DeliveryDate { get; set; }
        public string InvoiceType { get; set; }
        public string Retailer { get; set; }
        public string SR { get; set; }
    }
}