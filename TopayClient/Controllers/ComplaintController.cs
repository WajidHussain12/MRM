using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using DAL;
using Newtonsoft.Json;
using RestSharp;

namespace TopayClient.Controllers
{
    //public class test
    //{
    //    public string CN { get; set; }
    //    public string ComplaintContact { get; set; }
    //}
    public class ComplaintController : Controller
    {
        // GET: Complaint
        public ActionResult Index(string ticketId = "0", string CN = "", string Origin = "", string Destination = "", string BookingDate = "", string Weight = "", string Pieces = "", string Shipper = "", string ShipperContact = "", string ShipperAddress = "", string Consignee = "", string ConsigneeContact = "", string ConsigneeAddress = "", string Content = "", string Priority = null, string ComplaintName = "", string ComplaintContact = "", string ServiceType = null, string RequestType = null, string Comments = "", string IssueType = null, string AccountName = null, string AccountId = null)
        {
            string JSONString = string.Empty;
            ViewBag.TicketId = ticketId;
            ViewBag.Service = ServiceType;
            ViewBag.Request = RequestType;
            ViewBag.Priority = Priority;
            ViewBag.IssueType = IssueType;
            ViewBag.AccountId = AccountId;
            ViewBag.AccountName = AccountName;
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
                ViewBag.Username = userdata.Where(t => t.Userid == ViewBag.UserId).Select(a => a.userName);
                ViewBag.mobile = userdata.Where(t => t.Userid == ViewBag.UserId).Select(a => a.mobile);

                //ViewBag.UserId = Convert.ToInt32(Session["userId"]);
                //ViewBag.CityId = Session["ctid"].ToString();
                //UsersHelper u = new UsersHelper();
                //var user = u.getAllMrmUsers();
                //var userdata = user.Where(t => t.Userid == ViewBag.UserId).ToList();
                //ViewBag.Username = userdata.Where(t => t.Userid == ViewBag.UserId).Select(a => a.userName);
                //ViewBag.mobile = userdata.Where(t => t.Userid == ViewBag.UserId).Select(a => a.mobile);
                //ViewBag.Username = userdata;
            }


            return View();


        }

        public ActionResult GetMrmUsers()
        {

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                UsersHelper u = new UsersHelper();

                var lst = u.getAllMrmUsers();

                var jsonResult = Json(lst, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }

        }
        public JsonResult GetUserRoles(string UserType)
        {
            RoleHelper r = new RoleHelper();
            var rol = r.getRoles();

            rol = rol.Where(x => x.App_Id == "2").ToList();

            if (UserType == "7")
            {
                rol = rol.Where(x => x.Group_By == "MRM").ToList();
            }
            else
            {
                rol = rol.Where(x => x.Group_By != "MRM").ToList();
            }

            return Json(rol, JsonRequestBehavior.AllowGet);

        }
        ////    public async Task<ContentResult> Getdetail(string cn_number)
        ////{
        ////    string JSONString = string.Empty;
        ////    ComplaintRepositry logic = new ComplaintRepositry();
        ////    var data = await logic.Getcomplaints(cn_number);
        ////    JSONString = Newtonsoft.Json.JsonConvert.SerializeObject(data);
        ////    return new ContentResult { Content = JSONString, ContentType = "application/json" };
        ////}
        ////public async Task<ContentResult> GetTicket(string cn_number)
        ////{
        ////    string JSONString = string.Empty;
        ////    ComplaintRepositry logic = new ComplaintRepositry();
        ////    var data = await logic.GetTicket(cn_number);
        ////    JSONString = Newtonsoft.Json.JsonConvert.SerializeObject(data);
        ////    return new ContentResult { Content = JSONString, ContentType = "application/json" };

        ////}
        public ActionResult UpdateandView()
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
        public ActionResult Pickup()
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
                ViewBag.Username = userdata.Where(t => t.Userid == ViewBag.UserId).Select(a => a.userName);
                ViewBag.mobile = userdata.Where(t => t.Userid == ViewBag.UserId).Select(a => a.mobile);


                return View();


            }


        }

        public ActionResult GetNatureType()
        {

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                UsersHelper u = new UsersHelper();

                var lst = u.getNature();

                var jsonResult = Json(lst, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }

        }


        public ActionResult GetTicketType(string Natureid)
        {

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                UsersHelper u = new UsersHelper();

                var lst = u.getTicketType(Natureid);

                var jsonResult = Json(lst, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }

        }





        //[HttpPost]
        //public ActionResult CreateComplaintTicket(CRMTicket bb)
        //{
        //    try
        //    {


        //        byte[] fileInBytes = new byte[bb.DocFile.ContentLength];
        //        using (BinaryReader theReader = new BinaryReader(bb.DocFile.InputStream))
        //        {
        //            fileInBytes = theReader.ReadBytes(bb.DocFile.ContentLength);
        //        }
        //        string fileAsString = Convert.ToBase64String(fileInBytes);


        //        bb.Base64Attachment = fileAsString.Split(',').ToList();
        //        List<CRMTicket> list = new List<CRMTicket>();
        //        list.Add(bb);
        //        bb.DocFile = null;
        //        var client = new RestClient("http://172.16.1.84/CODTicketAPI/api/CODTicket/InsertTicket");
        //        client.Timeout = -1;
        //        var request = new RestRequest(Method.POST);
        //        request.AddHeader("Authorization", "Basic bGVvcGFyZHM6V2luZG9AMTIz");
        //        request.AddHeader("Content-Type", "application/json");
        //        var json = new JavaScriptSerializer().Serialize(list);
        //        var data = JsonConvert.DeserializeObject(json);
        //        request.AddParameter("application/json", data, RestSharp.ParameterType.RequestBody);
        //        var response = client.Execute(request);
        //        var myObj = JsonConvert.DeserializeObject<MessageResponse>(response.Content);
        //        return Json(myObj, JsonRequestBehavior.AllowGet);
               

        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(ex, JsonRequestBehavior.AllowGet);
        //    }



        //}

    }
}