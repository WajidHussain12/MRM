using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TopayClient.Models
{
    public class UserModel
    {
        public int Userid { get; set; }
        public string username { get; set; }
        public string password { get; set; }
        public string useremail { get; set; }
        public string userEmpNo { get; set; }
        public string usertype { get; set; }
        public string Default_CityId { get; set; } //default city of multi city users
        public List<int> cityid { get; set; }
        public string cityName { get; set; }
        public string cityShortCode { get; set; }
        public int expid { get; set; }

        public List<UserRole> Userrolecity { get; set; }

    }
    public class UserRole
    {
        public int User_Id { get; set; }
        public int City_Id { get; set; }
        public int Role_Id { get; set; }
    }
}