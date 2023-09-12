using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Web;
using System.Web.Mvc;
using TopayClient.Models;

namespace TopayClient.Controllers
{
    public class UsersController : Controller
    {
        public static List<City> CityList { get; set; }
        public List<Client> CentralClientList { get; set; }
        public static List<Client> CentralIdList { get; set; }
        public string CityId { get; set; }

        CardHelper cd = new CardHelper();

        public UsersController()
        {
            CityList = cd.getAllCities();           
            //CentralClientList = cd.getCentralClients();
        }

        //public ActionResult Index()
        //{
        //    //List<Role> lstPerms = ViewBag.lstPerms;
        //    string currentUrl = "/Users/Index";

        //    if (Session["userId"] == null)
        //    {
        //        return RedirectToAction("Login", "Users");
        //    }
        //    else
        //    {
        //        foreach (var item in lstPerms)
        //        {
        //            if (item.Url == currentUrl)
        //            {
        //                return View();
        //            }
        //        }
        //        return RedirectToAction("Error", "Home");
        //    }

        //    //var role = Session["roleid"].ToString();
        //    //var userid = Session["userId"].ToString();
        //    //if ((role == "1" || role == "2" || role == "3") && (userid != null))
        //    //{
        //    //    return View();
        //    //}
        //    //return RedirectToAction("Login", "Users");
        //}




        ////Get User by Id
        //public ActionResult GetUser(string City_Id, int User_Id)
        //{
        //   var usr = Session["userId"].ToString();
        //    UsersHelper u = new UsersHelper();
        //    RegisterUser user = new RegisterUser();

        //    if (usr == "11" || usr == "111")
        //    {
        //        user = u.getUserById(User_Id);
        //    }

        //    var jsonResult = Json(user, JsonRequestBehavior.AllowGet);
        //    jsonResult.MaxJsonLength = int.MaxValue;
        //    return jsonResult;
        //}



        public ActionResult Login()
        {
            ViewBag.Title = "Login - Express Center";
            return View();
        }


        public ActionResult isUserAvailable(string reg_user)
        {
            UsersHelper u = new UsersHelper();
            var userlst = u.getAllUsers().ToList();

            var usr = !userlst.Any(x => x.Username == reg_user);
            return Json(usr, JsonRequestBehavior.AllowGet);
        }


        public ActionResult isEmailAvailable(string reg_email)
        {
            UsersHelper u = new UsersHelper();
            var userlst = u.getAllUsers().ToList();

            var email = !userlst.Any(x => x.Email == reg_email);
            return Json(email, JsonRequestBehavior.AllowGet);
        }


        public ActionResult UserProfile()
        {
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                var userid = Convert.ToInt32(Session["userId"]);
                var cityid = Session["ctid"].ToString();
                var barcode = Session["barcode"].ToString();

                TopayHelper t = new TopayHelper();
                var citiesList = t.getToPayCities().ToList();
                var city = citiesList.Where(x => x.CityId == cityid).FirstOrDefault();

                //var exprList = b.getAllExpressCenter();
                //var exprs = exprList.Where(x => x.ExpressCenter_Id == expid).FirstOrDefault();

                UsersHelper u = new UsersHelper();
                var userslst = u.getAllUsers().ToList();
                RegisterUser currentUser = userslst.Where(x => x.userid == userid && (x.User_type == 3 || x.User_type == 7)).FirstOrDefault();

                currentUser.CityName = city.City_Name;
                currentUser.CityShortCode = barcode;
                //currentUser.ExpressCenterName = exprs.Express_Name;

                ViewBag.Title = "User Profile - Express Center";
                return View(currentUser);
            }

        }


