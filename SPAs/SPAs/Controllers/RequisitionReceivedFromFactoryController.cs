using SPAs.DAL.Common;
using SPAs.DAL.DAO;
using SPAs.Models;
using CompulsoryLimb.Thread;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SPAs.Controllers
{
    public class RequisitionReceivedFromFactoryController : Controller
    {
        DefaultDAO baseDAO = new DefaultDAO();
        RequisitionReceivedModel model = new RequisitionReceivedModel();
        RequisitionReceivedFromFactoryDAO requisitionReceivedFromFactoryDAO = new RequisitionReceivedFromFactoryDAO();
        //
        // GET: /RequisitionReceive/
        public ActionResult frmRequisitionReceivedFromFactory()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.formTiltle = "Requisition Received From Factory";
                return View(model);
            }
            return RedirectToAction("Index", "LoginRegistration");     
        }


        [HttpPost]
        public ActionResult ViewPopupPendingRequisition(RequisitionReceiveMaster model)
        {
            var data = requisitionReceivedFromFactoryDAO.ViewPopupPendingRequisition(model);
            return Json(data, JsonRequestBehavior.AllowGet);

        }
        [HttpPost]
        public ActionResult PendingRequisition(RequisitionReceiveMaster master)
        {
           // model.dtMasterList = requisitionReceivedFromFactoryDAO.PendingRequisitionMaster(master);
            model.dtDetailsList = requisitionReceivedFromFactoryDAO.PendingRequisitionDetail(master);

            return Json(model, JsonRequestBehavior.AllowGet);
        }


       [HttpPost]
        public ActionResult ProductDeatils(RequisitionReceiveMaster master)
        {
            var data = requisitionReceivedFromFactoryDAO.PendingRequisitionDetail(master);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
      [HttpPost]
       public ActionResult DeletedGridData(RequisitionReceiveDetails master)
       {
           if (requisitionReceivedFromFactoryDAO.Delete(master))
           {
               return Json(new { status = "Savesuccess" });
               // return Json(master, JsonRequestBehavior.AllowGet);
           }
           return Json(model, JsonRequestBehavior.AllowGet);
       }







        [HttpPost]
        public ActionResult RequisitionReceivedList(RequisitionReceiveMaster modelData)
        {
            model.dtMasterList = requisitionReceivedFromFactoryDAO.RequisitionReceivedMaster(modelData);
            model.dtDetailsList = requisitionReceivedFromFactoryDAO.RequisitionReceivedDetail(modelData);

            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public ActionResult OperationsMode(RequisitionReceivedModel master)
        {           
            try
            {
                if (requisitionReceivedFromFactoryDAO.Save(master))
                {
                    return Json(new { status = "Savesuccess" });
                    // return Json(master, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { status = "NotSaved" });
                }
                  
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
                return Json(new { status = "! Error : Error Code:" + e.Message.Substring(0, 9) });//Other Wise Error Found
            }
       
        }

  
	}
}