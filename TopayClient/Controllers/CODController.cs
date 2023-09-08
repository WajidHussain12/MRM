using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;

namespace TopayClient.Controllers
{
    public class CODController : Controller
    {

        public ActionResult CNValidation(string cn)
        {
            CODHelper c = new CODHelper();

            if (cn.Length > 11 || cn.Length < 11)
            {
                return Json("CN is not correct", JsonRequestBehavior.AllowGet);
            }
            if (!Regex.IsMatch(cn.ToString(), "^[A-Za-z]{2}[0-9]{9}$"))
            {
                return Json("CN is not in proper format", JsonRequestBehavior.AllowGet);
            }
            else
            {
                //var cn_num = c.isCNAvailable(cn).ToList();
                //if (cn_num.Count > 0)
                //{
                //    return Json(false, JsonRequestBehavior.AllowGet);
                //}
                //else
                //{
                //    return Json(true, JsonRequestBehavior.AllowGet);
                //}
                ////var cnum = cn_num.Any(x => x.CN_NUMBER == cn);  //// for single cn

                var rslt = c.isCNDelivered(cn).ToList();
                if (rslt.Count > 0)
                {
                    return Json("CN already delivered", JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(true, JsonRequestBehavior.AllowGet);
                }
            }

        }

        public ActionResult PendingCNValidation(string cn)
        {
            CODHelper c = new CODHelper();
            string cnAlreadyDelivered = "";
            var cns = Regex.Replace(cn, @"\s", ""); //reomve white spaces
            List<string> lstCN = null;
            lstCN = cns.Split(',').ToList();

            for (int i = 0; i < lstCN.Count; i++)
            {
                //duplicate entries in list
                var dup= lstCN.GroupBy(a => a).SelectMany(ab => ab.Skip(1).Take(1)).ToList();
                if (dup.Count > 0)
                {
                    return Json("Duplicate CN '" + dup.FirstOrDefault().ToString() + "' found", JsonRequestBehavior.AllowGet);
                }
                if (lstCN[i].Length > 11 || lstCN[i].Length < 11)
                {
                    return Json("CN: '" + lstCN[i] + "' is not correct", JsonRequestBehavior.AllowGet);
                }
                if (!Regex.IsMatch(lstCN[i].ToString(), "^[A-Za-z]{2}[0-9]{9}$"))
                {
                    return Json("CN: '" + lstCN[i] + "'  is not in proper format", JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var rslt = c.isCNDelivered(lstCN[i]).ToList();
                    if (rslt.Count > 0)
                    {
                        cnAlreadyDelivered = cnAlreadyDelivered + rslt.Select(x => x.CN_NUMBER).FirstOrDefault() + ", ";
                    }                  
                }              
            }
            if (cnAlreadyDelivered == "")
            {
                return Json(true, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json("CN: '" + cnAlreadyDelivered + "' already delivered", JsonRequestBehavior.AllowGet);
            }
        }


        //
        // GET: /COD/
        public ActionResult Index()
        {
            string currentUrl = "/COD/Index";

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
                        return View();
                    }
                }
                return RedirectToAction("Error", "Home");
            }
        }


