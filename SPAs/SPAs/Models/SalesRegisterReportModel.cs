using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class SalesRegisterReportModel
    {
        public string ReportType { get; set; }
        public string ReportName { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string Distributor { get; set; }
        public string chkDateBetween { get; set; }
        public string chkSR { get; set; }
        public string EMPLOYEE_CODE { get; set; }
        public string chkRoute { get; set; }
        public string chkRouteDate { get; set; }
        public string RouteDate { get; set; }

        public string Route { get; set; }

        public string RouteName { get; set; }


        public string ProgramNo { get; set; }
        public string ProgramTitle { get; set; }
        public string chkTradeProgram { get; set; }

        public string UserID { get; set; }
    }
}