using SPAs.DAL.DAO;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SPAs.Controllers
{
    public class ProductBonusMappingController : Controller
    {
        ProductBonusMappingModel model = new ProductBonusMappingModel();
        ProductBonusMappingDAO productBonusMappingDAO = new ProductBonusMappingDAO();
        //
        // GET: /ProductBonusMapping/
        public ActionResult frmProductBonusMapping()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.formTiltle = "Product Bonus Mapping";
                return View();
            }
            return RedirectToAction("Index", "LoginRegistration");     
            
        }


        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ProductList(string ProductName)
        {
            List<ProductBonusMappingModel> list = productBonusMappingDAO.GetProductList();           
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListPDetails(string ProductCode)
        {
            List<ProductBonusMappingModel> data = productBonusMappingDAO.GetProductList(ProductCode);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListLocation(string LocationType)
        {
            List<ProductBonusDiscountDTL> data = productBonusMappingDAO.GetLocationList(LocationType);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListLocationDiscount(string DiscountType)
        {
            List<ProductBonusDiscountDTL> data = productBonusMappingDAO.GetLocationList(DiscountType);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ProductListNameWise(string LocationType,string ProductName)
        {
            List<ProductBonusMappingModel> list = productBonusMappingDAO.GetProductListNameWise(LocationType,ProductName);
            return Json(list, JsonRequestBehavior.AllowGet);
        }
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ProductNameWiseBonusList(string LocationType,string ProductName)
        {
            List<ProductBonusMappingModel> list = productBonusMappingDAO.GetProductListNameWise(LocationType,ProductName);
            return Json(list, JsonRequestBehavior.AllowGet);
        }
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult MappingData(string BonusID)
        {
            try
            {
                List<ProductBonusMappingModel> list = productBonusMappingDAO.GetMasterDataList(BonusID);
                model = productBonusMappingDAO.GetProductDetailsObject(list);
                if (model != null)
                {
                    model.dtBonusLocationList = productBonusMappingDAO.GetBonusLocationList(BonusID);                   
                    model.dtBonusDiscountList = productBonusMappingDAO.GetBonusDiscountList(BonusID);
                    return Json(model, JsonRequestBehavior.AllowGet);
                    //    return Json(new { model = model, JsonRequestBehavior.AllowGet, status = "Found" });
                }
                else
                    return Json(new { status = "!Not Found" });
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
                return Json(new { status = "!Error:Error Code:" + e.Message.Substring(0, 9) });//Other Wise Error Found
            }
           return View("frmProductBonusMapping");

        }
          [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult DeleteMappingData(string BonusID)
        {
            try
            {               
                if (productBonusMappingDAO.DeleteData(BonusID))
                {                  
                    return Json(model, JsonRequestBehavior.AllowGet);                   
                }
                else
                    return Json(new { status = "!Not Found" });
            }
            catch (Exception e)
            {
                return Json(new { status = "!Error:Error Code:" + e.Message.Substring(0, 9) });//Other Wise Error Found
            }
           return View("frmProductBonusMapping");

        }
        
        public ActionResult OperationsMode(ProductBonusMappingModel master)
        {
            try
            {               
                if (!productBonusMappingDAO.IsExists(master))
                {
                    if (productBonusMappingDAO.Save(master))
                    {
                        return Json(new { maxID = productBonusMappingDAO.maxID, status = "Savesuccess" });
                        // return Json(master, JsonRequestBehavior.AllowGet);
                    }
                }
                //if (productBonusMappingDAO.Update(master))
                //{
                //}
                else
                    //return View("frmProductBonusMapping");
                    return Json(new { status = "!Already exists" });
            }
            catch (Exception e)
            {
                //if (e.Message.Substring(0, 9) == "ORA-00001")
                //    return Json("ORA-00001");//Unique Identifier.
                //else if (e.Message.Substring(0, 9) == "ORA-02292")
                //    return Json("ORA-02292");//Child Record Found.
                //else if (e.Message.Substring(0, 9) == "ORA-12899")
                //    return Json("ORA-12899");//Value Too Large.
                //else
                return Json(new { status = "!Error:Error Code:" + e.Message.Substring(0, 9) });//Other Wise Error Found
            }
            return View("frmProductBonusMapping");
        }

       
	}
}