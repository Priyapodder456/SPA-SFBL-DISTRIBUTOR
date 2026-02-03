using SPAs.DAL.DAO;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SPAs.Controllers
{
    public class ProductTradeProgramController : Controller
    {
        ProductInfoDAO products = new ProductInfoDAO();
        ProductTradeProgramDAO tradeProgram = new ProductTradeProgramDAO();
        public ActionResult frmProductTradeProgram()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.Title = "Distributor Information";
                return View();
            }
            return RedirectToAction("Index", "LoginRegistration");     
        }

        public ActionResult frmProductTPCategorywise()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.Title = "Distributor Information";
                return View();
            }
            return RedirectToAction("Index", "Login");
        }


        [HttpPost]
        public ActionResult Create(TradeProgramIndModel model,bool IsInsert)
        {
            if(IsInsert)
            {
                if (tradeProgram.Save(model))
                {
                    return Json(new { status = "Savesuccess" });
                }
            }
            else
            {
                if (tradeProgram.Update(model))
                {
                    return Json(new { status = "Updatesuccess" });
                }
            }

            return View(model);
        }

        [HttpPost]
        public JsonResult GetTradeProgramInfo(string productCode,string status,string fromDate,string toDate)
        {
            var tpInfo = tradeProgram.GetProductById(productCode,status, fromDate, toDate);
            return Json(tpInfo, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeleteProductWiseTP(Int64 dtlSlNo)
        {
            if (tradeProgram.Delete(dtlSlNo))
            {
                return Json(new { status = "Deletesuccess" });
            }
            return Json("Failed to Delete");
        }
        /************************End Productwise TradeProgram*************************/
        [HttpGet]
        public ActionResult CategoryInfo()
        {
            List<CategoryInfoModel> allCategory = products.Category().ToList();
            return Json(allCategory, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public JsonResult LoadProductByCategory(string categoryId)
        {
            var productByCategory = tradeProgram.GetCategoryWiseProduct(categoryId);
            return Json(productByCategory, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult Insert(TradeProgramCategoryModel model, bool IsInsert)
        {
            if(IsInsert)
            {
                if (tradeProgram.SaveTP(model))
                {
                    return Json(new { status = "Savesuccess" });
                }
            }
            else
            {
                if (tradeProgram.Edit(model))
                {
                    return Json(new { status = "Updatesuccess" });
                }
            }
            return View(model);
        }

        [HttpPost]
        public JsonResult GetTPInfoCategorywise(string categoryCode, string status,string fromDate,string toDate)
        {
            var tpCategoryInfo = tradeProgram.GetCategoryById(categoryCode, status, fromDate, toDate);
            return Json(tpCategoryInfo, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeleteTPCateAmt(Int64 slNo)
        {
            if (tradeProgram.DeleteCatAmt(slNo))
            {
                return Json(new { status = "Deletesuccess" });
            }
            return Json("Failed to Delete");
        }

        [HttpPost]
        public JsonResult DeleteCatProduct(Int64 slNo)
        {
            if (tradeProgram.DeleteCatProduct(slNo))
            {
                return Json(new { status = "Deletesuccess" });
            }
            return Json("Failed to Delete");
        }

        [HttpGet]
        public JsonResult GetProductInfo()
        {
            List<ProductInfoModel> allProducts = products.GetProducts();
            return Json(allProducts, JsonRequestBehavior.AllowGet);
        }
	}
}