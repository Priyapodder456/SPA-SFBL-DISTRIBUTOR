using SPAs.DAL.DAO;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SPAs.Controllers
{
    public class BankInfoController : Controller
    {
        BankInfoModel bankInfoModel = new BankInfoModel();
        BankInfoDAO bankInfoDAO = new BankInfoDAO();
        //
        // GET: /BankInfo/
        public ActionResult frmBankInfo()
        {
            //if (Session["UserId"] != null)
            //{
            //    ViewBag.Title = "Bank Information";
                return View();
            //}
            //return RedirectToAction("Index", "LoginRegistration");          
        }


        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListData(string bankCode) 
        {
            var allData = bankInfoDAO.GetDataList(bankCode);
            return Json(allData, JsonRequestBehavior.AllowGet);

        }
        
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult Save(BankInfoModel bankInfoModel) 
        {
            try
            {
                if (bankInfoDAO.Save(bankInfoModel) == 0)
                {
                    return Json(new { maxID = bankInfoDAO.maxID, status = "Savesuccess" });
                }
                else
                    return View("frmBankInfo");
            }

            catch (Exception ex)
            {
                if (ex.Message.Substring(0, 9) == "ORA-01400")
                    return Json("ORA-01400");

                if (ex.Message.Substring(0, 9) == "ORA-00001")
                    return Json("ORA-00001");
            }

            return View("frmBankInfo");
        }

         [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult Delete(string BankCode) 
         {
             if (bankInfoDAO.DeleteRow(BankCode) == 0)
             {
                 return Json(new { status = "Deletesuccess" });
             }

             return View();
         }
	}
}