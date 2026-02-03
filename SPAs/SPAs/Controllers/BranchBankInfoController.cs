using SPAs.DAL.DAO;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SPAs.Controllers
{
    public class BranchBankInfoController : Controller
    {
        BranchBankInfoModel branchBankInfo = new BranchBankInfoModel();
        BranchBankInfoDAO branchBankDAO = new BranchBankInfoDAO();
        //
        // GET: /BranchBankInfo/
        public ActionResult frmBranchBankInfo()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.formTitle = "Bank Branch Info";
                return View();
            }
            return RedirectToAction("Index", "LoginRegistration");     
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListData(string BankCode)
        {
            var allData = branchBankDAO.GetDataList(BankCode);
            return Json(allData, JsonRequestBehavior.AllowGet);
        }


        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListAllData(string BranchCode) 
        {
            var allData = branchBankDAO.GetAllDataList(BranchCode);
            return Json(allData, JsonRequestBehavior.AllowGet);
        }

         [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListLoadData() 
         {
             var allData = branchBankDAO.GetLoadData();
             return Json(allData, JsonRequestBehavior.AllowGet);
         }

        [HttpPost]
        public ActionResult Save(BranchBankInfoModel model) 
        {
            try
            {
                if (branchBankDAO.Save(model) == 0)
                {
                    return Json(new { maxID = branchBankDAO.maxID, status = "Savesuccess" });
                }
                else
                    return View("frmBranchBankInfo");
            }

            catch (Exception ex)
            {
                if (ex.Message.Substring(0, 9) == "ORA-01400")
                    return Json("ORA-01400");

                if (ex.Message.Substring(0, 9) == "ORA-00001")
                    return Json("ORA-00001");
            }
            return View("frmBranchBankInfo");
        }

        [HttpPost]
        public ActionResult Delete(string BranchCode) 
        {
            if(branchBankDAO.DeleteRow(BranchCode) == 0)
            {
                return Json(new { status = "Deletesuccess" });
            }

            return View();
        }
	}
}