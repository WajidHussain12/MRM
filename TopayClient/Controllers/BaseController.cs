using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TopayClient.Models;

namespace TopayClient.Controllers
{
    public class BaseController : Controller
    {
        static List<Role> lstUrl = null;
        static List<Role> lstPerm = null;



        /*** New Login ****/
        public ActionResult Login(string user, string pass, string type)
        {
            var login_msg = "";
            try
            {
                if (!string.IsNullOrWhiteSpace(user) || !string.IsNullOrWhiteSpace(pass))
                {
                    UsersHelper u = new UsersHelper();

                    List<Users> result = null;

                    if (type == "TOPAY")
                    {
                        result = u.getUserByUsernamePassword(user.Trim(), pass.Trim());
                        //Filler Topay Users only
                        result = result.Where(x => x.userType == 3 || x.userType == 7).ToList();

                        if (result != null && result.Count > 0) 
                        {
                            TopayLogin(result);
                        }
                        else 
                        {
                            login_msg = "wrong";
                            return Json(login_msg, JsonRequestBehavior.AllowGet);
                        }

                    }
                    else if (type == "MRM")
                    {
                        result = u.getMrmUserByUsernamePassword(user.Trim(), pass.Trim());

                        if (result != null && result.Count > 0)
                        {
                            MrmLogin(result[0]);
                        }
                        else
                        {
                            login_msg = "wrong";
                            return Json(login_msg, JsonRequestBehavior.AllowGet);
                        }

                    }


                    Users usr = new Users();
                    usr.roleId = result.Select(x => x.roleId).FirstOrDefault();
                    usr.userType = Convert.ToInt16(result.Select(x => x.userType).FirstOrDefault());

                    return Json(usr, JsonRequestBehavior.AllowGet);

                }
                else
                {
                    return Json("Please enter username and password", JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {

                login_msg = "Error occured.";

                return Json(login_msg,JsonRequestBehavior.AllowGet);
            }

        }



        public void TopayLogin(List<Users> result)
        {
            string login_msg = "";
            //BookingHelper b = new BookingHelper();
            TopayHelper t = new TopayHelper();
            RoleHelper r = new RoleHelper();
            CardHelper cd = new CardHelper();

            var appId = result.Select(x => x.app_id).FirstOrDefault();
            var roleid = result.Select(x => x.roleId).FirstOrDefault();
            var userType = result.Select(x => x.userType).FirstOrDefault();
            var userId = result.Select(x => x.Userid).FirstOrDefault();
            var userName = result.Select(x => x.userName).FirstOrDefault();
            var cityId = result.Select(x => x.expressUser_cityid).FirstOrDefault();
            var city_shortCode = result.Select(x => x.expressUser_cityCode).FirstOrDefault();
            //var expsId = result.Select(x => x.expid).FirstOrDefault();
            var defalut_ctid = result.Select(x => x.default_cityid).FirstOrDefault();

            var lst = r.getRoles();

            var cityid = "";

            Session["userId"] = userId;
            Session["usertype"] = userType;
            Session["userName"] = userName;
            Session["userEmail"] = "";
            Session["userEmpNo"] = 0;
            Session["appid"] = appId;
            Session["app"] = "TOPAY";
            Session["d_barcode"] = city_shortCode;

            var User_Assigned_Stations = result.Select(x => new City
            {
                City_Id = Convert.ToInt32(x.portalUser_cityid),
                CityId = x.portalUser_cityid.PadLeft(5, '0'),
                City_Name = x.portalUser_city,
                City_Short_Code = x.cityShortCode
            }).ToList();

            Session["user_cities"] = User_Assigned_Stations.ToList();

            List<int> topay_City_ids = result.Select(x => Convert.ToInt32(x.portalUser_cityid)).ToList();//user type 3;

            Session["roleid"] = roleid;

            /**** Session Default City ****/
            if (string.IsNullOrEmpty(defalut_ctid) || (defalut_ctid == "0"))
            {
                cityid = topay_City_ids.FirstOrDefault().ToString().PadLeft(5, '0').ToString();
                Session["ctid"] = cityid;
                //bc_lst = barcode_lst.Where(x => x.City_Id == cityid).FirstOrDefault();
                //Session["barcode"] = bc_lst.Barcode;
            }
            else
            {
                cityid = defalut_ctid.ToString().PadLeft(5, '0').ToString();
                Session["ctid"] = cityid;
            }

            /**** Session Other Cities ****/
            Session["cityId"] = topay_City_ids;

            /**** Session Barcode ****/
            ToPay bc_lst = null;
            var barcode_lst = t.getBarcode().ToList();
            bc_lst = barcode_lst.Where(x => x.City_Id == cityid).FirstOrDefault();
            Session["barcode"] = bc_lst.Barcode;


            /**** Session Menu Urls for Layout ****/
            lstUrl = r.getUserUrls(roleid);
            Session["Urls"] = lstUrl; //for Layout links

            /**** Session Menu Urls for Controller Authentication ****/
            lstPerm = r.getUsersPermissions(roleid);
            Session["Permissions"] = lstPerm; // for controller action links

            login_msg = "true";
            //return Json(login_msg, JsonRequestBehavior.AllowGet);

        }

        public void MrmLogin(Users result)
        {
            try
            {
                string login_msg = "";
            //BookingHelper b = new BookingHelper();
            TopayHelper t = new TopayHelper();
            RoleHelper r = new RoleHelper();
            CardHelper cd = new CardHelper();

            var appId = result.app_id;
            var roleid = result.roleId;
            var userType = result.userType;
            var userId = result.Userid;
            var userName = result.userName;
            var cityId = result.default_cityid;
            var city_shortCode = result.cityShortCode;
            //var expsId = result.Select(x => x.expid).FirstOrDefault();
            var defalut_ctid = result.default_cityid;

            var lst = r.getRoles();

            var cityid = "";

            Session["userId"] = userId;
            Session["usertype"] = userType;
            Session["userName"] = userName;
            Session["userEmail"] = "";
            Session["userEmpNo"] = 0;
            Session["appid"] = appId;
            
            Session["app"] = "MRM";
            Session["roleid"] = roleid;
            Session["d_barcode"] = city_shortCode;

            
            var mrm_city_lst = cd.getAllCities();

            //List<int> mrm_City_ids = null;
               
            List<City> User_Assigned_Stations = null;
            List<Client> User_Assigned_Clients = null;
            List<Client> User_Assigned_Centrals = null;

          
                       
            /**** Session Default City ****/
            if (string.IsNullOrEmpty(defalut_ctid) || (defalut_ctid == "0"))
            {
                //cityid = mrm_City_ids.FirstOrDefault().ToString().PadLeft(5, '0').ToString();
                Session["ctid"] = cityid;
            }
            else
            {
                cityid = defalut_ctid.ToString().PadLeft(5, '0').ToString();
                Session["ctid"] = defalut_ctid;
            }

   
            /**** Session Barcode ****/
            Session["barcode"] = city_shortCode.ToUpper();


            /**** Session Other Cities - with name ****/
            if (result.other_city_ids == "ALL" || result.other_city_ids == null)
            {
                //User_Assigned_Stations = mrm_city_lst;

                //User_Assigned_Stations = User_Assigned_Stations.Select(x => new City
                //{
                //    CityId = x.CityId,
                //    City_Name = x.City_Name,
                //    City_Short_Code = x.City_Short_Code
                //}).ToList();

                Session["user_cities"] = mrm_city_lst;
                //mrm_City_ids = User_Assigned_Stations.Select(x => Convert.ToInt32(x.CityId)).ToList();
            }
            else
            {
                List<string> other_ct_ids = result.other_city_ids.Split(',').ToList();
                User_Assigned_Stations = mrm_city_lst.Where(c => other_ct_ids.Any(x => x.ToString().PadLeft(5, '0').Equals(c.CityId.ToString().PadLeft(5, '0')))).ToList();

                User_Assigned_Stations = User_Assigned_Stations.Select(x => new City
                {
                    City_Id = Convert.ToInt32(x.CityId),
                    CityId = x.CityId,
                    City_Name = x.City_Name,
                    City_Short_Code = x.City_Short_Code
                }).ToList();

                //mrm_City_ids = new List<int>(result.other_city_ids.Split(',').Select(int.Parse));

                Session["user_cities"] = User_Assigned_Stations.ToList();
            }


            /**** Session Other Cities - Ids only****/
            //Session["cityId"] = mrm_City_ids;


            /**** Session User Assign Clients ****/
            if (result.assign_client_ids == "ALL" || result.assign_client_ids == null)
            {
                Session["user_clients"] = "ALL";
            }
            else
            {
                var clnt_lst = cd.getClients(result.default_cityid).ToList();

                List<string> usr_clnt_ids = result.assign_client_ids.Split(',').ToList();

                User_Assigned_Clients = clnt_lst.Where(c => usr_clnt_ids.Any(x => x.ToString().PadLeft(6, '0').Equals(c.Clnt_Id.ToString().PadLeft(6, '0')))).ToList();

                Session["user_clients"] = User_Assigned_Clients.ToList();
            }



            /**** Session User Assign Central Clients ****/
            if (string.IsNullOrEmpty(result.assign_central_ids))
            {
                Session["user_central_clients"] = null;
            }
            else
            {
                var central_lst = cd.getCentralClients().ToList();

                List<string> usr_central_ids = result.assign_central_ids.Split(',').ToList();

                User_Assigned_Centrals = central_lst.Where(c => usr_central_ids.Any(x => Convert.ToInt32(x.ToString()).Equals(Convert.ToInt32(c.Central_Id)))).ToList();

                Session["user_central_clients"] = User_Assigned_Centrals.ToList();
            }

            /**** Session Menu Urls for Layout ****/
            lstUrl = r.getUserUrls(roleid);
            Session["Urls"] = lstUrl; //for Layout links

            /**** Session Menu Urls for Controller Authentication ****/
            lstPerm = r.getUsersPermissions(roleid);
            Session["Permissions"] = lstPerm; // for controller action links

            login_msg = "true";
            //return Json(login_msg, JsonRequestBehavior.AllowGet);

            Users usr = new Users();
            usr.roleId = roleid;
            usr.userType = Convert.ToInt16(userType);

            }
            catch (Exception ex)
            {
                
                throw ex;
            }
        }




        /***** Not Using *****/
        public ActionResult isLogin(UserModel user)
        {
            RoleHelper r = new RoleHelper();
            TopayHelper t = new TopayHelper();

            var lst = r.getRoles();
            //var rid = lst.Where(x => x.Role_Desc == "Users").FirstOrDefault();
            //int roleid = Convert.ToInt32(rid.Role_Id);

            List<int> topay_City_ids;
            var cityid = "";

            Session["userId"] = user.Userid;
            Session["usertype"] = user.usertype;
            Session["userName"] = user.username;
            Session["userEmail"] = user.useremail;
            Session["userEmpNo"] = user.userEmpNo;

            int roleid = user.Userrolecity.Select(x => x.Role_Id).FirstOrDefault();
            topay_City_ids = user.Userrolecity.Select(x => x.City_Id).ToList(); //user type 3;

            Session["roleid"] = roleid;

            /**** Session Default City ****/
            if (string.IsNullOrEmpty(user.Default_CityId) || (user.Default_CityId == "0"))
            {
                cityid = topay_City_ids.FirstOrDefault().ToString().PadLeft(5, '0').ToString();
                Session["ctid"] = cityid;
                //bc_lst = barcode_lst.Where(x => x.City_Id == cityid).FirstOrDefault();
                //Session["barcode"] = bc_lst.Barcode;
            }
            else
            {
                cityid = user.Default_CityId.ToString().PadLeft(5, '0').ToString();
                Session["ctid"] = cityid;
            }

            /**** Session Other Cities ****/
            Session["cityId"] = topay_City_ids;

            /**** Session Barcode ****/
            ToPay bc_lst = null;
            var barcode_lst = t.getBarcode().ToList();
            bc_lst = barcode_lst.Where(x => x.City_Id == cityid).FirstOrDefault();
            Session["barcode"] = bc_lst.Barcode;

            /**** Session Application type ****/
            var apid = lst.Where(x => x.Role_Id == roleid.ToString()).Select(x => x.App_Id).FirstOrDefault();
            Session["appId"] = lst.Where(x => x.Role_Id == roleid.ToString()).Select(x => x.App_Id).FirstOrDefault();

            /**** Session Menu Urls for Layout ****/
            lstUrl = r.getUserUrls(roleid);
            Session["Urls"] = lstUrl; //for Layout links

            /**** Session Menu Urls for Controller Authentication ****/
            lstPerm = r.getUsersPermissions(roleid);
            Session["Permissions"] = lstPerm; // for controller action links

            return Json(roleid, JsonRequestBehavior.AllowGet);
        }


        public ActionResult UpdateUrlSession(List<Role> lstPrms)
        {
            
            RoleHelper r = new RoleHelper();

            var rolid = lstPerm.Select(x => x.Role_Id).FirstOrDefault();

            lstUrl = r.getUserUrls(Convert.ToInt32(rolid));
            Session["Urls"] = lstUrl; //for Layout links

            lstPerm = r.getUsersPermissions(Convert.ToInt32(rolid));
            Session["Permissions"] = lstPerm; // for controller action links

            return Json(true, JsonRequestBehavior.AllowGet);
        }


        public ActionResult UpdateCityIdSession(List<DAL.UserRole> user)
        {
            TopayHelper t = new TopayHelper();
            RoleHelper r = new RoleHelper();

            var barcode_lst = t.getBarcode().ToList();

            var roleid = user.Select(x => x.Role_Id).FirstOrDefault();
            var topay_City_ids = user.Select(x => x.City_Id).ToList(); //user type 3;

            Session["roleid"] = roleid;
            Session["cityId"] = topay_City_ids;
            Session["ctid"] = topay_City_ids.FirstOrDefault().ToString().PadLeft(5, '0');

            //Session["barcodeList"] = barcode_lst; (lcs city)
            var ctid = topay_City_ids.FirstOrDefault().ToString().PadLeft(5, '0').ToString();
            var bar_code = barcode_lst.Where(x => x.City_Id == ctid).FirstOrDefault();
            Session["barcode"] = bar_code.Barcode;

            return Json(true, JsonRequestBehavior.AllowGet);
        }


    }
}