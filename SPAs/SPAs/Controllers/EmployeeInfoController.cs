using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SPAs.Models;
using SPAs.DAL.DAO;
using SPAs.DAL.Gateway;

namespace SPAs.Controllers
{
    public class EmployeeInfoController : Controller
    {
        EmployeeInfoDAO employees = new EmployeeInfoDAO();
        EmployeeInfoModel model = new EmployeeInfoModel();
        // GET: /EmployeeInfo/
        public ActionResult frmEmployeeInfo()
        {
            if (Session["UserId"] != null)
            {
                ViewBag.Title = "Employee Information.";
                return View();
            }
            return RedirectToAction("Index", "LoginRegistration");     
          
          
        }

        [HttpGet]
        public ActionResult GetEmployeeList()
        {
            List<EmployeeInfoModel> listOfEmployees = employees.GetAllEmployee();
            return Json(listOfEmployees, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult Create(EmployeeInfoModel model, bool isInsert)
        {
            try
            {
                if (isInsert)
                {
                    if (employees.Save(model) == 0)
                    {
                        return Json(new {empId= model.EMPLOYEE_CODE, status = "Savesuccess" });
                    }
                }
                else
                {
                    if (employees.Update(model) == 0)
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

        [HttpPost]
        public ActionResult DeleteEmployeeById(string employeeCode)
        {
            if (employees.Delete(employeeCode) == 0)
            {
                return Json(new { status = "Deletesuccess" });
            }
            return View();
        }


        //Test case delete
        [HttpPost]
        public ActionResult DeleteEmployeeList(string[] employeeCode)
        {
            try
            {
                List<string> empListObj = employeeCode.ToList();
                if (employees.DeleteById(empListObj) == 0)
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