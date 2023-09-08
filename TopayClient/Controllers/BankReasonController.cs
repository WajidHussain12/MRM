using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace TopayClient.Controllers
{
    public class BankReasonController : Controller
    {
        CardHelper cd = new CardHelper();
        static List<Client> Clients = new List<Client>();
        //
        // GET: /BankReason/
        public ActionResult Index()
        {
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                //var filesList = cd.getAllFiles();
                var Reasons = cd.getAllReasons();
                var CityId = Session["ctid"].ToString();
                Clients = cd.getClients(CityId);
                //ViewBag.Files = new SelectList(filesList, "FileId", "file_name");
                ViewBag.Reasons = new SelectList(Reasons, "status", "reason");
                return View();
            }
        }



        public JsonResult getByCn(string ClientId,string ODate,string ODateTo,string Cn,bool IsCn)
        {
            try
            {
                var Result = cd.getByCn(ClientId, ODate,ODateTo, Cn, IsCn);
               
                if(Result !=null)
                {
                    if (Result.error != "")
                    {
                        return Json(Result, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json(Result, JsonRequestBehavior.AllowGet);
                    }               
                }
                else
                {
                    return Json("", JsonRequestBehavior.AllowGet);
                }

            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult SaveBankReason(BankBooking bb)
        {
          

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {

                try
                {
                   // bb.Station_Id = CityId;

                    var result = cd.SaveBankReason(bb);
                    if (result == true)
                    {
                       
                        return Json(true, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json(false, JsonRequestBehavior.AllowGet);
                    }

                }
                catch (Exception ex)
                {
                    return Json(ex.Message.ToString(), JsonRequestBehavior.AllowGet);
                }

            }

        }

        public JsonResult Search(string CN)
        {
            try
            {
                var data = cd.SearchforReason(CN);

                if (data == null)
                {
                    return Json("", JsonRequestBehavior.AllowGet);
                }

                return Json(data, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public JsonResult getClient(string ClientId)
        {
            try
            {
                var CityId = Session["ctid"].ToString();
                var lst = cd.getClients(CityId);
                var data = lst.Where(a => a.Clnt_Id == ClientId).FirstOrDefault();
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