using CompulsoryLimb.Thread;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class PackSizeInfoModel : BaseModel
    {
        public string PackCode { get; set; }
        public string  PackName { get; set; }
        public string  Remarks { get; set; }
    }
}