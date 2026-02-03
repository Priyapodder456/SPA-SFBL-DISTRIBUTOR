using CompulsoryLimb.Thread;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class ZABTMRModel:BaseModel
    {


    }

    public class Master
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string Remarks { get; set; }
        public string Status { get; set; }
        public string DataMode { get; set; }

    }

  
}