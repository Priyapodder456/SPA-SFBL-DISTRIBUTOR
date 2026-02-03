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
    public class DistributorInfoController : Controller
    {
        DistributorInfoDAO distributors = new DistributorInfoDAO();
        //
        // GET: /DistributorInfo/
        public ActionResult frmDistributorInfo()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.Title = "Distributor Information";
                return View();
            }
            return RedirectToAction("Index", "LoginRegistration");     
        }

        public ActionResult GetAllDistributorData()
        {
            List<DistributorInfoModel> allData = distributors.GetDistributor();
            return Json(allData,JsonRequestBehavior.AllowGet);
        }
        //
      
        //
        // POST: /DistributorInfo/Create
        [HttpPost]
        public ActionResult Create(DistributorInfoModel model, bool isInsert)
        {
            try
            {
                if(isInsert)
                {
                    if(distributors.Save(model)==0)
                    {
                        return Json(new { customerId = model.CUSTOMER_CODE, status = "Savesuccess" });
                    }
                }
                else
                {
                    if(distributors.Update(model)==0)
                    {
                        return Json(new { status = "Updatesuccess" });
                    }
                }
                return RedirectToAction("Index");
            }
            catch(Exception ex)
            {
                if (ex.Message.Substring(0, 9) == "ORA-01400")
                    return Json("ORA-01400");

                if (ex.Message.Substring(0, 9) == "ORA-00001")
                    return Json("ORA-00001");
                return View();
            }
        }

        //
        // POST: /DistributorInfo/Delete/5
        [HttpPost]
        public ActionResult DeleteDistributorList(string[] distributorCode)
        {
            try
            {
                List<string> listData = distributorCode.ToList();
                if (distributors.Delete(listData) == 0)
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

        [HttpPost]
        public ActionResult DeleteDistributorById(string code)
        {
            try
            {
                if (distributors.DeleteById(code) == 0)
                {
                    return Json(new { status = "Deletesuccess" });
                }

            }
            catch (Exception ex)
            {
                if (ex.Message.Substring(0, 9) == "ORA-02292")
                    return Json("ORA-02292");
            }
            return View();
        }
    }
}