        public ActionResult EditProfile(RegisterUser user, string OldPassword)
        {
            ////List<Role> lstPerms = ViewBag.lstPerms;
            //string currentUrl = "/Users/EditProfile";

            ////var role = Session["roleid"].ToString();
            ////var userid = Session["userId"].ToString();
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                var id = Convert.ToInt32(Session["userId"]);

                UsersHelper u = new UsersHelper();
                var currentUser = u.getUserById(id);

                if ((currentUser != null) && (currentUser.Password == OldPassword))
                {
                    if (OldPassword != user.Password)
                    {
                        //user.userid = currentUser.userid;
                        //user.Username = currentUser.Username;
                        //user.User_type = currentUser.User_type;
                        //user.User_Emp_num = currentUser.User_Emp_num;
                        //user.Cityid = currentUser.Cityid;
                        //user.ExprCenterid = currentUser.ExprCenterid;

                        currentUser.Password = user.Password;
                        //currentUser.Email = user.Email;

                        u.EditProfile(currentUser);

                        ViewBag.Title = "Edit Profile - Express Center";
                        return View("UserProfile");
                    }
                    else
                    {
                        return Content("same");
                    }
                }
                else
                {
                    return Content("fail");
                }

            }


        }

        public ActionResult UserRoles()
        {
            //List<Role> lstPerms = ViewBag.lstPerms;
            string currentUrl = "/Users/UserRoles";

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
                        ViewBag.Title = "User Roles - Express Center";
                        return View();
                    }
                }
                return RedirectToAction("Error", "Home");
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



        //public ActionResult RegisterPortal()
        //{
        //    //List<Role> lstPerms = ViewBag.lstPerms;
        //    string currentUrl = "/Users/RegisterPortal";

        //    if (Session["userId"] == null)
        //    {
        //        return RedirectToAction("Login", "Users");
        //    }
        //    else
        //    {
        //        foreach (var item in (List<Role>)Session["Permissions"])
        //        {
        //            if (item.Url == currentUrl)
        //            {
        //                
        //                TopayHelper t = new TopayHelper();
        //                //RoleHelper rh = new RoleHelper();

        //                //var lstbook = b.getBookingList();
        //                //var citiesList = b.getAllCities().ToList();
        //                //var usrtypes = rh.getUserTypes();

        //                //ViewBag.Cities = new SelectList(citiesList, "City_Id", "City_name");
        //                //ViewBag.UserType = new SelectList(usrtypes, "role_id", "user_role");

        //                var usertype = Session["usertype"].ToString();
        //                var userrole = Session["roleid"].ToString();
        //                List<City> ctylst;

        //                RoleHelper r = new RoleHelper();
        //                var rol = r.getRoles();
        //                //var app = rol.Where(x => x.Role_Id == userrole).FirstOrDefault();
        //                //rol = rol.Where(x => x.App_Id == "1").ToList();
        //                //ViewBag.Role = new SelectList(rol, "role_id", "role_desc");

        //                var app = rol.Where(x => x.Role_Id == userrole).FirstOrDefault();
        //                //UsersHelper u = new UsersHelper();
        //                //var lst = u.getAllUserTypes();
        //                //var type_lst = lst.Where(x => x.App_Id == "1").ToList();
        //                //ViewBag.UserType = new SelectList(type_lst, "user_type_id", "user_type");

        //                rol = rol.Where(x => x.App_Id == "2").ToList();
        //                ViewBag.UserType = new SelectList(rol, "role_id", "role_desc");

        //                //ctylst = b.getAllCities(0);
        //                ctylst = t.getAllTopayCities(0);

        //                ViewBag.Title = "Register New Users - Topay";
        //                return View(ctylst);
        //            }
        //        }
        //        return RedirectToAction("Error", "Home");
        //    }

        //}

        public JsonResult GetRemoteCities(string sch)
        {
            CardHelper cd = new CardHelper();

            List<Select2DTO> ctyList = new List<Select2DTO>();

            if ((CityList != null) && (!(string.IsNullOrEmpty(sch) || string.IsNullOrWhiteSpace(sch))))
            {
                CityList = CityList.Where(x => x.City_Name.ToLower().Contains(sch.ToLower()) || x.City_Id.ToString().Contains(sch)).ToList();

                Select2DTO singleCity;
                foreach (var item in CityList.Take(10))
                {
                    singleCity = new Select2DTO();
                    singleCity.id = item.City_Id.ToString().PadLeft(5, '0');
                    singleCity.text = item.City_Name.ToUpper();
                    ctyList.Add(singleCity);
                }

            }

            return Json(new { items = ctyList }, JsonRequestBehavior.AllowGet);
        }


        public ActionResult FillClientsByStationId(string StationId)
        {
            CardHelper cd = new CardHelper();
            var lst = cd.getClients(StationId.PadLeft(5, '0'));

            Session["reg_clnt"] = null;
            Session["reg_clnt"] = lst.FirstOrDefault();


            //var jsonResult = Json(lst, JsonRequestBehavior.AllowGet);
            //jsonResult.MaxJsonLength = int.MaxValue;
            //return jsonResult;


            string JSONString = Newtonsoft.Json.JsonConvert.SerializeObject(lst);
            return new ContentResult { Content = JSONString, ContentType = "application/json" };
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



        public JsonResult GetRemoteCentralIds(string sch)
        {
            CardHelper cd = new CardHelper();

            CityId = Session["ctid"].ToString();

            var lst = CentralIdList;
            //if (Session["reg_clnt"] != null)
            //{
            //    lst = (List<Client>)Session["reg_clnt"];
            //}

            //lst = lst.Where(x => x.CityId == CityId).ToList();

            List<Select2DTO> CIdList = new List<Select2DTO>();
            if ((lst != null) && (sch != null))
            {
                lst = lst.Where(x => x.Central_Id.ToString().StartsWith(sch)).ToList();

                Select2DTO singleId;
                foreach (var item in lst.Take(10))
                {
                    singleId = new Select2DTO();
                    singleId.id = item.Central_Id;
                    singleId.text = item.Central_Id;
                    CIdList.Add(singleId);
                }

            }

            return Json(new { items = CIdList }, JsonRequestBehavior.AllowGet);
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


        public ActionResult MRMUsers()
        {
            string currentUrl = "/Users/MRMUsers";

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                ViewBag.Title = "Uers List - MRM";
                return View();
            }

        }

        public ActionResult RegisterMRMUser()
        {
            string currentUrl = "/Users/RegisterMRMUser";

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                
                TopayHelper t = new TopayHelper();
                CardHelper cd = new CardHelper();

                var usertype = Session["usertype"].ToString();
                var userrole = Session["roleid"].ToString();

                //CentralIdList = cd.getCentralIds();


                //ViewBag.DefaultCity = new SelectList(CityList,"City_Id", "City_Name");
                //ViewBag.OtherCity = new SelectList(CityList, "City_Id", "City_Name");

                //RoleHelper r = new RoleHelper();
                //var rol = r.getRoles();
                //var app = rol.Where(x => x.Role_Id == userrole).FirstOrDefault();
                //rol = rol.Where(x => x.App_Id == "2").ToList();
                //ViewBag.Role = new SelectList(rol, "role_id", "role_desc");


                UsersHelper u = new UsersHelper();
                var lst = u.getAllUserTypes();
                var type_lst = lst.Where(x => x.App_Id == "2").ToList();
                ViewBag.UserType = new SelectList(type_lst, "user_type_id", "user_type");


                ViewBag.Title = "Register User - MRM";
                return View();
            }

        }


        [HttpGet]
        public ActionResult EditMrmUser(int userid)
        {
            //List<Role> lstPerms = ViewBag.lstPerms;
            string currentUrl = "/Users/EditMrmUser";

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                //foreach (var item in (List<Role>)Session["Permissions"])
                //{
                //    if (item.Url == currentUrl)
                //    {
                //        UsersHelper u = new UsersHelper();
                //        try
                //        {
                //            model.User_Type = "7"; // MRM Users
                //            model.CreateBy = Convert.ToInt32(Session["userId"].ToString());

                //            var result = u.AddMrmUser(model);
                //            if (result == true)
                //            {
                //                return Json("ok", JsonRequestBehavior.AllowGet);
                //            }
                //            else
                //            {
                //                return Json("faile", JsonRequestBehavior.AllowGet);
                //            }
                //        }
                //        catch (Exception ex)
                //        {
                //            return Json(ex.Message, JsonRequestBehavior.AllowGet);
                //        }

                //    }
                //}
                //return RedirectToAction("Error", "Home");

                UsersHelper u = new UsersHelper();
                var lst = u.getAllMrmUsers();
                var result = lst.Where(x => x.Userid == userid).FirstOrDefault();

                if (result != null)
                {

                    //Fill Roles Combox
                    JsonResult rol = GetUserRoles("7");
                    List<Role> rol_lst = (List<Role>)rol.Data;
                    //var rol_lst = JsonConvert.DeserializeObject<List<Role>>(rol.Data);
                    ViewBag.Role = new SelectList(rol_lst, "role_id", "role_desc", result.roleId);


                    //Fill Default Station
                    ViewBag.DefaultCity = new SelectList(CityList, "CityId", "City_Name", result.default_cityid);


                    //Fill Other Cities Combox
                    if (result.other_city_ids != null && result.other_city_ids != "" && result.other_city_ids != "ALL")
                    {
                        List<string> other_ct_ids = result.other_city_ids.Split(',').ToList();
                        var  User_Assigned_Stations = CityList.Where(c => other_ct_ids.Any(x => x.ToString().PadLeft(5, '0').Equals(c.CityId.ToString().PadLeft(5, '0')))).ToList();

                        List<Select2DTO> ctyList = new List<Select2DTO>();
                        Select2DTO singleCity;
                        foreach (var item in User_Assigned_Stations)
                        {
                            singleCity = new Select2DTO();
                            singleCity.id = item.CityId.ToString().PadLeft(5, '0');
                            singleCity.text = item.City_Name.ToUpper();
                            ctyList.Add(singleCity);
                        }

                        ViewBag.OtherCity = new MultiSelectList(CityList, "CityId", "City_Name", ctyList.Select(x=>x.id));

                    }
                    else
                    {
                        ViewBag.OtherCity = new MultiSelectList(CityList, "CityId", "City_Name");
                    }




                    //Fill Clients Combox                              
                    if (result.assign_client_ids != null && result.assign_client_ids != "" && result.assign_client_ids != "ALL")
                    {
                        var AllClients = cd.getClients(result.default_cityid);

                        List<string> clnt_ids = result.assign_client_ids.Split(',').ToList();
                        var User_Assigned_Clients = AllClients.Where(c => clnt_ids.Any(x => x.ToString().PadLeft(6, '0').Equals(c.Clnt_Id.ToString().PadLeft(6, '0')))).ToList();

                        List<Select2DTO> clntList = new List<Select2DTO>();
                            Select2DTO singleClient;
                            foreach (var item in User_Assigned_Clients)
                            {
                                singleClient = new Select2DTO();
                                singleClient.id = item.Clnt_Id.PadLeft(6,'0');
                                singleClient.text = item.Clnt_Name;
                                clntList.Add(singleClient);
                            }

                            ViewBag.Clients = new MultiSelectList(User_Assigned_Clients, "Clnt_Id", "Clnt_Name", clntList.Select(x => x.id));

                    }
                    else
                    {
                        ViewBag.Clients = null;
                    }



                    //Fill Central Ids Combox
                    if (!string.IsNullOrEmpty(result.assign_central_ids))
                    {
                        List<string> central_ids = result.assign_central_ids.Split(',').ToList();

                        List<Select2DTO> centralList = new List<Select2DTO>();
                        Select2DTO singleCity;
                        foreach (var item in central_ids)
                        {
                            singleCity = new Select2DTO();
                            singleCity.id = item;
                            singleCity.text = item;
                            centralList.Add(singleCity);
                        }

                        ViewBag.CentralIds = new MultiSelectList(centralList, "id", "text", centralList.Select(x => x.id));

                    }
                    else
                    {
                        ViewBag.CentralIds = null;
                    }



                    //return Json(result, JsonRequestBehavior.AllowGet);
                    return View("EditMRMUser", result);
                }
                return RedirectToAction("MRMUsers");

            }

        }



        [HttpPost]
        public ActionResult UpdateMrmUser(UserMrm model)
        {
            //List<Role> lstPerms = ViewBag.lstPerms;
            string currentUrl = "/Users/UpdateMrmUser";

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                //foreach (var item in (List<Role>)Session["Permissions"])
                //{
                //    if (item.Url == currentUrl)
                //    {
                //        UsersHelper u = new UsersHelper();
                //        try
                //        {
                //            model.User_Type = "7"; // MRM Users
                //            model.CreateBy = Convert.ToInt32(Session["userId"].ToString());

                //            var result = u.AddMrmUser(model);
                //            if (result == true)
                //            {
                //                return Json("ok", JsonRequestBehavior.AllowGet);
                //            }
                //            else
                //            {
                //                return Json("faile", JsonRequestBehavior.AllowGet);
                //            }
                //        }
                //        catch (Exception ex)
                //        {
                //            return Json(ex.Message, JsonRequestBehavior.AllowGet);
                //        }

                //    }
                //}
                //return RedirectToAction("Error", "Home");

                UsersHelper u = new UsersHelper();
                model.CreateBy = Convert.ToInt32(Session["userId"].ToString());

                if (model.Other_Citie_Ids != "ALL")
                {
                    model.Other_Citie_Ids = String.Join(",", model.OtherCitiesList);
                }

                if (model.Assign_Client_Ids != "ALL")
                {
                    model.Assign_Client_Ids = String.Join(",", model.ClientsList);
                }

                if (model.Assign_Central_Ids != "ALL")
                {
                    model.Assign_Central_Ids = String.Join(",", model.CentralClientsList);
                }


                   var result = u.UpdateMrmUser(model);

                return Json(result, JsonRequestBehavior.AllowGet);

            }

        }






        [HttpPost]
        public ActionResult SaveMrmUser(UserMrm model)
        {
            //List<Role> lstPerms = ViewBag.lstPerms;
            string currentUrl = "/Users/SaveMrmUser";

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                //foreach (var item in (List<Role>)Session["Permissions"])
                //{
                //    if (item.Url == currentUrl)
                //    {
                //        UsersHelper u = new UsersHelper();
                //        try
                //        {
                //            model.User_Type = "7"; // MRM Users
                //            model.CreateBy = Convert.ToInt32(Session["userId"].ToString());

                //            var result = u.AddMrmUser(model);
                //            if (result == true)
                //            {
                //                return Json("ok", JsonRequestBehavior.AllowGet);
                //            }
                //            else
                //            {
                //                return Json("faile", JsonRequestBehavior.AllowGet);
                //            }
                //        }
                //        catch (Exception ex)
                //        {
                //            return Json(ex.Message, JsonRequestBehavior.AllowGet);
                //        }

                //    }
                //}
                //return RedirectToAction("Error", "Home");

                UsersHelper u = new UsersHelper();
                model.CreateBy = Convert.ToInt32(Session["userId"].ToString());

                if (model.Other_Citie_Ids != "ALL")
                {
                    model.Other_Citie_Ids = String.Join(",", model.OtherCitiesList);
                }

                if (model.Assign_Client_Ids != "ALL")
                {
                    model.Assign_Client_Ids = String.Join(",", model.ClientsList);
                }

                if (model.Assign_Central_Ids != "ALL")
                {
                    model.Assign_Central_Ids = String.Join(",", model.CentralClientsList);
                }


                var result = u.AddMrmUser(model);
                //if (result == true)
                //{
                //    return Json("ok", JsonRequestBehavior.AllowGet);
                //}
                //else
                //{
                //    return Json("faile", JsonRequestBehavior.AllowGet);
                //}
                return Json(result, JsonRequestBehavior.AllowGet);

            }

        }






        //Create MRM Usre
        public ActionResult RegisterPortal(RegisterUser model)
        {
            //List<Role> lstPerms = ViewBag.lstPerms;
            string currentUrl = "/Users/RegisterPortal";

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
                        //RoleHelper rh = new RoleHelper();

                        //var lstbook = b.getBookingList();
                        //var citiesList = b.getAllCities().ToList();
                        //var usrtypes = rh.getUserTypes();

                        //ViewBag.Cities = new SelectList(citiesList, "City_Id", "City_name");
                        //ViewBag.UserType = new SelectList(usrtypes, "role_id", "user_role");

                        var usertype = Session["usertype"].ToString();
                        var userrole = Session["roleid"].ToString();
                        List<City> ctylst;

                        RoleHelper r = new RoleHelper();
                        var rol = r.getRoles();
                        var app = rol.Where(x => x.Role_Id == userrole).FirstOrDefault();
                        rol = rol.Where(x => x.App_Id == "2").ToList();
                        ViewBag.Role = new SelectList(rol, "role_id", "role_desc");


                        UsersHelper u = new UsersHelper();
                        var lst = u.getAllUserTypes();
                        var type_lst = lst.Where(x => x.App_Id == "2").ToList();
                        ViewBag.UserType = new SelectList(type_lst, "user_type_id", "user_type");


                        //ctylst = b.getAllCities(0);
                        ctylst = t.getAllTopayCities(0);

                        ViewBag.Title = "Register Portal - Express Center";
                        return View(ctylst);
                    }
                }
                return RedirectToAction("Error", "Home");
            }

        }


        public ActionResult SaveUser(RegisterUser model)
        {
            //List<Role> lstPerms = ViewBag.lstPerms;
            string currentUrl = "/Users/RegisterPortal";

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
                        UsersHelper u = new UsersHelper();
                        try
                        {
                            var result = u.AddPortalUser(model);
                            if (result == true)
                            {
                                return Json("ok", JsonRequestBehavior.AllowGet);
                            }
                            else
                            {
                                return Json("faile", JsonRequestBehavior.AllowGet);
                            }
                        }
                        catch (Exception ex)
                        {
                            return Json(ex.Message, JsonRequestBehavior.AllowGet);
                        }

                    }
                }
                return RedirectToAction("Error", "Home");
            }

        }



        //public ActionResult EditRole(int id)
        //{
        //    if (Session["userId"] != null)
        //    {
        //       // var id = Convert.ToInt32(Session["userId"]);

        //        UsersHelper u = new UsersHelper();
        //        var currentUser = u.getUserById(id);

        //        if ((currentUser != null) && (currentUser.Password == OldPassword))
        //        {
        //            if (OldPassword != user.Password)
        //            {
        //                currentUser.Password = user.Password;
        //                currentUser.Email = user.Email;

        //                u.EditProfile(currentUser);

        //                return View("UserProfile");
        //            }
        //            else
        //            {
        //                return Content("same");
        //            }
        //        }
        //        else
        //        {
        //            return Content("fail");
        //        }

        //    }
        //    else
        //    {
        //        return RedirectToAction("Login", "Users");
        //    }

        //}

        //public ActionResult ExpressUserList(string filter, string filter_by, string search, string search_by)
        //{
        //    //List<Role> lstPerms = ViewBag.lstPerms;
        //    string currentUrl = "/Users/ExpressUserList";

        //    if (Session["userId"] == null)
        //    {
        //        return RedirectToAction("Login", "Users");
        //    }
        //    else
        //    {
        //        foreach (var item in lstPerms)
        //        {
        //            if (item.Url == currentUrl)
        //            {
        //                UsersHelper u = new UsersHelper();
        //                List<RegisterUser> lstusr = new List<RegisterUser>();

        //                lstusr = u.getExpressUsers(filter, filter_by, search, search_by);
        //                var jsonResult = Json(lstusr, JsonRequestBehavior.AllowGet);
        //                jsonResult.MaxJsonLength = int.MaxValue;
        //                return jsonResult;
        //            }
        //        }
        //        return Content("error");
        //    }


        //    //if (Session["userId"] != null && Session["roleid"] != null)
        //    //{
        //    //    var role = Session["roleid"].ToString();
        //    //    var userid = Session["userId"].ToString();

        //    //    if ((role != "4" && role != "5") && (userid != null))
        //    //    {
        //    //        UsersHelper u = new UsersHelper();
        //    //        List<RegisterUser> lstusr = new List<RegisterUser>();

        //    //        lstusr = u.getExpressUsers(filter, filter_by, search, search_by);
        //    //        var jsonResult = Json(lstusr, JsonRequestBehavior.AllowGet);
        //    //        jsonResult.MaxJsonLength = int.MaxValue;
        //    //        return jsonResult;
        //    //    }
        //    //    else
        //    //    {
        //    //        return RedirectToAction("Error", "Home");
        //    //    }

        //    //}
        //    //else
        //    //{
        //    //    return RedirectToAction("Login", "Users");
        //    //}

        //}



        public ActionResult LeopardUsers()
        {
            //List<Role> lstPerms = ViewBag.lstPerms;
            string currentUrl = "/Users/LeopardUsers";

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
                        //UsersHelper u = new UsersHelper();
                        //List<RegisterUser> lstusr = new List<RegisterUser>();

                        //List<int> ct_ids = (List<int>)Session["cityId"];
                        //lstusr = u.getLeopardUsers();

                        TopayHelper t = new TopayHelper();
                        var citiesList = t.getToPayCities().ToList();

                        List<int> ct_ids = (List<int>)Session["cityId"];
                        citiesList = citiesList.Where(x => ct_ids.Contains(Convert.ToInt32(x.City_Id))).ToList();

                        ViewBag.Title = "Leopards Users List - Express Center";
                        return View();
                    }
                }
                return RedirectToAction("Error", "Home");
            }

        }


        public ActionResult PortalUsers()
        {
            //List<Role> lstPerms = ViewBag.lstPerms;
            string currentUrl = "/Users/PortalUsers";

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
                        //UsersHelper u = new UsersHelper();
                        //List<RegisterUser> lstusr = new List<RegisterUser>();

                        //List<int> ct_ids = (List<int>)Session["cityId"];
                        //lstusr = u.getPortalUsers();
                        ViewBag.Title = "Portal Users List - Express Center";
                        return View();
                    }
                }
                return RedirectToAction("Error", "Home");
            }

        }


        /***** Old user list *****/
        //public ActionResult UserList(string filter, string filter_by, string search, string user_type)
        //{
        //    //List<Role> lstPerms = ViewBag.lstPerms;
        //    string currentUrl = "/Users/UserList";

        //    if (Session["userId"] == null)
        //    {
        //        return RedirectToAction("Login", "Users");
        //    }
        //    else
        //    {
        //        UsersHelper u = new UsersHelper();
        //        TopayHelper t = new TopayHelper();

        //        List<RegisterUser> lstusr = new List<RegisterUser>();
        //        List<int> ct_ids = (List<int>)Session["cityId"];
        //        var userid = Session["userId"].ToString();
        //        lstusr = t.getLeopardUsers(filter, filter_by, search);

        //        var jsonResult = Json(lstusr, JsonRequestBehavior.AllowGet);
        //        jsonResult.MaxJsonLength = int.MaxValue;
        //        return jsonResult;
        //    }

        //}



        public ActionResult UserList(string filter, string filter_by, string search, string user_type)
        {
            //List<Role> lstPerms = ViewBag.lstPerms;
            string currentUrl = "/Users/UserList";

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                UsersHelper u = new UsersHelper();
                TopayHelper t = new TopayHelper();

                List<RegisterUser> lstusr = new List<RegisterUser>();
                List<int> ct_ids = (List<int>)Session["cityId"];
                var userid = Session["userId"].ToString();

                //lstusr = t.getLeopardUsers(filter, filter_by, search, user_type); //old code

                var lst = t.getAllTopayUsers();

                if (user_type == "7")
                {
                    lst = lst.Where(x => x.User_type == 7).ToList();
                }

                var jsonResult = Json(lst, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }

        }


        //[HttpPost]
        //public ActionResult DeleteUser(int user_id)
        //{
        //    //List<Role> lstPerms = ViewBag.lstPerms;
        //    string currentUrl = "/Users/DeleteUser";

        //    if (Session["userId"] == null)
        //    {
        //        return RedirectToAction("Login", "Users");
        //    }
        //    else
        //    {
        //        foreach (var item in lstPerms)
        //        {
        //            if (item.Url == currentUrl)
        //            {
        //                UsersHelper u = new UsersHelper();
        //                

        //                try
        //                {
        //                    var user = u.getExpressUserById(user_id);
        //                    u.deleteUser(user.userid);
        //                    return Json("success", JsonRequestBehavior.AllowGet);
        //                }
        //                catch (Exception ex)
        //                {
        //                    return Json(ex.Message.ToString(), JsonRequestBehavior.AllowGet);
        //                    throw;
        //                }
        //            }
        //        }
        //        return RedirectToAction("Error", "Home");
        //    }

        //    //var role = Session["roleid"].ToString();
        //    //var userid = Session["userId"].ToString();
        //    //if ((role == "1" || role == "2" || role == "3") && (userid != null))
        //    //{
        //    //    UsersHelper u = new UsersHelper();
        //    //    

        //    //    var currentUser = u.getExpressUserById(user.userid);
        //    //    currentUser.Password = user.Password;

        //    //    u.updateExpressUser(currentUser);

        //    //    return RedirectToAction("ExpressUsers");
        //    //}
        //    //else
        //    //{
        //    //    return RedirectToAction("Login", "Users");
        //    //}


        //}


        [HttpGet]
        public ActionResult EditPortalUsers(string roleid, string userid, string ctid)
        {
            //List<Role> lstPerms = ViewBag.lstPerms;
            string currentUrl = "/Users/EditPortalUsers";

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
                        var usrtype = Session["usertype"].ToString();
                        ViewBag.RoleId = roleid;

                        RoleHelper r = new RoleHelper();
                        var rol = r.getRoles().ToList();

                        ////seperate roles by app_id//
                        rol = rol.Where(x => x.App_Id == "2").ToList();
                        ViewBag.UserType = new SelectList(rol, "role_id", "role_desc", roleid);

                        UsersHelper u = new UsersHelper();
                        var lst = u.getAllUsers();
                        var userRrole = lst.Where(x => x.role_id == roleid && x.userid.ToString() == userid).FirstOrDefault();
                        ViewBag.UserId = userRrole.userid;


                        TopayHelper t = new TopayHelper();
                        var ctylst = t.getCitiesByUserRole(Convert.ToInt32(userRrole.userid), Convert.ToInt32(userRrole.role_id));
                        //var prmlst = b.getCitiesByUserRole(Convert.ToInt32(userRrole.userid), Convert.ToInt32(userRrole.role_id));


                        var cityList = t.getToPayCities().ToList();
                        ViewBag.DefaultCity = new SelectList(cityList, "CityId", "City_Name", ctid);

                        ViewBag.Title = "Edit Portal User - Express Center";
                        return View(ctylst);
                    }
                }
                return Json("UnAuthorized", JsonRequestBehavior.AllowGet);
            }

        }


        // Update Portal Users
        [HttpPost]
        public ActionResult UpdatePortalUsers(RegisterUser user)
        {
            //List<Role> lstPerms = ViewBag.lstPerms;
            string currentUrl = "/Users/EditPortalUsers";

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                UsersHelper u = new UsersHelper();
                var result = u.updatePortalUser(user);

                ////if (result == true && user[0].User_Id == Session["userId"].ToString()) // if login user and updated users are same (updation for current user only)
                ////{
                ////    var cityList = user.Select(x => x.City_Id).ToList();

                ////    Session.Remove("cityId");
                ////    Session["cityId"] = null;
                ////    Session["cityId"] = cityList;

                ////    Session.Remove("ctid");
                ////    Session["ctid"] = null;
                ////    Session["ctid"] = cityList.FirstOrDefault().ToString().PadLeft(5, '0');
                ////}


                // //edUser.Password = newPass;
                // //u.EditUser(edUser);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpPost]
        public ActionResult DeleteUser(int user_id)
        {
            //List<Role> lstPerms = ViewBag.lstPerms;
            string currentUrl = "/Users/DeleteUser";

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
                        UsersHelper u = new UsersHelper();
                        

                        try
                        {
                            var user = u.getExpressUserById(user_id);
                            u.deleteUser(user.userid);
                            return Json("success", JsonRequestBehavior.AllowGet);
                        }
                        catch (Exception ex)
                        {
                            return Json(ex.Message.ToString(), JsonRequestBehavior.AllowGet);
                            throw;
                        }
                    }
                }
                return Json("UnAuthorized", JsonRequestBehavior.AllowGet);
            }
        }


        ////Get Last User
        //public ActionResult GetLastUser()
        //{
        //    var usr = Session["userId"].ToString();
        //    UsersHelper u = new UsersHelper();
        //    RegisterUser user = new RegisterUser();

        //    user = u.getLastUser();

        //    var jsonResult = Json(user, JsonRequestBehavior.AllowGet);
        //    jsonResult.MaxJsonLength = int.MaxValue;
        //    return jsonResult;
        //}

        public ActionResult Logout()
        {

            Session.Clear();
            Session.Abandon();

            return RedirectToAction("Login", "Users");
        }
    }
}