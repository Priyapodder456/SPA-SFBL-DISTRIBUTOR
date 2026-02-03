using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class RequisitionReceivedModel
    {
        public string RequisitionDate { get; set; }
        public string RequisitionNo { get; set; }



        IList<RequisitionReceiveMaster> _dtMasterList = new List<RequisitionReceiveMaster>();
        public IList<RequisitionReceiveMaster> dtMasterList
        {
            get { return _dtMasterList; }
            set { _dtMasterList = value; }
        }

        IList<RequisitionReceiveDetails> _dtDetailsList = new List<RequisitionReceiveDetails>();
        public IList<RequisitionReceiveDetails> dtDetailsList
        {
            get { return _dtDetailsList; }
            set { _dtDetailsList = value; }
        }

        IList<RequisitionReceivedIssue> _dtIssueList = new List<RequisitionReceivedIssue>();
        public IList<RequisitionReceivedIssue> dtIssueList
        {
            get { return _dtIssueList; }
            set { _dtIssueList = value; }
        }
        IList<RequisitionReceivedBonus> _dtBonusList = new List<RequisitionReceivedBonus>();
        public IList<RequisitionReceivedBonus> dtBonusList
        {
            get { return _dtBonusList; }
            set { _dtBonusList = value; }
        }



        public virtual ICollection<RequisitionReceiveMaster> masterList { get; set; }
        public virtual ICollection<RequisitionReceiveDetails> detailsList { get; set; }
        public virtual ICollection<RequisitionReceivedIssue> issueList { get; set; }
        public virtual ICollection<RequisitionReceivedBonus> bonusList { get; set; }       
    }

    public class RequisitionReceiveMaster
    {
        public string mstSLNO { get; set; }
        public string RequisitionNo { get; set; }
        public string InvoiceNo { get; set; }
        public string InvoiceDate { get; set; }
        public string ReceivedCode { get; set; }
        public string ReceivedFrom { get; set; }
        public string DeliveryDate { get; set; }
        public string Remarks { get; set; }
        public string Status { get; set; }


        public string Destination { get; set; }
    }
    public class RequisitionReceiveDetails
    {
        public string dtlSLNO { get; set; }
        public string RequisitionNo { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string PackSize { get; set; }    
        public decimal TP { get; set; }
        public decimal OrderQty { get; set; }
        public decimal InvoiceQty { get; set; }      
        public decimal RemainedQty { get; set; }
        public decimal ReceivedQty { get; set; }
        public decimal RevisedQty { get; set; }
    }



    public class RequisitionReceiveList 
    {
        public IList<RequisitionReceiveMaster> MasterList { get; set; }
        public IList<RequisitionReceiveDetails> DetailList { get; set; }

      

    }


    public class RequisitionReceivedIssue
    {
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string PackSize { get; set; }
        public string BatchNo { get; set; }  
        public decimal TP { get; set; }
        public decimal Qty { get; set; }
        public decimal Value { get; set; }
    }

    public class RequisitionReceivedBonus
    {
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string PackSize { get; set; }
        public string BatchNo { get; set; }   
        public decimal TP { get; set; }
        public decimal Qty { get; set; }
        public decimal Value { get; set; }
    }
}