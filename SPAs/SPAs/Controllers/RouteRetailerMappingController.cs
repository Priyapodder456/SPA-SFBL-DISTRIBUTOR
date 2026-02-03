using SPAs.DAL.DAO;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace SPAs.Controllers
{
    public class RouteRetailerMappingController : Controller
    {
        RouteRetailerMappingModel model = new RouteRetailerMappingModel();
        RouteRetailerMappingDAO routeRetailerMappingDAO = new RouteRetailerMappingDAO();
        //
        // GET: /RouteRetailerMapping/
        public ActionResult frmRouteRetailerMapping()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.formTitle = "Route Retailer Mapping";
                return View();
            }
            return RedirectToAction("Index", "LoginRegistration");         
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListRouteData( string RouteCode)
        {
            List<RouteRetailerMappingModel> list = routeRetailerMappingDAO.GetRouteDataList(RouteCode);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListRetailerData()
        {
            List<RouteRetailerMappingDTL> list = routeRetailerMappingDAO.GetRetailerDataList();
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ListData(string RouteCode)
        {
            List<RouteRetailerMappingModel> list = routeRetailerMappingDAO.GetDataList(RouteCode);
            return Json(list, JsonRequestBehavior.AllowGet);
        }


        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListDataAll(string RouteCode)
        {
            List<RouteRetailerMappingModel> list = routeRetailerMappingDAO.GetDataList(RouteCode);
            model = routeRetailerMappingDAO.GetDetaultObject(list);
            if (model != null)
            {
                model.dtLlist = routeRetailerMappingDAO.GetDetailsList(RouteCode);
            }
            return Json(model, JsonRequestBehavior.AllowGet);
        }


        //[AcceptVerbs(HttpVerbs.Get)]
        //public ActionResult MasterListDataAll(string msterOnly)
        //{
        //    string CodeDate = "";
        //    List<RouteRetailerMappingModel> list = routeRetailerMappingDAO.GetAllDataList(CodeDate);
        //    return Json(list, JsonRequestBehavior.AllowGet);
        //}
        //[AcceptVerbs(HttpVerbs.Get)]
        //public ActionResult ListDataAll(string CodeDate)
        //{

        //    List<RouteRetailerMappingModel> list = routeRetailerMappingDAO.GetAllDataList(CodeDate);
        //    model = routeRetailerMappingDAO.GetDetaultObject(list);
        //    if (model != null)
        //    {
        //        model.dtLlist = routeRetailerMappingDAO.GetDetailsList(CodeDate);
        //    }
        //    return Json(model, JsonRequestBehavior.AllowGet);
        //}

        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult DeletedGridData(string DetailCode)
        {
            try
            {

                if (routeRetailerMappingDAO.DetailsDeleteData(DetailCode))
                {
                    return Json(new { status = "Deletesuccess" });
                }
                else return View("frmRouteRetailerMapping");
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

            return View("frmRouteRetailerMapping");
        }
        public ActionResult OperationsMode(RouteRetailerMappingModel master)
        {
            try
            {
                if (routeRetailerMappingDAO.Save(master))
                {
                    return Json(new { maxID = routeRetailerMappingDAO.maxID, status = "Savesuccess" });

                }
                else
                    return View("frmRouteRetailerMapping");
            }
            catch (Exception e)
            {
                return Json(new { status = "! Error : Error Code:" + e.Message.Substring(0, 9) });//Other Wise Error Found

            }
            return View("frmRouteRetailerMapping");
        }
	}
}