using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class BranchBankInfoModel
    {
        public string BankCode { get; set; }
        public string BankName { get; set; }
        public string BranchCode { get; set; }
        public string  BranchName { get; set; }
        public string BranchAddress { get; set; }
        public string Status { get; set; }
    }
}