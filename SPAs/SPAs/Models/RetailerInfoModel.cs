using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class RetailerInfoModel: CommonSecurityModel
    {
        public string RETAILER_CODE { get; set; }
        public string RETAILER_NAME { get; set; }
        public string ADDRESS { get; set; }
        public string CONTACT_NO { get; set; }
        public string EMAIL { get; set; }
        public string RETAILER_CATEGORY { get; set; }
        public string RETAILER_TYPE { get; set; }
        public string WORKSTATION { get; set; }
        public string DISTANCE { get; set; }
        public string MONTHLE_AVG_SALES { get; set; }
        public string CONTRIBUTION { get; set; }
        public string BASE_EXCHQ { get; set; }
        public string SPEC_DISCOUNT { get; set; }
        public string PRICE_TYPE { get; set; }
        public string DISCOUNT_VAL { get; set; }
        public string CREDIT_LIMIT_AMOUNT { get; set; }
        public string CREDIT_LIMIT_DAY { get; set; }
        public string REMARKS { get; set; }
        public string STATUS { get; set; }
        public string RETAILER_VERSION { get; set; }
        public string AddressBangla { get; set; }
        public string RetailerLocation { get; set; }
        public string CONTACT_PERSON { get; set; }
        public string RETAILER_NAME_BANGLA { get; set; }
        public string MONTHLY_AVG { get; set; }
        public string RETAILER_TYPE_NEW { get; set; }
        public string RETAIL_CHANNEL { get; set; }

        public string RETAILER_CATEGORY_NAME { get; set; }
    }
}