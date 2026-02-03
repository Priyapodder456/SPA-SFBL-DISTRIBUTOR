using SPAs.DAL.DAO;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SPAs.Controllers
{
    public class ManualReplacementReceiveInfoController : Controller
    {
        ManualReplacementReceiveInfoModel model = new ManualReplacementReceiveInfoModel();
        ManualReplacementReceiveInfoDAO replacementReceiveDAO = new ManualReplacementReceiveInfoDAO();
        IDGenerated IDGenerated = new IDGenerated();

        //
        // GET: /ManualReplacementReceiveInfo/
        public ActionResult frmManualReplacementReceiveInfo()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.formTiltle = "Replacement Receive Info";
                return View(model);
            }
            return RedirectToAction("Index", "LoginRegistration");
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult CustomerListData()
        {
            var allData = replacementReceiveDAO.GetCustomerDataList();
            return Json(allData, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult MarketListData(string DistributorCode)
        {
            var allData = replacementReceiveDAO.GetMarketDataList(DistributorCode);
            return Json(allData, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetAllProductReplacementList()
        {
            var model = replacementReceiveDAO.GetAllProductReplacementList();
            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public ActionResult OperationsMode(ManualReplacementReceiveInfoModel master)
        {
            try
            {
                if (master.SLNO == null)
                {
                    if (replacementReceiveDAO.Save(master))
                    {
                        return Json(new { maxID = replacementReceiveDAO.maxID, ReplaceNo = replacementReceiveDAO.ReplaceNo, status = "Savesuccess" });
                    }
                }
                else
                {
                    if (replacementReceiveDAO.Edit(master))
                    {
                        return Json(new { status = "Update Successfully" });
                    }
                }
                return View("frmManualReplacementReceiveInfo");
            }
            catch (Exception e)
            {
                return Json(new { status = "! Error : Error Code:" + e.Message.Substring(0, 9) });//Other Wise Error Found

            }

        }
        public ActionResult ReplacementList(string CustomerCode)
        {
            List<ManualReplacementReceiveInfoModel> list = replacementReceiveDAO.GetReplacementList(CustomerCode);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult ReplacementRecvListDetails(string ReplaceNo)
        {
            List<ManualReplacementReceiveInfoModel> list = replacementReceiveDAO.GetReplacementReceiveMasterList(ReplaceNo);
            model = replacementReceiveDAO.GetReplacementReceiveObject(list);

            model.dtDetailsList = replacementReceiveDAO.GetReplacementReceiveListDetails(ReplaceNo);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult Delete(string ProductCode, string DtlSLNO)
        {
            if (replacementReceiveDAO.DeleteReplacementById(ProductCode, DtlSLNO))
            {
                return Json(new { status = "Deletesuccess" });
            }
            return View();
        }
    }
}