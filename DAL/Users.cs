using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DAL
{
    public class Users
    {
        public int Userid { get; set; }
        public string userName { get; set; }
        public string userPassword { get; set; }
        public int userType { get; set; }
        public string user_employee_no { get; set; }
        public string useremail { get; set; }
        public bool inactive { get; set; }
        public byte is_delete { get; set; }
        public bool is_login { get; set; }
        public List<int> cityid { get; set; }
        public string cityName { get; set; }
        public string cityShortCode { get; set; }
        public int expid { get; set; }
        public string expressName { get; set; }
        public int roleId { get; set; }
        public string RoleName { get; set; }
        public string expressUser_cityid { get; set; }
        public string expressUser_city { get; set; }
        public string expressUser_cityCode { get; set; }
        public string portalUser_cityid { get; set; }
        public string portalUser_city { get; set; }
        public string portalUser_cityCode { get; set; }
        public int app_id { get; set; }
        public string default_cityid { get; set; }


        //Required for MRM
        public string default_city { get; set; }
        public string other_city_ids { get; set; }
        public string other_cities { get; set; }
        public string assign_client_ids { get; set; }
        public string assign_central_ids { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public string user_level { get; set; }
        public string mobile { get; set; }
        public string phone { get; set; }
    }
}