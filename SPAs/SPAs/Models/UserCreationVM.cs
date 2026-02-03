using CompulsoryLimb.Thread;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPAs.Models
{
    public class UserCreationVM : BaseModel
    {
        public string CustomerCode { get; set; }
        public string CustomerName { get; set;  }
        public string Address { get; set; }
        public string Password { get; set; }
        public string OldPassword { get; set; }

        public string TypeCode { get; set; }
        public string TypeName { get; set; }

        public string Status { get; set; }

        public string RoleID { get; set; }
        public string USER_ACT { get; set; }
        public string PASS_ACT { get; set; }
    }

    public class LoginUserVM: UserCreationVM
    {
        public string UserID { get; set; }
        public string Password { get; set; }
        public bool RememberMe { get; set; }
    }
}