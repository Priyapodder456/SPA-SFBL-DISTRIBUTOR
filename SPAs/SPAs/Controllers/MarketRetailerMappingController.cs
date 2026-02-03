using SPAs.DAL.DAO;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SPAs.Controllers
{
    public class MarketRetailerMappingController : Controller
    {
        MarketRetailerMappingModel model = new MarketRetailerMappingModel();
        MarketRetailerMappingDAO marketRetailerMappingDAO = new MarketRetailerMappingDAO();
        //RetailerInfoDAO retailerInfoDAO = new RetailerInfoDAO();
        //
        // GET: /MarketRetailerMapping/
        public ActionResult frmMarketRetailerMapping()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.formTitle = "Market Retailer Mapping";
                return View(model);
            }
            return RedirectToAction("Index", "LoginRegistration"); 
          
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListMarketData(string Code, string Mode)
        {
            var allData = marketRetailerMappingDAO.GetMarketDataList(Code, Mode);
            return Json(allData, JsonRequestBehavior.AllowGet);
        }

         [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListMarketAllData(string Code, string Mode)
        {
             var allData = marketRetailerMappingDAO.GetMarketAllDataList(Code, Mode);
            return Json(allData, JsonRequestBehavior.AllowGet);
        }


        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListRouteData(string Code, string Mode)
        {
            var allData = marketRetailerMappingDAO.GetRouteDataList(Code, Mode);
            return Json(allData, JsonRequestBehavior.AllowGet);
        }


        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListRetailerData(string Code, string Mode)
        {
            var allData = marketRetailerMappingDAO.GetRetailerDataList(Code, Mode);
            return Json(allData, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public ActionResult Save(MarketRetailerMappingModel model)
           {

             try
             {
                 if (marketRetailerMappingDAO.IsExist(model.MarketCode))
                 {

                     if (marketRetailerMappingDAO.Update(model) == 0)
                     {
                         return Json(new { status = "Updatesuccess" });
                     }
                     
                 }
                 else
                 {
                     if (marketRetailerMappingDAO.Save(model) == 0)
                     {
                         return Json(new { status = "Savesuccess" });
                     }
                 }

                 //else
                 //    return View("frmMarketRetailerMapping");
             }

             catch (Exception ex)
             {
                 if (ex.Message.Substring(0, 9) == "ORA-01400")
                     return Json("ORA-01400");

                 if (ex.Message.Substring(0, 9) == "ORA-00001")
                     return Json("ORA-00001");
             }

             return View(model);
             //return View("frmMarketRetailerMapping");
            }

        }
      
  }
