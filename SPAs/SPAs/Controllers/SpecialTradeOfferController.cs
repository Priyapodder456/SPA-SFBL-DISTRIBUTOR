using SPAs.DAL.DAO;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SPAs.Controllers
{
    public class SpecialTradeOfferController : Controller
    {
        SpecialTradeOfferModel model = new SpecialTradeOfferModel();
        SpecialTradeOfferDAO specialTradeOfferDAO = new SpecialTradeOfferDAO();
        
        //
        // GET: /SpecialTradeOffer/
        public ActionResult frmSpecialTradeOffer()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.formTitle = "Special Trade Offer";
                return View();
            }
            return RedirectToAction("Index", "LoginRegistration");     
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListProductData(string productCode)
        {
            List<SpecialTradeProductModel> list = specialTradeOfferDAO.GetProductList(productCode);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ListData()
        {
            List<SpecialTradeOfferModel> list = specialTradeOfferDAO.GetDataList();
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListDataAll(string mstSLNO)
        {
            List<SpecialTradeOfferModel> list = specialTradeOfferDAO.GetMasterDataList(mstSLNO);
            model = specialTradeOfferDAO.GetDetaultObject(list);
            if (model != null)
            {
                model.dtLlist = specialTradeOfferDAO.GetDetailsList(mstSLNO);
                model.dtConditionLlist = specialTradeOfferDAO.GetConditionList(mstSLNO);
            }
            return Json(model, JsonRequestBehavior.AllowGet);
        }                  

        [HttpPost]
       public ActionResult OperationMode(SpecialTradeOfferModel model)
       {
            try
            {
                if (specialTradeOfferDAO.Save(model))
                {
                    return Json(new { maxID = specialTradeOfferDAO.maxID, status = "Savesuccess" });

                }
                else
                    return View("frmSpecialTradeOffer");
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
            return View("frmSpecialTradeOffer");
       }

        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult DeletedGridData(string productCode)
        {
            try
            {

                if (specialTradeOfferDAO.DetailsDeleteData(productCode))
                {
                    return Json(new { status = "Deletesuccess" });
                }
                else return View("frmSpecialTradeOffer");
            }
            catch (Exception e)
            {
                return Json(new { status = "! Error : Error Code:" + e.Message.Substring(0, 9) });//Other Wise Error Found

            }

            return View("frmSpecialTradeOffer");
        }



        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult DeletedGridDataCon(Int64 SLNo)
       {
            try
            {

                if (specialTradeOfferDAO.ConDeleteData(SLNo))
                {
                    return Json(new { status = "Deletesuccess" });
                }
                else return View("frmSpecialTradeOffer");
            }
            catch (Exception e)
            {
                return Json(new { status = "! Error : Error Code:" + e.Message.Substring(0, 9) });//Other Wise Error Found

            }

            return View("frmSpecialTradeOffer");
        }

	}
}