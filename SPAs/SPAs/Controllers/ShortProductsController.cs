using SPAs.DAL.DAO;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SPAs.Controllers
{
    public class ShortProductsController : Controller
    {
        ShortProductsModel model = new ShortProductsModel();
        ShortProductsDAO shortProductsDAO = new ShortProductsDAO();
        //
        // GET: /ShortProducts/
        public ActionResult frmShortProducts()
        {     
            if (Session["UserId"] != null)
            {
                ViewBag.formTiltle = "Short Products";
                return View(model);
            }
            return RedirectToAction("Index", "LoginRegistration");     
        }
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult CmbListDataForSR()
        {
            var allData = shortProductsDAO.GetCmbDataListForSR();
            return Json(allData, JsonRequestBehavior.AllowGet);
        }


        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListProductData(string ProductCode)
        {
            List<ShortProductsDetails> list = shortProductsDAO.GetProductDataList(ProductCode);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListData(string SysDate)
        {
            List<ShortProductsModel> list = shortProductsDAO.GetDataList(SysDate);
            return Json(list, JsonRequestBehavior.AllowGet);
        }


        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListDataAll(string SRCode)
        {
            List<ShortProductsModel> list = shortProductsDAO.GetDataListBySRCode(SRCode);
            model = shortProductsDAO.GetDetaultObject(list);
            if (model != null)
            {
                model.dtLlist = shortProductsDAO.GetDetailsList(SRCode);
            }
            return Json(model, JsonRequestBehavior.AllowGet);
        }


        public ActionResult OperationsMode(ShortProductsModel master)
         {
            try
            {
                if (shortProductsDAO.Save(master))
                {
                    return Json(new { maxID = shortProductsDAO.maxID, status = "Savesuccess" });
                }
                else
                    return View("frmShortProducts");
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
            return View("frmShortProducts");
        }

	}
}