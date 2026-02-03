using SPAs.DAL.DAO;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SPAs.Controllers
{
    public class TerritoryMarketMappingController : Controller
    {
        TerritoryMarketMappingModel model = new TerritoryMarketMappingModel();
        TerritoryMarketMappingDAO territoryMarketMappingDAO = new TerritoryMarketMappingDAO();
        //
        // GET: /TerritoryMarketMapping/
        public ActionResult frmTerritoryMarketMapping()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.formTitle = "Territory Market Mapping";
                return View();
            }
            return RedirectToAction("Index", "LoginRegistration");     
           
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListTerritoryData(string TerritoryCode)
        {
            List<TerritoryMarketMappingModel> list = territoryMarketMappingDAO.GetTerritoryDataList(TerritoryCode);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListMarketData(string MarketCode)
        {
            List<TerritoryMarketMappingDTL> list = territoryMarketMappingDAO.GetMarketDataList(MarketCode);
            return Json(list, JsonRequestBehavior.AllowGet);
        }


        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListData(string TerritoryCode)
        {
            List<TerritoryMarketMappingModel> list = territoryMarketMappingDAO.GetDataList(TerritoryCode);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

       
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListDataAll(string TerritoryCode)
        {

            List<TerritoryMarketMappingModel> list = territoryMarketMappingDAO.GetDataList(TerritoryCode);
            model = territoryMarketMappingDAO.GetDetaultObject(list);
            if (model != null)
            {
                model.dtLlist = territoryMarketMappingDAO.GetDetailsList(TerritoryCode);
            }
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult DeletedGridData(string DetailCode)
        {
            try
            {

                if (territoryMarketMappingDAO.DetailsDeleteData(DetailCode))
                {
                    return Json(new { status = "Deletesuccess" });
                }
                else return View("frmTerritoryMarketMapping");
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

            return View("frmTerritoryMarketMapping");
        }
        public ActionResult OperationsMode(TerritoryMarketMappingModel master)
        {
            try
            {
                if (territoryMarketMappingDAO.Save(master))
                {
                    return Json(new { maxID = territoryMarketMappingDAO.maxID, status = "Savesuccess" });

                }
                else
                    return View("frmTerritoryMarketMapping");
            }
            catch (Exception e)
            {
                return Json(new { status = "! Error : Error Code:" + e.Message.Substring(0, 9) });//Other Wise Error Found

            }
            return View("frmTerritoryMarketMapping");
        }


	}
}