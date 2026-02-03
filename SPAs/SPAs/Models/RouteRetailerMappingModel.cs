using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class RouteRetailerMappingModel : RouteRetailerMappingDTL
    {
        public Int64? SLNo { get; set; }
        public string RouteCode { get; set; }
        public string RouteName { get; set; }


        IList<RouteRetailerMappingDTL> _dtLlist = new List<RouteRetailerMappingDTL>();
        public IList<RouteRetailerMappingDTL> dtLlist
        {
            get { return _dtLlist; }
            set { _dtLlist = value; }
        }
        public virtual ICollection<RouteRetailerMappingDTL> detailsList { get; set; }
    }

    public class RouteRetailerMappingDTL
    {
        public Int64? SLNo { get; set; }
        public string RetailerCode { get; set; }
        public string RetailerName { get; set; }
        public string Status { get; set; }


        public string Address { get; set; }
    }
    public class PopUpList5
    {

        public string Code { get; set; }
        public string Name { get; set; }

    }
}