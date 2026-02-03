using SPAs.DAL.DAO;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SPAs.Controllers
{
    public class ZoneAreaMappingController : Controller
    {
        ZoneAreaMappingModel model = new ZoneAreaMappingModel();
        ZoneAreaMappingDAO zoneAreaMappingDAO = new ZoneAreaMappingDAO();       
         //
         // GET: /ZoneAreaMapping/
        public ActionResult frmZoneAreaMapping()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.formTitle = "Zone Area Mapping";
                return View();
            }
            return RedirectToAction("Index", "Login");           
        }


        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListZoneData(string ZoneCode)
        {
            List<ZoneAreaMappingModel> list = zoneAreaMappingDAO.GetZoneDataList(ZoneCode);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ListAreaData( string AreaCode)
        {
            List<ZoneAreaMappingDTL> list = zoneAreaMappingDAO.GetAreaDataList(AreaCode);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ListData(string ZoneCode)
        {
            List<ZoneAreaMappingModel> list = zoneAreaMappingDAO.GetDataList(ZoneCode);
            return Json(list, JsonRequestBehavior.AllowGet);
        }
       
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListDataAll(string ZoneCode)
        {

            List<ZoneAreaMappingModel> list = zoneAreaMappingDAO.GetDataList(ZoneCode);
            model = zoneAreaMappingDAO.GetDetaultObject(list);
            if (model != null)
            {
                model.dtLlist = zoneAreaMappingDAO.GetDetailsList(ZoneCode);
            }
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult DeletedGridData(string DetailCode)
        {
            try
            {

                if (zoneAreaMappingDAO.DetailsDeleteData(DetailCode))
                {
                    return Json(new { status = "Deletesuccess" });
                }
                else return View("frmZoneAreaMapping");
            }
            catch (Exception e)
            {
                return Json(new { status = "! Error : Error Code:" + e.Message.Substring(0, 9) });//Other Wise Error Found

            }

            return View("frmZoneAreaMapping");
        }
        public ActionResult OperationsMode(ZoneAreaMappingModel master)
        {
            try
            {
                if (zoneAreaMappingDAO.Save(master))
                {
                    return Json(new { maxID = zoneAreaMappingDAO.maxID, status = "Savesuccess" });

                }
                else
                    return View("frmZoneAreaMapping");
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
            return View("frmZoneAreaMapping");
        }


	}
}