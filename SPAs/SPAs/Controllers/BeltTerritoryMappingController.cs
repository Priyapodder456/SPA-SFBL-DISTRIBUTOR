using SPAs.DAL.DAO;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SPAs.Controllers
{
    public class BeltTerritoryMappingController : Controller
    {


        BeltTerritoryMappingModel model = new BeltTerritoryMappingModel();
        BeltTerritoryMappingDAO beltTerritoryMappingDAO = new BeltTerritoryMappingDAO();


        //
        // GET: /BeltTerritoryMapping/
        public ActionResult frmBeltTerritoryMapping()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.formTitle = "Belt Territory Mapping";
                return View();
            }
            return RedirectToAction("Index", "LoginRegistration");     
          
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListBeltData(string BeltCode)
        {
            List<BeltTerritoryMappingModel> list = beltTerritoryMappingDAO.GetBeltDataList(BeltCode);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListTerritoryData(string TerritoryCode)
        {
            List<BeltTerritoryMappingDTL> list = beltTerritoryMappingDAO.GetTerritoryDataList(TerritoryCode);
            return Json(list, JsonRequestBehavior.AllowGet);
        }


        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListData(string BeltCode)
        {
            List<BeltTerritoryMappingModel> list = beltTerritoryMappingDAO.GetDataList(BeltCode);
            return Json(list, JsonRequestBehavior.AllowGet);
        }


        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListDataAll(string BeltCode)
         {

             List<BeltTerritoryMappingModel> list = beltTerritoryMappingDAO.GetDataList(BeltCode);
            model = beltTerritoryMappingDAO.GetDetaultObject(list);
            if (model != null)
            {
                model.dtLlist = beltTerritoryMappingDAO.GetDetailsList(BeltCode);
            }
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult DeletedGridData(string DetailCode)
        {
            try
            {

                if (beltTerritoryMappingDAO.DetailsDeleteData(DetailCode))
                {
                    return Json(new { status = "Deletesuccess" });
                }
                else return View("frmBeltTerritoryMapping");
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

            return View("frmBeltTerritoryMapping");
        }
        public ActionResult OperationsMode(BeltTerritoryMappingModel master)
        {
            try
            {
                if (beltTerritoryMappingDAO.Save(master))
                {
                    return Json(new { maxID = beltTerritoryMappingDAO.maxID, status = "Savesuccess" });

                }
                else
                    return View("frmBeltTerritoryMapping");
            }
            catch (Exception e)
            {
                return Json(new { status = "! Error : Error Code:" + e.Message.Substring(0, 9) });//Other Wise Error Found

            }
            return View("frmBeltTerritoryMapping");
        }


	}
}