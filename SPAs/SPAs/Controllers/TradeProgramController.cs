using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SPAs.Models;
using SPAs.DAL.DAO;

namespace SPAs.Controllers
{
    public class TradeProgramController : Controller
    {
        ProductInfoDAO products = new ProductInfoDAO();
        TradeProgramDAO tradePrograms = new TradeProgramDAO();
        public ActionResult frmTradeProgram()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.formTitle = "Trade Program Information";
                return View();
            }
            return RedirectToAction("Index", "LoginRegistration");     
          
        }

        //
        // POST: /TradeProgram/Create
        [HttpPost]
        public ActionResult Create(TradeProgramModel model, bool isInsert)
        {
            try
            {
                if(isInsert)
                {
                    if(tradePrograms.Save(model)==0)
                    {
                        return Json(new { status = "Savesuccess" });
                    }
                }
                else
                {
                    if(tradePrograms.Update(model)==0)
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
            return View(model);
        }

        //
        // POST: /TradeProgram/Delete/5
        [HttpPost]
        public ActionResult Delete(Int64 slNo, string productCode)
        {
            try
            {
                if(tradePrograms.Delete(slNo,productCode)==0)
                {
                    return Json(new { status = "Deletesuccess" });
                }
            }
            catch
            {
                return View();
            }
            return View();
        }
        //Function For Display Slab Product Information
        [HttpPost]
        public ActionResult GetSlabProduct(string slabDate)
        {
            List<TradeProgramModel> dataBySlabDate = tradePrograms.GetSlabDateWiseData(slabDate);
            return Json(dataBySlabDate, JsonRequestBehavior.AllowGet);
        }

        //Function For Load Product Information
        [HttpPost]
        public ActionResult GetProductInfo(string productName)
        {
            List<ProductInfoModel> productByName = products.GetProductByName(productName);
            return Json(productByName, JsonRequestBehavior.AllowGet);
        }
    }
}
