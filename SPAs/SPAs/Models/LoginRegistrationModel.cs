using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class LoginRegistrationModel
    {
        public string UserID { get; set; }
        public string Password { get; set; }


        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public string Address { get; set; }

        public string TypeCode { get; set; }

        public string RoleID { get; set; }

        public string TypeName { get; set; }

        public string RoleName { get; set; }

        public string DistributorName { get; set; }
    }
}