using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class DistributorInfoModel : CommonSecurityModel
    {
        public string CUSTOMER_CODE { get; set; }
        public string CUSTOMER_NAME { get; set; }
        public string VAT_REG_NO { get; set; }
        public string CUSTOMER_ADDRESS { get; set; }
        public string CUSTOMER_CONTACT { get; set; }
        public string CUSTOMER_EMAIL { get; set; }
        public string CUSTOMER_PROPTR { get; set; }
        public string CUSTOMER_STATUS { get; set; }
        public string CUSTOMER_TYPE { get; set; }
        public string PRICE_TYPE { get; set; }
        public Int64? CUSTOMER_COMMISSION { get; set; }
        public decimal? CUSTOMER_ADD_COMMISSION { get; set; }
        public string CUSTOMER_REMARKS { get; set; }
    }
}