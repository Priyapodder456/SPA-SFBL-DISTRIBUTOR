using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class RequisitionToFactoryModel 
    {
        public Int64? SLNO { get; set; }
        public string RequisitionNo { get; set; }
        public string RequisitionDate { get; set; }

        public string ApprovedDate { get; set; }
        public string Destination { get; set; }
        public string DestinationName { get; set; }   
        public decimal TotalRCVQuantity { get; set; }
        public decimal CommissionPct { get; set; }
        public decimal CommisionAmt { get; set; }
        public decimal TotalTdsAmt { get; set; }
        public decimal TotalOutstanding { get; set; }

        public string Remarks { get; set; }
        public string Status { get; set; }
        public string ReqSendToFactory { get; set; }

        public string PaymentType { get; set; }


        public string RefNo { get; set; }
        public string RefDate { get; set; }
        public string Amount { get; set; }


        //IList<RequisitionToFactoryDTL> _dtLlist = new List<RequisitionToFactoryDTL>();
        //public IList<RequisitionToFactoryDTL> dtLlist
        //{
        //    get { return _dtLlist; }
        //    set { _dtLlist = value; }
        //}
        public virtual ICollection<RequisitionToFactoryDTL> detailsList { get; set; }

        public List<RequisitionToFactoryDTL> dtDetailsList { get; set; }

        public string DistributorCode { get; set; }

        public string DistributorName { get; set; }
    }
    public class RequisitionToFactoryDTL
    {
        public Int64? SLNO { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string PackSize { get; set; }
        public decimal TP { get; set; }
        public int CurrentStock { get; set; }
        public int CurrentStockActual { get; set; }
        
        public int RequisitionBox { get; set; }
        public int ShipperQty { get; set; }
        public int SlabQty { get; set; }
        public int BonusQty { get; set; }
        
        public decimal Qty { get; set; }
        public decimal Amt { get; set; }
        public string DiscountType { get; set; }
        public decimal Discount { get; set; }
        public decimal Commission{ get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal AmtAfterDiscount { get; set; }
        public string Remarks { get; set; }
    }

    public class RequisitionToFactoryReportModel
    {
        public string ReportName { get; set; }
        public string RequisitionDate { get; set; }

        public string ApprovedDate { get; set; }
        public string Distributor { get; set; }

        //REQUISITION_NO,REQUISITION_DATE,FACTORY_NO,FACTORY_DESTINATION,DISTRIBUTOR_NAME,
        //    DISTRIBUTOR_ADDRESS,PRODUCT_CODE,PRODUCT_NAME
        //    PACK_SIZE, UNIT_TP, REQUISITION_QTY, AMOUNT, TOTAL_AMOUNT, COMMISSION_PCT,
        //    COMMISSION_AMOUNT, NET_AMOUNT
        //public string RequisitionNo { get; set; }
        //public string FactoryNo { get; set; }
        //public string FactoryDestination { get; set; }
        //public string DistributorName { get; set; }
        //public string DistributorAddress { get; set; }
        //public string ProductCode { get; set; }
        //public string  ProductName { get; set; }
        //public string PackSize { get; set; }
        //public decimal TP { get; set; }
        //public decimal Qty { get; set; }
        //public decimal Amt { get; set; }
        //public decimal TotalRCVQuantity { get; set; }
        //public decimal CommissionPct { get; set; }
        //public decimal CommisionAmt { get; set; }
        //public decimal NetAmt { get; set; }
    }
}