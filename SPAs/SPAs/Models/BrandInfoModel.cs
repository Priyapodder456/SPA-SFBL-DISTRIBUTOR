using CompulsoryLimb.Thread;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class BrandInfoModel : BaseModel
    {
        public string BrandCode { get; set; }
        public string BrandName { get; set; }
        public string BrandType { get; set; }
        public string BrandStatus { get; set; }
        public string BrandRemarks { get; set; }


    }
}