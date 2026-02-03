using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class EmployeeInfoModel
    {
        public string EMPLOYEE_CODE { get; set; }
        public string EMPLOYEE_NAME { get; set; }
        public string FATHER_NAME { get; set; }
        public string PRESENT_ADD { get; set; }
        public string PERMANENT_ADD { get; set; }
        public string JOINING_DATE { get; set; }
        public string DESIGNATION { get; set; }
        public string CONTACT_NO { get; set; }
        public string EMAIL { get; set; }
        public string REMARKS { get; set; }
        public string STATUS { get; set; }

        public string RouteCode { get; set; }

        public string RouteName { get; set; }
    }
}