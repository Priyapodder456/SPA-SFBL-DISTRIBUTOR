using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class EmployeeRouteScheduleModel
    {
        public string EmployeeCode { get; set; }

        public string EmployeeName { get; set; }

        public string DistributorCode { get; set; }

        public string DistributorName { get; set; }

        public string MarketCode { get; set; }

        public string MarketName { get; set; }

        public string DayName { get; set; }

        public string RouteCode { get; set; }

        public string RouteName { get; set; }
        public string MasterSL { get; set; }

        public string OrderStatus { get; set; }

      


        

        public virtual ICollection<EmployeeRouteScheduleDTL> DetailList { get; set; }

       
    }

    public class EmployeeRouteScheduleDTL
    {

        public string DetailSL { get; set; }
        public string BrandCode { get; set; }
        public string BrandName { get; set; }
        public string CategoryCode { get; set; }
        public string CategoryName { get; set; }
      
        public string Status { get; set; }
    }
}