using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class ProductAjdustmentModel
    {
        public Int64 ADJUSTMENT_MST_SLNO { get; set; }
        public string ADJUSTMENT_DATE { get; set; }
        public string CUSTOMER_CODE { get; set; }
        public List<ProductAdjDtlModel> DetailAdjustment { get; set; }
    }

    public class ProductAdjDtlModel : ProductInfoModel
    {
        public string CUSTOMER_CODE { get; set; }
        public Int64 ADJUSTMENT_DTL_SLNO { get; set; }
        public Int64 ADJUSTMENT_MST_SLNO { get; set; }
        public string PRODUCT_CODE { get; set; }
        public string BATCH_NO { get; set; }
        public Int64 LOT_NO { get; set; }

        public decimal TP { get; set; }
        public Int64 PASSED_QTY { get; set; }
        public string ADJUSTMENT_TYPE { get; set; }
        public Int64 ADJUSTMENT_QTY { get; set; }
        public string ADJUSTMENT_CAUSE { get; set; }
    }
}