using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SPAs.DAL.DAO;
using SPAs.Models;
using System.Net;

namespace SPAs.Controllers
{
    public class ProductPriceInfoController : Controller
    {
        //
        // GET: /ProductPriceInfo/
        ProductInfoDAO products = new ProductInfoDAO();
        ProductPriceInfoDAO productsPrice = new ProductPriceInfoDAO();
        public ActionResult frmProductPriceInfo()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.Title = "Product Price Information.";
                return View();
            }
            return RedirectToAction("Index", "LoginRegistration");     
          
        }

        //GET: /Get all product details information
        [HttpGet]
        public ActionResult ProductInfo()
        {
            var  allProducts = products.GetAllProduct().ToList();
            return Json(allProducts,JsonRequestBehavior.AllowGet);
        }


        //GET: /Get all product price details information
        public ActionResult ProductPriceDetail()
        {
            var allPriceInfo = productsPrice.GetPriceInfo();
            return Json(allPriceInfo,JsonRequestBehavior.AllowGet);
        }

        //POST: /Delete information
        [HttpPost]
        public ActionResult DeleteProductPriceById(string slNo)
        {
            if (productsPrice.Delete(slNo) == 0)
            {
                return Json(new { code = products.Code(), status = "Deletesuccess" });
            }
            return View();
        }

        public ActionResult Create()
        {
            return View();
        }
        //POST: /Save Update information
        [HttpPost]
        public ActionResult Create(ProductPriceInfoModel model, bool isInsert)
        {
            try
            {
                if (isInsert)
                {
                    if (productsPrice.SaveData(model, isInsert) == 0)
                    {
                        return Json(new { code = products.Code(), status = "Savesuccess" });
                    }
                }
                else
                {
                    if (productsPrice.Update(model, isInsert) == 0)
                    {
                        return Json(new { code = products.Code(), status = "Updatesuccess" });
                    }
                }

            }
            catch (Exception ex)
            {
                if (ex.Message.Substring(0, 9) == "ORA-01400")
                    return Json("ORA-01400");

                if (ex.Message.Substring(0, 9) == "ORA-00001")
                    return Json("ORA-00001");
            }

            return View(model);
        }
	}
}