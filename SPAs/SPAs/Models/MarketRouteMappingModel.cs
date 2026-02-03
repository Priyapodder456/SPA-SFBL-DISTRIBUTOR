using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class MarketRouteMappingModel : MarketRouteMappingDTL
    {

        public Int64? SLNo { get; set; }
        public string MarketCode { get; set; }
        public string MarketName { get; set; }


        IList<MarketRouteMappingDTL> _dtLlist = new List<MarketRouteMappingDTL>();
        public IList<MarketRouteMappingDTL> dtLlist
        {
            get { return _dtLlist; }
            set { _dtLlist = value; }
        }
        public virtual ICollection<MarketRouteMappingDTL> detailsList { get; set; }
    
    }

    public class MarketRouteMappingDTL
    {
        public Int64? SLNo { get; set; }
        public string RouteCode { get; set; }
        public string RouteName { get; set; }
        public string Status { get; set; }

    }

    public class PopUpList4
    {

        public string Code { get; set; }
        public string Name { get; set; }

    }
}