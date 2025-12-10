using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TopayClient.Models;

namespace TopayClient.Controllers
{
    public class ToPayController : Controller
    {
        //public ActionResult Billing(string CN)
        //{
        //    var ctid = Session["ctid"];
        //    var role = Session["roleid"].ToString();

        //    TopayHelper t = new TopayHelper();
        //    var result = t.getTopayBilling(CN);
        //    if (role == "9")
        //    {
        //        return Json(result, JsonRequestBehavior.AllowGet);
        //    }
        //    else
        //    {
        //        if (result.From_City.ToString() == ctid.ToString())
        //        {
        //            return Json(result, JsonRequestBehavior.AllowGet);
        //        }
        //        else
        //        {
        //            return Json("NotFound", JsonRequestBehavior.AllowGet);
        //        }
        //    }

        //}


        public ActionResult GetReasons(string search)
        {
            TopayHelper tp = new TopayHelper();
            var rsnList = tp.getTopayReasons();
            if (!string.IsNullOrEmpty(search))
            {
                rsnList = rsnList.Where(r => r.Reason.ToLower().Contains(search.ToLower())).ToList();
            }
            return Json(rsnList, JsonRequestBehavior.AllowGet);
        }

        public ActionResult FillClientsByStationId(string StationId)
        {
            TopayHelper t = new TopayHelper();
            var clientList = t.getToPayClients(StationId).ToList();

            Session["reg_clnt"] = null;
            Session["reg_clnt"] = clientList;

            var jsonResult = Json(clientList, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;

            //return Json("ok", JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetRemoteClients(string sch)
        {

            List<Client> lst = null;
            if (Session["reg_clnt"] != null)
            {
                lst = (List<Client>)Session["reg_clnt"];
            }

            //Dictionary<string, string> dictClient = new Dictionary<string, string>();
            //foreach (var item in lst)
            //{
            //    dictClient.Add(item.Clnt_Id.PadLeft(6, '0'), item.Clnt_Name.Trim());
            //}

            List<Select2DTO> ClientList = new List<Select2DTO>();

            if ((lst != null) && (!(string.IsNullOrEmpty(sch) || string.IsNullOrWhiteSpace(sch))))
            {
                lst = lst.Where(x => x.Clnt_Name.ToLower().Contains(sch.ToLower()) || x.Clnt_Id.Contains(sch)).ToList();

                Select2DTO singleClient;
                foreach (var item in lst.Take(10))
                {
                    singleClient = new Select2DTO();
                    singleClient.id = item.Clnt_Id;
                    singleClient.text = item.Clnt_Name;
                    ClientList.Add(singleClient);
                }

            }

            return Json(new { items = ClientList }, JsonRequestBehavior.AllowGet);
        }



        public ActionResult Clients(string login_ctid)
        {
            var ctid = Session["ctid"].ToString();
            var roleid = Session["roleid"].ToString();
            TopayHelper t = new TopayHelper();
            var clientList = t.getToPayClients(login_ctid).ToList();
            //clientList = clientList.Where(x => x.CityId == login_ctid).ToList();
            var jsonResult = Json(clientList, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;

        }

        public ActionResult Cities()
        {
            var ctid = Session["ctid"].ToString();
            TopayHelper t = new TopayHelper();
            var citiesList = t.getToPayCities().ToList();
            //List<int> ct_ids = (List<int>)Session["cityId"];
            //citiesList = citiesList.Where(x => ct_ids.Contains(Convert.ToInt32(x.CityId))).ToList();
            var jsonResult = Json(citiesList, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;

        }


        public ActionResult PickupCities()
        {
            var ctid = Session["ctid"].ToString();
            TopayHelper t = new TopayHelper();
            var citiesList = t.getToPayCities().ToList();
            //citiesList = citiesList.Where(x=>x.Leopards_Zone != "PEW ZONE" && x.Leopards_Zone != "UET").ToList();
            var jsonResult = Json(citiesList, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;

        }


        public ActionResult isCNAvailable(string cn)
        {
            TopayHelper t = new TopayHelper();
            var cn_num = t.isCNAvailable(cn).ToList();
            var cnum = !cn_num.Any(x => x.CN_Number == cn);
            return Json(cnum, JsonRequestBehavior.AllowGet);  //returns bool result
        }


        // Get Barcode for Topay Post - (admin only)
        public ActionResult getCityBarcode(string ctid)
        {
            TopayHelper t = new TopayHelper();
            var lst = t.getBarcode();
            var result = lst.Where(x => x.City_Id == ctid).FirstOrDefault();

            //if (ctid == "01171") //raiwind
            //{
            //    return Json("LE", JsonRequestBehavior.AllowGet);
            //}
            //else 
            if (result != null)
            {
                return Json(result.Barcode.ToString(), JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json("NoBarcode", JsonRequestBehavior.AllowGet);
            }

        }


        //For resending email
        public ActionResult GetTopayRequest(string reqid, string date_from, string date_to)
        {
            TopayHelper t = new TopayHelper();
            var lst = t.getAllTopayRequests("", "", "", date_from, date_to).ToList();
            var topay = lst.Where(x => x.Req_Id == reqid).FirstOrDefault();
            return Json(topay, JsonRequestBehavior.AllowGet);  //returns bool result
        }


        //
        // GET: /ToPay/
        public ActionResult Index()
        {
            string currentUrl = "/ToPay/Index";

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                foreach (var item in (List<Role>)Session["Permissions"])
                {
                    if (item.Url == currentUrl)
                    {
                        ViewBag.Title = "Topay List - ToPay";
                        return View();
                    }
                }
                return RedirectToAction("Error", "Home");
                //return Json("UnAuthorized", JsonRequestBehavior.AllowGet);
            }
        }



        public ActionResult Reason()
        {
            string currentUrl = "/ToPay/Reason";

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                foreach (var item in (List<Role>)Session["Permissions"])
                {
                    if (item.Url == currentUrl)
                    {
                        ViewBag.Title = "Add Reason - ToPay";
                        return View();
                    }
                }
                return RedirectToAction("Error", "Home");
                //return Json("UnAuthorized", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult AddReason(string reason)
        {
            //List<Role> lstPerms = ViewBag.lstPerms;
            //string currentUrl = "/ToPay/AddReason";

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                TopayHelper t = new TopayHelper();

                if (!string.IsNullOrEmpty(reason))
                {
                    try
                    {
                        t.addNewReason(reason);
                        return Content("success");
                    }
                    catch (Exception ex)
                    {
                        return Content(ex.Message.ToString());
                    }
                }
                else
                {
                    return Content("empty");
                }
            }

        }



        [HttpPost]
        public ActionResult UpdateReason(string reason_id, string reason)
        {
            //List<Role> lstPerms = ViewBag.lstPerms;
            //string currentUrl = "/ToPay/AddReason";

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                TopayHelper t = new TopayHelper();

                if (!string.IsNullOrEmpty(reason))
                {
                    try
                    {
                        t.updateReason(reason_id, reason);
                        return Content("success");
                    }
                    catch (Exception ex)
                    {
                        return Content(ex.Message.ToString());
                    }
                }
                else
                {
                    return Content("empty");
                }
            }

        }


        //Get TempTopayPostings
        public ActionResult GetTempTopayPostings(string Req_Id)
        {
            TopayHelper t = new TopayHelper();
            var lst = t.getTempTopayPostings(Req_Id).ToList();
            return Json(lst, JsonRequestBehavior.AllowGet);  //returns bool result
        }



        //Adding tempory topay posts
        [HttpPost]
        public ActionResult AddTempTopayPost(ToPay tp)
        {
            //List<Role> lstPerms = ViewBag.lstPerms;
            //string currentUrl = "/ToPay/AddReason";

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                TopayHelper t = new TopayHelper();

                if (!string.IsNullOrEmpty(tp.Req_Id))
                {
                    try
                    {
                        var result = t.AddTempTopayPost(tp);
                        if (result == true)
                        {
                            return Json("success", JsonRequestBehavior.AllowGet);
                        }
                        else
                        {
                            return Json("Updation failed", JsonRequestBehavior.AllowGet);
                        }

                    }
                    catch (Exception ex)
                    {
                        return Json(ex.Message.ToString(), JsonRequestBehavior.AllowGet);
                    }
                }
                else
                {
                    return Json("Updation failed", JsonRequestBehavior.AllowGet);
                }
            }

        }


        public ActionResult GetByRequestId(string ReqId)
        {
            TopayHelper tp = new TopayHelper();

            var result = tp.getTopayByRequestId(ReqId);

            var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }


        public ActionResult TopayList(string filter, string filter_by, string search, string search_by, string type, string date_from, string date_to)
        {
            TopayHelper tp = new TopayHelper();
            List<ToPay> result = null;
            if (type == "1")
            {
                //all pending & new
                result = tp.getAllTopayRequests(filter, filter_by, search, date_from, date_to).ToList();
            }
            else if (type == "3")
            {
                //only pending
                result = tp.getPendingTopayList(filter, filter_by, search).ToList();
            }
            else if (type == "2")
            {
                //only topaybilling request
                result = tp.getTopayBillingList(filter, filter_by, search, date_from, date_to).ToList();
            }
            else if (type == "4")
            {
                //only topaybilling request
                result = tp.getTopayBillingListCnNumberWise(filter_by, search).ToList();
            }

            List<int> ct_ids = (List<int>)Session["cityId"];
            result = result.Where(x => ct_ids.Contains(Convert.ToInt32(x.Req_FromCity)) || ct_ids.Contains(Convert.ToInt32(x.Req_ToCity)) || ct_ids.Contains(Convert.ToInt32(x.Pickup_Cityid))).ToList();

            var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }


        public ActionResult TopayRequest()
        {
            string currentUrl = "/ToPay/TopayRequest";

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                foreach (var item in (List<Role>)Session["Permissions"])
                {
                    if (item.Url == currentUrl)
                    {
                        TopayHelper t = new TopayHelper();
                        TopayModel topay = new TopayModel();
                        var ctid = Session["ctid"].ToString();

                        //////List<int> ct_ids = (List<int>)Session["cityId"];

                        //var citiesList = t.getToPayCities().ToList();
                        //////citiesList = citiesList.Where(x => ct_ids.Contains(x.City_Id)).ToList();
                        //ViewBag.Cities = new SelectList(citiesList, "CityId", "City_name");

                        //////List<string> ctids = ct_ids.ConvertAll<string>(x => x.ToString());  //converting 'int' to 'string' 

                        //var clientList = t.getToPayClients(ctid).ToList();
                        //////clientList = clientList.Where(x => ct_ids.Contains(x.City_Id)).ToList();
                        //clientList = clientList.Where(x => x.CityId == ctid).ToList();
                        //ViewBag.Clients = new SelectList(clientList, "Clnt_Id", "Clnt_Name");

                        var shpList = t.getAllShipmentsTypes();
                        shpList = shpList.Where(x => x.shipment_code_id == 1 || x.shipment_code_id == 2 || x.shipment_code_id == 3 || x.shipment_code_id == 8).ToList();
                        ViewBag.Shipment = new SelectList(shpList, "shipment_code_id", "shipment_type");

                        ////topay.cityList = citiesList;
                        ////topay.clntList = clientList;


                        ViewBag.Title = "ToPay Request - ToPay";
                        return View();
                    }
                }
                return RedirectToAction("Error", "Home");
                //return Json("UnAuthorized", JsonRequestBehavior.AllowGet);
            }

        }




        public ActionResult CNDetail(string CN)
        {
            //List<Role> lstPerms = ViewBag.lstPerms;
            //string currentUrl = "/BookingDetail/CNDetail";

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                TopayHelper b = new TopayHelper();
                var bklist = b.getByCNNumber(CN);
                return View(bklist);
            }

        }




        public ActionResult PendingList()
        {
            string currentUrl = "/ToPay/PendingList";

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                foreach (var item in (List<Role>)Session["Permissions"])
                {
                    if (item.Url == currentUrl)
                    {
                        ViewBag.Title = "Pending Request - ToPay";
                        return View();
                    }
                }
                return RedirectToAction("Error", "Home");
            }

        }


