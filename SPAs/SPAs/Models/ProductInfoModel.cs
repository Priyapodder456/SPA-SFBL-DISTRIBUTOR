using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class ProductInfoModel
    {
        [Required(ErrorMessage="Enter Product Code.")]
        public string PRODUCT_CODE { get; set; }

        [Required(ErrorMessage = "Enter Product Name.")]
        public string PRODUCT_NAME { get; set; }
        public string PACK_SIZE { get; set; }
        public string BRAND_CODE { get; set; }
        public string PRODUCT_CATEGORY { get; set; }
        public string BONUS_ALLOW { get; set; }
        public string DISCOUNT_ALLOW { get; set; }
        public string DISCOUNT_TYPE { get; set; }
        public decimal? DISCOUNT_VAL { get; set; }
        public Int64? SHIPPER_QTY { get; set; }
        public string STATUS { get; set; }
        public Int64 PRODUCT_VERSION { get; set; }
        public string GROUP_CODE { get; set; }
        public string GROUP_NAME { get; set; }
    }
    public class ProductPriceInfoModel:ProductInfoModel
    {
        public Int64 PRD_PRICE_SLNO { get; set; }
        public string PRICE_DATE { get; set; }
        public decimal? UNIT_TP { get; set; }
        public decimal? UNIT_VAT { get; set; }
        public decimal? SUPP_TAX { get; set; }
        public decimal? MRP { get; set; }
        public decimal? EMPLOYEE_PRICE { get; set; }
        public decimal? SPECIAL_PRICE { get; set; }
        public decimal? GROSS_PROFIT { get; set; }
    }
}