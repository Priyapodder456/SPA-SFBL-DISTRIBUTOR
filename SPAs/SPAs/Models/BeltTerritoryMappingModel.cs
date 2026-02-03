using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class BeltTerritoryMappingModel : BeltTerritoryMappingDTL
    {
        public Int64? SLNo { get; set; }
        public string BeltCode {get;set;}
        public string BeltName {get;set;}


        IList<BeltTerritoryMappingDTL> _dtLlist = new List<BeltTerritoryMappingDTL>();
        public IList<BeltTerritoryMappingDTL> dtLlist
        {
            get { return _dtLlist; }
            set { _dtLlist = value; }
        }
        public virtual ICollection<BeltTerritoryMappingDTL> detailsList { get; set; }
    }

    public class BeltTerritoryMappingDTL
    {
        public Int64? SLNo { get; set; }
        public string TerritoryCode { get; set; }
        public string TerritoryName { get; set; }
        public string Status { get; set; }


    }
     public class PopUpList2
    {
       
        public string Code { get; set; }
        public string Name { get; set; }
       
    }


}