        //public ActionResult TopayRequestList(List<ToPayRequest> topay)
        //{
        //    //string currentUrl = "/ToPay/TopayRequestList";
        //    if (topay != null)
        //    {
        //        if (Session["userId"] == null)
        //        {
        //            return RedirectToAction("Login", "Users");
        //        }
        //        else
        //        {
        //            TopayHelper t = new TopayHelper();
        //            //var ctid = Session["ctid"].ToString();
        //            var roleid = Session["roleId"].ToString();
        //            var clientNo = Session["userEmpNo"].ToString();
        //            List<int> ct_ids = (List<int>)Session["cityId"];
        //            var citiesList = t.getToPayCities().ToList();
        //            //citiesList = citiesList.Where(x => ct_ids.Contains(Convert.ToInt32(x.CityId))).ToList();

        //            List<ToPayRequest> result = new List<ToPayRequest>();

        //            // Role 14 = Topay Client
        //            if (roleid == "14")
        //            {
        //                // result = topay.Where(x => x.Client == "EXPEDITORS INTERNATIONAL PAKISTAN (PVT) LIMITED").ToList();
        //                result = topay.Where(x => Convert.ToInt32(x.Client_Id) == Convert.ToInt32(clientNo)).ToList();
        //            }
        //            else
        //            {
        //                result = topay.Where(x => ct_ids.Contains(Convert.ToInt32(x.Req_FromCity)) || ct_ids.Contains(Convert.ToInt32(x.Req_ToCity))).ToList();
        //            }

