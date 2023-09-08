using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace TopayClient.Controllers
{
    public class TestController : Controller
    {
        //
        // GET: /Test/
        public ActionResult Index()
        {
            return View();
        }


        public ActionResult AccessRemoteData(string q)
        {

            var list = new List<Select2DTO>();

            list.Add(new Select2DTO()
            {
                text = "India",
                id = "101"
            });
            list.Add(new Select2DTO()
            {
                text = "Srilanka",
                id = "102"
            });
            list.Add(new Select2DTO()
            {
                text = "Singapore",
                id = "103"
            });
            list.Add(new Select2DTO()
            {
                text = "Test1",
                id = "104"
            });
            list.Add(new Select2DTO()
            {
                text = "Karachi",
                id = "104"
            });
            list.Add(new Select2DTO()
            {
                text = "Multan",
                id = "106"
            });

            if (!(string.IsNullOrEmpty(q) || string.IsNullOrWhiteSpace(q)))
            {
                list = list.Where(x => x.text.ToLower().StartsWith(q.ToLower())).ToList();
            }
            return Json(new { items = list }, JsonRequestBehavior.AllowGet);
        }


	}
}