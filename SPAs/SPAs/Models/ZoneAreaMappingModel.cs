using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class ZoneAreaMappingModel : ZoneAreaMappingDTL
    {
        public Int64? SLNo { get; set; }
        public string ZoneCode { get; set; }
        public string ZoneName { get; set; }

        IList<ZoneAreaMappingDTL> _dtLlist = new List<ZoneAreaMappingDTL>();
        public IList<ZoneAreaMappingDTL> dtLlist
        {
            get { return _dtLlist; }
            set { _dtLlist = value; }
        }

        public virtual ICollection<ZoneAreaMappingDTL> detailsList { get; set; }

    }
    public class ZoneAreaMappingDTL
    {
        public Int64? SLNo { get; set; }
        public string AreaCode { get; set; }
        public string AreaName { get; set; }
        public string Status { get; set; }


    }

    public class PopUpList1
    {

        public string Code { get; set; }
        public string Name { get; set; }

    }
}