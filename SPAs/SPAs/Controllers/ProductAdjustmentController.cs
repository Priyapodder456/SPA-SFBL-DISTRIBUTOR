using SPAs.DAL.DAO;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SPAs.Controllers
{
    public class ProductAdjustmentController : Controller
    {
        ProductAjdustmentModel model = new ProductAjdustmentModel();
        ProductAdjustmentDAO productAdjustment = new ProductAdjustmentDAO();
        IDGenerated idGenerated = new IDGenerated();
        // GET: /ProductAdjustment/
        public ActionResult frmProductAdjustment()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.Title = "Product Adjustment";
                return View();
            }
            return RedirectToAction("Index", "LoginRegistration");     
           
        }


        // POST: /ProductAdjustment/Create
        [HttpPost]
        public ActionResult Create(ProductAjdustmentModel model)
        {
            try
            {
                if (model.ADJUSTMENT_MST_SLNO == null || model.ADJUSTMENT_MST_SLNO==0)
                {
                   if(productAdjustment.Insert(model))
                   {
                       return Json(new { slNo = productAdjustment.maxID, status = "Savesuccess" });
                   }
                  else 
                   {
                       if (productAdjustment.ChkQtyForLoss(model))
                       {
                           return Json(new { productCode = productAdjustment.ProductCodeStatus, status = "Empty" });
                       }
                   }                   
                }
                else
                {
                    if (productAdjustment.Update(model))
                    {
                        return Json(new { status = "Updatesuccess" });
                    }
                    else
                    {
                        if (productAdjustment.ChkQtyForLoss(model))
                        {
                            return Json(new { productCode = productAdjustment.ProductCodeStatus, status = "Empty" });
                        }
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


        // POST: /ProductAdjustment/Delete/5
        [HttpPost]
        public ActionResult Delete(string ProductCode,string Date)
        {
            try
            {
                if (productAdjustment.Delete(ProductCode, Date) == 0)
                {
                    return Json(new { status = "Deletesuccess" });
                }
                else
                {
                    return Json(new { status = "Deletesuccess" });
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
           
        }

        //Retrive Adjustment Data from DB
        [HttpPost]
        public ActionResult GetAdjustmentData(string date, string Distributor)
        {
            ProductAjdustmentModel model = new ProductAjdustmentModel();
            model = productAdjustment.GetMstAdjustmentData(date);
            model.DetailAdjustment = new List<ProductAdjDtlModel>();

            List<ProductAdjDtlModel> detailModel = productAdjustment.GetDetailAdjustmentData(date, Distributor);
            if (detailModel != null)
            {
                foreach (ProductAdjDtlModel detailData in detailModel)
                {
                    model.DetailAdjustment.Add(detailData);
                }
            }

            return Json(model, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public ActionResult GetCustomer(string TypeCode)
        {
            var Data = productAdjustment.GetCustomer(TypeCode);
            return Json(Data, JsonRequestBehavior.AllowGet);

        }

        //POST: /Product Information From Batch Lot Wise  Stock
        [HttpPost]
        public ActionResult GetProductInfo(string Distributor)
        {
            List<ProductAdjDtlModel> allProducts = productAdjustment.GetProductInfo(Distributor);

            //var jsonResult = Json(new { MaxJsonLength = 86753090, allProducts, status = "Savesuccess" }, JsonRequestBehavior.AllowGet);   
            //return jsonResult;


            var jsonResult = Json(allProducts, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;

           // return Json(allProducts, JsonRequestBehavior.AllowGet);
        }

        //POST: /Product Batch No.
        public ActionResult GetBatch(string productCode)
        {
            List<BatchInfo> getAllBatch = productAdjustment.GetBatchNo(productCode);
            return Json(getAllBatch, JsonRequestBehavior.AllowGet);
        }

        //GET: /Product Lot No.
        public ActionResult GetLot()
        {
            List<LotInfo> getAllLot = productAdjustment.GetLotNo();
            return Json(getAllLot, JsonRequestBehavior.AllowGet);
        }
    }
}
