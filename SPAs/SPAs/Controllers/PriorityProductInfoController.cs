using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SPAs.DAL.DAO;
using SPAs.Models;

namespace SPAs.Controllers
{
    public class PriorityProductInfoController : Controller
    {
        ProductInfoDAO products = new ProductInfoDAO();
        ProductPriorityInfoDAO productPriority = new ProductPriorityInfoDAO();
        // GET: /PriorityProductInfo/
        public ActionResult frmPriorityProductInfo()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.Title = "Priority Product Info";
                return View();
            }
            return RedirectToAction("Index", "LoginRegistration");     
           
        }


        // POST: /PriorityProductInfo/Create
        [HttpPost]
        public ActionResult Create(PriorityProductMstModel model, bool isInsert)
        {
            try
            {
                if(isInsert)
                {
                    if(productPriority.Save(model)==0)
                    {
                        return Json(new { status = "Savesuccess" });
                    }
                }
                else
                {
                    if(productPriority.Update(model)==0)
                    {
                        return Json(new { status = "Updatesuccess" });
                    }
                }
            }
            catch
            {
                return View();
            }
            return View(model);
        }

        // POST: /PriorityProductInfo/Retrive/5
        [HttpPost]
        public ActionResult GetPriorityInfo(string fromDate, string toDate)
        {
            try
            {
                List<PriorityProductDtlModel> allData = productPriority.GetProductByDate(fromDate, toDate);
                return Json(allData, JsonRequestBehavior.AllowGet);
            }
            catch
            {
                return View();
            }
        }

        //Retrive Product Inforamtion
        [HttpPost]
        public ActionResult GetProductInfo(string productName)
        {
            List<ProductInfoModel> allProductsByName = products.GetProductByName(productName);
            return Json(allProductsByName, JsonRequestBehavior.AllowGet);
        }
    }
}
