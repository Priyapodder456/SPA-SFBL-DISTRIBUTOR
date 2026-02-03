using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class TradeProgramIndModel
    {
        public Int64 TradeMstSl { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string Status { get; set; }
        public string ProductCode { get; set; }
        public string TradeType { get; set; }
        public Int64 NoOfInv { get; set; }
        public List<TradeProgramIndDtlModel> TradeProgramDetails { get; set; }
    }
    public class TradeProgramIndDtlModel
    {
        public Int64 TradeDtlSl { get; set; }
        public Int64 TradeMstSl { get; set; }
        public decimal TradeAmount { get; set; }
        public decimal TradeDiscount { get; set; }
        public TradeProgramIndModel TradePrograms { get; set; }
    }

    public class TradeProgramCategoryModel
    {
        public Int64 TradeMstSl { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string Status { get; set; }
        public string TradeType { get; set; }
        public string CategoryCode { get; set; }
        public Int64 NoOfInv { get; set; }
        public List<TradeProgramProduct> TradeProgramProducts { get; set; }
        public List<TradeProgramDiscount> TradeProgramDiscounts { get; set; }
    }
    public class TradeProgramProduct : ProductInfoModel
    {
        public Int64 TradeProdSlNo { get; set; }
        public Int64 TradeMstSl { get; set; }
        public string ProductCode { get; set; }
    }
    public class TradeProgramDiscount
    {
        public Int64 TradeDiscSlNo { get; set; }
        public Int64 TradeMstSl { get; set; }
        public decimal TradeDiscount { get; set; }
        public decimal TradeAmount { get; set; }
    }
}