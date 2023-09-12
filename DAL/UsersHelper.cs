using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using MySql.Data.MySqlClient;
using System.Data;
using Dapper;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace DAL
{
    public class UsersHelper
    {
        //for login - old
        //public RegisterUser getUserByUsernamePassword(string username, string pass)
        //{
        //    MySqlConnection conn = new MySqlConnection(globalVariables.connString);
        //    MySqlCommand command = conn.CreateCommand();
        //    MySqlDataReader dr = null;

        //    try
        //    {
        //        conn.Open();
        //        command.CommandText = @"SELECT * FROM leopardsadmin.users where user_name = '" + username + "' and user_password = '" + pass + "' ";
        //        dr = command.ExecuteReader();
        //        RegisterUser usr = new RegisterUser();
        //        while (dr.Read())
        //        {
        //            usr.userid = Convert.ToInt32(dr["user_id"].ToString());
        //            usr.User_type = Convert.ToInt32(dr["user_type"].ToString());
        //            usr.Username = dr["user_name"].ToString();
        //            usr.Email = dr["user_email"].ToString();
        //            usr.User_Emp_num = Convert.ToInt32(dr["user_employee_no"].ToString());
        //            usr.Password = dr["user_password"].ToString();
        //            usr.inactive = Convert.ToBoolean(dr["inactive"].ToString());
        //            usr.is_delete = Convert.ToByte(dr["is_delete"].ToString());
        //            usr.is_login = Convert.ToBoolean(dr["is_login"].ToString());
        //            usr.Cityid = dr["city_id"].ToString();
        //            usr.ExprCenterid = Convert.ToInt32(dr["express_id"].ToString());
        //            usr.Userrolecity = null;
        //        }
        //        conn.Close();

        //        conn.Open();
        //        command.CommandText = @"SELECT * FROM lcs_int.role_cities r where user_id = '" + usr.userid + "' ";
        //        dr = command.ExecuteReader();
        //        List<UserRole> roleList = new List<UserRole>();
        //        while (dr.Read())
        //        {
        //            UserRole role = new UserRole();
        //            role.User_Id = Convert.ToInt32(dr["user_id"].ToString());
        //            role.Role_Id = Convert.ToInt32(dr["role_id"].ToString());
        //            role.City_Id = Convert.ToInt32(dr["city_id"].ToString());
        //            roleList.Add(role);
        //        }
        //        conn.Close();

        //        usr.Userrolecity = roleList;

        //        return usr;

        //    }
        //    catch (Exception ex)
        //    {

        //        throw ex;
        //    }

        //}


        // login user - new
        public List<Users> getUserByUsernamePassword(string username, string pass)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();
            MySqlDataReader dr = null;

            try
            {
                conn.Open();
                //command.CommandText = @"SELECT * FROM leopardsadmin.users where user_name = '" + username + "' and user_password = '" + pass + "' ";
                command.CommandText = @"SELECT u.user_id, 
                        u.user_name, 
                        u.user_password, 
                        u.user_type, 
                        u.user_email, 
                        u.user_employee_no, 
                        u.city_id    AS expressUser_cityid, 
                        u.city_id    AS default_cityid, 
                        ec.city_name AS expressUser_city, 
                        ec.city_short_code AS expressUser_cityCode,
                        u.express_id, 
                        e.express_name, 
                        u.inactive,
                        u.is_delete,
                        u.is_login,
                        rc.role_id, 
                        r.role_desc, 
                        rc.city_id   AS portalUser_cityid, 
                        pc.city_name AS portalUser_city, 
                        pc.city_short_code AS portalUser_cityCode,
                        r.app_id 
                FROM leopardsadmin.users u
                left join lcs_int.role_cities rc on u.user_id = rc.user_id
                left join lcs_int.roles r on rc.role_id = r.role_id
                left join leopards.city ec on CAST(u.city_id AS UNSIGNED) = ec.city_id
                left join leopards.city pc on rc.city_id = pc.city_id
                left join leopards.expresscenter e on CAST(u.express_id AS UNSIGNED) = e.expressCenter_id
                where u.user_name = '" + username + "' and user_password = '" + pass + "' ";

                dr = command.ExecuteReader();
                List<Users> lst = new List<Users>();
                while (dr.Read())
                {
                    Users usr = new Users();
                    usr.Userid = Convert.ToInt32(dr["user_id"].ToString());
                    usr.userType = Convert.ToInt32(dr["user_type"].ToString());
                    usr.userName = dr["user_name"].ToString();
                    usr.useremail = dr["user_email"].ToString();
                    usr.user_employee_no = dr["user_employee_no"].ToString();
                    usr.userPassword = dr["user_password"].ToString();
                    usr.inactive = Convert.ToBoolean(dr["inactive"].ToString());
                    usr.is_delete = Convert.ToByte(dr["is_delete"].ToString());
                    usr.is_login = Convert.ToBoolean(dr["is_login"].ToString());
                    usr.expid = Convert.ToInt32(dr["express_id"].ToString());                   
                    usr.expressName = dr["express_name"].ToString();
                    usr.expressUser_cityid = dr["expressUser_cityid"].ToString();
                    usr.expressUser_city = dr["expressUser_city"].ToString();
                    usr.expressUser_cityCode = dr["expressUser_cityCode"].ToString();
                    usr.default_cityid = dr["default_cityid"].ToString();

                    if (dr["user_type"].ToString() == "2")
                    {
                        usr.roleId = 5;
                        usr.RoleName = "Users";
                        usr.app_id = 1;
                    }
                    else
                    {
                        usr.roleId = (dr["role_id"] == DBNull.Value) ? 0 : Convert.ToInt32(dr["role_id"].ToString());
                        usr.RoleName = dr["role_desc"].ToString();
                        usr.portalUser_cityid = dr["portalUser_cityid"].ToString();
                        usr.portalUser_city = dr["portalUser_city"].ToString();
                        usr.portalUser_cityCode = dr["portalUser_cityCode"].ToString();
                        usr.app_id = (dr["app_id"] == DBNull.Value) ? 0 : Convert.ToInt32(dr["app_id"].ToString());
                    }

                    lst.Add(usr);
                }
                conn.Close();

                return lst;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }



        //for validation
        public List<RegisterUser> getListUsers()
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                string sql = @"SELECT * FROM leopardsadmin.users";
                conn.Open();
                command.CommandText = sql;

                MySqlDataReader dr = command.ExecuteReader();

                List<RegisterUser> lstusers = new List<RegisterUser>();
                while (dr.Read())
                {
                    RegisterUser usr = new RegisterUser();

                    usr.userid = Convert.ToInt32(dr["user_id"].ToString());
                    usr.Username = dr["user_name"].ToString();
                    usr.Password = dr["user_password"].ToString();
                    usr.Email = dr["user_email"].ToString();
                    usr.User_Emp_num = Convert.ToInt32(dr["user_employee_no"].ToString());
                    usr.User_type = Convert.ToInt32(dr["user_type"].ToString());
                    usr.Cityid = dr["city_id"].ToString();
                    usr.ExprCenterid = Convert.ToInt32(dr["express_id"].ToString());

                    lstusers.Add(usr);

                }


                conn.Close();

                return lstusers;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }


        public RegisterUser getUserById(int id)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                //                string sql = @"SELECT us.*, exp.express_Name AS express_name, c.City_name AS city_name, c.city_short_code AS city_code   
                //                                            FROM leopardsadmin.users us 
                //                                            INNER JOIN leopards.expresscenter exp ON us.express_id = exp.expressCenter_id 
                //                                            INNER JOIN leopards.city c ON us.city_id = c.City_id
                //                                            WHERE us.user_id = "+id;

                conn.Open();
                command.CommandText = "SELECT * FROM leopardsadmin.users WHERE user_id = " + id;

                MySqlDataReader dr = command.ExecuteReader();

                RegisterUser usr = new RegisterUser();

                while (dr.Read())
                {
                    usr.userid = Convert.ToInt32(dr["user_id"].ToString());
                    usr.Username = dr["user_name"].ToString();
                    usr.Password = dr["user_password"].ToString();
                    usr.Email = dr["user_email"].ToString();
                    usr.User_Emp_num = Convert.ToInt32(dr["user_employee_no"].ToString());
                    usr.User_type = Convert.ToInt32(dr["user_type"].ToString());
                    usr.Cityid = dr["city_id"].ToString();
                    usr.ExprCenterid = Convert.ToInt32(dr["express_id"].ToString());
                }

                conn.Close();

                return usr;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }


        public List<UserApplication> getAllUserTypes()
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {

                string sql = @"SELECT u.user_type_id, u.user_type, u.app_id, a.app_name
                FROM leopardsadmin.user_type u
                Left join lcs_int.application a on u.app_id = a.app_id ";

                conn.Open();
                command.CommandText = sql;

                MySqlDataReader dr = command.ExecuteReader();

                List<UserApplication> lst = new List<UserApplication>();
                while (dr.Read())
                {
                    UserApplication usr = new UserApplication();

                    usr.User_Type_Id = dr["user_type_id"].ToString();
                    usr.User_Type = dr["User_Type"].ToString();

                    usr.App_Id = dr["app_id"].ToString();
                    usr.App_Name = dr["app_name"].ToString();

                    lst.Add(usr);

                }

                conn.Close();

                return lst;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }


        public List<RegisterUser> getAllUsers()
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                //               string sql = @"SELECT us.*, exp.express_Name AS express_name, c.City_name AS city_name, c.city_short_code AS city_code   
                //                                            FROM leopardsadmin.users us 
                //                                            LEFT JOIN leopards.expresscenter exp ON us.express_id = exp.expressCenter_id 
                //                                            LEFT JOIN leopards.city c ON us.city_id = c.City_id";

                string sql = @"SELECT DISTINCT u.user_id,u.user_type,u.user_name,u.user_email,u.user_employee_no,u.user_password,u.city_id,c.city_name,c.city_short_code,r.role_id, r.role_desc
                                        FROM leopardsadmin.users u
                                        LEFT JOIN lcs_int.role_cities rc ON u.user_id = rc.user_id
                                        LEFT JOIN lcs_int.roles r on rc.role_id = r.role_id
                                        LEFT JOIN leopards.city c on u.city_id = c.city_id order by u.user_id ";

                conn.Open();
                command.CommandText = sql;

                MySqlDataReader dr = command.ExecuteReader();

                List<RegisterUser> lstusers = new List<RegisterUser>();
                while (dr.Read())
                {
                    RegisterUser usr = new RegisterUser();

                    usr.userid = Convert.ToInt32(dr["user_id"].ToString());
                    usr.Username = dr["user_name"].ToString();
                    usr.Password = dr["user_password"].ToString();
                    usr.Email = dr["user_email"].ToString();
                    usr.User_Emp_num = Convert.ToInt32(dr["user_employee_no"].ToString());
                    usr.User_type = Convert.ToInt32(dr["user_type"].ToString());
                    usr.role_id = dr["role_id"].ToString();
                    usr.role_desc = dr["role_desc"].ToString();
                    usr.CityName = dr["city_name"].ToString();
                    //usr.ExpressCenterName = dr["express_name"].ToString();
                    usr.CityShortCode = dr["city_short_code"].ToString();

                    lstusers.Add(usr);

                }


                conn.Close();

                return lstusers;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }


        public List<RegisterUser> getPortalUsers(string filter, string filter_by, string search, string search_by)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {

                if (filter != "" && filter_by != "" && search != "" && search_by != "")
                {
                    //command.CommandText = "select rc.user_id,rc.role_id,r.role_desc, u.user_type,u.user_name,u.user_email,u.user_employee_no, GROUP_CONCAT(city_name  SEPARATOR ', ') AS cities " +
                    //                " from leopards.city c " +
                    //                " inner join lcs_int.role_cities rc on c.city_id=rc.city_id " +
                    //                " inner join leopardsadmin.users u on u.user_id = rc.user_id " +
                    //                " inner join lcs_int.roles r on rc.role_id = r.role_id " +
                    //                 " WHERE  c.city_id = parent_id and city_short_code<>'' and city_short_code<>'zz' and u.inactive != 1  and (u." + filter + " = " + filter_by + ") and (u." + search + " = '" + search_by + "') " +
                    //                " group by rc.user_id order by u.user_id,role_id desc,city_name ";

                    command.CommandText = @"select rc.user_id,rc.role_id,r.role_desc, u.user_type,u.user_name,u.user_email,u.user_employee_no,u.city_id as default_city_id, GROUP_CONCAT(city_name  SEPARATOR ', ') AS cities
                    from leopards.city c
                    inner join lcs_int.role_cities rc on c.city_id=rc.city_id
                    inner join leopardsadmin.users u on u.user_id = rc.user_id
                    inner join lcs_int.roles r on rc.role_id = r.role_id
                    WHERE (u.user_type = 1 or u.user_type = 2) and c.city_id = parent_id and city_short_code<>'' and city_short_code<>'zz' and u.inactive != 1  and (u." + filter + " = " + filter_by + ") and (u." + search + " = '" + search_by + "') group by rc.user_id order by u.user_id,role_id desc,city_name ";
                }
                else if (filter != "" && filter_by != "" && search == "" && search_by == "")
                {
                    //command.CommandText = "select rc.user_id,rc.role_id,r.role_desc, u.user_type,u.user_name,u.user_email,u.user_employee_no, GROUP_CONCAT(city_name  SEPARATOR ', ') AS cities " +
                    //                " from leopards.city c " +
                    //                " inner join lcs_int.role_cities rc on c.city_id=rc.city_id " +
                    //                " inner join leopardsadmin.users u on u.user_id = rc.user_id " +
                    //                " inner join lcs_int.roles r on rc.role_id = r.role_id " +
                    //                 " WHERE  c.city_id = parent_id and city_short_code<>'' and city_short_code<>'zz' and u.inactive != 1  and (u." + filter + " = " + filter_by + ") " +
                    //                " group by rc.user_id order by u.user_id,role_id desc,city_name ";

                    command.CommandText = @"select rc.user_id,rc.role_id,r.role_desc, u.user_type,u.user_name,u.user_email,u.user_employee_no,u.city_id as default_city_id, GROUP_CONCAT(city_name  SEPARATOR ', ') AS cities
                    from leopards.city c
                    inner join lcs_int.role_cities rc on c.city_id=rc.city_id
                    inner join leopardsadmin.users u on u.user_id = rc.user_id
                    inner join lcs_int.roles r on rc.role_id = r.role_id
                    WHERE (u.user_type = 1 or u.user_type = 2) and c.city_id = parent_id and city_short_code<>'' and city_short_code<>'zz' and u.inactive != 1  and (u." + filter + " = " + filter_by + ") group by rc.user_id order by u.user_id,role_id desc,city_name ";

                }
                else if (filter == "" && filter_by == "" && search != "" && search_by != "")
                {
                    //command.CommandText = "select rc.user_id,rc.role_id,r.role_desc, u.user_type,u.user_name,u.user_email,u.user_employee_no, GROUP_CONCAT(city_name  SEPARATOR ', ') AS cities " +
                    //                " from leopards.city c " +
                    //                " inner join lcs_int.role_cities rc on c.city_id=rc.city_id " +
                    //                " inner join leopardsadmin.users u on u.user_id = rc.user_id " +
                    //                " inner join lcs_int.roles r on rc.role_id = r.role_id " +
                    //                 " WHERE  c.city_id = parent_id and city_short_code<>'' and city_short_code<>'zz' and u.inactive != 1  and (u." + search + " = '" + search_by + "') " +
                    //                " group by rc.user_id order by u.user_id,role_id desc,city_name ";

                    command.CommandText = @"select rc.user_id,rc.role_id,r.role_desc, u.user_type,u.user_name,u.user_email,u.user_employee_no,u.city_id as default_city_id, GROUP_CONCAT(city_name  SEPARATOR ', ') AS cities
                    from leopards.city c
                    inner join lcs_int.role_cities rc on c.city_id=rc.city_id
                    inner join leopardsadmin.users u on u.user_id = rc.user_id
                    inner join lcs_int.roles r on rc.role_id = r.role_id
                    WHERE (u.user_type = 1 or u.user_type = 2) and c.city_id = parent_id and city_short_code<>'' and city_short_code<>'zz' and u.inactive != 1  and (u." + search + " = '" + search_by + "') group by rc.user_id order by u.user_id,role_id desc,city_name ";
                }
                else
                {
                    command.CommandText = @"select rc.user_id,rc.role_id,r.role_desc, u.user_type,u.user_name,u.user_email,u.user_employee_no,u.city_id as default_city_id, GROUP_CONCAT(city_name  SEPARATOR ', ') AS cities
                    from leopards.city c
                    inner join lcs_int.role_cities rc on c.city_id=rc.city_id
                    inner join leopardsadmin.users u on u.user_id = rc.user_id
                    inner join lcs_int.roles r on rc.role_id = r.role_id
                    WHERE (u.user_type = 1 or u.user_type = 2) and c.city_id = parent_id and city_short_code<>'' and city_short_code<>'zz' and u.inactive != 1
                    group by rc.user_id
                    order by u.user_id,role_id desc,city_name ";
                }

                conn.Open();

                MySqlDataReader dr = command.ExecuteReader();

                List<RegisterUser> lstusers = new List<RegisterUser>();
                while (dr.Read())
                {
                    RegisterUser usr = new RegisterUser();

                    usr.userid = Convert.ToInt32(dr["user_id"].ToString());
                    usr.Username = dr["user_name"].ToString();
                    //usr.Password = dr["user_password"].ToString();
                    usr.Email = dr["user_email"].ToString();
                    usr.User_Emp_num = Convert.ToInt32(dr["user_employee_no"].ToString());
                    usr.User_type = Convert.ToInt32(dr["user_type"].ToString());
                    usr.role_id = dr["role_id"].ToString();
                    usr.role_desc = dr["role_desc"].ToString();
                    usr.CityName = dr["cities"].ToString();
                    usr.Cityid = dr["default_city_id"].ToString();


                    lstusers.Add(usr);

                }


                conn.Close();

                return lstusers;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }


        public RegisterUser getExpressUserById(int id)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            //var fl = "express_id";
            //var fb = "2";
            //var sh = "user_name";
            //var sb = "ali";

            try
            {
                string sql = " SELECT us.*, exp.express_Name AS express_name, c.City_name AS city_name, c.city_short_code AS city_code " +
                                     " FROM leopardsadmin.users us " +
                                       "  LEFT JOIN leopards.expresscenter exp ON us.express_id = exp.expressCenter_id " +
                                       "  LEFT JOIN leopards.city c ON us.city_id = c.City_id " +
                                       "  Where(us.user_id = " + id + ") ";

                //string sql = "select r.user_id,r.role_id, u.user_type,u.user_name,u.user_email,u.user_employee_no, GROUP_CONCAT(city_name  SEPARATOR ', ') AS cities " +
                //                         " from leopards.city c " +
                //                        " inner join lcs_int.role_cities r on (c.city_id=r.city_id ) " +
                //                        " inner join leopardsadmin.users u on u.user_id = r.user_id " +
                //                        " WHERE  c.city_id = parent_id and city_short_code<>'' and city_short_code<>'zz' " +
                //                        " group by r.user_id order by u.user_id,role_id desc,city_name ";
                conn.Open();
                command.CommandText = sql;

                MySqlDataReader dr = command.ExecuteReader();

                RegisterUser usr = new RegisterUser();

                while (dr.Read())
                {
                    usr.userid = Convert.ToInt32(dr["user_id"].ToString());
                    usr.Username = dr["user_name"].ToString();
                    usr.Password = dr["user_password"].ToString();
                    usr.Email = dr["user_email"].ToString();
                    usr.User_Emp_num = Convert.ToInt32(dr["user_employee_no"].ToString());
                    usr.User_type = Convert.ToInt32(dr["user_type"].ToString());
                    usr.ExprCenterid = Convert.ToInt32(dr["express_id"].ToString());
                    usr.ExpressCenterName = dr["express_name"].ToString();
                    usr.CityName = dr["city_name"].ToString();
                    usr.Cityid = dr["city_id"].ToString();
                    usr.CityShortCode = dr["city_code"].ToString();
                }


                conn.Close();

                return usr;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }




        public List<RegisterUser> getExpressUsers(string filter, string filter_by, string search, string search_by)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            //var fl = "express_id";
            //var fb = "2";
            //var sh = "user_name";
            //var sb = "ali";
            string sql;
            try
            {
                if (filter != "" && filter_by != "" && search != "" && search_by != "")
                {
                    sql = " SELECT us.*, exp.express_Name AS express_name, c.City_name AS city_name, c.city_short_code AS city_code " +
                                     " FROM leopardsadmin.users us " +
                                       "  LEFT JOIN leopards.expresscenter exp ON us.express_id = exp.expressCenter_id " +
                                       "  LEFT JOIN leopards.city c ON us.city_id = c.City_id " +
                                       "  Where (us.user_type = 2 and us.inactive != 1) and (us." + filter + " = " + filter_by + ") and (us." + search + " = '" + search_by + "') " +
                                       "  order by us.user_id";
                }
                else if (filter != "" && filter_by != "" && search == "" && search_by == "")
                {
                    sql = " SELECT us.*, exp.express_Name AS express_name, c.City_name AS city_name, c.city_short_code AS city_code " +
                                     " FROM leopardsadmin.users us " +
                                       "  LEFT JOIN leopards.expresscenter exp ON us.express_id = exp.expressCenter_id " +
                                       "  LEFT JOIN leopards.city c ON us.city_id = c.City_id " +
                                       "  Where (us.user_type = 2 and us.inactive != 1) and (us." + filter + " = " + filter_by + ") " +
                                       "  order by us.user_id";
                }
                else if (filter == "" && filter_by == "" && search != "" && search_by != "")
                {
                    sql = " SELECT us.*, exp.express_Name AS express_name, c.City_name AS city_name, c.city_short_code AS city_code " +
                                     " FROM leopardsadmin.users us " +
                                       "  LEFT JOIN leopards.expresscenter exp ON us.express_id = exp.expressCenter_id " +
                                       "  LEFT JOIN leopards.city c ON us.city_id = c.City_id " +
                                       "  Where (us.user_type = 2 and us.inactive != 1) and (us." + search + " = '" + search_by + "') " +
                                       "  order by us.user_id";
                }
                else
                {
                    sql = @"SELECT us.*, exp.express_Name AS express_name, c.City_name AS city_name, c.city_short_code AS city_code
                            FROM leopardsadmin.users us
                            LEFT JOIN leopards.expresscenter exp ON us.express_id = exp.expressCenter_id
                            LEFT JOIN leopards.city c ON us.city_id = c.City_id
                            Where (us.user_type = 2 and us.inactive != 1)
                            order by us.user_id";
                }

                //string sql = "select r.user_id,r.role_id, u.user_type,u.user_name,u.user_email,u.user_employee_no, GROUP_CONCAT(city_name  SEPARATOR ', ') AS cities " +
                //                         " from leopards.city c " +
                //                        " inner join lcs_int.role_cities r on (c.city_id=r.city_id ) " +
                //                        " inner join leopardsadmin.users u on u.user_id = r.user_id " +
                //                        " WHERE  c.city_id = parent_id and city_short_code<>'' and city_short_code<>'zz' " +
                //                        " group by r.user_id order by u.user_id,role_id desc,city_name ";
                conn.Open();
                command.CommandText = sql;

                MySqlDataReader dr = command.ExecuteReader();

                List<RegisterUser> lstusers = new List<RegisterUser>();
                while (dr.Read())
                {
                    RegisterUser usr = new RegisterUser();

                    usr.userid = Convert.ToInt32(dr["user_id"].ToString());
                    usr.Username = dr["user_name"].ToString();
                    usr.Password = dr["user_password"].ToString();
                    usr.Email = dr["user_email"].ToString();
                    usr.User_Emp_num = Convert.ToInt32(dr["user_employee_no"].ToString());
                    usr.User_type = Convert.ToInt32(dr["user_type"].ToString());
                    usr.ExpressCenterName = dr["express_name"].ToString();
                    usr.City_Id = Convert.ToInt32(dr["city_id"].ToString());
                    usr.CityName = dr["city_name"].ToString();
                    usr.CityShortCode = dr["city_code"].ToString();

                    lstusers.Add(usr);

                }


                conn.Close();

                return lstusers;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }


        //public List<RegisterUser> getUsers(string filter, string filter_by, string search, string search_by, string type)
        //{
        //    MySqlConnection conn = new MySqlConnection(globalVariables.connString);
        //    MySqlCommand command = conn.CreateCommand();

        //    //var fl = "express_id";
        //    //var fb = "2";
        //    //var sh = "user_name";
        //    //var sb = "ali";
        //    string sql;
        //    try
        //    {
        //        if (filter != "" && filter_by != "" && search != "" && search_by != "")
        //        {
        //            sql = " SELECT us.*, exp.express_Name AS express_name, c.City_name AS city_name, c.city_short_code AS city_code " +
        //                             " FROM leopardsadmin.users us " +
        //                               "  LEFT JOIN leopards.expresscenter exp ON us.express_id = exp.expressCenter_id " +
        //                               "  LEFT JOIN leopards.city c ON us.city_id = c.City_id " +
        //                               "  Where (us.user_type = "+type+" and us.inactive != 1) and (us." + filter + " = " + filter_by + ") and (us." + search + " = '" + search_by + "') " +
        //                               "  order by us.user_id";
        //        }
        //        else if (filter != "" && filter_by != "" && search == "" && search_by == "")
        //        {
        //            sql = " SELECT us.*, exp.express_Name AS express_name, c.City_name AS city_name, c.city_short_code AS city_code " +
        //                             " FROM leopardsadmin.users us " +
        //                               "  LEFT JOIN leopards.expresscenter exp ON us.express_id = exp.expressCenter_id " +
        //                               "  LEFT JOIN leopards.city c ON us.city_id = c.City_id " +
        //                               "  Where (us.user_type = " + type + " and us.inactive != 1) and (us." + filter + " = " + filter_by + ") " +
        //                               "  order by us.user_id";
        //        }
        //        else if (filter == "" && filter_by == "" && search != "" && search_by != "")
        //        {
        //            sql = " SELECT us.*, exp.express_Name AS express_name, c.City_name AS city_name, c.city_short_code AS city_code " +
        //                             " FROM leopardsadmin.users us " +
        //                               "  LEFT JOIN leopards.expresscenter exp ON us.express_id = exp.expressCenter_id " +
        //                               "  LEFT JOIN leopards.city c ON us.city_id = c.City_id " +
        //                               "  Where (us.user_type = " + type + " and us.inactive != 1) and (us." + search + " = '" + search_by + "') " +
        //                               "  order by us.user_id";
        //        }
        //        else
        //        {
        //            sql = " SELECT us.*, exp.express_Name AS express_name, c.City_name AS city_name, c.city_short_code AS city_code " +
        //                             " FROM leopardsadmin.users us " +
        //                               "  LEFT JOIN leopards.expresscenter exp ON us.express_id = exp.expressCenter_id " +
        //                               "  LEFT JOIN leopards.city c ON us.city_id = c.City_id " +
        //                               "  Where (us.user_type = " + type + " and us.inactive != 1) " +
        //                               "  order by us.user_id";
        //        }

        //        //string sql = "select r.user_id,r.role_id, u.user_type,u.user_name,u.user_email,u.user_employee_no, GROUP_CONCAT(city_name  SEPARATOR ', ') AS cities " +
        //        //                         " from leopards.city c " +
        //        //                        " inner join lcs_int.role_cities r on (c.city_id=r.city_id ) " +
        //        //                        " inner join leopardsadmin.users u on u.user_id = r.user_id " +
        //        //                        " WHERE  c.city_id = parent_id and city_short_code<>'' and city_short_code<>'zz' " +
        //        //                        " group by r.user_id order by u.user_id,role_id desc,city_name ";
        //        conn.Open();
        //        command.CommandText = sql;

        //        MySqlDataReader dr = command.ExecuteReader();

        //        List<RegisterUser> lstusers = new List<RegisterUser>();
        //        while (dr.Read())
        //        {
        //            RegisterUser usr = new RegisterUser();

        //            usr.userid = Convert.ToInt32(dr["user_id"].ToString());
        //            usr.Username = dr["user_name"].ToString();
        //            usr.Password = dr["user_password"].ToString();
        //            usr.Email = dr["user_email"].ToString();
        //            usr.User_Emp_num = Convert.ToInt32(dr["user_employee_no"].ToString());
        //            usr.User_type = Convert.ToInt32(dr["user_type"].ToString());
        //            usr.ExpressCenterName = dr["express_name"].ToString();
        //            usr.CityName = dr["city_name"].ToString();
        //            usr.CityShortCode = dr["city_code"].ToString();

        //            lstusers.Add(usr);

        //        }


        //        conn.Close();

        //        return lstusers;

        //    }
        //    catch (Exception ex)
        //    {

        //        throw ex;
        //    }

        //}


        public List<City> getAllCities()
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandText = "select * from leopards.city order by City_Name";

                MySqlDataReader dr = command.ExecuteReader();

                List<City> lstBooking = new List<City>();
                while (dr.Read())
                {
                    City bk = new City();

                    bk.City_Id = Convert.ToInt32(dr["City_Id"].ToString());
                    bk.City_Name = dr["City_Name"].ToString();
                    bk.City_Short_Code = dr["City_Short_Code"].ToString();


                    lstBooking.Add(bk);

                }


                conn.Close();

                return lstBooking;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }




        public bool AddUser(RegisterUser bk)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();  //new MySqlCommand("insertUser", con)

            int Result = 0;
            try
            {
                conn.Open();
                //command.CommandType = CommandType.StoredProcedure;
                command.CommandText = "insert into leopardsadmin.users_expcenter (username,password,user_email,city_id, city_short_code,expcenter_id) values('" + bk.Username + "','" + bk.Password + "','" + bk.Email + "', '" + bk.Cityid + "','" + bk.CityShortCode + "','" + bk.ExprCenterid + "')";

                Result = command.ExecuteNonQuery();

                conn.Close();

                if (Result <= 0)
                {
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }


        public bool EditProfile(RegisterUser us)
        {

            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();
            MySqlTransaction tr = null;

            int Result = 0;
            try
            {
                conn.Open();
                tr = conn.BeginTransaction();
                command.CommandText = "update leopardsadmin.users set user_password='" + us.Password + "' where user_id =" + us.userid;
                //command.CommandText = "update leopardsadmin.users set user_password='" + us.Password + "', user_email='" + us.Email + "' where user_id =" + us.userid;

                Result = command.ExecuteNonQuery();

                tr.Commit();

                conn.Close();

                if (Result <= 0)
                {
                    return false;
                }

                return true;

            }
            catch (Exception ex)
            {
                tr.Rollback();
                throw ex;
            }

        }



        public bool updatePortalUser(RegisterUser us)
        {

            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();
            MySqlTransaction tr = null;

            int Result = 0;
            try
            {
                conn.Open();
                tr = conn.BeginTransaction();
                command.CommandText = "update leopardsadmin.users set city_id ='" + us.Default_CityId + "' where user_id =" + us.userid;
                //command.CommandText = "update leopardsadmin.users set user_password='" + us.Password + "', user_email='" + us.Email + "' where user_id =" + us.userid;
                Result = command.ExecuteNonQuery();
                tr.Commit();
                conn.Close();


                if (Result>0)
                {
                    conn.Open();
                    command.CommandText = "delete from  lcs_int.role_cities where user_id = " + us.userid + " ";
                    command.ExecuteNonQuery();
                    conn.Close();

                    conn.Open();
                    foreach (UserRole city in us.Userrolecity)
                    {
                        if (city.City_Id != null)
                        {
                            command.CommandText = "replace INTO lcs_int.role_cities VALUES(" + city.Role_Id + "," + city.City_Id + "," + city.User_Id + " ) ";
                            Result = command.ExecuteNonQuery();
                        }


                    }
                    conn.Close();
                }


                if (Result <= 0)
                {
                    return false;
                }

                return true;

            }
            catch (Exception ex)
            {
                tr.Rollback();
                throw ex;
            }

        }


        public int AddExpressUser(RegisterUser bk)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();  //new MySqlCommand("insertUser", con)

            int Result = 0;
            try
            {
                conn.Open();
                //command.CommandType = CommandType.StoredProcedure;
                command.CommandText = "insert into leopardsadmin.users (user_type, user_name, user_email, user_employee_no, user_password, date_created, city_id, express_id) values('2','" + bk.Username + "','" + bk.Email + "', '" + bk.User_Emp_num + "', '" + bk.Password + "', NOW(),'" + bk.City_Id + "','" + bk.ExprCenterid + "'); SELECT LAST_INSERT_ID();";

                //Result = command.ExecuteNonQuery();
                Result = Convert.ToInt32(command.ExecuteScalar());

                conn.Close();

                if (Result <= 0)
                {
                    return 0;
                }

                return Result;
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        //All MRM Users
        public List<Users> getAllMrmUsers()
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();
            MySqlDataReader dr = null;

            try
            {
                conn.Open();
                //command.CommandText = @"SELECT * FROM leopardsadmin.users where user_name = '" + username + "' and user_password = '" + pass + "' ";
                command.CommandText = @"SELECT u.user_id,
                        u.username,
                        u.password,
                        u.user_type,
                        u.employee_no,
                        u.email,
                        u.user_type,
                        u.role_id,
                        r.role_desc,
                        u.default_city_id,
                        dc.city_name as default_city,
                        dc.barcode AS barcode,
                        u.Other_cities,
                        u.Assign_Clients,
                        u.Assign_Central_Ids,
                        u.First_Name,
                        u.Last_Name,
                        u.User_Level,
                        u.Phone,
                        u.Mobile
                FROM leopardsadmin.users_mrm u
                left join lcs_int.roles r on u.role_id = r.role_id
                left join lcs.city dc on u.default_city_id = dc.city_id";

                dr = command.ExecuteReader();
                List<Users> lst = new List<Users>();
                while (dr.Read())
                {
                    Users usr = new Users();
                    usr.Userid = Convert.ToInt32(dr["user_id"].ToString());
                    usr.userName = dr["username"].ToString();
                    usr.userPassword = dr["password"].ToString();
                    usr.userType = Convert.ToInt32(dr["user_type"].ToString());
                    usr.useremail = dr["email"].ToString();
                    usr.user_employee_no = dr["employee_no"].ToString();
                    usr.roleId = (dr["role_id"] == DBNull.Value) ? 0 : Convert.ToInt32(dr["role_id"].ToString());
                    usr.RoleName = dr["role_desc"].ToString();
                    usr.default_cityid = dr["default_city_id"].ToString();
                    usr.default_city = dr["default_city"].ToString();
                    usr.cityShortCode = dr["barcode"].ToString();
                    usr.other_city_ids = dr["Other_cities"].ToString();
                    usr.assign_client_ids = dr["Assign_Clients"].ToString();
                    usr.assign_central_ids = dr["Assign_Central_Ids"].ToString();                   
                    usr.first_name = dr["first_name"].ToString();
                    usr.last_name = dr["last_name"].ToString();
                    usr.user_level = dr["user_level"].ToString();
                    usr.phone = dr["phone"].ToString();
                    usr.mobile = dr["mobile"].ToString();

                    lst.Add(usr);
                }
                conn.Close();

                return lst;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }





        //MRM Users - For Login
        public List<Users> getMrmUserByUsernamePassword(string username, string pass)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();
            MySqlDataReader dr = null;

            try
            {
                conn.Open();
                //command.CommandText = @"SELECT * FROM leopardsadmin.users where user_name = '" + username + "' and user_password = '" + pass + "' ";
                command.CommandText = @"SELECT u.user_id,
                  u.username,
                  u.password,
                  u.user_type,
                  u.employee_no,
                  u.user_type,
                  u.role_id,
                  r.app_id,
                  r.role_desc,
                  u.default_city_id,
                  dc.city_name as default_city,
                  dc.barcode AS barcode,
                  u.Other_cities,
                  u.Assign_Clients,
                  u.Assign_Central_Ids,
                  u.First_Name,
                  u.Last_Name,
                  u.User_Level,
                  u.Phone,
                  u.Mobile
                FROM leopardsadmin.users_mrm u
                left join lcs_int.roles r on u.role_id = r.role_id
                left join lcs.city dc on u.default_city_id = dc.city_id
                where u.username = '" + username + "' and u.password = '" + pass + "' ";

                dr = command.ExecuteReader();
                List<Users> lst = new List<Users>();
                while (dr.Read())
                {
                    Users usr = new Users();
                    usr.Userid = Convert.ToInt32(dr["user_id"].ToString());
                    usr.userName = dr["username"].ToString();
                    usr.userPassword = dr["password"].ToString();
                    usr.userType = Convert.ToInt32(dr["user_type"].ToString());
                    //usr.useremail = dr["email"].ToString();
                    usr.user_employee_no = dr["employee_no"].ToString();
                    usr.roleId = (dr["role_id"] == DBNull.Value) ? 0 : Convert.ToInt32(dr["role_id"].ToString());
                    usr.app_id = Convert.ToInt32(dr["app_id"].ToString());
                    usr.RoleName = dr["role_desc"].ToString();
                    usr.default_cityid = dr["default_city_id"].ToString();
                    usr.default_city = dr["default_city"].ToString();
                    usr.cityShortCode = dr["barcode"].ToString();
                    usr.other_city_ids = dr["Other_cities"].ToString();
                    usr.assign_client_ids = dr["Assign_Clients"].ToString();
                    usr.assign_central_ids = dr["Assign_Central_Ids"].ToString();
                    usr.first_name = dr["first_name"].ToString();
                    usr.last_name = dr["last_name"].ToString();
                    usr.user_level = dr["user_level"].ToString();
                    usr.phone = dr["phone"].ToString();
                    usr.mobile = dr["mobile"].ToString();

                    lst.Add(usr);
                }
                conn.Close();

                return lst;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }



        //For MRM users
        public string AddMrmUser(UserMrm us)
        {

            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();
            MySqlTransaction tr = null;

            int Result = 0;
            conn.Open();
            tr = conn.BeginTransaction();

            try
            {

                command.CommandText = "select * from leopardsadmin.users_mrm  where username = '"+us.Username+"' ";
                var UserExist = command.ExecuteScalar();
                if (UserExist != null)
                {
                    return "Username Already Exist";
                }


                command.Transaction = tr;
                command.CommandText = @"INSERT into leopardsadmin.users_mrm 
              (Username, Password, User_Type, Role_Id, Default_City_Id, Other_Cities, Assign_Clients, Assign_Central_Ids, First_Name, Last_Name,Employee_No,Email, User_Level, Phone, Mobile, Poc_Low_Name, Poc_Low_Mobile, Poc_Low_Email, Poc_Mid_Name, Poc_Mid_Mobile, Poc_Mid_Email, Poc_Top_Name, Poc_Top_Mobile, Poc_Top_Email, Sale_Person_Name, Sale_Person_Mobile, Sale_Person_Email, Leopard_Name, Leopard_Mobile, Leopard_Email) 
              Values 
              ('" + us.Username + "', '" + us.Password + "','" + us.User_Type + "', '" + us.Role_Id + "', '" + us.Default_City_Id + "', '" + us.Other_Citie_Ids + "', '" + us.Assign_Client_Ids + "', '" + us.Assign_Central_Ids + "', '" + us.First_Name + "', '" + us.Last_Name + "','" + us.Employee_No + "','" + us.Email + "', '" + us.User_Level + "', '" + us.Phone + "', '" + us.Mobile + "', '" + us.Poc_Low_Name + "', '" + us.Poc_Low_Mobile + "', '" + us.Poc_Low_Email + "', '" + us.Poc_Low_Name + "', '" + us.Poc_Mid_Mobile + "', '" + us.Poc_Mid_Email + "', '" + us.Poc_Top_Name + "', '" + us.Poc_Top_Mobile + "', '" + us.Poc_Top_Email + "', '" + us.Sale_Person_Name + "', '" + us.Sale_Person_Mobile + "', '" + us.Sale_Person_Email + "', '" + us.Leopard_Name + "', '" + us.Leopard_Mobile + "', '" + us.Leopard_Email + "')";

               Result = command.ExecuteNonQuery();


                if (Result > 0)
                {
                    tr.Commit();
                    conn.Close();
                    conn.Dispose();
                    MySqlConnection.ClearPool(conn);
                    //return true;
                    return "Successfully Registered..!";
                }
                else
                {
                    tr.Rollback();
                    conn.Close();
                    conn.Dispose();
                    MySqlConnection.ClearPool(conn);
                    //return false;
                    return "Failed..!/n/nError occured.";
                }

            }
            catch (Exception ex)
            {
                tr.Rollback();
                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);
                //throw ex;
                return ex.Message;
            }

        }





        public string UpdateMrmUser(UserMrm us)
        {

            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();
            MySqlTransaction tr = null;

            int Result = 0;
            conn.Open();
            tr = conn.BeginTransaction();

            try
            {

                //command.CommandText = "select * from leopardsadmin.users_mrm  where username = '" + us.Username + "' ";
                //var UserExist = command.ExecuteScalar();
                //if (UserExist != null)
                //{
                //    return "Username Already Exist";
                //}


                command.Transaction = tr;
                command.CommandText = @"UPDATE leopardsadmin.users_mrm 
                SET Role_Id =  '" + us.Role_Id + "', Default_City_Id = '" + us.Default_City_Id + "', Other_Cities = '" + us.Other_Citie_Ids + "', Assign_Clients =   '" + us.Assign_Client_Ids + "', Assign_Central_Ids = '" + us.Assign_Central_Ids + "', First_Name =   '" + us.First_Name + "', Last_Name = '" + us.Last_Name + "',Employee_No = '" + us.Employee_No + "',Email = '" + us.Email + "', Phone = '" + us.Phone + "', Mobile = '" + us.Mobile + "' "+
                "WHERE user_id = "+us.User_Id+"";

                Result = command.ExecuteNonQuery();


                if (Result > 0)
                {
                    tr.Commit();
                    conn.Close();
                    conn.Dispose();
                    MySqlConnection.ClearPool(conn);
                    //return true;
                    return "Successfully Updated..!";
                }
                else
                {
                    tr.Rollback();
                    conn.Close();
                    conn.Dispose();
                    MySqlConnection.ClearPool(conn);
                    //return false;
                    return "Failed..!/n/nError occured.";
                }

            }
            catch (Exception ex)
            {
                tr.Rollback();
                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);
                //throw ex;
                return ex.Message;
            }

        }












        //For Topay Users
        public bool AddPortalUser(RegisterUser us)
        {

            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();
            MySqlTransaction tr = null;

            int Result = 0;
            conn.Open();
            tr = conn.BeginTransaction();

            try
            {
                string Default_CityId = (us.User_type == 7) ? us.City_Id.ToString().PadLeft(5, '0') : us.City_Id.ToString();


                command.Transaction = tr;
                command.CommandText = "INSERT into leopardsadmin.users " +
              "  (user_type, user_name,user_employee_no, user_password, inactive, is_delete, city_id, express_id) " +
              " Values (" + us.User_type + ", '" + us.Username + "',0, '" + us.Password + "', 0, 0, '" + Default_CityId + "', " + us.ExprCenterid + "); " +
              " SELECT LAST_INSERT_ID() as 'User_Id'";
                //Result = command.ExecuteNonQuery();
                int UserId = Convert.ToInt32(command.ExecuteScalar());

                if (UserId > 0)
                {
                    foreach (UserRole city in us.Userrolecity)
                    {
                        if (city.City_Id != null)
                        {
                            command.Transaction = tr;
                            command.CommandText = "INSERT INTO lcs_int.role_cities VALUES(" + city.Role_Id + "," + city.City_Id + "," + UserId + " ) ";

                            //command.Parameters.AddWithValue("@CN_NUMBER", pn.CN_Number.ToUpper());
                            //command.Parameters.Clear();

                            Result = command.ExecuteNonQuery();

                        }
                    }
                }


                if (Result > 0)
                {
                    tr.Commit();
                    conn.Close();
                    conn.Dispose();
                    MySqlConnection.ClearPool(conn);
                    return true;
                }
                else
                {
                    tr.Rollback();
                    conn.Close();
                    conn.Dispose();
                    MySqlConnection.ClearPool(conn);
                    return false;
                }

            }
            catch (Exception ex)
            {
                tr.Rollback();
                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);
                throw ex;
            }

        }



        public bool UpdateuserEC(RegisterUser us)
        {

            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();
            MySqlTransaction tr = null;

            int Result = 0;
            try
            {
                conn.Open();
                tr = conn.BeginTransaction();
                command.CommandText = "update leopardsadmin.users set express_id='" + us.ExprCenterid + "' where user_id =" + us.userid;
                //command.CommandText = "update leopardsadmin.users set user_password='" + us.Password + "', user_email='" + us.Email + "' where user_id =" + us.userid;

                Result = command.ExecuteNonQuery();

                tr.Commit();

                conn.Close();

                if (Result <= 0)
                {
                    return false;
                }

                return true;

            }
            catch (Exception ex)
            {
                tr.Rollback();
                throw ex;
            }

        }







        public bool updateExpressUser(RegisterUser us)
        {

            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();
            MySqlTransaction tr = null;

            int Result = 0;
            try
            {
                conn.Open();
                tr = conn.BeginTransaction();
                command.CommandText = "update leopardsadmin.users set user_password='" + us.Password + "' where user_id =" + us.userid;
                //command.CommandText = "update leopardsadmin.users set user_password='" + us.Password + "', user_email='" + us.Email + "' where user_id =" + us.userid;

                Result = command.ExecuteNonQuery();

                tr.Commit();

                conn.Close();

                if (Result <= 0)
                {
                    return false;
                }

                return true;

            }
            catch (Exception ex)
            {
                tr.Rollback();
                throw ex;
            }

        }


        public bool deleteUser(int user_id)
        {

            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();
            MySqlTransaction tr = null;

            int Result = 0;
            try
            {
                conn.Open();
                tr = conn.BeginTransaction();
                command.CommandText = "Update leopardsadmin.users SET user_password = 1234, inactive = 1  where user_id =" + user_id;
                //command.CommandText = "update leopardsadmin.users set user_password='" + us.Password + "', user_email='" + us.Email + "' where user_id =" + us.userid;

                Result = command.ExecuteNonQuery();

                tr.Commit();

                conn.Close();

                if (Result <= 0)
                {
                    return false;
                }

                return true;

            }
            catch (Exception ex)
            {
                tr.Rollback();
                throw ex;
            }

        }


        public bool EditUser(RegisterUser us)
        {

            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();
            MySqlTransaction tr = null;

            int Result = 0;
            try
            {
                conn.Open();
                tr = conn.BeginTransaction();
                command.CommandText = "update leopardsadmin.users set user_password='" + us.Password + "' where user_id =" + us.userid;
                //command.CommandText = "update leopardsadmin.users set user_password='" + us.Password + "', user_email='" + us.Email + "' where user_id =" + us.userid;

                Result = command.ExecuteNonQuery();

                tr.Commit();

                conn.Close();

                if (Result <= 0)
                {
                    return false;
                }

                return true;

            }
            catch (Exception ex)
            {
                tr.Rollback();
                throw ex;
            }

        }

        public List<DropDownDynamic> getNature()
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.CentralOperation);
            try
            {
                var NatureQuery = @"CALL lcs_cms.sp_GetAllNature()";
                conn.Open();
                var rs = conn.Query<DropDownDynamic>(NatureQuery).ToList();
                conn.Close();
                return rs;
            }
            catch (Exception)
            {
                throw;
            }

        }


        public List<DropDownDynamic> getTicketType(string natureId)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.CentralOperation);
            try
            {
                var getTicketType = "call lcs_cms.sp_GetIssueTypeByID(" + natureId + ")";
                conn.Open();
                var rs = conn.Query<DropDownDynamic>(getTicketType).ToList();
                conn.Close();
                return rs;
            }
            catch (Exception)
            {
                throw;
            }

        }


        //public ComplaintModels sendDataToMetech(ComplaintModels model)
        //{
        //    List<ComplaintModels> res = new List<ComplaintModels>();
        //    var client = new RestClient("http://172.16.1.84/CODTicketAPI/api/CODTicket/InsertTicket");
        //    client.Timeout = -1;
        //    var request = new RestRequest(Method.POST);
        //    request.AddHeader("Authorization", "Basic bGVvcGFyZHM6V2luZG9AMTIz");
        //    request.AddHeader("Content-Type", "application/json");
        //    var JsonData = JsonConvert.SerializeObject(model);
        //    var body = JsonConvert.DeserializeObject(JsonData);
        //    request.AddParameter("application/json", body, ParameterType.RequestBody);
        //    var response = client.Execute(request);
        //    //Console.WriteLine(response.Content);            
        //    return (ComplaintModels)response;
        //}

        //public RegisterUser getLastUser()
        //{
        //    MySqlConnection conn = new MySqlConnection(globalVariables.connString);
        //    MySqlCommand command = conn.CreateCommand();

        //    try
        //    {
        //        conn.Open();
        //        command.CommandText = "SELECT * FROM leopardsadmin.users order by user_id desc limit 1";

        //        MySqlDataReader dr = command.ExecuteReader();

        //        RegisterUser usr = new RegisterUser();

        //        while (dr.Read())
        //        {
        //            usr.userid = Convert.ToInt32(dr["user_id"].ToString());
        //            usr.Username = dr["user_name"].ToString();
        //            usr.Password = dr["user_password"].ToString();
        //            usr.Email = dr["user_email"].ToString();
        //            usr.User_Emp_num = Convert.ToInt32(dr["user_employee_no"].ToString());
        //            usr.User_type = Convert.ToInt32(dr["user_type"].ToString());
        //            usr.Cityid = dr["city_id"].ToString();
        //            usr.ExprCenterid = Convert.ToInt32(dr["express_id"].ToString());
        //        }

        //        conn.Close();

        //        return usr;

        //    }
        //    catch (Exception ex)
        //    {

        //        throw ex;
        //    }

        //}

    }
}