        //            ViewBag.Title = "ToPay Request - ToPay";
        //            return Json(result, JsonRequestBehavior.AllowGet);
        //        }
        //    }
        //    else
        //    {
        //        return Json("NotFound", JsonRequestBehavior.AllowGet);
        //    }

        //}


        //Edit requests
        public ActionResult EditRequest(ToPay topay)
        {
            string currentUrl = "/ToPay/EditRequest";

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                foreach (var item in (List<Role>)Session["Permissions"])
                {
                    if (item.Url == currentUrl)
                    {
                        TopayHelper t = new TopayHelper();
                        //var result = t.getTopayById(Convert.ToInt32(topay.req_id)).FirstOrDefault();
                        //List<int> ct_ids = (List<int>)Session["cityId"];
                        var ctid = Session["ctid"].ToString();

                        var citiesList = t.getToPayCities().ToList();
                        ViewBag.LoginCity = new SelectList(citiesList, "CityId", "City_name", topay.Req_FromCity);
                        ViewBag.Cities = new SelectList(citiesList, "CityId", "City_name", topay.Req_ToCity);

                        var clientList = t.getToPayClients(topay.Req_FromCity).ToList();
                        //clientList = clientList.Where(x => x.CityId == topay.Req_FromCity).ToList();
                        ViewBag.Clients = new SelectList(clientList, "Clnt_Id", "Clnt_Name", topay.Req_Client);

                        var shpList = t.getAllShipmentsTypes();
                        shpList = shpList.Where(x => x.shipment_code_id == 1 || x.shipment_code_id == 2 || x.shipment_code_id == 3 || x.shipment_code_id == 8).ToList();
                        ViewBag.Shipment = new SelectList(shpList, "shipment_code_id", "shipment_type", topay.Shipment_Type_Id);

                        ViewBag.Title = "Edit ToPay Request - ToPay";
                        return View(topay);
                    }
                }
                return Json("UnAuthorized", JsonRequestBehavior.AllowGet);
            }

        }



