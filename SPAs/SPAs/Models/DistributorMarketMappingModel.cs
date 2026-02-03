using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class DistributorMarketMappingModel : DistributorMarketMappingDTL
    {
        public Int64? SLNo { get; set; }
        public string DistributorCode1 { get; set; }
        public string DistributorName1 { get; set; }


        IList<DistributorMarketMappingDTL> _dtLlist = new List<DistributorMarketMappingDTL>();
        public IList<DistributorMarketMappingDTL> dtLlist
        {
            get { return _dtLlist; }
            set { _dtLlist = value; }
        }
        public virtual ICollection<DistributorMarketMappingDTL> detailsList { get; set; }
    }

    public class DistributorMarketMappingDTL
    {
        public Int64? SLNo { get; set; }
        public string MarketCode { get; set; }
        public string MarketName { get; set; }
        public string Status { get; set; }


    }

   
}