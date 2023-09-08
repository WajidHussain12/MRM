using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class RoleHelper
    {
        public List<Role> getRoles()
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandText = @"SELECT r.role_id, r.role_desc,r.app_id,a.app_name, r.group_by FROM lcs_int.roles r 
                                                                   INNER JOIN lcs_int.application a on r.app_id = a.app_id order by r.role_id, r.app_id;" ;

                MySqlDataReader dr = command.ExecuteReader();

                List<Role> lstalerts = new List<Role>();
                while (dr.Read())
                {
                    Role r = new Role();
                    r.Role_Id = dr["role_id"].ToString();
                    r.Role_Desc = dr["role_desc"].ToString();
                    r.Group_By = dr["group_by"].ToString();
                    r.App_Id = dr["app_id"].ToString();
                    r.App_Name = dr["app_name"].ToString();
                    lstalerts.Add(r);
                }

                conn.Close();

                return lstalerts;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        public List<Role> getRolesCities()
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandText = @"SELECT rc.*, u.user_name, r.role_desc, c.city_name FROM lcs_int.role_cities rc 
                                                                    Inner join lcs_int.roles r on rc.role_id = r.role_id 
                                                                    inner join leopardsadmin.users u on rc.user_id = u.user_id 
                                                                    inner join leopards.city c on rc.city_id = c.city_id";

                MySqlDataReader dr = command.ExecuteReader();

                List<Role> lst = new List<Role>();
                while (dr.Read())
                {
                    Role r = new Role();
                    r.Role_Id = dr["role_id"].ToString();
                    r.User_Id = dr["user_id"].ToString();
                    r.City_Id = dr["city_id"].ToString();
                    r.User_Name = dr["user_name"].ToString();
                    r.Role_Desc = dr["role_desc"].ToString();
                    r.City_Name = dr["city_name"].ToString();

                    lst.Add(r);
                }

                conn.Close();

                return lst;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        public bool addNewRoles(string role, string appid)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            int Result = 0;

            try
            {
                conn.Open();
                command.CommandText = "INSERT INTO lcs_int.roles(role_desc, app_id) VALUES ( '" + role + "', " + appid + ") ";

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

        public bool addNewPermission(string url, string mainmenu, string appid)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            int Result = 0;

            try
            {
                conn.Open();
                command.CommandText = "INSERT INTO lcs_int.permissions(url, MainMenu, app_id) VALUES ( '" + url + "', '" + mainmenu + "', " + appid + ") ";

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

        public bool addRoleCities(List<RoleCity> lst)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();

                command.CommandText = "delete from  lcs_int.role_cities where role_id=" + lst[0].Role_Id;
                command.ExecuteNonQuery();
                conn.Close();

                conn.Open();
                foreach (RoleCity city in lst)
                {
                    if (city.City_Id != null)
                    {
                        command.CommandText = "replace INTO lcs_int.role_cities VALUES(" + city.Role_Id + "," + city.City_Id + "," + city.User_Id + " )";
                        command.ExecuteNonQuery();
                    }


                }
                conn.Close();

                return true;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }


        //old update user
        public bool updateRoleCities(List<RoleCity> lst)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();
            var Result = 0;
            try
            {
                conn.Open();

                command.CommandText = "delete from  lcs_int.role_cities where user_id = " + lst[0].User_Id + " ";
                command.ExecuteNonQuery();
                conn.Close();

                conn.Open();
                foreach (RoleCity city in lst)
                {
                    if (city.City_Id != null)
                    {
                        command.CommandText = "replace INTO lcs_int.role_cities VALUES(" + city.Role_Id + "," + city.City_Id + "," + city.User_Id + " ) ";
                        Result = command.ExecuteNonQuery();
                    }


                }
                conn.Close();

                if (Result <= 0)
                {
                    return false;
                }

                return true;

            }
            catch (Exception ex)
            {

                return false;
            }

        }


      
        //public bool AddPermission(Roles r)
        //{
        //    MySqlConnection conn = new MySqlConnection(globalVariables.connString);
        //    MySqlCommand command = conn.CreateCommand();  //new MySqlCommand("insertUser", con)

        //    int Result = 0;
        //    try
        //    {
        //        conn.Open();
        //        //command.CommandType = CommandType.StoredProcedure;
        //        command.CommandText = "insert into lcs_int.role_permission (user_id,permission_id) values('" + r.User_Id + "','" + r.Permission_Id + "')";

        //        Result = command.ExecuteNonQuery();

        //        conn.Close();

        //        if (Result <= 0)
        //        {
        //            return false;
        //        }

        //        return true;
        //    }
        //    catch (Exception ex)
        //    {

        //        throw ex;
        //    }

        //}

        public List<Role> getUrlMainMenus()
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandText = "SELECT * FROM lcs_int.permissions p group by MainMenu";

                MySqlDataReader dr = command.ExecuteReader();

                List<Role> lst = new List<Role>();

                while (dr.Read())
                {
                    Role r = new Role();

                    r.Permission_Id = dr["Permission_Id"].ToString();
                    r.Url = dr["url"].ToString();
                    r.MainMenu = dr["MainMenu"].ToString();
                    r.App_Id = dr["app_id"].ToString();
                    lst.Add(r);
                }

                conn.Close();

                return lst;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        public List<Role> getUsersPermissions(int roleid)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandText = "SELECT distinct  r.role_id,p.url FROM lcs_int.role_permission r " +
                                                                  " inner join lcs_int.permissions p on r.permission_id = p.permission_id " +
                                                                   "  where r.role_id = " + roleid + "  order by r.role_id ";

                MySqlDataReader dr = command.ExecuteReader();

                List<Role> lst = new List<Role>();

                while (dr.Read())
                {
                    Role r = new Role();

                    //      r.Permission_Id = dr["permission_id"].ToString();
                    r.Role_Id = dr["role_id"].ToString();
                    r.Url = dr["url"].ToString();
                    lst.Add(r);
                }

                conn.Close();

                return lst;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        public List<Role> getUserUrls(int roleid)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandText = "SELECT distinct  r.role_id, p.MainMenu FROM lcs_int.role_permission r " +
                                                                    " inner join lcs_int.permissions p on r.permission_id = p.permission_id " +
                                                                    " where r.role_id = " + roleid +
                                                                    " order by r.role_id ";

                MySqlDataReader dr = command.ExecuteReader();

                List<Role> lst = new List<Role>();

                while (dr.Read())
                {
                    Role r = new Role();

                    //      r.Permission_Id = dr["permission_id"].ToString();
                    r.MainMenu = dr["MainMenu"].ToString();
                    r.SubMenusOne = getSubMenusByRoleId(roleid, dr["MainMenu"].ToString());
                    r.Role_Id = dr["role_id"].ToString();
                    r.MenuUrls = getUrlsByRoleId(roleid, dr["MainMenu"].ToString());                  
                    lst.Add(r);
                }

                conn.Close();

                return lst;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }



        public List<SubMenus> getSubMenusByRoleId(int RoleId, string MainMenu)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandText = "SELECT distinct  p.submenu FROM lcs_int.role_permission r " +
                                                                    " inner join lcs_int.permissions p on r.permission_id = p.permission_id " +
                                                                    " where r.role_id = " + RoleId + " and " +
                                                                    " Mainmenu='" + MainMenu + "'" +
                                                                    " order by r.role_id, p.MainMenu, p.url";

                MySqlDataReader dr = command.ExecuteReader();

                List<SubMenus> lst = new List<SubMenus>();

                while (dr.Read())
                {
                    SubMenus r = new SubMenus();

                    r.SubMenu = dr["submenu"].ToString();
                    lst.Add(r);
                }

                conn.Close();

                return lst;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }



        public List<Urls> getUrlsByRoleId(int RoleId, string MainMenu)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandText = "SELECT distinct  p.url FROM lcs_int.role_permission r " +
                                                                    " inner join lcs_int.permissions p on r.permission_id = p.permission_id " +
                                                                    " where r.role_id = " + RoleId + " and " +
                                                                    " Mainmenu='" + MainMenu + "'" +
                                                                    " order by r.role_id, p.MainMenu, p.ord, p.url";

                MySqlDataReader dr = command.ExecuteReader();

                List<Urls> lst = new List<Urls>();

                while (dr.Read())
                {
                    Urls r = new Urls();

                    r.Url = dr["url"].ToString();
                    lst.Add(r);
                }

                conn.Close();

                return lst;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }


        public List<Role> getPermissions(int roleid)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandText = " SELECT p.*, r.role_id FROM lcs_int.permissions p " +
                                                                    " left join lcs_int.role_permission r on p.permission_id = r.permission_id and r.role_id = " + roleid +
                                                                    " order by r.role_id, p.permission_id; ";

                MySqlDataReader dr = command.ExecuteReader();

                List<Role> lst = new List<Role>();
                while (dr.Read())
                {
                    Role r = new Role();
                    r.Permission_Id = dr["permission_id"].ToString();
                    r.Role_Id = dr["role_id"].ToString();
                    r.MainMenu = dr["MainMenu"].ToString();
                    r.Url = dr["Url"].ToString();
                    r.App_Id = dr["app_id"].ToString();
                    lst.Add(r);
                }

                conn.Close();

                return lst;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }


        public bool updatePermission(List<Role> lst)
        {

            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();
            MySqlTransaction tr = null;

            int Result = 0;

            try
            {
                if (lst[0].Role_Id != null && lst[0].Permission_Id != null)
                {
                    conn.Open();
                    command.CommandText = "delete from  lcs_int.role_permission where role_id=" + lst[0].Role_Id;
                    Result = command.ExecuteNonQuery();
                    conn.Close();

                    conn.Open();
                    foreach (var role in lst)
                    {
                        if (role.Role_Id != null)
                        {
                            command.CommandText = "replace INTO lcs_int.role_permission VALUES(" + role.Role_Id + "," + role.Permission_Id + ")";
                            Result = command.ExecuteNonQuery();
                        }
                    }
                    conn.Close();
                    //if (Result <= 0)
                    //{
                    //    return false;
                    //}
                    //return true;

                }
                else
                {
                    conn.Open();
                    command.CommandText = "delete from  lcs_int.role_permission where role_id = " + lst[0].Role_Id;
                    Result = command.ExecuteNonQuery();
                    conn.Close();
                    //if (Result <= 0)
                    //{
                    //    return false;
                    //}
                    //return true;
                }

                return true;

            }
            catch (Exception ex)
            {

                return false;
            }


        }


    }
}
