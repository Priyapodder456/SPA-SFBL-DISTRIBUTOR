using CompulsoryLimb;
using CompulsoryLimb.Thread;
using SPAs.DAL.Common;
using SPAs.DAL.Gateway;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SPAs.Controllers
{
    public class HomeController : Controller
    {
        RetrivedData retrivedData = new RetrivedData();
    
        DefaultDAO defaultDAO = new DefaultDAO();
        BaseModel model = new BaseModel();
        DistributorModel distributorModel = new DistributorModel();
        DBConnection dbConnection = new DBConnection();

       public ActionResult frmHome()
        {
            Session["FormName"] = "Home";
            Session["Preview"] = "Preview";
            return View();
        }


         [HttpGet]
        public ActionResult LoadMenu(int? id)
        {
            var nodes = GetMenuItemDataTable(Session["RoleID"].ToString());
            return Json(nodes, JsonRequestBehavior.AllowGet);
        }
        public List<MenuItemView> GetMenuItemDataTable(string UserID)
        {
            List<MenuItemView> listMenuItemViews = new List<MenuItemView>();
            string Qry = " Select m.MENU_ID,m.SCREEN_CODE,m.MENU_NAME,NVL(m.PARENT_ID,0) PARENT_ID,m.ROLE_ID,m.IS_ACTIVE,d.URL,d.SCREEN_NAME " +
                         " From SA_MENU m,SA_SCREEN d Where m.SCREEN_CODE=d.SCREEN_CODE AND m.IS_ACTIVE='True' AND m.ROLE_ID='" + Session["RoleID"].ToString() + "' Order by MENU_ID";

            //SA_MENU_RPT_SVR
            DataTable dt = retrivedData.GetDataTable(dbConnection.StringRead(), Qry);

            for (int i = 0; i < dt.Rows.Count; i++)
            {
         

                //string ReportRootURL = @"http://103.147.56.56:80/";
               // string ReportRootURL = @"http://103.147.56.56:80/LoginRegistration/CheckUserURL?UserID=NorthGroup&Password=NorthGroup1277";
                string ReportRootURL = @"http://103.147.56.56:80/LoginRegistration/CheckUserURL?UserID=" + Session["UserID"] + "&Password=" + Session["Password"] + "";
                 
                MenuItemView menuItemView = new MenuItemView();
         
                menuItemView.MenuID = Convert.ToInt64(dt.Rows[i]["MENU_ID"].ToString());
                menuItemView.MenuName = dt.Rows[i]["MENU_NAME"].ToString();
                menuItemView.ParentID = Convert.ToInt64(dt.Rows[i]["PARENT_ID"].ToString()) == 0 ? default(Int64?) : Convert.ToInt64(dt.Rows[i]["PARENT_ID"].ToString());
                //if (menuItemView.ParentID == 10009)
                //{
                //    //menuItemView.FormURL = ReportRootURL + "/" + dt.Rows[i]["URL"].ToString().Substring(3) + "/" + dt.Rows[i]["URL"].ToString();
                //    menuItemView.FormURL = ReportRootURL;
                //}
                //else
                //{
                //    menuItemView.FormURL = "" + "/" + dt.Rows[i]["URL"].ToString().Substring(3) + "/" + dt.Rows[i]["URL"].ToString();
                //}

               menuItemView.FormURL = "" + "/" + dt.Rows[i]["URL"].ToString().Substring(3) + "/" + dt.Rows[i]["URL"].ToString();

                listMenuItemViews.Add(menuItemView);
            }

            List<MenuItemView> parentMenuTree = GetMenuTreeList(listMenuItemViews, null);
            return parentMenuTree.ToList();
        }

        public List<MenuItemView> GetMenuTreeList(List<MenuItemView> list, Int64? parentID)
        {
            return list.Where(x => x.ParentID == parentID).Select(x => new MenuItemView()
            {
                MenuID = x.MenuID,
                MenuName = x.MenuName,
                ParentID = x.ParentID,
                FormURL = x.FormURL,
                MenuItemList = GetMenuTreeList(list, x.MenuID)
            }).ToList();
        }


        [HttpPost]
        public ActionResult GetForm(string FormName)
        {
            FormName = (FormName == null || FormName == "") ? "Home" : FormName;
            var Data = FormName;
            Session["FormName"] = FormName;
            return Json(Data, JsonRequestBehavior.AllowGet);
        }
         
         
         

    }
    public class MenuItemView
    {
        public Int64? MenuID { get; set; }
        public string MenuName { get; set; }
        public Int64? ParentID { get; set; }
        public string FormURL { get; set; }
        //public bool HasChild { get; set; }
        public IList<MenuItemView> MenuItemList { get; set; }

    }


}