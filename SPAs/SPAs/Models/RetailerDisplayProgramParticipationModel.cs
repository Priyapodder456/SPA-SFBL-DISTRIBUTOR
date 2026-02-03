using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class RetailerDisplayProgramParticipationModel
    {
        public Int64? SLNO { get; set; }
        public string DisplayProgramName { get; set; }
        public string DisplayProgramNameForReport { get; set; }
        public string DisplayProgramCode { get; set; }
        public string DisplayProgramCodeForReport { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string Status { get; set; }
        public string RetailerName { get; set; }
        public string RetailerCode { get; set; }
        public string RouteName { get; set; }
        public string RouteCode { get; set; }
        public string MarketName { get; set; }
        public string MarketCode { get; set; }
        public string DistributorName { get; set; }
        public string DistributorCode { get; set; }
        public string TerritoryName { get; set; }
        public string TerritoryCode { get; set; }
        public string ParticipationMonthName { get; set; }
        public string ParticipationMonthCode { get; set; }
        public string ParticipationDate { get; set; }
        public string InvoiceNo { get; set; }
        public string InvoiceDate { get; set; }
        public string InactiveReason { get; set; }
        public string InactiveDate { get; set; }
        public string ContinueStatus { get; set; }
        public string MonthCode { get; set; }
        public string PARTICIPATION_START_DATE { get; set; }
        public string PARTICIPATION_END_DATE { get; set; }
        public string SETTLEMENT_START_DATE { get; set; }
        public string MATURITY_DATE { get; set; }
        
        public string SETTLEMENT_END_DATE { get; set; }
        public int ALLOCATION_LIMIT { get; set; }
        public int NO_OF_PARTICIPATE { get; set; }
        public string DBLocation { get; set; }
        //public string DisplayProgramName { get; set; }
        //public string DisplayProgramName { get; set; }
        //public string DisplayProgramName { get; set; }
        //public string DisplayProgramName { get; set; }
    }
    public class ParticipateCheckModel
    {
        public int IsEqual { get; set; }

    }
}