using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace TopayClient.Controllers
{
    public class HomeController : Controller
    {

        static int UserId = 0;
        public ActionResult Index()
        {
            //ViewBag.beforeweek = DateTimeExtensions.AddWeek(DateTime.Now, -1);
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            UserId = Convert.ToInt32(Session["userId"]);
            return View();
        }

        public ActionResult LeopardsHome()
        {
            return View();
        }


        //public static DateTime AddWeek(this DateTime dateTime, int count)
        //{
        //    return dateTime.AddDays(7 * count);
        //}


        public JsonResult getDashBoardSummery(string Dfrom, string Dto, string ClientId)
        {
            try
            {

                DAL.CardHelper bh = new CardHelper();
                var data = bh.getDashBoardReport(Dfrom, Dto, ClientId, UserId);
                return Json(data, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public ActionResult ExpressCenter()
        {
            //List<Role> lstPerms = ViewBag.lstPerms;
            // string currentUrl = "/Home/ExpressCenter";

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                ViewBag.Title = "Home - Express Center";
                return View();
            }


        }


        public ActionResult Error()
        {
            return PartialView("Error");
        }



	}

    public static class DateTimeExtensions
    {

        public static DateTime AddWeek(this DateTime dateTime, int count)
        {
            return dateTime.AddDays(7 * count);
        }
    }


}