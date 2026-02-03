using SPAs.DAL.DAO;
using SPAs.DAL.Gateway;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SPAs.Controllers
{
    public class EmployeeRetailerMappingController : Controller
    {
        EmployeeRetailerMappingModel model = new EmployeeRetailerMappingModel();
        EmployeeRetailerMappingDAO employeeRetailerMappingDAO = new EmployeeRetailerMappingDAO();
        DBConnection dbConnection = new DBConnection(); 
        //
        // GET: /EmployeeRetailerMapping/
        public ActionResult frmEmployeeRetailerMapping()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.formTitle = "Employee Retailer Mapping";
                return View();
            }
            return RedirectToAction("Index", "LoginRegistration");     
           
        }

        [HttpGet]
        public ActionResult ListEmployeeData(string EmployeeCode) 
        {
            List<EmployeeRetailerMappingModel> list = employeeRetailerMappingDAO.GetEmployeeData(EmployeeCode);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult ListRetailerData(string RetailerCode) 
        {
            List<EmployeeRetailerMappingDTL> list = employeeRetailerMappingDAO.GetRetailerData(RetailerCode);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult ListData(string EmployeeCode) 
        {
            List<EmployeeRetailerMappingModel> list = employeeRetailerMappingDAO.GetListData(EmployeeCode);
            return Json(list, JsonRequestBehavior.AllowGet);
        }



        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ListDataAll(string EmployeeCode)
        {
            List<EmployeeRetailerMappingModel> list = employeeRetailerMappingDAO.GetListData(EmployeeCode);

            model = employeeRetailerMappingDAO.GetDetaultObject(list);

            if (model != null)
            {
                model.dtLlist = employeeRetailerMappingDAO.GetDetailsList(EmployeeCode);
            }
            return Json(model, JsonRequestBehavior.AllowGet);
        }


        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult DeletedGridData(string DetailCode) 
        {
            try
            {
                if (employeeRetailerMappingDAO.DetailsDeleteData(DetailCode))
                {
                    return Json(new { status = "Deletesuccess" });
                }
                else return View("frmEmployeeRetailerMapping");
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

            return View("frmEmployeeRetailerMapping");
        }


        public ActionResult OperationsMode(EmployeeRetailerMappingModel master) 
        {
            try 
            {
                if(employeeRetailerMappingDAO.Save(master))
                {
                    return Json(new { maxID = employeeRetailerMappingDAO.maxID, status = "Savesuccess" });
                }

                else
                {
                    return View("frmEmployeeRetailerMapping");
                }
            }

            catch(Exception e)
            {
                return Json(new { status = "! Error : Error Code:" + e.Message.Substring(0, 9) });//Other Wise Error Found
            }

            return View("frmEmployeeRetailerMapping");
        }
            
	}
}