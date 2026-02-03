using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SPAs.Models;
using SPAs.DAL.DAO;

namespace SPAs.Controllers
{
    public class RetailerInfoController : Controller
    {
        RetailerInfoDAO retailerInfo = new RetailerInfoDAO();
        IDGenerated idGenerated = new IDGenerated();
        // GET: /RetailerInfo/
        public ActionResult frmRetailerInfo()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.RetailerCategory = "Category";
                return View();
            }
            return RedirectToAction("Index", "LoginRegistration");     
           
        }



        [HttpPost]
        public ActionResult GetCategory(string TypeCode)
        {
            var Data = retailerInfo.GetCategory(TypeCode);
            return Json(Data, JsonRequestBehavior.AllowGet);

        }



        [HttpGet]
        public ActionResult GetRetailerInfo()
        {
            List<RetailerInfoModel> allRetailer = retailerInfo.GetAllRetailerInfo();
            var data = Json(allRetailer, JsonRequestBehavior.AllowGet);
            data.MaxJsonLength = int.MaxValue;
            return data;
         
        }



        [HttpPost]
        public ActionResult GetRetailerDetail(string RetailerCode)
        {
            var data = retailerInfo.GetRetailerDetail(RetailerCode);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
       

        //
        // POST: /RetailerInfo/Create
        [HttpPost]
        public ActionResult Create(RetailerInfoModel model, bool isInsert)
        {
            try
            {
                if(isInsert)
                {
                    model.RETAILER_CODE = (idGenerated.getMAXID("RETAILER_CODE", "RETAILER_INFO","000000")).Trim();
                    if(retailerInfo.Save(model))
                    {
                        return Json(new { maxRetailerCode = model.RETAILER_CODE, status = "Savesuccess" });
                    }
                }
                else
                {
                    if(retailerInfo.Update(model))
                    {
                        return Json(new { status = "Updatesuccess" });
                    }
                }
            }
            catch(Exception ex)
            {
                if (ex.Message.Substring(0, 9) == "ORA-01400")
                    return Json("ORA-01400");

                if (ex.Message.Substring(0, 9) == "ORA-00001")
                    return Json("ORA-00001");
            }
       
            return View("frmRetailerInfo");
        }
        //
        // POST: /RetailerInfo/Delete/5
        [HttpPost]
        public ActionResult DeleteRetailer(string code)
        {
            try
            {
               if(retailerInfo.Delete(code)==0)
               {
                   return Json(new { status = "Deletesuccess" });
               }
            }
            catch(Exception ex)
            {
                if (ex.Message.Substring(0, 9) == "ORA-02292")
                    return Json("ORA-02292");   
            }
            return View();
        }

    }
}
