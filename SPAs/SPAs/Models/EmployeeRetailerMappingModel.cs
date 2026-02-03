using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class EmployeeRetailerMappingModel : EmployeeRetailerMappingDTL
    {
        public Int64? SLNo { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }


        IList<EmployeeRetailerMappingDTL> _dtLlist = new List<EmployeeRetailerMappingDTL>();
        public IList<EmployeeRetailerMappingDTL> dtLlist
        {
            get { return _dtLlist; }
            set { _dtLlist = value; }
        }
        public virtual ICollection<EmployeeRetailerMappingDTL> detailsList { get; set; }
    }

    public class EmployeeRetailerMappingDTL
    {
        public Int64? SLNo { get; set; }
        public string RetailerCode { get; set; }
        public string RetailerName { get; set; }
        public string Status { get; set; }

    }

  
}