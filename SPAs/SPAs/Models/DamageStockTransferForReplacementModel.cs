using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class DamageStockTransferForReplacementModel
    {
        public Int64? SLNO { get; set; }
        public string TransferNo { get; set; }
        public string TransferDate { get; set; }
        public string DistributorCode { get; set; }
        public string DistributorName { get; set; }
        public string MarketCode { get; set; }
        public string MarketName { get; set; }
        public decimal TotalAmt { get; set; }

        public string CauseTypeCode { get; set; }
        public string CauseTypeName { get; set; }

        //IList<RequisitionToFactoryDTL> _dtLlist = new List<RequisitionToFactoryDTL>();
        //public IList<RequisitionToFactoryDTL> dtLlist
        //{
        //    get { return _dtLlist; }
        //    set { _dtLlist = value; }
        //}
        public virtual ICollection<DamageStockTransferForReplacementDtlModel> detailsList { get; set; }

        // public List<RequisitionToFactoryDTL> dtDetailsList { get; set; }

        public decimal TP { get; set; }
        public decimal MRP { get; set; }
        public string PackSize { get; set; }

        public string ProductName { get; set; }

        public string ProductCode { get; set; }

        public decimal CurrentStock { get; set; }

        public decimal Qty { get; set; }

        public string Remarks { get; set; }
    }

    public class DamageStockTransferForReplacementDtlModel
    {
        public string DtlSLNO { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string PackSize { get; set; }
        public decimal TP { get; set; }
        public decimal Qty { get; set; }
        public decimal Amt { get; set; }
        public decimal CurrentStock { get; set; }

        public string CauseCode { get; set; }
        public string Remarks { get; set; }
        public decimal MRP { get; set; }
        
    }

    public class DamageStockTransferForReplacementReportModel
    {
        public Int64? SLNO { get; set; }
        public string TransferNo { get; set; }
        public string TransferDate { get; set; }
        public string DistributorCode { get; set; }
        public string DistributorName { get; set; }
        public string DistributorAddress { get; set; }
        public string MarketCode { get; set; }
        public string MarketName { get; set; }
        public decimal TotalAmt { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string PackSize { get; set; }
        public decimal TP { get; set; }
        public decimal Qty { get; set; }
        public decimal Amt { get; set; }


        public string Remarks { get; set; }
        public string CauseTypeCode { get; set; }

        
    }
}