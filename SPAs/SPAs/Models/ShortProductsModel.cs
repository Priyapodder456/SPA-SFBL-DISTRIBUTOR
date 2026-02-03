using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class ShortProductsModel
    {

        public Int64? SLNO { get; set; }
        public string SysDate { get; set; }
      
        public string SRCode { get; set; }
        public string SRName { get; set; }

        IList<ShortProductsDetails> _dtLlist = new List<ShortProductsDetails>();
        public IList<ShortProductsDetails> dtLlist
        {
            get { return _dtLlist; }
            set { _dtLlist = value; }
        }


        public virtual ICollection<ShortProductsDetails> detailsList { get; set; }


    }

    public class ShortProductsDetails
    {
        public Int64 SLNO { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string PackSize { get; set; }
        public decimal Qty { get; set; }
        public string Remarks { get; set; }

    }
}