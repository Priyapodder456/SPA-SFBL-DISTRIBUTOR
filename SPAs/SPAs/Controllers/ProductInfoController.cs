using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SPAs.DAL.DAO;
using System.Net;

namespace SPAs.Controllers
{
    public class ProductInfoController : Controller
    {
        //
        // GET: /ProductInfo/
        ProductInfoDAO products = new ProductInfoDAO();
        public ActionResult frmProductInfo()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.Title = "Product Information.";
                return View();
            }
            return RedirectToAction("Index", "LoginRegistration");     
           
        }

        [HttpGet]
        public ActionResult GetProductData()
        {
            List<ProductInfoModel> allProducts = products.GetAllProduct();
            return Json(allProducts, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(ProductInfoModel model, bool isInsert)
        {
            var errors = ModelState.Where(x => x.Value.Errors.Count > 0).Select(x => new { x.Key, x.Value.Errors }).ToArray();
            //model.ENTERED_BY = Session["CustomerCode"].ToString();
           // model.ENTERED_DATE = DateTime.Now.ToString("dd/MMM/yyyy");
           // model.ENTERED_TERMINAL = Dns.GetHostName();
            //model.UPDATED_BY = Session["CustomerCode"].ToString();
            //model.UPDATED_DATE = DateTime.Now.ToString("dd/MMM/yyyy");
            //model.UPDATED_TERMINAL = Dns.GetHostName();

            try
            {
                if (isInsert)
                {
                    //if (ModelState.IsValid)
                    //{
                    if (products.SaveData(model, isInsert) == 0)
                    {
                        return Json(new { code = products.Code(), status = "Savesuccess" });
                    }
                    //}

                }
                else
                {
                    if (products.Update(model, isInsert) == 0)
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

        [HttpPost]
        public ActionResult DeleteProduct(string id)
        {
            if (products.Delete(id) == 0)
            {
                return Json(new { code = products.Code(), status = "Deletesuccess" });
            }
            return View();
        }

        //Load Brand Information
        [HttpGet]
        public ActionResult BrandInfo()
        {
            List<BrandInfoModel> allBrand = products.BrandList().ToList();
            return Json(allBrand, JsonRequestBehavior.AllowGet);
        }
        //Load Category Information
        [HttpGet]
        public ActionResult CategoryInfo()
        {
            List<CategoryInfoModel> allCategory = products.Category().ToList();
            return Json(allCategory, JsonRequestBehavior.AllowGet);
        }

        //Load Pack Size Information
        public JsonResult PackInfo()
        {
            List<PackSizeInfoModel> allPackSize = products.PackList().ToList();
            return Json(allPackSize, JsonRequestBehavior.AllowGet);
        }

        //Load Group Information
        public JsonResult GroupInfo()
        {
            List<ProductInfoModel> allGroup = products.GroupList();
            return Json(allGroup, JsonRequestBehavior.AllowGet);
        }
    }
}