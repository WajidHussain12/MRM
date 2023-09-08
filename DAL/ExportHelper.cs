using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class ExportHelper
    {
        static private int rowsPerSheet = 100;
        static private DataTable ResultsData = new DataTable();

        public List<Booking> ExportRecord(string filter, string filter_by, string srch, string searchBy, string userid, string roleid, string date_from, string date_to, string sch)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                //var offset = (15 * page) - 15;
                //var limt = offset + 15;
                //var pageSize = 15;
                int totalRows = 0;
                conn.Open();

                string query = "";
              
                if (date_from!= "" && date_to != "" )
                {
                    if (filter != "" && filter_by != "" && srch != "" && searchBy != "")
                    {
                        //command.CommandText = "SELECT * FROM lcs.booking_info where  (status = 'RC' and station_id = '" + cityid + "' ) and (" + filter + " = '" + filter_by + "') and (" + srch + " = '" + searchBy + "') Order by CN_NUMBER LIMIT 100 OFFSET " + offset + " ";                   
                        query = "SELECT  b.*,ct.city_name as DestinationCity, u.user_employee_no as Employee_Code, u.user_name  FROM lcs.booking_info b " +
                                                                        " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
                                                                        " INNER JOIN leopardsadmin.users u ON b.user_id = u.user_id " +
                                                                        " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                                                                        " where c.user_id=@userid and c.role_id=@roleid and status = 'RC'  and (b." + filter + " = '" + filter_by + "') and  (" + srch + " = '" + searchBy + "')  and (Book_date between '" + date_from + "' and '" + date_to + "' ) " +
                                                                        " and (name_to like '%" + sch + "%' or  name_from like '%" + sch + "%' or mobile_from like '%" + sch + "%' or mobile_to like '%" + sch + "%' or ct.city_Name like '%" + sch + "%' )  " +
                                                                        " ORDER  BY cn_number Limit 40000 ";
                        command.CommandText = query;
                        command.Parameters.AddWithValue("@userid", userid);
                        command.Parameters.AddWithValue("@roleid", roleid);

                    }
                    else if (filter != "" && filter_by != "" && srch == "" && searchBy == "")
                    {
                        //command.CommandText = "SELECT * FROM lcs.booking_info where  (status = 'RC' and station_id = '" + cityid + "' ) and (" + filter + " = '" + filter_by + "') Order by CN_NUMBER LIMIT 100 OFFSET " + offset + " ";
                        query = "SELECT  b.*, ct.city_name as DestinationCity, u.user_employee_no as Employee_Code, u.user_name  FROM lcs.booking_info b " +
                                                                        " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
                                                                        " INNER JOIN leopardsadmin.users u ON b.user_id = u.user_id " +
                                                                        " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                                                                       " where c.user_id=@userid and c.role_id=@roleid and status = 'RC' and (b." + filter + " = '" + filter_by + "')  and (Book_date between '" + date_from + "' and '" + date_to + "' )  " +
                                                                       " and (name_to like '%" + sch + "%' or  name_from like '%" + sch + "%' or mobile_from like '%" + sch + "%' or mobile_to like '%" + sch + "%'  or ct.city_Name like '%" + sch + "%')  " +
                                                                       " ORDER  BY cn_number Limit 40000 ";
                        command.CommandText = query;
                        command.Parameters.AddWithValue("@userid", userid);
                        command.Parameters.AddWithValue("@roleid", roleid);

                    }
                    else if (filter == "" && filter_by == "" && srch != "" && searchBy != "")
                    {
                        // command.CommandText = "SELECT * FROM lcs.booking_info where  (status = 'RC' and station_id = '" + cityid + "' ) and (" + srch + " = '" + searchBy + "') Order by CN_NUMBER LIMIT 100 OFFSET " + offset + " ";
                        query = "SELECT  b.*, ct.city_name as DestinationCity, u.user_employee_no as Employee_Code, u.user_name  FROM lcs.booking_info b " +
                                                                        " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
                                                                        " INNER JOIN leopardsadmin.users u ON b.user_id = u.user_id " +
                                                                        " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                                                                          " where c.user_id=@userid and c.role_id=@roleid and status = 'RC' and  (b." + srch + " = '" + searchBy + "')  and (Book_date between '" + date_from + "' and '" + date_to + "' ) " +
                                                                          " and (name_to like '%" + sch + "%' or  name_from like '%" + sch + "%' or mobile_from like '%" + sch + "%' or mobile_to like '%" + sch + "%'  or ct.city_Name like '%" + sch + "%')  " +
                                                                          " ORDER  BY cn_number Limit 40000 ";
                        command.CommandText = query;
                        command.Parameters.AddWithValue("@userid", userid);
                        command.Parameters.AddWithValue("@roleid", roleid);

                    }
                    else
                    {
                        //command.CommandText = "SELECT * FROM lcs.booking_info where  (status = 'RC' and station_id = '" + cityid + "' ) Order by CN_NUMBER LIMIT 100 OFFSET " + offset + " ";                       
                        query = "SELECT  b.*, ct.city_name as DestinationCity, u.user_employee_no as Employee_Code, u.user_name  FROM lcs.booking_info b " +
                                                                        " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
                                                                        " INNER JOIN leopardsadmin.users u ON b.user_id = u.user_id " +
                                                                        " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                                                                           " where c.user_id=@userid and c.role_id=@roleid and status = 'RC'  and (Book_date between '" + date_from + "' and '" + date_to + "' ) " +
                                                                           " and (name_to like '%" + sch + "%' or  name_from like '%" + sch + "%' or mobile_from like '%" + sch + "%' or mobile_to like '%" + sch + "%'  or ct.city_Name like '%" + sch + "%')  " +
                                                                           " ORDER  BY cn_number Limit 40000 ";
                        command.CommandText = query;
                        command.Parameters.AddWithValue("@userid", userid);
                        command.Parameters.AddWithValue("@roleid", roleid);
                    }

                }
                else
                {
                    if (filter != "" && filter_by != "" && srch != "" && searchBy != "")
                    {
                        //command.CommandText = "SELECT * FROM lcs.booking_info where  (status = 'RC' and station_id = '" + cityid + "' ) and (" + filter + " = '" + filter_by + "') and (" + srch + " = '" + searchBy + "') Order by CN_NUMBER LIMIT 100 OFFSET " + offset + " ";                   
                        query = "SELECT  b.*,ct.city_name as DestinationCity, u.user_employee_no as Employee_Code, u.user_name  FROM lcs.booking_info b " +
                                                                        " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
                                                                        " INNER JOIN leopardsadmin.users u ON b.user_id = u.user_id " +
                                                                        " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                                                                        " where c.user_id=@userid and c.role_id=@roleid and status = 'RC'  and (b." + filter + " = '" + filter_by + "') and  (" + srch + " = '" + searchBy + "') " +
                                                                        " and (name_to like '%" + sch + "%' or  name_from like '%" + sch + "%' or mobile_from like '%" + sch + "%' or mobile_to like '%" + sch + "%' or ct.city_Name like '%" + sch + "%' )  " +
                                                                        " ORDER  BY cn_number  Limit 40000 ";
                        command.CommandText = query;
                        command.Parameters.AddWithValue("@userid", userid);
                        command.Parameters.AddWithValue("@roleid", roleid);

                    }
                    else if (filter != "" && filter_by != "" && srch == "" && searchBy == "")
                    {
                        //command.CommandText = "SELECT * FROM lcs.booking_info where  (status = 'RC' and station_id = '" + cityid + "' ) and (" + filter + " = '" + filter_by + "') Order by CN_NUMBER LIMIT 100 OFFSET " + offset + " ";
                        query = "SELECT  b.*, ct.city_name as DestinationCity, u.user_employee_no as Employee_Code, u.user_name  FROM lcs.booking_info b " +
                                                                        " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
                                                                        " INNER JOIN leopardsadmin.users u ON b.user_id = u.user_id " +
                                                                        " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                                                                       " where c.user_id=@userid and c.role_id=@roleid and status = 'RC' and (b." + filter + " = '" + filter_by + "')  " +
                                                                       " and (name_to like '%" + sch + "%' or  name_from like '%" + sch + "%' or mobile_from like '%" + sch + "%' or mobile_to like '%" + sch + "%'  or ct.city_Name like '%" + sch + "%')  " +
                                                                       " ORDER  BY cn_number Limit 40000 ";
                        command.CommandText = query;
                        command.Parameters.AddWithValue("@userid", userid);
                        command.Parameters.AddWithValue("@roleid", roleid);

                    }
                    else if (filter == "" && filter_by == "" && srch != "" && searchBy != "")
                    {
                        // command.CommandText = "SELECT * FROM lcs.booking_info where  (status = 'RC' and station_id = '" + cityid + "' ) and (" + srch + " = '" + searchBy + "') Order by CN_NUMBER LIMIT 100 OFFSET " + offset + " ";
                        query = "SELECT  b.*, ct.city_name as DestinationCity, u.user_employee_no as Employee_Code, u.user_name  FROM lcs.booking_info b " +
                                                                        " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
                                                                        " INNER JOIN leopardsadmin.users u ON b.user_id = u.user_id " +
                                                                        " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                                                                          " where c.user_id=@userid and c.role_id=@roleid and status = 'RC' and  (b." + srch + " = '" + searchBy + "') " +
                                                                          " and (name_to like '%" + sch + "%' or  name_from like '%" + sch + "%' or mobile_from like '%" + sch + "%' or mobile_to like '%" + sch + "%'  or ct.city_Name like '%" + sch + "%')  " +
                                                                          " ORDER  BY cn_number Limit 40000 ";
                        command.CommandText = query;
                        command.Parameters.AddWithValue("@userid", userid);
                        command.Parameters.AddWithValue("@roleid", roleid);

                    }
                    else
                    {
                        //command.CommandText = "SELECT * FROM lcs.booking_info where  (status = 'RC' and station_id = '" + cityid + "' ) Order by CN_NUMBER LIMIT 100 OFFSET " + offset + " ";                       
                        query = "SELECT  b.*, ct.city_name as DestinationCity, u.user_employee_no as Employee_Code, u.user_name  FROM lcs.booking_info b " +
                                                                        " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
                                                                        " INNER JOIN leopardsadmin.users u ON b.user_id = u.user_id " +
                                                                        " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                                                                           " where c.user_id=@userid and c.role_id=@roleid and status = 'RC' " +
                                                                           " and (name_to like '%" + sch + "%' or  name_from like '%" + sch + "%' or mobile_from like '%" + sch + "%' or mobile_to like '%" + sch + "%'  or ct.city_Name like '%" + sch + "%')  " +
                                                                           " ORDER  BY cn_number Limit 40000 ";
                        command.CommandText = query;
                        command.Parameters.AddWithValue("@userid", userid);
                        command.Parameters.AddWithValue("@roleid", roleid);
                    }
                }

                MySqlDataReader dr = command.ExecuteReader();

                var count = 1;

                List<Booking> lstBooking = new List<Booking>();
                while (dr.Read())
                {
                    Booking bk = new Booking();

                    bk.Ser = (count++).ToString();

                    bk.CN_NUMBER = dr["CN_NUMBER"].ToString();
                    bk.Book_Type_Code = dr["Book_Type_Code"].ToString();
                    if (!string.IsNullOrEmpty(dr["Book_Date"].ToString()))
                    {
                        bk.Books_DateTime = dr.GetDateTime("Book_Date"); // date time
                        bk.Book_Date = bk.Books_DateTime != null ? bk.Books_DateTime.Value.ToString("yyyy-MM-dd") : ""; //date only
                        bk.Book_Time = dr["Book_Time"].ToString(); //Time only
                    }
                    else
                    {
                        bk.Books_DateTime = dr.GetDateTime("activity"); // date                         
                        bk.Book_Date = bk.Books_DateTime != null ? bk.Books_DateTime.Value.ToString("yyyy-MM-dd") : ""; //date only
                        bk.Book_Time = bk.Books_DateTime != null ? bk.Books_DateTime.Value.ToString("hh:mm:ss") : ""; //Time only
                    }
                    bk.Cour_Id = dr["express_id"].ToString();
                    bk.Cour_Name = dr["express_name"].ToString();                 //express_name
                    bk.Express_Name = dr["express_name"].ToString();              //express_name
                    bk.Name_To = dr["name_to"].ToString();
                    bk.Add_To = dr["add_To"].ToString();
                    bk.Ph_To = dr["ph_To"].ToString();
                    bk.Mobile_To = dr["mobile_To"].ToString();
                    bk.Name_from = dr["name_from"].ToString();
                    bk.Add_From = dr["add_From"].ToString();
                    bk.Ph_From = dr["ph_From"].ToString();
                    bk.Mobile_From = dr["mobile_From"].ToString();
                    bk.Item = dr["Item"].ToString();
                    bk.Dec_Value = Convert.ToDouble(dr["dec_value"].ToString());
                    bk.Insurance_Value = Convert.ToDouble(dr["insurance_value"].ToString());
                    bk.Hight = Convert.ToDouble(dr["Hight"].ToString());
                    bk.Width = Convert.ToDouble(dr["width"].ToString());
                    bk.Length = Convert.ToDouble(dr["length"].ToString());
                    bk.Dim_Weight = Convert.ToDouble(dr["dim_Weight"].ToString());
                    bk.Weight = Convert.ToDouble(dr["weight"].ToString());
                    bk.Pcs = dr["pcs"].ToString();
                    bk.Client_Id = dr["client_id"].ToString();
                    bk.Dest_City_Id = dr["dest_city_id"].ToString();
                    bk.DestinationCity = dr["DestinationCity"].ToString();
                    bk.Station_Id = dr["station_id"].ToString();
                    bk.expressId = dr["express_name"].ToString();
                    bk.Status = dr["Status"].ToString();
                    bk.Activity = dr["activity"].ToString();
                    bk.User_Id = dr["User_Id"].ToString();
                    bk.User_Name = dr["user_name"].ToString();
                    bk.Rate = dr["Rate"].ToString();
                    bk.Extras = dr["extras"].ToString();
                    bk.Amount = dr["amount"].ToString();
                    bk.Shipment_Type_Id = dr["shipment_type_id"].ToString();
                    bk.Area_Id = dr["area_id"].ToString();
                    bk.Activity = dr["Activity"].ToString();

                    //bk.DestinationCity = dr["Destination_city"].ToString();
                    //bk.User_Employee_No = dr["Employee_Code"].ToString();
                    bk.User_Employee_No = dr["cour_id"].ToString();

                    if (dr["status"].ToString() == "RC")
                    {
                        bk.Status = "Used";
                    }
                    else if (dr["status"].ToString() == "CB")
                    {
                        bk.Status = "Pending";
                    }
                    else if (dr["status"].ToString() == "CL")
                    {
                        bk.Status = "Cancelled";
                    }

                    lstBooking.Add(bk);

                    totalRows++;
                }


                conn.Close();

                return lstBooking;

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public List<Booking> ExportExpressRecord(string filter, string filter_by, string srch, string srchBy, string date_from, string date_to, string sch)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                //var offset = (15 * page) - 15;
                //var limt = offset + 15;
                //var pageSize = 15;
                int totalRows = 0;
                conn.Open();

                if (!string.IsNullOrEmpty(date_from) && !string.IsNullOrEmpty(date_to))
                {
                    if (filter != "" && filter_by != "" && srch != "" && srchBy != "")
                    {
                        command.CommandText = "SELECT b.*, ct.city_name as DestinationCity, u.user_employee_no,u.user_Name FROM lcs.booking_info b " +
                                                                                   "  INNER JOIN leopardsadmin.users u ON b.user_id = u.user_id "+
                                                                                   " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                                                                                    " Where  (status = 'RC') and (b." + filter + " = '" + filter_by + "')  and (b." + srch + " = '" + srchBy + "') and (Book_date between '"+date_from+"' and '"+date_to+"' ) "+
                                                                                    " and (name_to like '%" + sch + "%' or  name_from like '%" + sch + "%' or mobile_from like '%" + sch + "%' or mobile_to like '%" + sch + "%'  or ct.city_Name like '%" + sch + "%' )  " +
                                                                                    " Order by Book_date desc Limit 40000 ";
                    }
                    else if (filter != "" && filter_by != "" && srch == "" && srchBy == "")
                    {
                        command.CommandText = "SELECT b.*, ct.city_name as DestinationCity,u.user_employee_no,u.user_Name FROM lcs.booking_info b " +
                                                                               " INNER JOIN leopardsadmin.users u  ON b.user_id = u.user_id  "+
                                                                               " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                                                                               " where  (status = 'RC') and (b." + filter + " = '" + filter_by + "')  and (Book_date between '" + date_from + "' and '" + date_to + "' ) "+
                                                                               " and (name_to like '%" + sch + "%' or  name_from like '%" + sch + "%' or mobile_from like '%" + sch + "%' or mobile_to like '%" + sch + "%'  or ct.city_Name like '%" + sch + "%' )  " +
                                                                               " Order by Book_date desc Limit 40000 ";
                    }
                    else if (filter == "" && filter_by == "" && srch != "" && srchBy != "")
                    {
                        command.CommandText = "SELECT b.*, ct.city_name as DestinationCity,u.user_employee_no,u.user_Name FROM lcs.booking_info b " +
                                                                               " INNER JOIN leopardsadmin.users u ON b.user_id = u.user_id  "+
                                                                               " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                                                                               " where  (status = 'RC') and (b." + srch + " = '" + srchBy + "')  and (Book_date between '" + date_from + "' and '" + date_to + "' ) "+
                                                                               " and (name_to like '%" + sch + "%' or  name_from like '%" + sch + "%' or mobile_from like '%" + sch + "%' or mobile_to like '%" + sch + "%'  or ct.city_Name like '%" + sch + "%' )  " +
                                                                               " Order by Book_date desc Limit 40000 ";
                    }
                    else
                    {
                        command.CommandText = "SELECT b.*, ct.city_name as DestinationCity,u.user_employee_no,u.user_Name FROM lcs.booking_info b " +
                                                                               " INNER JOIN leopardsadmin.users u ON b.user_id = u.user_id "+
                                                                               " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                                                                               " where  (status = 'RC')  and Book_date (between '" + date_from + "' and '" + date_to + "' ) "+
                                                                               " and (name_to like '%" + sch + "%' or  name_from like '%" + sch + "%' or mobile_from like '%" + sch + "%' or mobile_to like '%" + sch + "%'  or ct.city_Name like '%" + sch + "%' )  " +
                                                                               " Order by Book_date desc Limit 40000 ";
                    }
                }
                else
                {
                    if (filter != "" && filter_by != "" && srch != "" && srchBy != "")
                    {
                        command.CommandText = "SELECT b.*, ct.city_name as DestinationCity, u.user_employee_no,u.user_Name FROM lcs.booking_info b " +
                                                                                   "  INNER JOIN leopardsadmin.users u ON b.user_id = u.user_id " +
                                                                                   " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                                                                                    " Where  (status = 'RC') and (b." + filter + " = '" + filter_by + "')  and (b." + srch + " = '" + srchBy + "') " +
                                                                                    " and (name_to like '%" + sch + "%' or  name_from like '%" + sch + "%' or mobile_from like '%" + sch + "%' or mobile_to like '%" + sch + "%'  or ct.city_Name like '%" + sch + "%' )  " +
                                                                                    " Order by Book_date desc Limit 40000 ";
                    }
                    else if (filter != "" && filter_by != "" && srch == "" && srchBy == "")
                    {
                        command.CommandText = "SELECT b.*, ct.city_name as DestinationCity,u.user_employee_no,u.user_Name FROM lcs.booking_info b " +
                                                                               " INNER JOIN leopardsadmin.users u  ON b.user_id = u.user_id  " +
                                                                               " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                                                                               " where  (status = 'RC') and (b." + filter + " = '" + filter_by + "') " +
                                                                               " and (name_to like '%" + sch + "%' or  name_from like '%" + sch + "%' or mobile_from like '%" + sch + "%' or mobile_to like '%" + sch + "%'  or ct.city_Name like '%" + sch + "%' )  " +
                                                                               " Order by Book_date desc Limit 40000 ";
                    }
                    else if (filter == "" && filter_by == "" && srch != "" && srchBy != "")
                    {
                        command.CommandText = "SELECT b.*, ct.city_name as DestinationCity,u.user_employee_no,u.user_Name FROM lcs.booking_info b " +
                                                                               " INNER JOIN leopardsadmin.users u ON b.user_id = u.user_id  " +
                                                                               " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                                                                               " where  (status = 'RC') and (b." + srch + " = '" + srchBy + "') " +
                                                                               " and (name_to like '%" + sch + "%' or  name_from like '%" + sch + "%' or mobile_from like '%" + sch + "%' or mobile_to like '%" + sch + "%'  or ct.city_Name like '%" + sch + "%' )  " +
                                                                               " Order by Book_date desc Limit 40000 ";
                    }
                    else
                    {
                        command.CommandText = "SELECT b.*, ct.city_name as DestinationCity,u.user_employee_no,u.user_Name FROM lcs.booking_info b " +
                                                                               " INNER JOIN leopardsadmin.users u ON b.user_id = u.user_id " +
                                                                               " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                                                                               " where  (status = 'RC') " +
                                                                               " and (name_to like '%" + sch + "%' or  name_from like '%" + sch + "%' or mobile_from like '%" + sch + "%' or mobile_to like '%" + sch + "%'  or ct.city_Name like '%" + sch + "%' )  " +
                                                                               " Order by Book_date desc Limit 40000 ";
                    }
                }
                



                MySqlDataReader dr = command.ExecuteReader();

                var count = 1;

                List<Booking> lstBooking = new List<Booking>();
                while (dr.Read())
                {
                    Booking bk = new Booking();

                    bk.Ser = (count++).ToString();

                    bk.CN_NUMBER = dr["CN_NUMBER"].ToString();
                    bk.Book_Type_Code = dr["Book_Type_Code"].ToString();
                    if (!string.IsNullOrEmpty(dr["Book_Date"].ToString()))
                    {
                        bk.Books_DateTime = dr.GetDateTime("Book_Date"); // date time
                        bk.Book_Date = bk.Books_DateTime != null ? bk.Books_DateTime.Value.ToString("yyyy-MM-dd") : ""; //date only
                        bk.Book_Time = dr["Book_Time"].ToString(); //Time only
                    }
                    else
                    {
                        bk.Books_DateTime = dr.GetDateTime("activity"); // date                         
                        bk.Book_Date = bk.Books_DateTime != null ? bk.Books_DateTime.Value.ToString("yyyy-MM-dd") : ""; //date only
                        bk.Book_Time = bk.Books_DateTime != null ? bk.Books_DateTime.Value.ToString("hh:mm:ss") : ""; //Time only
                    }
                    bk.Cour_Id = dr["express_id"].ToString();
                    bk.Cour_Name = dr["express_name"].ToString();                 //express_name
                    bk.Express_Name = dr["Cour_Name"].ToString();              //express_name
                    bk.Name_To = dr["name_to"].ToString();
                    bk.Add_To = dr["add_To"].ToString();
                    bk.Ph_To = dr["ph_To"].ToString();
                    bk.Mobile_To = dr["mobile_To"].ToString();
                    bk.Name_from = dr["name_from"].ToString();
                    bk.Add_From = dr["add_From"].ToString();
                    bk.Ph_From = dr["ph_From"].ToString();
                    bk.Mobile_From = dr["mobile_From"].ToString();
                    bk.Item = dr["Item"].ToString();
                    bk.Dec_Value = Convert.ToDouble(dr["dec_value"].ToString());
                    bk.Insurance_Value = Convert.ToDouble(dr["insurance_value"].ToString());
                    bk.Hight = Convert.ToDouble(dr["Hight"].ToString());
                    bk.Width = Convert.ToDouble(dr["width"].ToString());
                    bk.Length = Convert.ToDouble(dr["length"].ToString());
                    bk.Dim_Weight = Convert.ToDouble(dr["dim_Weight"].ToString());
                    bk.Weight = Convert.ToDouble(dr["weight"].ToString());
                    bk.Pcs = dr["pcs"].ToString();
                    bk.Client_Id = dr["client_id"].ToString();
                    bk.Dest_City_Id = dr["dest_city_id"].ToString();
                    bk.DestinationCity = dr["DestinationCity"].ToString();
                    bk.Station_Id = dr["station_id"].ToString();
                    bk.expressId = dr["express_id"].ToString();
                    bk.Status = dr["Status"].ToString();
                    bk.Activity = dr["activity"].ToString();
                    bk.User_Id = dr["User_Id"].ToString();
                    bk.User_Name = dr["user_name"].ToString();
                    bk.Rate = dr["Rate"].ToString();
                    bk.Extras = dr["extras"].ToString();
                    bk.Amount = dr["amount"].ToString();
                    bk.Shipment_Type_Id = dr["shipment_type_id"].ToString();
                    bk.Area_Id = dr["area_id"].ToString();
                    bk.Activity = dr["Activity"].ToString();

                    //bk.DestinationCity = dr["Destination_city"].ToString();
                    //bk.User_Employee_No = dr["user_employee_no"].ToString();
                    bk.User_Employee_No = dr["cour_id"].ToString();

                    if (dr["status"].ToString() == "RC")
                    {
                        bk.Status = "Used";
                    }
                    else if (dr["status"].ToString() == "CB")
                    {
                        bk.Status = "Pending";
                    }
                    else if (dr["status"].ToString() == "CL")
                    {
                        bk.Status = "Cancelled";
                    }

                    lstBooking.Add(bk);

                    totalRows++;
                }


                conn.Close();

                return lstBooking;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }



    }
}
