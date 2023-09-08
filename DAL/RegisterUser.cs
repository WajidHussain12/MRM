using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DAL
{
    public class RegisterUser
    {
        public int userid { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public int User_type { get; set; }
        public int User_Emp_num { get; set; }
        public string ConfirmPasswrod { get; set; }
        //public string OldPassword { get; set; }
        public string role_id { get; set; }
        public string role_desc { get; set; }
        public string Email { get; set; }
        public string Default_CityId { get; set; } //default city of multi city users
        public string DefaultCity { get; set; } //default city of multi city users
        public string Cityid { get; set; }
        public int City_Id { get; set; }
        public string CityName { get; set; }
        public string CityShortCode { get; set; }
        public int ExprCenterid { get; set; }
        public string ExpressCenterName { get; set; }
        public List<string> Cities { get; set; }
        public bool inactive { get; set; }
        public byte is_delete { get; set; }
        public bool is_login { get; set; }

        public List<UserRole> Userrolecity { get; set; }
    }


    public class UserRole
    {
        public int User_Id { get; set; }
        public int City_Id { get; set; }
        public int Role_Id { get; set; }
    }


    public class UserApplication
    {
        //public string User_Id { get; set; }
        //public string Username { get; set; }
        //public string City_Id { get; set; }
        //public string City { get; set; }
        //public string Role_Id { get; set; }
        //public string Role { get; set; }
        public string User_Type_Id { get; set; }
        public string User_Type { get; set; }
        public string App_Id { get; set; }
        public string App_Name { get; set; }
    }




    public class UserMrm
    {
        public int User_Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string User_Type { get; set; }
        public string Role_Id { get; set; }
        public string Role_Name { get; set; }
        public string Default_City_Id { get; set; }
        public string Default_City { get; set; }
        public string Other_Citie_Ids { get; set; }
        public List<City> User_Assign_Cities { get; set; }
        public string Assign_Client_Ids { get; set; }
        public List<Client> User_Clients { get; set; }
        public string Assign_Central_Ids { get; set; }
        public List<Client> User_CentralClients { get; set; }
        public string First_Name { get; set; }
        public string Last_Name { get; set; }
        public string Employee_No { get; set; }
        public string Email { get; set; }
        public string User_Level { get; set; }
        public string Phone { get; set; }
        public string Mobile { get; set; }
        public string Poc_Low_Name { get; set; }
        public string Poc_Low_Mobile { get; set; }
        public string Poc_Low_Email { get; set; }
        public string Poc_Mid_Name { get; set; }
        public string Poc_Mid_Mobile { get; set; }
        public string Poc_Mid_Email { get; set; }
        public string Poc_Top_Name { get; set; }
        public string Poc_Top_Mobile { get; set; }
        public string Poc_Top_Email { get; set; }
        public string Sale_Person_Name { get; set; }
        public string Sale_Person_Mobile { get; set; }
        public string Sale_Person_Email { get; set; }
        public string Leopard_Name { get; set; }
        public string Leopard_Mobile { get; set; }
        public string Leopard_Email { get; set; }

        //
        public List<string> OtherCitiesList { get; set; }
        public List<string> ClientsList { get; set; }
        public List<string> CentralClientsList { get; set; }
        //
        public int CreateBy { get; set; }
        public string CreateDate { get; set; }
        public string UpdateDate { get; set; }
       
    }

}
