using DAL;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace TopayClient.Controllers
{
    public class ShipperAdviceController : Controller
    {
        ShipperAdviseHelper ShipperAdvise = new ShipperAdviseHelper();
        // GET: ShipperAdvise
        public ActionResult Index()
        {
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                ViewBag.UserId = Convert.ToInt32(Session["userId"]);
                ViewBag.CityId = Session["ctid"].ToString();
                UsersHelper u = new UsersHelper();
                var user = u.getAllMrmUsers();
                var userdata = user.Where(t => t.Userid == ViewBag.UserId).ToList();
                ViewBag.Username = userdata;

                return View();


            }
        }

        public JsonResult GetShipperAdviseGridByAccountNumber(int AccountNo, string AccountName)
        {
            
            var rs = ShipperAdvise.GetShipperAdviseGridByAccountNumber(AccountNo);
            string JSONString = string.Empty;
            JSONString = JsonConvert.SerializeObject(rs.Result);
            return Json(rs, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult SaveShipperAdvise(ShipperAdviseUpdateModel ShipperAdviseModel)
        {
            var rs = ShipperAdvise.SaveShipperAdvise(ShipperAdviseModel);
            return Json(rs.Result, JsonRequestBehavior.AllowGet);
        }
    }
}