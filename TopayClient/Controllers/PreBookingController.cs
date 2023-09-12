using CefSharp.Web;
using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace TopayClient.Controllers
{
    public class PreBookingController : Controller
    {


        CardHelper cd = new CardHelper();

        PreBooking pre = new PreBooking();
        // GET: PreBooking
        public ActionResult Index()
        {
            if(Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {

                Session["loaded_data"] = null;//Clear all loaded files

                //CityId = Session["ctid"].ToString();
                //Clients = cd.getClients(CityId);
                var cityList = cd.getAllCities();
                var shpList = cd.getAllShipmentTypes();
                var filesList = cd.getAllFiles();
                ViewBag.Destination = new SelectList(cityList, "City_Id", "City_Name");
                ViewBag.ShipmentType = new SelectList(shpList, "shipment_code_id", "shipment_type");
                ViewBag.Files = new SelectList(filesList, "FileId", "file_name");

                return View();
            }
        }



        
        //[HttpGet]
        //public async Task<ContentResult> LoadGridView()
        //{
        //    //cityId = user.CityId;
        //    string JSONString = string.Empty;
        //    var result = await pre.GetPreBooking();
        //    return Json(result. JsonRequestBehavior.AllowGet);

        //    JSONString = Newtonsoft.Json.JsonConvert.SerializeObject(result);
        //    return new ContentResult { Content = JSONString, ContentType = "application/json" };
        //}

        [HttpGet]
        public async Task<JsonResult> getEditByReferenceAsync(string Reference, string Cn)
        {
            var result = Session["result"] as List<PreBookingModel>;
            try
            {
                    var data = await pre.GetById(Reference,Cn);
                    if (data != null)
                    {
                      return Json(data, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json("", JsonRequestBehavior.AllowGet);
                    }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetRecordByCnNumber(string Cn)
        {
            PreBookingModel PreBookingModel = new PreBookingModel();
            List<PreBookingModel> list = new List<PreBookingModel>();
            //var result = Session["result"] as List<PreBookingModel>;
            try
            {
                var data = await pre.GetById(Cn);
                //list.Add(data);

                if (Session["result"] != null)
                {
                    var curData = (List<PreBookingModel>)Session["result"];
                    curData.Add(data);
                    Session["result"] = curData;
                }
                else
                {
                    list.Add(data);
                    Session["result"] = list;
                }

                //if (Cn !=null)
                //{
                //    list.Add(data);
                //}
                if (data != null)
                {
                    return Json(data, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json("", JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}