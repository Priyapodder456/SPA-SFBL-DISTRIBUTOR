using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class OrderGenerationModel
    {
        public string SLNO { get; set; }
        public string TypeCode { get; set; }
        public string TypeName { get; set; }
        public string OrderDate { get; set; }    
        public string MarketCode { get; set; }
        public string EmployeeCode { get; set; }
        public string RouteCode { get; set; }
        public string RetailerCode { get; set; }
        public string RetailerName { get; set; }
        public virtual ICollection<OrderGenerationDetails> detailsList { get; set; }

        
    }

    public class OrderGenerationDetails
    {  
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string PackSize { get; set; }
        public decimal OrderQty { get; set; }


        public string StockQty { get; set; }
    }

    public class OrderCmbListModel
    {
        public string MarketCode { get; set; }
        public string MarketName { get; set; }

        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }

        public string RouteCode { get; set; }
        public string RouteName { get; set; }

        public string RetailerCode { get; set; }
        public string RetailerName { get; set; }
    }
}