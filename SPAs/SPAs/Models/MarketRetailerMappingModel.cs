using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class MarketRetailerMappingModel
    {
        public string MarketCode { get; set; }
        public string MarketName { get; set; }
        public string RouteCode { get; set; }
        public string RouteName { get; set; }
        public string RetailerCode { get; set; }
        public string RetailerName { get; set; }
        public string RetailerType { get; set; }
        public string RetailerCategory { get; set; }
        public string Address { get; set; }
        public string SpecialDiscount { get; set; }
        public Int64 MonthlyAvgSales { get; set; }
        public string ContactNo { get; set; }
        public Int64 Contribution { get; set; }
        public Int64 Discount { get; set; }
        public string BaseExHq { get; set; }
        public string Status { get; set; }
        public Int64 CreLimitAmmount { get; set; }
        public Int64 CreditLimitDays { get; set; }
        //public string Station { get; set; }
        public Int64 Distance { get; set; }
        public string Remarks { get; set; }
        public string Email { get; set; }
    }
}