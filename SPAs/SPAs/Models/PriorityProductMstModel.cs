using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class PriorityProductMstModel
    {
        public Int64 PRIO_PRO_MST_SLNO { get; set; }
        public string EFFECT_START_DATE { get; set; }
        public string EFFECT_END_DATE { get; set; }
        public string MST_REMARKS { get; set; }
        public List<PriorityProductDtlModel> PriorityDetails { get; set; }
    }

    public class PriorityProductDtlModel : ProductInfoModel
    {
        public Int64 PRIO_PRO_DTL_SLNO { get; set; }
        public Int64 PRIO_PRO_MST_SLNO { get; set; }
        //public virtual PriorityProductMstModel PriorityMaster { get; set; }
        public string REMARKS { get; set; }
        public string MST_REMARKS { get; set; }
        public string EFFECT_START_DATE { get; set; }
        public string EFFECT_END_DATE { get; set; }
        public PriorityProductMstModel PriorityMst { get; set; }
    }
}