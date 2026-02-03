using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SPAs.Models;
using SPAs.DAL.DAO;
using System.Net;

namespace SPAs.Controllers
{
    public class CollectionFromRetailerController : Controller
    {
        RetailerInfoDAO retailers = new RetailerInfoDAO();
        CollectionFromRetailerDAO collectionObj = new CollectionFromRetailerDAO();
        IDGenerated idGenerated = new IDGenerated();

        // GET: /CollectionFromRetailer/
        public ActionResult frmCollectionFromRetailer()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.Title = "Collection From Retailer";
                return View();
            }
            return RedirectToAction("Index", "LoginRegistration");     
        }


        // GET: /CollectionFromRetailer/Create
        public ActionResult Create()
        {
            return View();
        }


        // POST: /CollectionFromRetailer/Create
        [HttpPost]
        public ActionResult Create(RetailerMstModel model, bool isInsert)
        {
            //model.ENTERED_BY = Session["CustomerCode"].ToString();
            model.ENTERED_DATE = DateTime.Now.ToString("dd/MMM/yyyy");
            model.ENTERED_TERMINAL = Dns.GetHostName();
            //model.UPDATED_BY = Session["CustomerCode"].ToString();
            model.UPDATED_DATE = DateTime.Now.ToString("dd/MMM/yyyy");
            model.UPDATED_TERMINAL = Dns.GetHostName();

            try
            {
                if (isInsert)
                {
                    model.BATCH_NO = idGenerated.getMAXID("BATCH_NO", "COLLECTION_RET_MST", "fm00000");
                    if (collectionObj.Save(model) == 0)
                    {
                        return Json(new { maxBatchNo = model.BATCH_NO, status = "Savesuccess" });
                    }
                    else if(collectionObj.Save(model) == 0)
                    {
                        return Json(new { status = "InvalidData" });
                    }
                    else
                    {
                        return Json(new { status = "Error" });
                    }
                }
                else
                {
                    if (collectionObj.Update(model) == 0)
                    {
                        return Json(new {status = "Updatesuccess" });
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

        //Post Batch posting status
        [HttpPost]
        public ActionResult PostBatchData(RetailerMstModel model)
        {
            if(collectionObj.UpdatePostingStatus(model)==0)
            {
                return Json(new { status = "Postingsuccess" });
            }
            return View();
        }

        //Retrive Retailer Collection Information
        [HttpPost]
        public ActionResult GetRetailerCollectionInfo(string batchNo)
        {
            RetailerMstModel mstModel = new RetailerMstModel();
            var masterData = collectionObj.GetAllRetailerMstDataById(batchNo);

            mstModel.COLL_RET_MST_SLNO = masterData.COLL_RET_MST_SLNO;
            mstModel.BATCH_NO = masterData.BATCH_NO;
            mstModel.BATCH_DATE = masterData.BATCH_DATE;
            mstModel.BATCH_STATUS = masterData.BATCH_STATUS;
            mstModel.BATCH_POSTING_STATUS = masterData.BATCH_POSTING_STATUS;
            mstModel.GetDetailRtlData = new List<RetailerDtlModel>();

            var detailRetailerData = collectionObj.GetAllRetailerDtlDataById(mstModel);

            foreach (var allData in detailRetailerData)
            {
                var retailerDtlVm = new RetailerDtlModel();
                retailerDtlVm.COLL_RET_DTL_SLNO = allData.COLL_RET_DTL_SLNO;
                retailerDtlVm.COLL_RET_MST_SLNO = allData.COLL_RET_MST_SLNO;
                retailerDtlVm.RETAILER_CODE = allData.RETAILER_CODE;
                retailerDtlVm.RETAILER_NAME = allData.RETAILER_NAME;
                retailerDtlVm.ADDRESS = allData.ADDRESS;
                retailerDtlVm.VOUCHER_NO = allData.VOUCHER_NO;
                retailerDtlVm.VOUCHER_DATE = allData.VOUCHER_DATE;
                retailerDtlVm.BRANCH_CODE = allData.BRANCH_CODE;
                retailerDtlVm.BRANCH_NAME = allData.BRANCH_NAME;
                retailerDtlVm.INVOICE_NO = allData.INVOICE_NO;
                retailerDtlVm.COLLECTION_MODE = allData.COLLECTION_MODE;
                retailerDtlVm.COLLECTION_AMT = allData.COLLECTION_AMT;
                retailerDtlVm.TDS_AMT = allData.TDS_AMT;
                retailerDtlVm.MEMO_COST = allData.MEMO_COST;
                mstModel.GetDetailRtlData.Add(retailerDtlVm);
            }

            return Json(mstModel, JsonRequestBehavior.AllowGet);
        }

        //Delete from retailer collection info through detail id
        [HttpPost]
        public ActionResult DeleteIdWiseRetailerCollection(Int64 dtlSlNo)
        {
            if(collectionObj.DeleteByDtlId(dtlSlNo)==0)
            {
                return Json(new { status = "Deletesuccess" });
            }
            return View();
        }

        //Delete all data from retailer collection info 
        public ActionResult DeleteAllData(RetailerMstModel model)
        {
            if(collectionObj.Delete(model)==0)
            {
                return Json(new { status = "Deletesuccess" });
            }
            return View();
        }
        //Retailer Retrive Action
        [HttpPost]
        public ActionResult GetRetailerInfo(string name)
        {
            List<RetailerInfoModel> retailerData = retailers.GetRetailerByName(name);
            return Json(retailerData, JsonRequestBehavior.AllowGet);
        }

        //Bank Branch Retrive Action
        [HttpPost]
        public ActionResult GetBranchInfo(string name)
        {
            List<BranchInfoModel> branchData = collectionObj.GetBranchName(name);
            return Json(branchData, JsonRequestBehavior.AllowGet);
        }
    }
}
