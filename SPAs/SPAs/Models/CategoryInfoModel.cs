using CompulsoryLimb.Thread;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class CategoryInfoModel : BaseModel
    {
        public string CategoryCode { get; set; }
        public string CategoryName { get; set; }
        public string CategoryRemarks { get; set; }

    }
}