using SPAs.DAL.DAO;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SPAs.Controllers
{
    public class PaymentToFactoryController : Controller
    {
        PaymentToFactoryDAO paymentFactory = new PaymentToFactoryDAO();
        UserCreationDAO customerDao = new UserCreationDAO();
        IDGenerated idGenerated = new IDGenerated();

        // GET: /PaymentToFactory/
        public ActionResult frmPaymentToFactory()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.Title = "Payment To Factory";
                return View();
            }
            return RedirectToAction("Index", "LoginRegistration");     
          
        }

        // POST: /PaymentToFactory/Create
        [HttpPost]
        public ActionResult Create(PaymentToFactoryModel model, bool isInsert)
        {
            try
            {
                if(isInsert)
                {
                    model.SlNo = idGenerated.getMAXSL("PAYMENT_SLNO", "DISTRIBUTOR_PAYMENT");
                    if(paymentFactory.Save(model))
                    {
                        return Json(new { maxSlNo = model.SlNo, status = "Save successful." });
                    }
                }
                else
                {
                    if(paymentFactory.Update(model))
                    {
                        return Json(new { status = "Update successful." });
                    }
                }
            }
            catch
            {
                return View();
            }

            return View(model);
        }


        // POST: /PaymentToFactory/Delete/5
        [HttpPost]
        public ActionResult Delete(Int64? slNo)
        {
            try
            {
                if(paymentFactory.Delete(slNo))
                {
                    return Json(new { status = "Deletesuccess" });
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
            return View();
        }

        //POST: /Get Payment to factory data
        [HttpPost]
        public ActionResult GetPaymentData(string customerCode, string payDate)
        {
            List<PaymentToFactoryModel> allData = paymentFactory.PaymentList(customerCode, payDate);
            return Json(allData, JsonRequestBehavior.AllowGet);
        }

        //GET: /Get Branch Information
        public JsonResult GetBranch()
        {
            var allData = paymentFactory.BranchInfo().ToList();
            return Json(allData, JsonRequestBehavior.AllowGet);
        }

        //GET: /Get Distributor Information
        public JsonResult GetDistributor()
        {
            var allDistributor = customerDao.GetAllCustomer();
            return Json(allDistributor, JsonRequestBehavior.AllowGet);
        }
    }
}
