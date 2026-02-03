using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class TerritoryMarketMappingModel : TerritoryMarketMappingDTL
    {

        public Int64? SLNo { get; set; }
        public string TerritoryCode { get; set; }
        public string TerritoryName { get; set; }


        IList<TerritoryMarketMappingDTL> _dtLlist = new List<TerritoryMarketMappingDTL>();
        public IList<TerritoryMarketMappingDTL> dtLlist
        {
            get { return _dtLlist; }
            set { _dtLlist = value; }
        }
        public virtual ICollection<TerritoryMarketMappingDTL> detailsList { get; set; }
    }

    public class TerritoryMarketMappingDTL
    {
        public Int64? SLNo { get; set; }
        public string MarketCode { get; set; }
        public string MarketName { get; set; }
        public string Status { get; set; }


    }

    public class PopUpList3
    {

        public string Code { get; set; }
        public string Name { get; set; }

    }
}