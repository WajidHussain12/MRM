using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace TopayClient.Controllers
{
    public class PagingController : Controller
    {
        ////BaseController b_cnt = new BaseController();

        //Cout Search Filter Rows (BookType)
        //public ActionResult TotalSearchRows(string filter, string filter_by, string search, string search_by, string type)
        //{
        //    TopayHelper t = new TopayHelper();
        //    int rows;

        //    var userid = Session["userId"].ToString();
        //    var roleid = Session["roleid"].ToString();

        //    if (userid != null)
        //    {

        //        rows = t.totalSearchRows(filter, filter_by, search, search_by, userid, roleid, type);

        //        var jsonResult = Json(rows, JsonRequestBehavior.AllowGet);
        //        jsonResult.MaxJsonLength = int.MaxValue;
        //        return jsonResult;
        //    }
        //    else
        //    {
        //        return RedirectToAction("Login", "Users");
        //    }

        //}


        //public ActionResult FilterSearch(string filter, string filter_by, string search, string search_by, int CurrentPage, string type)
        //{
        //    TopayHelper t = new TopayHelper();

        //    var userid = Session["userId"].ToString();
        //    var roleid = Session["roleid"].ToString();

        //    if (userid != null)
        //    {
        //       var result = t.filterSearch(filter, filter_by, search, search_by, userid, roleid, CurrentPage, type);
        //        var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
        //        jsonResult.MaxJsonLength = int.MaxValue;
        //        return jsonResult;

        //    }
        //    else
        //    {
        //        return RedirectToAction("Login", "Users");
        //    }

        //}


        //Cout Search Filter Rows (COD)
        public ActionResult TotalCodRows(string filter, string filter_by, string search)
        {
            CODHelper b = new CODHelper();
            int rows;

            var userid = Session["userId"].ToString();
            //var roleid = Session["roleid"].ToString();
            //var usertype = Session["usertype"].ToString();
            //var expid = Session["expressid"].ToString();

            if (userid != null)
            {
                rows = b.totalCodRows(filter, filter_by, search);

                var jsonResult = Json(rows, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            else
            {
                return RedirectToAction("Login", "Users");
            }

        }


        public ActionResult FilterSearchCod(string filter, string filter_by, string search, int CurrentPage)
        {
            CODHelper b = new CODHelper();

            var userid = Session["userId"].ToString();
            //var roleid = Session["roleid"].ToString();
            //var usertype = Session["usertype"].ToString();
            //var expid = Session["expressid"].ToString();

            if (userid != null)
            {
                List<COD> lst = new List<COD>();
                lst = b.filterSearchCod(filter, filter_by, search, CurrentPage);

                var jsonResult = Json(lst, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;

            }
            else
            {
                return RedirectToAction("Login", "Users");
            }

        }


        //New Order Detail
        public ActionResult TotalLoveLineRows(string filter, string filter_by, string search)
        {
            LovelineHelper lh = new LovelineHelper();
            int rows;

            var userid = Session["userId"].ToString();
            //var roleid = Session["roleid"].ToString();
            //var usertype = Session["usertype"].ToString();
            //var expid = Session["expressid"].ToString();
            
            //var ctids = Session["cityId"];
            //var str_ctids = String.Join(",", ctids);
            
            if (userid != null)
            {
                rows = lh.totalLovelineRows(filter, filter_by, search);

                var jsonResult = Json(rows, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            else
            {
                return RedirectToAction("Login", "Users");
            }

        }

        public ActionResult FilterSearchLoveLine(string filter, string filter_by, string search, int CurrentPage)
        {
            LovelineHelper lh = new LovelineHelper();

            var userid = Session["userId"].ToString();
            //var roleid = Session["roleid"].ToString();
            //var usertype = Session["usertype"].ToString();
            //var expid = Session["expressid"].ToString();

            if (userid != null)
            {
                List<LoveLine> lst = new List<LoveLine>();
                lst = lh.filterSearchLoveline(filter, filter_by, search, CurrentPage);

                var jsonResult = Json(lst, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;

            }
            else
            {
                return RedirectToAction("Login", "Users");
            }

        }




        //Order Delivered Detail
        public ActionResult TotalOrderDeliveredRows(string filter, string filter_by, string search)
        {
            LovelineHelper lh = new LovelineHelper();
            int rows;

            var userid = Session["userId"].ToString();
            //var roleid = Session["roleid"].ToString();
            //var usertype = Session["usertype"].ToString();
            //var expid = Session["expressid"].ToString();

            if (userid != null)
            {
                rows = lh.totalOrderDeliveredRows(filter, filter_by, search);

                var jsonResult = Json(rows, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            else
            {
                return RedirectToAction("Login", "Users");
            }

        }


        public ActionResult FilterSearchOrderDelivered(string filter, string filter_by, string search, int CurrentPage)
        {
            LovelineHelper lh = new LovelineHelper();

            var userid = Session["userId"].ToString();
            //var roleid = Session["roleid"].ToString();
            //var usertype = Session["usertype"].ToString();
            //var expid = Session["expressid"].ToString();

            if (userid != null)
            {
                List<LoveLine> lst = new List<LoveLine>();
                lst = lh.filterSearchOrderDelivered(filter, filter_by, search, CurrentPage);

                var jsonResult = Json(lst, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;

            }
            else
            {
                return RedirectToAction("Login", "Users");
            }

        }




        public ActionResult FilterSearchLoveLineProducts(string filter, string filter_by, string search)
        {
            LovelineHelper lh = new LovelineHelper();

            var userid = Session["userId"].ToString();
            //var roleid = Session["roleid"].ToString();
            //var usertype = Session["usertype"].ToString();
            //var expid = Session["expressid"].ToString();

            if (userid != null)
            {
                // List<LoveLine> lst = new List<LoveLine>();
                var lst = lh.filterSearchLovelineProducts(filter, filter_by, search);

                var jsonResult = Json(lst, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;

            }
            else
            {
                return RedirectToAction("Login", "Users");
            }

        }


	}
}