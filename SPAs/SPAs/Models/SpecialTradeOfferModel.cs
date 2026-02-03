using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class SpecialTradeOfferModel  
    {
        public Int64? SLNo { get; set; }
        public string TradeNo { get; set; }
        public string TradeStatus { get; set; }
        //public Int64 TradeNo { get; set; }
        public Int64 SalesTarget { get; set; }
        public string Description { get; set; }
        public string Remarks { get; set; }

        IList<SpecialTradeProductModel> _dtLlist = new List<SpecialTradeProductModel>();
        public IList<SpecialTradeProductModel> dtLlist
        {
            get { return _dtLlist; }
            set { _dtLlist = value; }
        }

        public virtual ICollection<SpecialTradeProductModel> detailsList { get; set; }


        IList<SpecialTradeCondition> _dtConditionLlist = new List<SpecialTradeCondition>();
        public IList<SpecialTradeCondition> dtConditionLlist
        {
            get { return _dtConditionLlist; }
            set { _dtConditionLlist = value; }
        }

        public virtual ICollection<SpecialTradeCondition> conditionList { get; set; }
    }

    public class SpecialTradeProductModel 
    {
        public Int64? SLNo { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string PackSize { get; set; }
        

    }

    public class SpecialTradeCondition 
    {
        public Int64? SLNo { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public Int64 Target { get; set; }
    }

}