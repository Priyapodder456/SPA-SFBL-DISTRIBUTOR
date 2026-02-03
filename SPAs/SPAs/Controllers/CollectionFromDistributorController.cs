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
    public class CollectionFromDistributorController : Controller
    {
        DistributorInfoDAO distributors = new DistributorInfoDAO();
        CollectionFromDistributorDAO objCollection = new CollectionFromDistributorDAO();
        CollectionFromRetailerDAO retailers = new CollectionFromRetailerDAO();
        IDGenerated idGenerated = new IDGenerated();
        //
        // GET: /CollectionFromDistributor/
        public ActionResult frmCollectionFromDistributor()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.Title = "Collection From Distributor";
                return View();
            }
            return RedirectToAction("Index", "LoginRegistration");     
        }

        //
        // GET: /CollectionFromDistributor/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: /CollectionFromDistributor/Create
        [HttpPost]
        public ActionResult Create(CollDistributorModel model, bool isInsert)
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
                    model.BATCH_NO = idGenerated.getMAXID("BATCH_NO", "COLLECTION_DIST_MST", "fm00000");
                    if (objCollection.Save(model) == 0)
                    {
                        return Json(new { maxBatchNo = model.BATCH_NO, status = "Savesuccess" });
                    }
                    else if (objCollection.Save(model) == 10)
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
                    if (objCollection.Update(model) == 0)
                    {
                        return Json(new { status = "Updatesuccess" });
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


        //Retrive Distributor Collection Information
        [HttpPost]
        public ActionResult GetDistributorCollectionInfo(string batchNo)
        {
            CollDistributorModel mstModel = new CollDistributorModel();
            var masterData = objCollection.GetAllDistributorMstDataById(batchNo);

            mstModel.COLL_DIST_MST_SLNO = masterData.COLL_DIST_MST_SLNO;
            mstModel.BATCH_NO = masterData.BATCH_NO;
            mstModel.BATCH_DATE = masterData.BATCH_DATE;
            mstModel.BATCH_STATUS = masterData.BATCH_STATUS;
            mstModel.BATCH_POSTING_STATUS = masterData.BATCH_POSTING_STATUS;
            mstModel.GetDetailDisData = new List<CollDistributorDtlModel>();

            var detailRetailerData = objCollection.GetAllDistributorDtlDataById(mstModel);

            foreach (var allData in detailRetailerData)
            {
                var distributorDtlVm = new CollDistributorDtlModel();
                distributorDtlVm.COLL_DIST_DTL_SLNO = allData.COLL_DIST_DTL_SLNO;
                distributorDtlVm.COLL_DIST_MST_SLNO = allData.COLL_DIST_MST_SLNO;
                distributorDtlVm.CUSTOMER_CODE = allData.CUSTOMER_CODE;
                distributorDtlVm.CUSTOMER_NAME = allData.CUSTOMER_NAME;
                distributorDtlVm.CUSTOMER_ADDRESS = allData.CUSTOMER_ADDRESS;
                distributorDtlVm.VOUCHER_NO = allData.VOUCHER_NO;
                distributorDtlVm.VOUCHER_DATE = allData.VOUCHER_DATE;
                distributorDtlVm.BRANCH_CODE = allData.BRANCH_CODE;
                distributorDtlVm.BRANCH_NAME = allData.BRANCH_NAME;
                distributorDtlVm.INVOICE_NO = allData.INVOICE_NO;
                distributorDtlVm.COLLECTION_MODE = allData.COLLECTION_MODE;
                distributorDtlVm.COLLECTION_AMT = allData.COLLECTION_AMT;
                distributorDtlVm.TDS_AMT = allData.TDS_AMT;
                distributorDtlVm.MEMO_COST = allData.MEMO_COST;
                mstModel.GetDetailDisData.Add(distributorDtlVm);
            }

            return Json(mstModel, JsonRequestBehavior.AllowGet);
        }

        //Delete from retailer collection info through detail id
        [HttpPost]
        public ActionResult DeleteIdWiseDistributorCollection(Int64 dtlSlNo)
        {
            if (objCollection.DeleteByDtlId(dtlSlNo) == 0)
            {
                return Json(new { status = "Deletesuccess" });
            }
            return View();
        }

        //Delete all data from retailer collection info 
        public ActionResult DeleteAllData(CollDistributorModel model)
        {
            if (objCollection.Delete(model) == 0)
            {
                return Json(new { status = "Deletesuccess" });
            }
            return View();
        }

        //Post Batch posting status
        [HttpPost]
        public ActionResult PostBatchData(CollDistributorModel model)
        {
            if (objCollection.UpdatePostingStatus(model) == 0)
            {
                return Json(new { status = "Postingsuccess" });
            }
            return View();
        }

        //Load Distributor Function
        [HttpGet]
        public ActionResult LoadDistributor()
        {
            var distributorData = distributors.GetDistributor();
            return Json(distributorData, JsonRequestBehavior.AllowGet);
        }

        //Bank Branch Retrive Action
        [HttpPost]
        public ActionResult GetBranchInfo(string name)
        {
            List<BranchInfoModel> branchData = retailers.GetBranchName(name);
            return Json(branchData, JsonRequestBehavior.AllowGet);
        }





        //Load Kendo dropdownList
        public ActionResult KendoCombo()
        {
            var comboData = KendoComboData();
            return Json(comboData, JsonRequestBehavior.AllowGet);
        }
        public List<CollectionMode> KendoComboData()
        {
            List<CollectionMode> ListData = new List<CollectionMode>();
            ListData.Add(new CollectionMode() { Value = "01", Text = "Cash" });
            ListData.Add(new CollectionMode() { Value = "02", Text = "Check" });
            return ListData;
        }
        public class CollectionMode
        {
            public string Value { get; set; }
            public string Text { get; set; }
        }
    }
}
