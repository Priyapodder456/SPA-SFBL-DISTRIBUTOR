using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SPAs.Controllers
{
    public class TestReportController : Controller
    {
        //
        // GET: /TestReport/
        public ActionResult frmTestReport()
        {
            return View();
        }

        public ActionResult frmTestAspxForm()
        {
            return View();
        }
	}
}