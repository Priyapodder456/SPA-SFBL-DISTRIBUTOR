using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class CollDistributorModel : CommonSecurityModel
    {
        public Int64 COLL_DIST_MST_SLNO { get; set; }
        public string BATCH_NO { get; set; }
        public string BATCH_DATE { get; set; }
        public string BATCH_STATUS { get; set; }
        public string BATCH_POSTING_STATUS { get; set; }
        public List<CollDistributorDtlModel> GetDetailDisData { get; set; }
    }

    public class CollDistributorDtlModel
    {
        public Int64 COLL_DIST_DTL_SLNO { get; set; }
        public Int64 COLL_DIST_MST_SLNO { get; set; }
        public string CUSTOMER_CODE { get; set; }
        public string CUSTOMER_NAME { get; set; }
        public string CUSTOMER_ADDRESS { get; set; }
        public string VOUCHER_NO { get; set; }
        public string VOUCHER_DATE { get; set; }
        public string BRANCH_CODE { get; set; }
        public string BRANCH_NAME { get; set; }
        public string INVOICE_NO { get; set; }
        public string COLLECTION_MODE { get; set; }
        public decimal COLLECTION_AMT { get; set; }
        public decimal? TDS_AMT { get; set; }
        public decimal? MEMO_COST { get; set; }

    }
}