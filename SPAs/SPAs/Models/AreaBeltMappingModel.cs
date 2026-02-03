using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class AreaBeltMappingModel : AreaBeltMappingDTL
    {
        public Int64? SLNo{get;set;}
        public string AreaCode{get;set;}
        public string AreaName{get;set;}


        IList<AreaBeltMappingDTL> _dtLlist = new List<AreaBeltMappingDTL>();
        public IList<AreaBeltMappingDTL> dtLlist
        {
            get { return _dtLlist; }
            set { _dtLlist = value; }
        }
        public virtual ICollection<AreaBeltMappingDTL> detailsList { get; set; }
    }
    public class AreaBeltMappingDTL
    {
        public Int64? SLNo { get; set; }
        public string BeltCode { get; set; }
        public string BeltName { get; set; }
        public string Status { get; set; }


    }

    public class PopUpList
    {
       
        public string Code { get; set; }
        public string Name { get; set; }
       
    }
}