using SPAs.DAL.DAO;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SPAs.Controllers
{
    public class DistributorMarketMappingController : Controller
    {
        DistributorMarketMappingModel model = new DistributorMarketMappingModel();
        DistributorMarketMappingDAO distributorMarketMappingDAO = new DistributorMarketMappingDAO();
        //
        // GET: /DistributorMarketMapping/
        public ActionResult frmDistributorMarketMapping()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.formTitle = "Distributor Market Mapping";
                return View();
            }
            return RedirectToAction("Index", "LoginRegistration");     
          
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListDistributorData(string DistributorCode1)
        {
            List<DistributorMarketMappingModel> list = distributorMarketMappingDAO.GetDistributorDataList(DistributorCode1);
            return Json(list, JsonRequestBehavior.AllowGet);
        }


        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListMarketData(string MarketCode)
        {
            List<DistributorMarketMappingDTL> list = distributorMarketMappingDAO.GetMarketDataList(MarketCode);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListData(string DistributorCode1)
        {
            List<DistributorMarketMappingModel> list = distributorMarketMappingDAO.GetDataList(DistributorCode1);
            return Json(list, JsonRequestBehavior.AllowGet);
        }


        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListDataAll(string DistributorCode1)
        {

            List<DistributorMarketMappingModel> list = distributorMarketMappingDAO.GetDataList(DistributorCode1);
            model = distributorMarketMappingDAO.GetDetaultObject(list);
            if (model != null)
            {
                model.dtLlist = distributorMarketMappingDAO.GetDetailsList(DistributorCode1);
            }
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult DeletedGridData(string DetailCode)
        {
            try
            {

                if (distributorMarketMappingDAO.DetailsDeleteData(DetailCode))
                {
                    return Json(new { status = "Deletesuccess" });
                }
                else return View("frmDistributorMarketMapping");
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

            return View("frmDistributorMarketMapping");
        }
        public ActionResult OperationsMode(DistributorMarketMappingModel master)
        {
            try
            {
                if (distributorMarketMappingDAO.Save(master))
                {
                    return Json(new { maxID = distributorMarketMappingDAO.maxID, status = "Savesuccess" });

                }
                else
                    return View("frmDistributorMarketMapping");
            }
            catch (Exception e)
            {
                return Json(new { status = "! Error : Error Code:" + e.Message.Substring(0, 9) });//Other Wise Error Found

            }
            return View("frmDistributorMarketMapping");
        }
	}
}