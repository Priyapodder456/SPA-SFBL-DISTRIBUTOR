using SPAs.DAL.DAO;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SPAs.Controllers
{
    public class AreaBeltMappingController : Controller
    {
        AreaBeltMappingModel model = new AreaBeltMappingModel();     
        AreaBeltMappingDAO areaBeltMappingDAO = new AreaBeltMappingDAO();
        //
        // GET: /AreaBeltMapping/
        public ActionResult frmAreaBeltMapping()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.formTiltle = "Area Belt Mapping";
                return View();
            }
            return RedirectToAction("Index", "LoginRegistration");     
        }
        [HttpGet]
        public ActionResult ListAreaData(string AreaCode)
        {
            List<AreaBeltMappingModel> list = areaBeltMappingDAO.GetAreaDataList(AreaCode);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

          [HttpGet]
        public ActionResult ListBeltData(string BeltCode)
        {
            List<AreaBeltMappingDTL> list = areaBeltMappingDAO.GetBeltDataList(BeltCode);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult ListData(string AreaCode)
        {
            List<AreaBeltMappingModel> list = areaBeltMappingDAO.GetDataList(AreaCode);
            return Json(list, JsonRequestBehavior.AllowGet);
        }


          [HttpGet]
        public ActionResult ListDataAll(string AreaCode)
        {
            List<AreaBeltMappingModel> list = areaBeltMappingDAO.GetDataList(AreaCode);
            model = areaBeltMappingDAO.GetDetaultObject(list);
            if (model != null)
            {
                model.dtLlist = areaBeltMappingDAO.GetDetailsList(AreaCode);   
            }
            return Json(model, JsonRequestBehavior.AllowGet);
        }

           [HttpGet]
        public ActionResult DeletedGridData(string DetailCode)
        {
            try
            {
                if (areaBeltMappingDAO.DetailsDeleteData(DetailCode))
                {
                    return Json(new { status = "Savesuccess" });
                }
                else return View("frmAreaBeltMapping");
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

            return View("frmAreaBeltMapping");
        }
        public ActionResult OperationsMode(AreaBeltMappingModel master)
        {
            try
            {
                if (areaBeltMappingDAO.Save(master))
                {
                    return Json(new { maxID = areaBeltMappingDAO.maxID, status = "Savesuccess" });
                  
                }
                else
                    return View("frmAreaBeltMapping");
            }
            catch (Exception e)
            {
                return Json(new { status = "! Error : Error Code:" + e.Message.Substring(0, 9) });//Other Wise Error Found

            }
            return View("frmAreaBeltMapping");
        }
	}
}