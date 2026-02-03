using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class ProductBonusMappingModel 
    {
        public string BonusSL { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string PackSize { get; set; }
        public string BonusEffectFrom { get; set; }
        public string BonusEffectTo { get; set; }
        public string BonusLocation { get; set; }
        public string PriceDiscountLocation { get; set; }
   

        IList<ProductBonusLocationDTL> _dtBonusLocationList = new List<ProductBonusLocationDTL>();
        public IList<ProductBonusLocationDTL> dtBonusLocationList
        {
            get { return _dtBonusLocationList; }
            set { _dtBonusLocationList = value; }
        }

        IList<ProductBonusDiscountDTL> _dtBonusDiscountList = new List<ProductBonusDiscountDTL>();
        public IList<ProductBonusDiscountDTL> dtBonusDiscountList
        {
            get { return _dtBonusDiscountList; }
            set { _dtBonusDiscountList = value; }
        }



       
        public virtual ICollection<ProductBonusLocationDTL> locationDTLList { get; set; }
        public virtual ICollection<ProductBonusDiscountDTL> discountDTLList { get; set; }
    }
  
  
    public class ProductBonusLocationDTL
    {
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string PackSize { get; set; }
        public decimal SlabQty { get; set; }
        public decimal Qty { get; set; }
        public string LocationCode { get; set; }
        public string LocationName { get; set; } 
        public string Status { get; set; }
    }
   
    public class ProductBonusDiscountDTL
    {
        public string LocationCode { get; set; }
        public string LocationName { get; set; }
        public decimal DisQty { get; set; }     
        public decimal PriceDiscount { get; set; }       
        public string Status { get; set; }
    }
}