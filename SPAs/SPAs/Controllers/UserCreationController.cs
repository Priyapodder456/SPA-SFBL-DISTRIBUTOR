using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SPAs.Models;
using SPAs.DAL.DAO;
using SPAs.DAL.Gateway;

namespace SPAs.Controllers
{
    public class UserCreationController : Controller
    {
        UserCreationDAO dalUser = new UserCreationDAO();
        UserCreationVM userVM = new UserCreationVM();
        DBConnection dbCon = new DBConnection();

        [HttpGet]
        public ActionResult frmUserCreation()
        {
            ViewBag.Title = "User Creation Information";
         
            if (Session["UserId"] != null)
            {
                return View();
            }
            return RedirectToAction("Index", "LoginRegistration");     
        }

       

        [HttpPost]
        public ActionResult Save(UserCreationVM model)
        {
            try
            {

                if (dalUser.SaveUpdateData(model) >= 0)
                {
                    return Json(new { code = dalUser.Code(), status = "Savesuccess" });
                }          
              
            }
            catch(Exception ex)
            {
                if (ex.Message.Substring(0, 9) == "ORA-01400")
                    return Json("ORA-01400");

                if (ex.Message.Substring(0, 9) == "ORA-00001")
                    return Json("ORA-00001");

            }
            return View();
        }

      

        [HttpPost]
        public ActionResult DeleteUserById(string UserId)
        {
            try
            {
                if (UserId != null)
                {
                    if (dalUser.DeleteUser(UserId) > 0)
                    {
                        return Json(new { code = dalUser.Code(), status = "Deletesuccess" });
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return View();
        }

          [HttpGet]
          public ActionResult GetType()
          {         
             var data = dalUser.GetTypeList();
             return Json(data, JsonRequestBehavior.AllowGet);       

          }

        [HttpPost]
        public ActionResult GetCustomer(string TypeCode)
        {
            var Data = dalUser.GetCustomer(TypeCode);
            return Json(Data, JsonRequestBehavior.AllowGet);          
         
        }

        [HttpGet]
        public ActionResult GetUserData()
        {
            var allData = dalUser.GetUserData();
            return Json(allData, JsonRequestBehavior.AllowGet);      
        }

    
       
	}
}