using SPAs.DAL.Common;
using SPAs.DAL.DAO;
using SPAs.DAL.Gateway;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SPAs.Controllers
{
    public class LoginRegistrationController : Controller
    {
        DBHelper dbHelper = new DBHelper();
        DBConnection dbConnection = new DBConnection();


        LoginRegistrationDAO loginRegistrationDAO = new LoginRegistrationDAO();

        public ActionResult Index()
        {
            ViewBag.formTitle = "Sales Process Automation";
            return View();
        }
         [HttpPost]
        public ActionResult CheckUser2(string UserID,string Password)
        {
            return Json(new { status = "failed" });

        }
        [HttpPost]
        public ActionResult CheckUser(LoginRegistrationModel master)
        {
            //string Select = " Insert Into SA_USER(USER_ID,PASSWORD,OLD_PASSWORD,IS_ACTIVE,ROLE_ID,MENU_TERMINAL_CODE,TYPE_CODE) ";
            //Select = Select + " Select '" + EncryptorDecryptor.Encrypt("sa") + "','" + EncryptorDecryptor.Encrypt("sysadmin") + "','','True','1','SysA','SA' from Dual";
            //Select = Select + " Union All Select '" + EncryptorDecryptor.Encrypt("pvc@u") + "','" + EncryptorDecryptor.Encrypt("pvc@u") + "','','True','1','SysA','SA' from Dual";
            //Select = Select + " Union All Select '" + EncryptorDecryptor.Encrypt("sad") + "','" + EncryptorDecryptor.Encrypt("superadmin") + "','','True','2','SAd','SuperAdmin' from Dual";
            //Select = Select + " Union All Select '" + EncryptorDecryptor.Encrypt("admin@u") + "','" + EncryptorDecryptor.Encrypt("admin@u") + "','','True','3','Ad','Admin' from Dual";
            //Select = Select + " Union All Select '" + EncryptorDecryptor.Encrypt("su") + "','" + EncryptorDecryptor.Encrypt("superuser") + "','','True','4','SU','SuperUser' from Dual";

            //Formula
            //string Select = " Insert Into SA_USER(USER_ID,PASSWORD,OLD_PASSWORD,IS_ACTIVE,ROLE_ID,MENU_TERMINAL_CODE,TYPE_CODE) ";
            //Select = Select + " Select '" + EncryptorDecryptor.Encrypt("2087") + "','" + EncryptorDecryptor.Encrypt("2087") + "','','True','30','2087','D' from Dual";
           //// Select = Select + " Union All Select '" + EncryptorDecryptor.Encrypt("03") + "','" + EncryptorDecryptor.Encrypt("asm") + "','','True','20','Code','A' from Dual";
            //Select = Select + " Union All Select '" + EncryptorDecryptor.Encrypt("02") + "','" + EncryptorDecryptor.Encrypt("rsm") + "','','True','15','Code','R' from Dual";
            //Select = Select + " Union All Select '" + EncryptorDecryptor.Encrypt("b") + "','" + EncryptorDecryptor.Encrypt("dsm") + "','','True','10','Code','Z' from Dual";

           // SFBL
            //string SFBL = " Insert Into SA_USER(USER_ID,PASSWORD,OLD_PASSWORD,IS_ACTIVE,ROLE_ID,MENU_TERMINAL_CODE,TYPE_CODE) ";
            //SFBL = SFBL + " Select '" + EncryptorDecryptor.Encrypt("tso018") + "','" + EncryptorDecryptor.Encrypt("018") + "','','True','10','018','T' from Dual";
            ////SFBL = SFBL + " Union All Select '" + EncryptorDecryptor.Encrypt("asm03") + "','" + EncryptorDecryptor.Encrypt("03") + "','','True','10','03','A' from Dual";
            ////SFBL = SFBL + " Union All Select '" + EncryptorDecryptor.Encrypt("rsm02") + "','" + EncryptorDecryptor.Encrypt("02") + "','','True','10','02','R' from Dual";
            //SFBL = SFBL + " Union All Select '" + EncryptorDecryptor.Encrypt("dsmB") + "','" + EncryptorDecryptor.Encrypt("B") + "','','True','10','B','Z' from Dual";

           //// STL
           // string STL = " Insert Into SA_USER(USER_ID,PASSWORD,OLD_PASSWORD,IS_ACTIVE,ROLE_ID,MENU_TERMINAL_CODE,TYPE_CODE) ";
           // STL = STL + " Select '" + EncryptorDecryptor.Encrypt("nsm@stl") + "','" + EncryptorDecryptor.Encrypt("nsm@stl") + "','','True','6','MIS04','UM' from Dual";
           //// STL = STL + " Union All Select '" + EncryptorDecryptor.Encrypt("asm06") + "','" + EncryptorDecryptor.Encrypt("06") + "','','True','10','06','A' from Dual";
           // STL = STL + " Union All Select '" + EncryptorDecryptor.Encrypt("rsm06") + "','" + EncryptorDecryptor.Encrypt("06") + "','','True','10','06','R' from Dual";
           // STL = STL + " Union All Select '" + EncryptorDecryptor.Encrypt("dsmC") + "','" + EncryptorDecryptor.Encrypt("C") + "','','True','10','C','Z' from Dual";

            //string SFBL = " Insert Into SA_USER(USER_ID,PASSWORD,OLD_PASSWORD,IS_ACTIVE,ROLE_ID,MENU_TERMINAL_CODE,TYPE_CODE) ";
            //SFBL = SFBL + " Select '" + EncryptorDecryptor.Encrypt("nsm@sfbl") + "','" + EncryptorDecryptor.Encrypt("nsm@sfbl") + "','','True','6','MIS04','UM' from Dual";
            ////SFBL = SFBL + " Union All Select '" + EncryptorDecryptor.Encrypt("tso015") + "','" + EncryptorDecryptor.Encrypt("015") + "','','True','10','015','T' from Dual";
            //SFBL = SFBL + " Union All Select '" + EncryptorDecryptor.Encrypt("tso016") + "','" + EncryptorDecryptor.Encrypt("016") + "','','True','10','016','T' from Dual";
            //SFBL = SFBL + " Union All Select '" + EncryptorDecryptor.Encrypt("tso017") + "','" + EncryptorDecryptor.Encrypt("017") + "','','True','10','017','T' from Dual";
            //SFBL = SFBL + " Union All Select '" + EncryptorDecryptor.Encrypt("tso84") + "','" + EncryptorDecryptor.Encrypt("84") + "','','True','10','84','T' from Dual";

            //SFBL = SFBL + " Union All Select '" + EncryptorDecryptor.Encrypt("asm02") + "','" + EncryptorDecryptor.Encrypt("02") + "','','True','10','02','A' from Dual";
            //SFBL = SFBL + " Union All Select '" + EncryptorDecryptor.Encrypt("asm03") + "','" + EncryptorDecryptor.Encrypt("03") + "','','True','10','03','A' from Dual";
            //SFBL = SFBL + " Union All Select '" + EncryptorDecryptor.Encrypt("asm21") + "','" + EncryptorDecryptor.Encrypt("21") + "','','True','10','21','A' from Dual";

            //SFBL = SFBL + " Union All Select '" + EncryptorDecryptor.Encrypt("rsm01") + "','" + EncryptorDecryptor.Encrypt("01") + "','','True','10','01','R' from Dual";
            //SFBL = SFBL + " Union All Select '" + EncryptorDecryptor.Encrypt("rsm02") + "','" + EncryptorDecryptor.Encrypt("02") + "','','True','10','02','R' from Dual";
            //SFBL = SFBL + " Union All Select '" + EncryptorDecryptor.Encrypt("dsmA") + "','" + EncryptorDecryptor.Encrypt("A") + "','','True','10','A','Z' from Dual";
            //SFBL = SFBL + " Union All Select '" + EncryptorDecryptor.Encrypt("dsmJ") + "','" + EncryptorDecryptor.Encrypt("J") + "','','True','10','J','Z' from Dual";

            //string STL = " Insert Into SA_USER(USER_ID,PASSWORD,OLD_PASSWORD,IS_ACTIVE,ROLE_ID,MENU_TERMINAL_CODE,TYPE_CODE) ";
            //STL = STL + " Select '" + EncryptorDecryptor.Encrypt("tso251") + "','" + EncryptorDecryptor.Encrypt("251") + "','','True','10','251','T' from Dual";
            //STL = STL + " Union All Select '" + EncryptorDecryptor.Encrypt("tso252") + "','" + EncryptorDecryptor.Encrypt("252") + "','','True','10','252','T' from Dual";
            //STL = STL + " Union All Select '" + EncryptorDecryptor.Encrypt("tso253") + "','" + EncryptorDecryptor.Encrypt("253") + "','','True','10','253','T' from Dual";
            //STL = STL + " Union All Select '" + EncryptorDecryptor.Encrypt("tso259") + "','" + EncryptorDecryptor.Encrypt("259") + "','','True','10','259','T' from Dual";
            //STL = STL + " Union All Select '" + EncryptorDecryptor.Encrypt("tso357") + "','" + EncryptorDecryptor.Encrypt("357") + "','','True','10','357','T' from Dual";

            //STL = STL + " Union All Select '" + EncryptorDecryptor.Encrypt("asm06") + "','" + EncryptorDecryptor.Encrypt("06") + "','','True','10','06','A' from Dual";
            //STL = STL + " Union All Select '" + EncryptorDecryptor.Encrypt("asm08") + "','" + EncryptorDecryptor.Encrypt("08") + "','','True','10','08','A' from Dual";
            //STL = STL + " Union All Select '" + EncryptorDecryptor.Encrypt("asm18") + "','" + EncryptorDecryptor.Encrypt("18") + "','','True','10','18','A' from Dual";

            //STL = STL + " Union All Select '" + EncryptorDecryptor.Encrypt("rsm06") + "','" + EncryptorDecryptor.Encrypt("06") + "','','True','10','06','R' from Dual";
            //STL = STL + " Union All Select '" + EncryptorDecryptor.Encrypt("rsm14") + "','" + EncryptorDecryptor.Encrypt("14") + "','','True','10','14','R' from Dual";

            //string STL = " Insert Into SA_USER(USER_ID,PASSWORD,OLD_PASSWORD,IS_ACTIVE,ROLE_ID,MENU_TERMINAL_CODE,TYPE_CODE) ";
            //STL = STL + " Select '" + EncryptorDecryptor.Encrypt("tso257") + "','" + EncryptorDecryptor.Encrypt("257") + "','','True','10','257','T' from Dual";
            //STL = STL + " Union All Select '" + EncryptorDecryptor.Encrypt("tsonew252") + "','" + EncryptorDecryptor.Encrypt("252") + "','','True','10','252','T' from Dual";

            // string query = "Insert Into SA_USER(USER_ID,PASSWORD,OLD_PASSWORD,IS_ACTIVE,ROLE_ID,MENU_TERMINAL_CODE,TYPE_CODE) values('" + EncryptorDecryptor.Encrypt(master.UserID) + "','" + EncryptorDecryptor.Encrypt(master.Password) + "','','True','5','0','UA')";
            //if (dbHelper.CmdExecute(query) > 0)
            //{
            //}


            if ((master.UserID != null) && (master.Password != null))
            {
                string user = EncryptorDecryptor.Encrypt(master.UserID);
                string pass = EncryptorDecryptor.Encrypt(master.Password);
                var obj = loginRegistrationDAO.CheckAuthirizedUser().Where(m => m.UserID.Equals(EncryptorDecryptor.Encrypt(master.UserID)) && m.Password.Equals(EncryptorDecryptor.Encrypt(master.Password))).FirstOrDefault();
           


                if (obj != null)
                {
                    Session["UserID"] = EncryptorDecryptor.Decrypt(obj.UserID);
                    Session["Password"] = master.Password;
                    Session["CustomerCode"] = obj.CustomerCode;
                    Session["DistributorCode"] = obj.CustomerCode;
                    Session["DistributorName"] = obj.CustomerName;
                    Session["TypeCode"] = obj.TypeCode;
                    Session["TypeName"] = obj.TypeName;
                    Session["RoleID"] = obj.RoleID;
                    Session["RoleName"] = obj.RoleName;

                    //Add
                    Session["enUserID"] = obj.UserID;
                    Session["deUserID"] = EncryptorDecryptor.Decrypt(obj.UserID);
                    Session["EmpID"] = obj.CustomerCode;
                    Session["EmpName"] = obj.CustomerName;
                    Session["Designation"] = obj.TypeName;
                    //Session["LocName"] = obj.LocName;
                    //Session["LocCode"] = obj.LocCode;
                    return Json(new { status = "success" });
                }
            }
            return Json(new { status = "failed" });

        }

        [HttpGet]
        [Route("/CheckUserURL/{UserID}/{Password}")]
        public ActionResult CheckUserURL(string UserID,string Password)
        {
            LoginRegistrationModel master =new LoginRegistrationModel();
            master.UserID = UserID;
            master.Password = Password;
            if ((master.UserID != null) && (master.Password != null))
            {
                var isNotNull = loginRegistrationDAO.CheckAuthirizedUser().Where(m => m.UserID.Equals(EncryptorDecryptor.Encrypt(master.UserID)) && m.Password.Equals(EncryptorDecryptor.Encrypt(master.Password))).FirstOrDefault();


                if (isNotNull != null)
                {
                    Session["UserID"] = EncryptorDecryptor.Decrypt(isNotNull.UserID);
                    Session["Password"] = master.Password;
                    Session["CustomerCode"] = isNotNull.CustomerCode;
                    Session["DistributorCode"] = isNotNull.CustomerCode;
                    Session["DistributorName"] = isNotNull.CustomerName;
                    Session["TypeCode"] = isNotNull.TypeCode;
                    Session["TypeName"] = isNotNull.TypeName;
                    Session["RoleID"] = isNotNull.RoleID;
                    Session["RoleName"] = isNotNull.RoleName;

                    return RedirectToAction("frmHome", "Home");

                   // return Json(new { status = "success" }, JsonRequestBehavior.AllowGet);
                }
            }
            return Json(new { status = "failed" }, JsonRequestBehavior.AllowGet);

        }
        [HttpPost]
        public ActionResult ForgotPassword(string customerCode, string userId)
        {
            var password = loginRegistrationDAO.ForgotPassword(customerCode, userId);
            return Json(password, JsonRequestBehavior.AllowGet);
        }
	}
}