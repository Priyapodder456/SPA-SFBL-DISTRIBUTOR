using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class TradeProgramModel: ProductInfoModel
    {
        public Int64 TRADE_MSL_SLNO { get; set; }
        public string EFFECT_FROM_DATE { get; set; }
        public string EFFECT_TO_DATE { get; set; }
        public string PAYMENT_MODE { get; set; }
        public string PAYMENT_TYPE { get; set; }
        public string SLAB_ENTRY_DATE { get; set; }
        public decimal SLAB_AMOUNT { get; set; }
        public decimal SLAB_DISCOUNT_AMOUNT { get; set; }
        public string SLAB_STATUS { get; set; }
        public string REMARKS { get; set; }
    }
}