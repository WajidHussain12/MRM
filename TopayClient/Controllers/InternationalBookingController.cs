using DAL;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Xml;
using System.Xml.Serialization;
using Twilio.TwiML;

namespace TopayClient.Controllers
{
    public class InternationalBookingController : Controller
    {
        InternationalBookingHelper InternationalBookingRepo = new InternationalBookingHelper();
        
        // GET: InternationalBooking
        public ActionResult Index()
        {
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                var city = Session["ctid"].ToString();
                ViewBag.CityId = city;
                return View();
            }
        }

        public JsonResult getClient(string ClientId)
        {
            var city = Session["ctid"].ToString();
            ViewBag.CityId = city;
            var rs = InternationalBookingRepo.GetClientById(ClientId, city);
            string JSONString = string.Empty;
            JSONString = JsonConvert.SerializeObject(rs);
            return Json(rs, JsonRequestBehavior.AllowGet);
            //return new ContentResult { Content = JSONString, ContentType = "application/json" };
        }

        public JsonResult getShipmentType()
        {
            var rs = InternationalBookingRepo.getShipmentType();
            return Json(rs.Result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult getConsigneeCountry()
        {
            var rs = InternationalBookingRepo.getConsigneeCountry();
            return Json(rs.Result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult getConsigneeCity(string CountryCode)
        {
            var rs = InternationalBookingRepo.getConsigneeCity(CountryCode);
            return Json(rs.Result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult getInvoiceType()
        {
            var rs = InternationalBookingRepo.getInvoiceTypes();
            return Json(rs.Result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult getDollarToPKRRates()
        {
            var rs = InternationalBookingRepo.getDollarToPKRRates();
            return Json(rs.Result, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult SaveInvoiceData(List<InvoiceModel> invoiceModel) 
        {
            var rs = InternationalBookingRepo.SaveInvoiceData(invoiceModel);
            return Json(rs.Result, JsonRequestBehavior.AllowGet);
        }
        
        
        [HttpPost]
        public JsonResult SaveInternationalBooking(InternationalShipmentDetailModel internationalShipmentModel) 
        {
            var user = Convert.ToInt32(Session["userId"]);
            var rs = InternationalBookingRepo.InsertInternationalBooking(internationalShipmentModel,user);
            return Json(rs.Result, JsonRequestBehavior.AllowGet);
        }

        
    }
}