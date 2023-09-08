using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using DAL;

namespace TopayClient.Controllers
{
    public class PBagReportController : Controller
    {
        // GET: PbagReport
        public ActionResult Index()
        {
            return View();
        }
       [HttpPost]
        public ActionResult Index(string Pbag)
        {
            PbagRepositry pbagRepositry = new PbagRepositry();
            ReportDocument Rd = new ReportDocument();
            var result = pbagRepositry.GetPbag(Pbag);
            
            try
            {
                if (result.Result.Count > 0)
                {

                    Rd.Load(Path.Combine(Server.MapPath("~/Report/"), "rptPbagDispatch.rpt"));
                    Rd.SetDataSource(result.Result);
                    Rd.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false,"PbagReport");
                    Rd.Close();
                    return Json(true, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    Rd.Close();
                    ViewBag.Error = "No data found";
                    //return Json("No data found..!", JsonRequestBehavior.AllowGet);
                    return View();
                }
            }
            catch (Exception ex)
            {
                //throw ex;
                Rd.Close();
                ViewBag.Error = ex.Message;
                return View();
                //return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }

           
        }
    }
}