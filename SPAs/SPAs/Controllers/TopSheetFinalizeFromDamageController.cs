using SPAs.DAL.DAO;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SPAs.Controllers
{
    public class TopSheetFinalizeFromDamageController : Controller
    {
        TopSheetFinalizeDAO primaryDAO = new TopSheetFinalizeDAO();
        public ActionResult frmTopSheetFinalizeFromDamage()
        {           
            return View();
        }

       
        [HttpPost]
        public ActionResult GetDefaultDataForTopSheetFinalizeFromDamage2(string DistributorCode, string CauseTypeCode, string ChallanDate)
        {
            Session["vDistributorCode"] = DistributorCode;
            Session["vCauseTypeCode"] = CauseTypeCode;
            Session["vChallanDate"] = ChallanDate;
            List<TopSheetFinalizeModel> list = primaryDAO.GetDefaultDataForTopSheetFinalizeFromDamage(DistributorCode, CauseTypeCode, ChallanDate);
            return Json(list, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult GetViewList()
        {
            List<TopSheetFinalizeModel> list = primaryDAO.GetViewListFromDamage();
            return Json(list, JsonRequestBehavior.AllowGet);
        }
        public ActionResult OperationsMode(TopSheetFinalizeModel master)
        {
            try
            {
                if (primaryDAO.SaveFromDamage(master))
                {
                    return Json(new { maxID = primaryDAO.maxID, SLNO = primaryDAO.maxID, status = "Savesuccess" });
                }
                else
                    return View("frmTopSheetFinalizeFromDamage");
            }
            catch (Exception e)
            {
                if (e.Message.Substring(0, 9) == "ORA-00001")
                    return Json(new { status = "Error:ORA-00001,Data already exists!" });//Unique Identifier.
                else if (e.Message.Substring(0, 9) == "ORA-02292")
                    return Json(new { status = "Error:ORA-02292,Data already exists!" });//Child Record Found.
                else if (e.Message.Substring(0, 9) == "ORA-12899")
                    return Json(new { status = "Error:ORA-12899,Data Value Too Large!" });//Value Too Large.
                else
                    return Json(new { status = "! Error : Error Code:" + e.Message.Substring(0, 9) });//Other Wise Error Found

            }

        }
	}
}