using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace TopayClient.Controllers
{
    public class BankBulkEditController : Controller
    {
        //
        // GET: /BankBulkEdit/
        CardHelper cd = new CardHelper();
        static List<Client> Clients = new List<Client>();
        public ActionResult Index()
        {
            
            //var CityId = Session["ctid"].ToString();
            //Clients = cd.getClients(CityId);
            return View();
        }



        public JsonResult getClient(string ClientId)
        {
            try
            {
                var data = Clients.Where(a => a.Clnt_Id == ClientId).FirstOrDefault();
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


        public JsonResult ValidateCnRange(string StartCn,string EndCn)
        {
            try
            {

               var Result=  cd.ValidateCnRange(StartCn, EndCn);
                
                
                return Json(Result, JsonRequestBehavior.AllowGet);
                
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        [HttpPost]
        public ActionResult UpdateBulkEdit(BankBulkEdit bb)
        {

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {



                try
                {
                    

                    var result = cd.UpdateBulkEdit(bb);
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
	}
}