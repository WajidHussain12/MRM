using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace TopayClient.Controllers
{
    public class RolesController : Controller
    {

        public ActionResult Index()
        {
            return View();
        }


        public ActionResult GetRole(string appid)
        {
            //List<Role> lstPerms = ViewBag.lstPerms;
            //string currentUrl = "/Roles/GetRole";

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            {
                RoleHelper r = new RoleHelper();
                var rol = r.getRoles();
                var roleid = Session["roleid"].ToString();

                rol = rol.Where(x => x.App_Id == "2").ToList();

                if (Session["app"] != null )
                {
                    if (Session["app"].ToString() == "MRM")
                    {
                        rol = rol.Where(x => x.Group_By == "MRM").ToList();
                    }
                }

                return Json(rol, JsonRequestBehavior.AllowGet);
            }

        }


        [HttpGet]
        public ActionResult AddRole()
        {
            //List<Role> lstPerms = ViewBag.lstPerms;
            string currentUrl = "/Roles/AddRole";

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
                        ViewBag.Title = "Add Role - Express Center";
                        return View();
                    }
                }
                return Json("UnAuthorized", JsonRequestBehavior.AllowGet);
            }

        }

        [HttpPost]
        public ActionResult AddRole(string role_desc)
        {
            //List<Role> lstPerms = ViewBag.lstPerms;
            //string currentUrl = "/Roles/AddRole";

            var appid = Session["appid"].ToString();

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                RoleHelper r = new RoleHelper();

                if (!string.IsNullOrEmpty(role_desc))
                {
                    try
                    {
                        r.addNewRoles(role_desc, appid);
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





        public ActionResult EditRole(int id, string appid)
        {
            //List<Role> lstPerms = ViewBag.lstPerms;
            string currentUrl = "/Roles/EditRole";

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
                        RoleHelper r = new RoleHelper();
                        //var perms = r.getPermissions(id);
                        var perms = r.getPermissions(id);

                        var roleid = Session["roleid"].ToString();

                        perms = perms.Where(x => x.App_Id == appid).ToList();

                        //if (roleid != "1")
                        //{
                        //    perms = perms.Where(x => x.App_Id == appid).ToList();
                        //}

                        var lst = r.getRoles();

                        var rol = lst.Where(x => x.Role_Id == id.ToString()).FirstOrDefault();
                        ViewBag.RoleId = id;
                        ViewBag.Rol = rol.Role_Desc;

                        ViewBag.Title = "Edit Role - Express Center";
                        return View(perms);
                    }
                }

                return Json("UnAuthorized", JsonRequestBehavior.AllowGet);
            }

        }

        [HttpPost]
        public ActionResult EditRole(List<Role> lstPrms)
        {
            //List<Role> lstPerms = ViewBag.lstPerms;
            //string currentUrl = "/Roles/EditRole";

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                RoleHelper r = new RoleHelper();
                var result = r.updatePermission(lstPrms);

                //if (result == true)
                //{
                //    List<Role> lstUrl = r.getUserUrls(Convert.ToInt32(lstPrms[0].Role_Id));
                //    Session.Remove("Urls");
                //    Session["Urls"] = null;
                //    Session["Urls"] = lstUrl; //for Layout links

                //    List<Role> lstPerm = r.getUsersPermissions(Convert.ToInt32(lstPrms[0].Role_Id));
                //    Session.Remove("Permissions");
                //    Session["Permissions"] = null;
                //    Session["Permissions"] = lstPerm; // for controller action links
                //}

                return Json(result, JsonRequestBehavior.AllowGet);
            }

        }




        [HttpGet]
        public ActionResult AddPermission()
        {
            //List<Role> lstPerms = ViewBag.lstPerms;
            string currentUrl = "/Roles/AddPermission";
            var appid = Session["appid"].ToString();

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
                        RoleHelper r = new RoleHelper();

                        var lstMenus = r.getUrlMainMenus().Where(x => x.MainMenu != "Home" || x.MainMenu != "Logout" || x.MainMenu != "Login").ToList();
                        lstMenus = lstMenus.Where(x => x.App_Id == appid).ToList();
                        ViewBag.Menu = new SelectList(lstMenus, null, "MainMenu");

                        ViewBag.Title = "Add Permission - Express Center";
                        return View();
                    }
                }
                return Json("UnAuthorized", JsonRequestBehavior.AllowGet);
            }
            //else
            //{
            //    foreach (var item in (List<Role>)Session["Permissions"])
            //    {
            //        if (item.Url == currentUrl)
            //        {
            //            RoleHelper r = new RoleHelper();

            //            var lstMenus = r.getUrlMainMenus().Where(x => x.MainMenu != "Home" || x.MainMenu != "Logout" || x.MainMenu != "Login").ToList();
            //            lstMenus = lstMenus.Where(x => x.App_Id == appid).ToList();
            //            ViewBag.Menu = new SelectList(lstMenus, null, "MainMenu");

            //            ViewBag.Title = "Add Permission - Express Center";
            //            return View();
            //        }
            //    }
            //    return Json("UnAuthorized", JsonRequestBehavior.AllowGet);
            //}

        }


        [HttpPost]
        public ActionResult AddPermission(string url, string mainmenu)
        {
            //List<Role> lstPerms = ViewBag.lstPerms;
            //string currentUrl = "/Roles/AddPermission";
            var appid = Session["appid"].ToString();

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                RoleHelper r = new RoleHelper();

                if (!string.IsNullOrEmpty(url) && !string.IsNullOrEmpty(mainmenu))
                {
                    try
                    {
                        r.addNewPermission(url, mainmenu, appid);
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



        //public ActionResult CitiesList()
        //{
        //    if (Session["userId"] != null)
        //    {
        //        BookingHelper b = new BookingHelper();
        //        var ctylst = b.getAllCities();
        //        RoleHelper r = new RoleHelper();
        //        var role = r.getRoles();
        //        ViewBag.Role = new SelectList(role, "role_id", "role_desc");

        //        //var jsonResult = Json(ctylst, JsonRequestBehavior.AllowGet);
        //        //jsonResult.MaxJsonLength = int.MaxValue;
        //        //return jsonResult;
        //        return View(ctylst);
        //    }
        //    else
        //    {
        //        return RedirectToAction("Login", "Users");
        //    }
        //}


        [HttpPost]
        public ActionResult AddRoleCity(List<RoleCity> lst)
        {
            //List<Role> lstPerms = ViewBag.lstPerms;
            //string currentUrl = "/Roles/AddRoleCity";

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                RoleHelper r = new RoleHelper();
                r.addRoleCities(lst);
                return RedirectToAction("Index");
            }

        }


    }
}