        public ActionResult DeleteRequest(int reqid)
        {
            string currentUrl = "/ToPay/DeleteRequest";

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                foreach (var item in (List<Role>)Session["Permissions"])
                {
                    if (item.Url == currentUrl)
                    {
                        TopayHelper t = new TopayHelper();

                        var usrid = Session["userId"].ToString();

                        var result = t.deleteTopayRequest(reqid, usrid);

                        ////var result = t.getTopayById(Convert.ToInt32(topay.req_id)).FirstOrDefault();
                        ////List<int> ct_ids = (List<int>)Session["cityId"];
                        //var ctid = Session["ctid"].ToString();


                        //var citiesList = t.getToPayCities().ToList();
                        //ViewBag.Cities = new SelectList(citiesList, "CityId", "City_name", topay.Req_ToCity);

                        //var clientList = t.getToPayClients(ctid).ToList();
                        //ViewBag.Clients = new SelectList(clientList, "Clnt_Id", "Clnt_Name", topay.Req_Client);

                        //var shpList = t.getAllShipmentsTypes();
                        //shpList = shpList.Where(x => x.shipment_code_id == 1 || x.shipment_code_id == 2 || x.shipment_code_id == 3 || x.shipment_code_id == 8).ToList();
                        //ViewBag.Shipment = new SelectList(shpList, "shipment_code_id", "shipment_type", topay.Shipment_Type_Id);

                        //ViewBag.Title = "Edit ToPay Request - ToPay";

                        return Json(result, JsonRequestBehavior.AllowGet);
                    }
                }
                return Json("UnAuthorized", JsonRequestBehavior.AllowGet);
            }

        }



        public ActionResult TopayResponse(ToPay topay)
        {
            string currentUrl = "/ToPay/TopayResponse";

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                foreach (var item in (List<Role>)Session["Permissions"])
                {
                    if (item.Url == currentUrl)
                    {
                        TopayHelper t = new TopayHelper();
                        var ctid = Session["ctid"].ToString();

                        var shpList = t.getAllShipmentsTypes();
                        shpList = shpList.Where(x => x.shipment_code_id == 1 || x.shipment_code_id == 2 || x.shipment_code_id == 3 || x.shipment_code_id == 8).ToList();
                        ViewBag.Shipment = new SelectList(shpList, "shipment_code_id", "shipment_type", topay.Shipment_Type_Id);

                        var clientList = t.getToPayClients(topay.Req_FromCity).ToList();
                        clientList = clientList.Where(x => x.Clnt_Id == topay.Req_Client).ToList();
                        ViewBag.Clients = new SelectList(clientList, "Clnt_Id", "Clnt_Name", topay.Req_Client);

                        var citiesList = t.getToPayCities().ToList();
                        var from_ctid = citiesList.Where(x => x.CityId == topay.Req_FromCity).FirstOrDefault();
                        var pup_ctid = citiesList.Where(x => x.CityId == topay.Req_ToCity).FirstOrDefault();
                        topay.From_City = from_ctid.City_Name.ToString();
                        //topay.To_City = pup_ctid.City_Name.ToString();
                        topay.Pickup_Cityid = topay.Req_ToCity;
                        topay.Pickup_City = pup_ctid.City_Name.ToString();
                        //citiesList = citiesList.Where(x => ct_ids.Contains(x.City_Id)).ToList(); Req_FromCity                     
                        //ViewBag.Cities = new SelectList(citiesList, "CityId", "City_name", topay.Req_ToCity);

                        ViewBag.Title = "Topay Response - ToPay";
                        return View(topay);
                    }
                }
                return Json("UnAuthorized", JsonRequestBehavior.AllowGet);
            }

        }


        //Change PENDING status of topay request
        public ActionResult PendingRequest(ToPay topay)
        {
            string currentUrl = "/ToPay/PendingRequest";

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                foreach (var item in (List<Role>)Session["Permissions"])
                {
                    if (item.Url == currentUrl)
                    {
                        TopayHelper t = new TopayHelper();
                        //var result = t.getTopayById(Convert.ToInt32(topay.req_id)).FirstOrDefault();
                        //List<int> ct_ids = (List<int>)Session["cityId"];
                        var ctid = Session["ctid"].ToString();

                        var citiesList = t.getToPayCities().ToList();

                        var loginCity = citiesList.Where(x => x.CityId == topay.Req_FromCity).ToList();
                        ViewBag.LoginCity = new SelectList(loginCity, "CityId", "City_name", topay.Req_FromCity);

                        var destCity = citiesList.Where(x => x.CityId == topay.Req_ToCity).ToList();
                        ViewBag.DestCities = new SelectList(destCity, "CityId", "City_name", topay.Req_ToCity);

                        var clientList = t.getToPayClients(topay.Req_FromCity).ToList();
                        clientList = clientList.Where(x => x.CityId == topay.Req_FromCity && x.Clnt_Id == topay.Req_Client).ToList();
                        ViewBag.Clients = new SelectList(clientList, "Clnt_Id", "Clnt_Name", topay.Req_Client);

                        var shpList = t.getAllShipmentsTypes();
                        shpList = shpList.Where(x => x.shipment_code_id == 1 || x.shipment_code_id == 2 || x.shipment_code_id == 3 || x.shipment_code_id == 8).ToList();
                        ViewBag.Shipment = new SelectList(shpList, "shipment_code_id", "shipment_type", topay.Shipment_Type_Id);

                        var reasonList = t.getTopayReasons();
                        ViewBag.Reason = new SelectList(reasonList, "Reason_id", "Reason");

                        ViewBag.Title = "Pending ToPay Request - ToPay";
                        return View(topay);
                    }
                }
                return Json("UnAuthorized", JsonRequestBehavior.AllowGet);
            }

        }



        [HttpPost]
        public ActionResult AddPendingRequest(ToPay tp)
        {
            //List<Role> lstPerms = ViewBag.lstPerms;
            //string currentUrl = "/ToPay/AddReason";

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                TopayHelper t = new TopayHelper();

                if (!string.IsNullOrEmpty(tp.Req_Id))
                {
                    try
                    {
                        var result = t.insertPendingRequest(tp);
                        if (result == true)
                        {
                            return Json("success", JsonRequestBehavior.AllowGet);
                        }
                        else
                        {
                            return Json("Updation failed", JsonRequestBehavior.AllowGet);
                        }

                    }
                    catch (Exception ex)
                    {
                        return Json(ex.Message.ToString(), JsonRequestBehavior.AllowGet);
                    }
                }
                else
                {
                    return Json("Updation failed", JsonRequestBehavior.AllowGet);
                }
            }

        }




        public ActionResult TopayPost()
        {
            string currentUrl = "/ToPay/TopayPost";

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                foreach (var item in (List<Role>)Session["Permissions"])
                {
                    if (item.Url == currentUrl)
                    {
                        ViewBag.Title = "Search Topay Post - ToPay";
                        return View();
                    }
                }
                return RedirectToAction("Error", "Home");
                //return Json("UnAuthorized", JsonRequestBehavior.AllowGet);
            }

        }


        //delete temp posting by cn
        public ActionResult DeleteTempPostingByCN(ToPay model)
        {
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                TopayHelper th = new TopayHelper();

                var result = th.DeleteTempPostingByCN(model);

                return Json(result, JsonRequestBehavior.AllowGet);
            }

        }



        //delete all temp posting after saving data
        public ActionResult DeleteAllTempPosting(ToPay model)
        {
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                TopayHelper th = new TopayHelper();

                var result = th.DeleteAllTempPosting(model);

                return Json(result, JsonRequestBehavior.AllowGet);
            }

        }



        public ActionResult PostEdit(ToPay topay)
        {
            string currentUrl = "/ToPay/PostEdit";

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                foreach (var item in (List<Role>)Session["Permissions"])
                {
                    if (item.Url == currentUrl)
                    {
                        TopayHelper t = new TopayHelper();
                        var ctid = Session["ctid"].ToString();
                        var role = Session["roleid"].ToString();

                        var shpList = t.getAllShipmentsTypes();
                        shpList = shpList.Where(x => x.shipment_code_id == 1 || x.shipment_code_id == 2 || x.shipment_code_id == 3 || x.shipment_code_id == 8).ToList();
                        ViewBag.Shipment = new SelectList(shpList, "shipment_code_id", "shipment_type", topay.Shipment_Type_Id);

                        var clientList = t.getToPayClients(topay.Station_Id).ToList();
                        clientList = clientList.Where(x => x.Clnt_Id.ToString() == topay.Client_Id.ToString()).ToList();
                        ViewBag.Clients = new SelectList(clientList, "Clnt_Id", "Clnt_Name", topay.Client_Id);


                        var citiesList = t.getToPayCities().ToList();
                        //citiesList = citiesList.Where(x => ct_ids.Contains(x.City_Id)).ToList();
                        ViewBag.Cities = new SelectList(citiesList, "CityId", "City_name", topay.To_City);

                        ViewBag.Title = "Post Edit - ToPay";
                        return View(topay);
                    }
                }
                return Json("UnAuthorized", JsonRequestBehavior.AllowGet);
            }

        }


        public ActionResult SendEmail(string from_ctid, string to_ctid, string to_city_email, string client, string service, string from_addrs, string to_addrs, string type)
        {
            //string currentUrl = "/ToPay/TopayPost";

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                TopayHelper t = new TopayHelper();
                var usr_email = Session["userEmail"].ToString();
                var from_ct = t.getCityEmail(from_ctid).FirstOrDefault();
                var to_ct = t.getCityEmail(to_ctid).FirstOrDefault();
                List<string> mTo = new List<string>();
                string m_subj;
                string m_msg;
                string result;

                //saving log for missing PICKUP email address
                if (to_ct == null || string.IsNullOrEmpty(to_ct.City_Email))
                {
                    result = "Pikup City email address missing";

                    EmailLog log = new EmailLog();
                    log.from_city = from_ctid;
                    log.to_city = to_ctid;
                    log.client = client;
                    log.email_msg = "Topay Request Form " + from_ctid.PadLeft(5, '0').ToString() + " TO " + to_ctid.PadLeft(5, '0').ToString();
                    log.created_by = Session["UserName"].ToString().ToUpper();
                    log.error_msg = "Pickup city email is missing - Email sent on " + to_city_email.PadLeft(5, '0').ToString();

                    t.addTopayEmailErrorLog(log);  //save email error log

                }
                //saving log for missing FROM CITY email address
                if (from_ct == null || string.IsNullOrEmpty(from_ct.City_Email))
                {
                    result = "From City email address missing";

                    EmailLog log = new EmailLog();
                    log.from_city = from_ctid;
                    log.to_city = to_ctid;
                    log.client = client;
                    log.email_msg = "Topay Request Form " + from_ctid.PadLeft(5, '0').ToString() + " TO " + to_ctid.PadLeft(5, '0').ToString();
                    log.created_by = Session["UserName"].ToString().ToUpper();
                    log.error_msg = result;

                    t.addTopayEmailErrorLog(log);  //save email error log
                }

                //Email To
                mTo.Add(from_ct.City_Email);
                mTo.Add(to_ct.City_Email);

                //Request Type
                if (type == "update")
                {
                    m_subj = "UPDATE - Request Form " + from_ct.City_Name + " To " + to_ct.City_Name;
                }
                else
                {
                    m_subj = "Topay Request Form " + from_ct.City_Name + " To " + to_ct.City_Name;
                }

                //Email body
                m_msg = "---REQUEST UPDATED--- \n\n";
                m_msg = m_msg + "Please Arrange Topay Pickup \n\n";
                m_msg = m_msg + "Client Name : " + client + " \n";
                m_msg = m_msg + "Mode Of Booking : " + service + " \n";
                m_msg = m_msg + "From Address/Contact Person : " + from_addrs + " \n";
                m_msg = m_msg + "To Address : " + to_addrs + " \n\n";
                m_msg = m_msg + "Regards, " + " \n";
                m_msg = m_msg + Session["UserName"].ToString().ToUpper() + " \n";

                try
                {
                    //mTo.Add("m.ayyub@leopardscourier.com");
                    //mTo.Add("m.ayyub@leopardscourier.com");
                    t.SendMail(from_ct.City_Email, mTo, m_subj, m_msg);
                    result = "success";
                }
                catch (Exception ex)
                {
                    result = ex.Message;

                    EmailLog log = new EmailLog();
                    log.from_city = from_ct.City_Name;
                    log.to_city = to_ct.City_Name;
                    log.client = client;
                    log.email_msg = "Topay Request Form " + from_ct.City_Email + " TO " + to_ct;
                    log.created_by = Session["UserName"].ToString().ToUpper();
                    log.error_msg = ex.Message;

                    t.addTopayEmailErrorLog(log);  //save email error log

                    return Json(result, JsonRequestBehavior.AllowGet);
                }

                return Json(result, JsonRequestBehavior.AllowGet);

            }

        }


        public ActionResult ResendEmail(ToPay topay)
        {
            //string currentUrl = "/ToPay/TopayPost";

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                UsersHelper u = new UsersHelper();
                TopayHelper t = new TopayHelper();
                EmailLog log = new EmailLog();

                var userList = u.getAllUsers();

                var uid = Session["userId"].ToString();

                var user = userList.Where(x => x.userid.ToString() == uid).FirstOrDefault();
                //var usr_email = Session["userEmail"].ToString();
                var from_ct = t.getCityEmail(topay.Req_FromCity).FirstOrDefault();
                var to_ct = t.getCityEmail(topay.Req_ToCity).FirstOrDefault();
                List<string> mTo = new List<string>();
                string m_subj;
                string m_msg;
                string result = "";

                //saving log for missing PICKUP email address
                if (to_ct == null || string.IsNullOrEmpty(to_ct.City_Email))
                {
                    result = "Email not sent due to missing pikup city email";

                    //email log
                    log.from_city = topay.From_City.ToString().ToUpper();
                    log.to_city = topay.To_City.ToString().ToUpper();
                    log.email_msg = "Topay Request Form " + from_ct.City_Email.ToString() + " TO " + to_ct.City_Email.ToString();
                    log.created_by = Session["UserName"].ToString().ToUpper();
                    log.error_msg = result;

                    t.addTopayEmailErrorLog(log);  //save email error log

                }

                //saving log for missing FROM CITY email address
                if (from_ct == null || string.IsNullOrEmpty(from_ct.City_Email))
                {
                    result = "Email not sent due to missing from city email";

                    //email log
                    log.from_city = topay.From_City.ToString().ToUpper();
                    log.to_city = topay.To_City.ToString().ToUpper();
                    log.email_msg = "Topay Request Form " + from_ct.City_Email.ToString() + " TO " + to_ct.City_Email.ToString();
                    log.created_by = Session["UserName"].ToString().ToUpper();
                    log.error_msg = result;

                    t.addTopayEmailErrorLog(log);  //save email error log
                }

                //Email To
                mTo.Add(from_ct.City_Email.ToString().Trim());
                mTo.Add(to_ct.City_Email.ToString().Trim());

                m_subj = "Topay Request Form " + from_ct.City_Name + " To " + to_ct.City_Name;

                m_msg = "Please Arrange Topay Pickup From " + topay.From_City.ToString().ToUpper() + " to " + topay.To_City.ToString().ToUpper() + " \n\n";
                m_msg = m_msg + "Client Name : " + topay.Client_Name + " \n";
                m_msg = m_msg + "Mode Of Booking : " + topay.Shipment_Type + " \n";
                m_msg = m_msg + "From Address/Contact Person : " + topay.PickUp_Address + " \n";
                m_msg = m_msg + "To Address : " + topay.Delivery_Address + " \n\n";
                m_msg = m_msg + "Regards, " + " \n";
                m_msg = m_msg + user.Username.ToUpper() + " \n";

                try
                {
                    //mTo.Add("mudassar.akram@leopardscourier.com");
                    //mTo.Add("m.ayyub@leopardscourier.com");
                    t.SendMail(from_ct.City_Email, mTo, m_subj, m_msg);
                    result = "success";
                }
                catch (Exception ex)
                {
                    //email log
                    log.from_city = topay.From_City.ToString().ToUpper();
                    log.to_city = topay.To_City.ToString().ToUpper();
                    log.email_msg = "Topay Request Form " + from_ct.City_Email.ToString() + " TO " + to_ct.City_Email.ToString();
                    log.created_by = Session["UserName"].ToString().ToUpper();
                    log.error_msg = ex.Message;

                    t.addTopayEmailErrorLog(log);  //save email error log

                    result = ex.Message;
                }


                return Json(result, JsonRequestBehavior.AllowGet);

            }

        }

        public ActionResult CityEmail(string cityid)
        {
            TopayHelper t = new TopayHelper();
            var cityemail = t.getCityEmail(cityid).FirstOrDefault();
            if (cityemail != null)
            {
                return Json(cityemail, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json("NoEmail", JsonRequestBehavior.AllowGet);
            }

        }


    }
}