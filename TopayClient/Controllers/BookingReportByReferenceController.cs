using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace TopayClient.Controllers
{
    public class BookingReportByReferenceController : Controller
    {
        
        // GET: BookingReportByReference
        public ActionResult Index()
        {
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            return View();
        }
        public async Task<ActionResult> getBookingReportByReference(string AccountNo,string ReferenceNo,string CNNumber)
        {
            var check = CheckAccount(AccountNo);
            if(check != null)
            {
                BookingReportByReferenceHelper repo = new BookingReportByReferenceHelper();
                var rs = await repo.BookingReportByReferenceNo(AccountNo, ReferenceNo, CNNumber);
                return Json(rs, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(null, JsonRequestBehavior.AllowGet);
            }
            
        }

        public Client CheckAccount(string AccountNo)
        {
            CardHelper cd = new CardHelper();
            var CityId = Session["ctid"].ToString();
            var Clients = cd.getClients(CityId);
            var data = Clients.Where(a => a.Clnt_Id.PadLeft(6, '0') == AccountNo.PadLeft(6, '0')).FirstOrDefault();
            return data;
        }
    }
}