        public ActionResult CodStatus()
        {
            string currentUrl = "/COD/CodStatus";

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
                        CODHelper cod = new CODHelper();
                        //var lstReasons = cod.getReasons();  //not required
                        var lstRelation = cod.getRelations();

                        //ViewBag.Reasons = new SelectList(lstReasons, "R_Code", "Reason");  //not reuired
                        ViewBag.Relations = new SelectList(lstRelation, "id", "rel");

                        return View();
                    }
                }
                return RedirectToAction("Error", "Home");

            }
        }

        [HttpPost]
        public ActionResult AddCodStatus(CodStatus cod)
        {
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                CODHelper c = new CODHelper();
                try
                {
                    if (cod.status == "Delivered")
                    {
                        var result = c.AddStatus(cod);
                        return Json(result, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        cod.receiver_relation = "";
                        cod.cod_amount_recv = "0";
                        cod.cod_receive_date = null;
                        cod.cod_receive_time = "";
                        cod.deposit_slip_no = "0";

                        var result = c.AddStatus(cod);
                        return Json(result, JsonRequestBehavior.AllowGet);
                    }
                }
                catch (Exception ex)
                {
                    return Json(ex.Message.ToString(), JsonRequestBehavior.AllowGet);
                }
            }
        }





        public ActionResult EditCod(int srno)
        {
            string currentUrl = "/COD/EditCod";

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
                        CODHelper cod = new CODHelper();

                        var result = cod.getStatusById(srno);

                        //var lstReasons = cod.getReasons(); //not required
                        var lstRelation = cod.getRelations();

                        List<SelectListItem> Status = new List<SelectListItem>();
                        Status.Add(new SelectListItem() { Text = "Delivered", Value = "Delivered" });
                        Status.Add(new SelectListItem() { Text = "Pending", Value = "Pending" });

                        var select_satus = Status.Where(x => x.Value == result.status).Select(x => x.Value).FirstOrDefault().ToString();
                        ViewBag.Status = new SelectList(Status, "Value", "Text", select_satus);
                        //ViewBag.Status = new SelectList(Status, "Value", "Text");

                        List<SelectListItem> Reason = new List<SelectListItem>();
                        Reason.Add(new SelectListItem() { Text = "Held At Express Center For Self Collection", Value = "Held At Express Center For Self Collection" });
                        Reason.Add(new SelectListItem() { Text = "Send To Main Office For Self Collection", Value = "Send To Main Office For Self Collection" });

                        if (result.status == "Pending")
                        {
                            var select_reason = Reason.Where(x => x.Value.ToString().ToLower() == result.receiver_name.ToString().ToLower()).Select(x => x.Value).FirstOrDefault().ToString();
                            //var select_reason = Reason.Where(x => x.Value == result.receiver_name).Select(x => x.Value).FirstOrDefault().ToString();
                            ViewBag.Reason = new SelectList(Reason, "Value", "Text", select_reason);
                            ViewBag.Relation = new SelectList(lstRelation, "rel", "rel");
                        }
                        else
                        {
                            ViewBag.Reason = new SelectList(Reason, "Value", "Text");
                            var select_relation = Reason.Where(x => x.Value.ToString().ToLower() == result.relation.ToString().ToLower()).Select(x => x.Value).FirstOrDefault().ToString();
                            ViewBag.Relation = new SelectList(Reason, "Value", "Text", select_relation);
                        }
                        return View(result);
                    }
                }
                return Json("UnAuthorized", JsonRequestBehavior.AllowGet);

            }
        }


        [HttpPost]
        public ActionResult UpdateCod(COD cod)
        {
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                try
                {
                    CODHelper c = new CODHelper();
                    if (cod.status == "Delivered")
                    {
                        string result = c.UpdateStatus(cod);
                        return Json(result, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        cod.relation = "";
                        cod.receiver_relation = "";
                        cod.cod_amount_recv = 0;
                        cod.cod_receive_time = "";
                        cod.deposit_slip_no = "0";

                        string result = c.UpdateStatus(cod);
                        return Json(result, JsonRequestBehavior.AllowGet);
                    }

                }
                catch (Exception ex)
                {
                    var jsonResult = Json("false", JsonRequestBehavior.AllowGet);
                    return jsonResult;
                }
            }
        }



        //public ActionResult CodStatusById(int srno)
        //{
        //    if (Session["userId"] == null)
        //    {
        //        return RedirectToAction("Login", "Users");
        //    }
        //    else
        //    {
        //        CODHelper cod = new CODHelper();
        //        //var lstReasons = cod.getReasons();
        //        //var lstRelation = cod.getRelations();

        //        //ViewBag.Reasons = new SelectList(lstReasons, "R_Code", "Reason");
        //        //ViewBag.Relations = new SelectList(lstRelation, "id", "rel");

        //        try
        //        {
        //            var result = cod.getStatusById(srno);

        //            var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
        //            jsonResult.MaxJsonLength = int.MaxValue;
        //            return jsonResult;
        //        }
        //        catch (Exception ex)
        //        {
        //            var jsonResult = Json("error", JsonRequestBehavior.AllowGet);
        //            return jsonResult;
        //        }
        //    }
        //}


        public ActionResult PendingCod()
        {
            string currentUrl = "/COD/PendingCod";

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
                        CODHelper cod = new CODHelper();
                        //var lstReasons = cod.getReasons();  //not required
                        var lstRelation = cod.getRelations();

                        //ViewBag.Reasons = new SelectList(lstReasons, "R_Code", "Reason");  //not reuired
                        ViewBag.Relations = new SelectList(lstRelation, "id", "rel");

                        return View();
                    }
                }
                return RedirectToAction("Error", "Home");

            }
        }

        [HttpPost]
        public ActionResult AddPendingCod(CodStatus cod)
        {
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {

                var cns = Regex.Replace(cod.CN_NUMBER, @"\s", ""); //reomve white spaces
                List<string> lstCN = null;
                lstCN = cns.Split(',').ToList();

                CODHelper c = new CODHelper();
                try
                {
                    cod.receiver_relation = "";
                    cod.cod_amount_recv = "0";
                    cod.cod_receive_date = null;
                    cod.cod_receive_time = "";
                    cod.deposit_slip_no = "0";
                    cod.CNs = lstCN;
                    var result = c.InsertPendingCods(cod);
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
                catch (Exception ex)
                {
                    return Json(ex.Message.ToString(), JsonRequestBehavior.AllowGet);
                }
            }
        }



        public ActionResult CodStatusList()
        {
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                CODHelper cod = new CODHelper();
                //var lstReasons = cod.getReasons();
                //var lstRelation = cod.getRelations();

                //ViewBag.Reasons = new SelectList(lstReasons, "R_Code", "Reason");
                //ViewBag.Relations = new SelectList(lstRelation, "id", "rel");

                try
                {
                    var result = cod.getStatusList();

                    var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
                    jsonResult.MaxJsonLength = int.MaxValue;
                    return jsonResult;
                }
                catch (Exception ex)
                {
                    var jsonResult = Json("error", JsonRequestBehavior.AllowGet);
                    return jsonResult;
                }
            }
        }

        public ActionResult SearchCod(string search)
        {
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                CODHelper cod = new CODHelper();
                //var lstReasons = cod.getReasons();
                //var lstRelation = cod.getRelations();

                //ViewBag.Reasons = new SelectList(lstReasons, "R_Code", "Reason");
                //ViewBag.Relations = new SelectList(lstRelation, "id", "rel");

                try
                {
                    var result = cod.searchStatusList(search);
                    var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
                    jsonResult.MaxJsonLength = int.MaxValue;
                    return jsonResult;
                }
                catch (Exception ex)
                {
                    var jsonResult = Json("error", JsonRequestBehavior.AllowGet);
                    return jsonResult;
                }

            }
        }




    }
}