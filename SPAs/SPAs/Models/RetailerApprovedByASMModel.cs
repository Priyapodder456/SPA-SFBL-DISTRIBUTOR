using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class RetailerApprovedByASMModel
    {
        public string AreaCode { get; set; }
        public string TerritoryCode { get; set; }
        public string DistributorCode { get; set; }

        public string DistributorName { get; set; }

        public string MarketCode { get; set; }

        public string MarketName { get; set; }

        public string RouteCode { get; set; }

        public string RouteName { get; set; }

        public string RetailerCode { get; set; }

        public string RetailerName { get; set; }

        public string RetailerAddress { get; set; }

        public string ContactPerson { get; set; }

        public string ContactNo { get; set; }

        public string RetailerType { get; set; }

        public string RetailerCategory { get; set; }

        public string RetailerLocation { get; set; }

        public string Route { get; set; }

        public string Market { get; set; }

        public string DBLocation { get; set; }

        public string Status { get; set; }

        public IEnumerable<RetailerApprovedByASMModel> detailsList { get; set; }

        public string TerritoryName { get; set; }



        public string CheckDate { get; set; }

        public string ApprovedDate { get; set; }
    }
}