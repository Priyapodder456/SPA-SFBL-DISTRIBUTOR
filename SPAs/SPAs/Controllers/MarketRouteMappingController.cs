using SPAs.DAL.DAO;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SPAs.Controllers
{
    public class MarketRouteMappingController : Controller
    {
        MarketRouteMappingModel model = new MarketRouteMappingModel();
        MarketRouteMappingDAO marketRouteMappingDAO = new MarketRouteMappingDAO();
        //
        // GET: /MarketRouteMapping/
        public ActionResult frmMarketRouteMapping()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.formTitle = "Market Route Mapping";
                return View();
            }
            return RedirectToAction("Index", "LoginRegistration");     
           
        }


        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListMarketData(string MarketCode)
        {
            List<MarketRouteMappingModel> list = marketRouteMappingDAO.GetMarketDataList(MarketCode);
            return Json(list, JsonRequestBehavior.AllowGet);
        }


        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListRouteData(string RouteCode)
        {
            List<MarketRouteMappingDTL> list = marketRouteMappingDAO.GetRouteDataList(RouteCode);
            return Json(list, JsonRequestBehavior.AllowGet);
        }


        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListData(string MarketCode)
        {
            List<MarketRouteMappingModel> list = marketRouteMappingDAO.GetDataList(MarketCode);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

       
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListDataAll(string MarketCode)
        {

            List<MarketRouteMappingModel> list = marketRouteMappingDAO.GetDataList(MarketCode);
            model = marketRouteMappingDAO.GetDetaultObject(list);
            if (model != null)
            {
                model.dtLlist = marketRouteMappingDAO.GetDetailsList(MarketCode);
            }
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult DeletedGridData(string DetailCode)
        {
            try
            {

                if (marketRouteMappingDAO.DetailsDeleteData(DetailCode))
                {
                    return Json(new { status = "Deletesuccess" });
                }
                else return View("frmMarketRouteMapping");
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

            return View("frmMarketRouteMapping");
        }
        public ActionResult OperationsMode(MarketRouteMappingModel master)
        {
            try
            {
                if (marketRouteMappingDAO.Save(master))
                {
                    return Json(new { maxID = marketRouteMappingDAO.maxID, status = "Savesuccess" });

                }
                else
                    return View("frmMarketRouteMapping");
            }
            catch (Exception e)
            {
                return Json(new { status = "! Error : Error Code:" + e.Message.Substring(0, 9) });//Other Wise Error Found

            }
            return View("frmMarketRouteMapping");
        }

	}
}