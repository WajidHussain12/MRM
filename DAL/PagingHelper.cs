using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class PagingHelper
    {


        //public int totalRows(string userid, string roleid, string type)
        //{
        //    MySqlConnection conn = new MySqlConnection(globalVariables.connString);
        //    MySqlCommand command = conn.CreateCommand();

        //    try
        //    {
        //        conn.Open();

        //            if (type == "Booking")
        //            {
        //                //command.CommandText = "SELECT count(*) as Total_Rows FROM lcs.booking_info where status = 'RC' and station_id in (" + citylist + ") ORDER  BY cn_number";
        //                command.CommandText = "SELECT  count(*) as Total_Rowsl FROM lcs.booking_info b " +
        //                                                                    " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
        //                                                                    " where c.user_id=?userid and c.role_id=?roleid and status = 'RC' " +
        //                                                                    " ORDER  BY cn_number;";
        //                command.Parameters.AddWithValue("?userid", userid);
        //                command.Parameters.AddWithValue("?roleid", roleid);
        //            }
        //            else if (type == "Blank")
        //            {
        //                //command.CommandText = "SELECT COUNT(*) as Total_Rows FROM (select * from lcs.booking_info where station_id in (" + citylist + ") group by status,cour_id, book_type_code ORDER BY CN_NUMBER) sub";
        //                command.CommandText = "SELECT count(*) AS Total_Rows FROM (select b.* from lcs.booking_info b " +
        //                                                                   " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
        //                                                                   " where c.user_id=?userid and c.role_id=?roleid group by status,cour_id, book_type_code) sub;";

        //                command.Parameters.AddWithValue("?userid", userid);
        //                command.Parameters.AddWithValue("?roleid", roleid);
        //            }
        //            else if (type == "Cancel")
        //            {
        //                //command.CommandText = "SELECT count(*) as Total_Rows FROM lcs.booking_info where status = 'CL' and station_id in (" + citylist + ") ORDER  BY cn_number";
        //                command.CommandText = "SELECT  count(*) as Total_Rows FROM lcs.booking_info b " +
        //                                                                    " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
        //                                                                    " where c.user_id=?userid and c.role_id=?roleid and status = 'CL' " +
        //                                                                    " ORDER  BY cn_number;";
        //                command.Parameters.AddWithValue("?userid", userid);
        //                command.Parameters.AddWithValue("?roleid", roleid);
        //            }


        //        MySqlDataReader dr = command.ExecuteReader();
        //        int totalrwos = 0;
        //        //List<ShipmentType> lstShipmentTypes = new List<ShipmentType>();
        //        while (dr.Read())
        //        {
        //            totalrwos = Convert.ToInt32(dr["Total_Rows"].ToString());

        //        }

        //        conn.Close();

        //        return totalrwos;

        //    }
        //    catch (Exception ex)
        //    {

        //        throw ex;
        //    }

        //}

        //public List<Booking> getFifteen(int page, string userid, string roleid, string type)
        //{
        //    MySqlConnection conn = new MySqlConnection(globalVariables.connString);
        //    MySqlCommand command = conn.CreateCommand();

        //    try
        //    {
        //        var offset = (100 * page) - 100;
        //        var limt = offset + 100;
        //        var pageSize = 100;
        //        conn.Open();

        //            if (type == "Booked")
        //            {

        //                //    command.CommandText = "SELECT * FROM lcs.booking_info where status = 'RC' and station_id in (" + citylist + ") ORDER  BY cn_number LIMIT 100 OFFSET " + offset;
        //                command.CommandText = "SELECT  b.* FROM lcs.booking_info b " +
        //                                                                    " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
        //                                                                    " where c.user_id=?userid and c.role_id=?roleid and status = 'RC' " +
        //                                                                    " ORDER  BY cn_number LIMIT 100 OFFSET " + offset;
        //                command.Parameters.AddWithValue("?userid", userid);
        //                command.Parameters.AddWithValue("?roleid", roleid);
        //            }
        //            else if (type == "Blank")
        //            {

        //                //command.CommandText = "select *, min(cn_number) as Start_CN, max(cn_number) as End_CN from lcs.booking_info where station_id in " + cityid + " group by status,cour_id, book_type_code ORDER BY CN_NUMBER LIMIT 100 OFFSET " + offset;
        //                command.CommandText = "select b.*,min(cn_number) as Start_CN, max(cn_number) as End_CN from lcs.booking_info b " +
        //                                                                   " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
        //                                                                   " where c.user_id=?userid and c.role_id=?roleid group by status,cour_id, book_type_code " +
        //                                                                   " ORDER  BY cn_number LIMIT 100 OFFSET " + offset;
        //                command.Parameters.AddWithValue("?userid", userid);
        //                command.Parameters.AddWithValue("?roleid", roleid);
        //            }
        //            else if (type == "Cancel")
        //            {
        //                //command.CommandText = "SELECT * FROM lcs.booking_info where status = 'CL' and station_id in " + cityid + " ORDER  BY cn_number LIMIT 100 OFFSET " + offset;
        //                command.CommandText = "SELECT  b.* FROM lcs.booking_info b " +
        //                                                                   " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
        //                                                                   " where c.user_id=?userid and c.role_id=?roleid and status = 'CL' " +
        //                                                                   " ORDER  BY cn_number LIMIT 100 OFFSET " + offset;
        //                command.Parameters.AddWithValue("?userid", userid);
        //                command.Parameters.AddWithValue("?roleid", roleid);
        //            }


        //        MySqlDataReader dr = command.ExecuteReader();
        //        var count = 1;
        //        List<Booking> lstBooking = new List<Booking>();
        //        while (dr.Read())
        //        {
        //            Booking bk = new Booking();

        //            bk.Ser = (count++).ToString();

        //            if (type == "Blank")
        //            {
        //                bk.Start_CN = dr["Start_CN"].ToString();
        //                bk.End_CN = dr["End_CN"].ToString();
        //            }

        //            bk.CN_NUMBER = dr["CN_NUMBER"].ToString();
        //            bk.Book_Type_Code = dr["Book_Type_Code"].ToString();
        //            if (dr["Book_Date"].ToString() != "")
        //            {
        //                bk.Books_DateTime = dr.GetDateTime("Book_Date"); // date time
        //                bk.Book_Date = bk.Books_DateTime != null ? bk.Books_DateTime.Value.ToString("yyyy-MM-dd") : ""; //date only
        //                bk.Book_Time = bk.Books_DateTime != null ? bk.Books_DateTime.Value.ToString("hh:mm tt") : ""; //Time only
        //            }
        //            else
        //            {
        //                //bk.Books_DateTime = null;
        //                //bk.Book_Time = dr["Book_Date"].ToString();
        //                //bk.Book_Time = dr["Book_Time"].ToString();
        //                bk.Books_DateTime = dr.GetDateTime("activity"); // date                         
        //                bk.Book_Date = bk.Books_DateTime != null ? bk.Books_DateTime.Value.ToString("yyyy-MM-dd") : ""; //date only
        //                bk.Book_Time = bk.Books_DateTime != null ? bk.Books_DateTime.Value.ToString("hh:mm:ss") : ""; //Time only
        //            }
        //            bk.Cour_Id = dr["cour_id"].ToString();
        //            bk.Cour_Name = dr["Cour_Name"].ToString();                 //express_name
        //            bk.Express_Name = dr["Cour_Name"].ToString();              //express_name
        //            bk.Name_To = dr["name_to"].ToString();
        //            bk.Add_To = dr["add_To"].ToString();
        //            bk.Ph_To = dr["ph_To"].ToString();
        //            bk.Mobile_To = dr["mobile_To"].ToString();
        //            bk.Name_from = dr["name_from"].ToString();
        //            bk.Add_From = dr["add_From"].ToString();
        //            bk.Ph_From = dr["ph_From"].ToString();
        //            bk.Mobile_From = dr["mobile_From"].ToString();
        //            bk.Item = dr["Item"].ToString();
        //            bk.Dec_Value = Convert.ToDouble(dr["dec_value"].ToString());
        //            bk.Insurance_Value = Convert.ToDouble(dr["insurance_value"].ToString());
        //            bk.Hight = Convert.ToDouble(dr["Hight"].ToString());
        //            bk.Width = Convert.ToDouble(dr["width"].ToString());
        //            bk.Length = Convert.ToDouble(dr["length"].ToString());
        //            bk.Dim_Weight = Convert.ToDouble(dr["dim_Weight"].ToString());
        //            bk.Weight = Convert.ToDouble(dr["weight"].ToString());
        //            bk.Pcs = dr["pcs"].ToString();
        //            bk.Client_Id = dr["client_id"].ToString();
        //            bk.Dest_City_Id = dr["dest_city_id"].ToString();
        //            bk.Station_Id = dr["station_id"].ToString();
        //            bk.expressId = dr["cour_id"].ToString();
        //            bk.Status = dr["Status"].ToString();
        //            bk.Activity = dr["activity"].ToString();
        //            bk.User_Id = dr["User_Id"].ToString();
        //            bk.Rate = dr["Rate"].ToString();
        //            bk.Extras = dr["extras"].ToString();
        //            bk.Amount = dr["amount"].ToString();
        //            bk.Shipment_Type_Id = dr["shipment_type_id"].ToString();
        //            bk.Area_Id = dr["area_id"].ToString();
        //            bk.Activity = dr["Activity"].ToString();
        //            //  bk.Total_Rows = Convert.ToInt32(dr["Total_Rows"].ToString());


        //            if (dr["status"].ToString() == "RC")
        //            {
        //                bk.Status = "Used";
        //            }
        //            else if (dr["status"].ToString() == "CB")
        //            {
        //                bk.Status = "Pending";
        //            }
        //            else if (dr["status"].ToString() == "CL")
        //            {
        //                bk.Status = "Used";
        //            }

        //            lstBooking.Add(bk);

        //        }


        //        conn.Close();

        //        return lstBooking;

        //    }
        //    catch (Exception ex)
        //    {

        //        throw ex;
        //    }

        //}

        /******* Search by Name, Phone, Mob (Internatioanl) ******/
        public int totalSearchIntRows(string filter, string filter_by, string search, string search_by, string type, string srch, string userid, string roleid)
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

                if (filter != "" && filter_by != "" && search != "" && search_by != "")
                {
                    if (srch != "")
                    {
                        //command.CommandText = "SELECT count(*) as Total_Rows lcs.booking_info where  (status = 'RC' and station_id = '" + cityid + "' ) and (" + filter + " = '" + filter_by + "') and (" + srch + " = '" + searchBy + "')   Order by CN_NUMBER ";
                        command.CommandText = "SELECT  count(*) as Total_Rows FROM lcs_int.intl_shipmentdetail b " +
                                                                            " where  (" + filter + " = '" + filter_by + "') and  (" + search + " = '" + search_by + "') and (awb_no like '%" + srch + "%' or  cn_number like '%" + srch + "%' or shipment_date like '%" + srch + "%' or rcv_company like '%" + srch + "%' or rcv_attention like '%" + srch + "%'  or rcv_country like '%" + srch + "%'   or rcv_city like '%" + srch + "%' or rcv_telephone like '%" + srch + "%' or rcv_mobile like '%" + srch + "%' or shp_company like '%" + srch + "%' or shp_name like '%" + srch + "%' or shp_city like '%" + srch + "%' or shp_telephone like '%" + srch + "%' or shp_mobile like '%" + srch + "%' or CNIC like '%" + srch + "%') " +
                                                                            " ORDER  BY cn_number;";
                    }
                }
                else if (filter != "" && filter_by != "" && search == "" && search_by == "")
                {
                    if (srch != "")
                    {
                        //command.CommandText = "SELECT count(*) as Total_Rows lcs.booking_info where  (status = 'RC' and station_id = '" + cityid + "' ) and (" + filter + " = '" + filter_by + "') and (" + srch + " = '" + searchBy + "')   Order by CN_NUMBER ";
                        command.CommandText = "SELECT  count(*) as Total_Rows FROM  lcs_int.intl_shipmentdetail b " +
                                                                            " where  (" + filter + " = '" + filter_by + "')  and (awb_no like '%" + srch + "%' or  cn_number like '%" + srch + "%' or shipment_date like '%" + srch + "%' or rcv_company like '%" + srch + "%' or rcv_attention like '%" + srch + "%'  or rcv_country like '%" + srch + "%'   or rcv_city like '%" + srch + "%' or rcv_telephone like '%" + srch + "%' or rcv_mobile like '%" + srch + "%' or shp_company like '%" + srch + "%' or shp_name like '%" + srch + "%' or shp_city like '%" + srch + "%' or shp_telephone like '%" + srch + "%' or shp_mobile like '%" + srch + "%' or CNIC like '%" + srch + "%') " +
                                                                            " ORDER  BY cn_number;";
                    }
                }
                else if (filter == "" && filter_by == "" && search != "" && search_by != "")
                {
                    if (srch != "")
                    {
                        //command.CommandText = "SELECT count(*) as Total_Rows lcs.booking_info where  (status = 'RC' and station_id = '" + cityid + "' ) and (" + filter + " = '" + filter_by + "') and (" + srch + " = '" + searchBy + "')   Order by CN_NUMBER ";
                        command.CommandText = "SELECT  count(*) as Total_Rows FROM  lcs_int.intl_shipmentdetail b " +
                                                                            " where  (" + search + " = '" + search_by + "') and (awb_no like '%" + srch + "%' or  cn_number like '%" + srch + "%' or shipment_date like '%" + srch + "%' or rcv_company like '%" + srch + "%' or rcv_attention like '%" + srch + "%'  or rcv_country like '%" + srch + "%'   or rcv_city like '%" + srch + "%' or rcv_telephone like '%" + srch + "%' or rcv_mobile like '%" + srch + "%' or shp_company like '%" + srch + "%' or shp_name like '%" + srch + "%' or shp_city like '%" + srch + "%' or shp_telephone like '%" + srch + "%' or shp_mobile like '%" + srch + "%' or CNIC like '%" + srch + "%') " +
                                                                            " ORDER  BY cn_number;";
                    }
                }
                else
                {
                    if (srch != "")
                    {
                        //command.CommandText = "SELECT count(*) as Total_Rows lcs.booking_info where  (status = 'RC' and station_id = '" + cityid + "' ) and (" + filter + " = '" + filter_by + "') and (" + srch + " = '" + searchBy + "')   Order by CN_NUMBER ";
                        command.CommandText = "SELECT  count(*) as Total_Rows FROM lcs_int.intl_shipmentdetail b " +
                                                                            " where (awb_no like '%" + srch + "%' or  cn_number like '%" + srch + "%' or shipment_date like '%" + srch + "%' or rcv_company like '%" + srch + "%' or rcv_attention like '%" + srch + "%'  or rcv_country like '%" + srch + "%'   or rcv_city like '%" + srch + "%' or rcv_telephone like '%" + srch + "%' or rcv_mobile like '%" + srch + "%' or shp_company like '%" + srch + "%' or shp_name like '%" + srch + "%' or shp_city like '%" + srch + "%' or shp_telephone like '%" + srch + "%' or shp_mobile like '%" + srch + "%' or CNIC like '%" + srch + "%') " +
                                                                            " ORDER  BY cn_number;";
                    }
                }


                MySqlDataReader dr = command.ExecuteReader();
                int totalrwos = 0;
                //List<ShipmentType> lstShipmentTypes = new List<ShipmentType>();
                while (dr.Read())
                {
                    totalrwos = Convert.ToInt32(dr["Total_Rows"].ToString());

                }

                conn.Close();

                return totalrwos;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }


        /******* Search by Name, Phone, Mob (BookingInfo) ******/
        public int totalSearchBookingRows(string filter, string filter_by, string search, string search_by, string type, string srch, string userid, string roleid)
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

                if (filter != "" && filter_by != "" && search != "" && search_by != "")
                {
                    if (srch != "")
                    {
                        //command.CommandText = "SELECT count(*) as Total_Rows lcs.booking_info where  (status = 'RC' and station_id = '" + cityid + "' ) and (" + filter + " = '" + filter_by + "') and (" + srch + " = '" + searchBy + "')   Order by CN_NUMBER ";
                        command.CommandText = "SELECT  count(*) as Total_Rows FROM lcs.booking_info b " +
                                                                            " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
                                                                             " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                                                                            " where  (" + filter + " = '" + filter_by + "') and  (" + search + " = '" + search_by + "') and c.user_id=" + userid + " and c.role_id=" + roleid + " and status = 'RC'  " +
                                                                            " and (CN_NUMBER like '%" + srch + "%' or name_to like '%" + srch + "%' or  name_from like '%" + srch + "%' or mobile_from like '%" + srch + "%' or mobile_to like '%" + srch + "%'  or ct.city_Name like '%" + srch + "%' ) " +
                                                                            " ORDER  BY cn_number;";
                    }
                }
                else if (filter != "" && filter_by != "" && search == "" && search_by == "")
                {
                    if (srch != "")
                    {
                        //command.CommandText = "SELECT count(*) as Total_Rows lcs.booking_info where  (status = 'RC' and station_id = '" + cityid + "' ) and (" + filter + " = '" + filter_by + "') and (" + srch + " = '" + searchBy + "')   Order by CN_NUMBER ";
                        command.CommandText = "SELECT  count(*) as Total_Rows FROM lcs.booking_info b " +
                                                                            " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
                                                                            " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                                                                            " where   (" + filter + " = '" + filter_by + "') and c.user_id=" + userid + " and c.role_id=" + roleid + " and status = 'RC'  " +
                                                                            " and (CN_NUMBER like '%" + srch + "%' or name_to like '%" + srch + "%' or  name_from like '%" + srch + "%' or mobile_from like '%" + srch + "%' or mobile_to like '%" + srch + "%'   or ct.city_Name like '%" + srch + "%') " +
                                                                            " ORDER  BY cn_number;";
                    }
                }
                else if (filter == "" && filter_by == "" && search != "" && search_by != "")
                {
                    if (srch != "")
                    {
                        //command.CommandText = "SELECT count(*) as Total_Rows lcs.booking_info where  (status = 'RC' and station_id = '" + cityid + "' ) and (" + filter + " = '" + filter_by + "') and (" + srch + " = '" + searchBy + "')   Order by CN_NUMBER ";
                        command.CommandText = "SELECT  count(*) as Total_Rows FROM lcs.booking_info b " +
                                                                            " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
                                                                            " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                                                                            " where   (" + search + " = '" + search_by + "') and c.user_id=" + userid + " and c.role_id=" + roleid + " and status = 'RC'  " +
                                                                            " and (CN_NUMBER like '%" + srch + "%' or name_to like '%" + srch + "%' or  name_from like '%" + srch + "%' or mobile_from like '%" + srch + "%' or mobile_to like '%" + srch + "%'   or ct.city_Name like '%" + srch + "%') " +
                                                                            " ORDER  BY cn_number;";
                    }
                }
                else
                {
                    if (srch != "")
                    {
                        //command.CommandText = "SELECT count(*) as Total_Rows lcs.booking_info where  (status = 'RC' and station_id = '" + cityid + "' ) and (" + filter + " = '" + filter_by + "') and (" + srch + " = '" + searchBy + "')   Order by CN_NUMBER ";
                        command.CommandText = "SELECT  count(*) as Total_Rows FROM lcs.booking_info b " +
                                                                            " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
                                                                            " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                                                                            " where  c.user_id=" + userid + " and c.role_id=" + roleid + " and status = 'RC'  " +
                                                                            " and (CN_NUMBER like '%" + srch + "%' or name_to like '%" + srch + "%' or  name_from like '%" + srch + "%' or mobile_from like '%" + srch + "%' or mobile_to like '%" + srch + "%'   or ct.city_Name like '%" + srch + "%') " +
                                                                            " ORDER  BY cn_number;";
                    }
                }


                MySqlDataReader dr = command.ExecuteReader();
                int totalrwos = 0;
                //List<ShipmentType> lstShipmentTypes = new List<ShipmentType>();
                while (dr.Read())
                {
                    totalrwos = Convert.ToInt32(dr["Total_Rows"].ToString());

                }

                conn.Close();

                return totalrwos;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        /******* Search by Name, Phone, Mob (BookingInfo) ******/
        public List<Booking> searchBooking(string filter, string filter_by, string search, string search_by, string type, string srch, string userid, string roleid, int page)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();
            command.CommandTimeout = 0;

            try
            {
                var offset = (50 * page) - 50;
                var limt = offset + 50;
                var pageSize = 50;
                int totalRows = 0;
                conn.Open();

                if (filter != "" && filter_by != "" && search != "" && search_by != "")
                {

                    if (srch != "")
                    {
                        //command.CommandText = "SELECT * FROM lcs.booking_info where  (status = 'RC' and station_id = '" + cityid + "' ) and (" + filter + " = '" + filter_by + "') and (" + srch + " = '" + searchBy + "') Order by CN_NUMBER LIMIT 100 OFFSET " + offset + " ";
                        command.CommandText = "SELECT  b.*,ct.city_name as DestinationCity,u.user_name,u.user_employee_no  FROM lcs.booking_info b " +
                                                                        " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
                                                                         " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                                                                         " INNER JOIN leopardsadmin.users u ON b.user_id = u.user_id " +
                                                                        " where   (" + filter + " = '" + filter_by + "') and  (" + search + " = '" + search_by + "') and c.user_id=" + userid + " and c.role_id=" + roleid + " and status = 'RC'  " +
                                                                        " and (CN_NUMBER like '%" + srch + "%' or name_to like '%" + srch + "%' or  name_from like '%" + srch + "%' or mobile_from like '%" + srch + "%' or mobile_to like '%" + srch + "%' or ct.city_Name like '%" + srch + "%' )  " +
                                                                        " ORDER  BY cn_number LIMIT " + pageSize + " OFFSET " + offset;
                    }
                }
                else if (filter != "" && filter_by != "" && search == "" && search_by == "")
                {

                    if (srch != "")
                    {
                        //command.CommandText = "SELECT * FROM lcs.booking_info where  (status = 'RC' and station_id = '" + cityid + "' ) and (" + filter + " = '" + filter_by + "') and (" + srch + " = '" + searchBy + "') Order by CN_NUMBER LIMIT 100 OFFSET " + offset + " ";
                        command.CommandText = "SELECT  b.*,ct.city_name as DestinationCity,u.user_name,u.user_employee_no  FROM lcs.booking_info b " +
                                                                        " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
                                                                         " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                                                                         " INNER JOIN leopardsadmin.users u ON b.user_id = u.user_id " +
                                                                        " where (" + filter + " = '" + filter_by + "') and c.user_id=" + userid + " and c.role_id=" + roleid + " and status = 'RC'  " +
                                                                        " and (CN_NUMBER like '%" + srch + "%' or name_to like '%" + srch + "%' or  name_from like '%" + srch + "%' or mobile_from like '%" + srch + "%' or mobile_to like '%" + srch + "%'  or ct.city_Name like '%" + srch + "%' ) " +
                                                                        " ORDER  BY cn_number LIMIT " + pageSize + " OFFSET " + offset;
                    }
                }
                else if (filter == "" && filter_by == "" && search != "" && search_by != "")
                {

                    if (srch != "")
                    {
                        //command.CommandText = "SELECT * FROM lcs.booking_info where  (status = 'RC' and station_id = '" + cityid + "' ) and (" + filter + " = '" + filter_by + "') and (" + srch + " = '" + searchBy + "') Order by CN_NUMBER LIMIT 100 OFFSET " + offset + " ";
                        command.CommandText = "SELECT  b.*,ct.city_name as DestinationCity,u.user_name,u.user_employee_no  FROM lcs.booking_info b " +
                                                                        " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
                                                                         " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                                                                         " INNER JOIN leopardsadmin.users u ON b.user_id = u.user_id " +
                                                                        " where   (" + search + " = '" + search_by + "') and c.user_id=" + userid + " and c.role_id=" + roleid + " and status = 'RC'  " +
                                                                        " and (CN_NUMBER like '%" + srch + "%' or name_to like '%" + srch + "%' or  name_from like '%" + srch + "%' or mobile_from like '%" + srch + "%' or mobile_to like '%" + srch + "%'  or ct.city_Name like '%" + srch + "%' ) " +
                                                                        " ORDER  BY cn_number LIMIT " + pageSize + " OFFSET " + offset;
                    }
                }
                else
                {

                    if (srch != "")
                    {
                        //command.CommandText = "SELECT * FROM lcs.booking_info where  (status = 'RC' and station_id = '" + cityid + "' ) and (" + filter + " = '" + filter_by + "') and (" + srch + " = '" + searchBy + "') Order by CN_NUMBER LIMIT 100 OFFSET " + offset + " ";
                        command.CommandText = "SELECT  b.*, ct.city_name as DestinationCity,u.user_name,u.user_employee_no  FROM lcs.booking_info b " +
                                                                        " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
                                                                         " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                                                                         " INNER JOIN leopardsadmin.users u ON b.user_id = u.user_id " +
                                                                        " where  c.user_id=" + userid + " and c.role_id=" + roleid + " and status = 'RC'  " +
                                                                        " and (CN_NUMBER like '%" + srch + "%' or name_to like '%" + srch + "%' or  name_from like '%" + srch + "%' or mobile_from like '%" + srch + "%' or mobile_to like '%" + srch + "%'  or ct.city_Name like '%" + srch + "%' ) " +
                                                                        " ORDER  BY cn_number LIMIT " + pageSize + " OFFSET " + offset;
                    }
                }

                MySqlDataReader dr = command.ExecuteReader();

                var count = 1;

                List<Booking> lstBooking = new List<Booking>();
                while (dr.Read())
                {
                    Booking bk = new Booking();

                    bk.CN_NUMBER = dr["CN_NUMBER"].ToString();
                    bk.Book_Type_Code = dr["Book_Type_Code"].ToString();
                    if (!string.IsNullOrEmpty(dr["Book_Date"].ToString()))
                    {
                        bk.Books_DateTime = dr.GetDateTime("Book_Date"); // date time
                        bk.Book_Date = bk.Books_DateTime != null ? bk.Books_DateTime.Value.ToString("yyyy-MM-dd") : ""; //date only
                        bk.Book_Time = dr["Book_Time"].ToString(); ; //Time only
                    }
                    else
                    {
                        //bk.Books_DateTime = null;
                        //bk.Book_Time = dr["Book_Date"].ToString();
                        //bk.Book_Time = dr["Book_Time"].ToString();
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
                    bk.expressId = dr["express_id"].ToString();
                    bk.Status = dr["Status"].ToString();
                    bk.Activity = dr["activity"].ToString();
                    bk.User_Name = dr["user_name"].ToString();
                    bk.User_Id = dr["user_id"].ToString();
                    bk.User_Employee_No = dr["cour_id"].ToString();
                    bk.Rate = dr["Rate"].ToString();
                    bk.Extras = dr["extras"].ToString();
                    bk.Amount = dr["amount"].ToString();
                    bk.Shipment_Type_Id = dr["shipment_type_id"].ToString();
                    bk.Area_Id = dr["area_id"].ToString();
                    bk.Activity = dr["Activity"].ToString();
                    bk.Is_Deleted = Convert.ToBoolean(dr["is_deleted"].ToString());

                    if (bk.Is_Deleted == true)
                    {
                        bk.Status = "Deleted";
                    }
                    else if (bk.Is_Deleted == false && dr["status"].ToString() == "RC")
                    {
                        bk.Status = "Used";
                    }
                    else if (bk.Is_Deleted == false && dr["status"].ToString() == "CB")
                    {
                        bk.Status = "Pending";
                    }
                    else if (bk.Is_Deleted == false && dr["status"].ToString() == "CL")
                    {
                        bk.Status = "Cancelled";
                    }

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



        /****(BookingInfo)***/
        public int totalSearchRows(string filter, string filter_by, string srch, string searchBy, string userid, string roleid, string type)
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

                if (type == "Booking")
                {
                    if (filter != "" && filter_by != "" && srch != "" && searchBy != "")
                    {
                        //command.CommandText = "SELECT count(*) as Total_Rows lcs.booking_info where  (status = 'RC' and station_id = '" + cityid + "' ) and (" + filter + " = '" + filter_by + "') and (" + srch + " = '" + searchBy + "')   Order by CN_NUMBER ";
                        command.CommandText = "SELECT  count(*) as Total_Rows FROM lcs.booking_info b " +
                                                                            " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
                                                                            " where  c.user_id=?userid and c.role_id=?roleid and status = 'RC' and (" + filter + " = '" + filter_by + "') and  (" + srch + " = '" + searchBy + "') " +
                                                                            " ORDER  BY cn_number;";

                        command.Parameters.AddWithValue("?userid", userid);
                        command.Parameters.AddWithValue("?roleid", roleid);

                    }
                    else if (filter != "" && filter_by != "" && srch == "" && searchBy == "")
                    {
                        //command.CommandText = "SELECT count(*) as Total_Rows lcs.booking_info where  (status = 'RC' and station_id = '" + cityid + "' ) and (" + filter + " = '" + filter_by + "')  Order by CN_NUMBER ";

                        command.CommandText = "SELECT  count(*) as Total_Rows FROM lcs.booking_info b " +
                                                                            " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
                                                                            " where c.user_id=?userid and c.role_id=?roleid and status = 'RC' and (" + filter + " = '" + filter_by + "') " +
                                                                            " ORDER  BY cn_number;";

                        command.Parameters.AddWithValue("?userid", userid);
                        command.Parameters.AddWithValue("?roleid", roleid);
                    }
                    else if (filter == "" && filter_by == "" && srch != "" && searchBy != "")
                    {
                        //command.CommandText = "SELECT count(*) as Total_Rows lcs.booking_info where  (status = 'RC' and station_id = '" + cityid + "' ) and (" + srch + " = '" + searchBy + "')  Order by CN_NUMBER ";

                        command.CommandText = "SELECT  count(*) as Total_Rows FROM lcs.booking_info b " +
                                                                            " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
                                                                            " where c.user_id=?userid and c.role_id=?roleid and status = 'RC' and (" + srch + " = '" + searchBy + "') " +
                                                                            " ORDER  BY cn_number;";

                        command.Parameters.AddWithValue("?userid", userid);
                        command.Parameters.AddWithValue("?roleid", roleid);

                    }
                    else
                    {

                        //command.CommandText = "SELECT count(*) as Total_Rows lcs.booking_info where  (status = 'RC' and station_id = '" + cityid + "' ) Order by CN_NUMBER";
                        command.CommandText = "SELECT  count(*) as Total_Rows FROM lcs.booking_info b " +
                                                                            " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
                                                                            " where c.user_id=?userid and c.role_id=?roleid and status = 'RC' " +
                                                                            " ORDER  BY cn_number;";

                        command.Parameters.AddWithValue("?userid", userid);
                        command.Parameters.AddWithValue("?roleid", roleid);
                    }
                }
                else if (type == "Blank")
                {
                    if (filter != "" && filter_by != "" && srch != "" && searchBy != "")
                    {
                        ////command.CommandText = " SELECT Count(*) AS Total_Rows " +
                        ////                                                    " From(  " +
                        ////                                                    "SELECT b.cn_number, min(cn_number) as Start_CN, max(cn_number) as End_CN, Count(*) AS Count_CN, " +
                        ////                                                   " CASE " +
                        ////                                                   " WHEN status=@prevStatus THEN @curRank:=@curRank else @curRank:=@curRank + 1 " +
                        ////                                                    " END AS rank, " +
                        ////                                                    " @prevStatus := status " +
                        ////                                                    " FROM lcs.booking_info b " +
                        ////                                                   "  INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id, " +
                        ////                                                   " (Select @curRank := 1) r " +
                        ////                                                  " WHERE c.user_id=" + userid + " and c.role_id=" + roleid + "  and (" + filter + " = '" + filter_by + "')  and  (" + srch + " = '" + searchBy + "') " +
                        ////                                                  " group by status,cour_id, book_type_code, rank " +
                        ////                                                    " order by cn_number " +
                        ////                                                    " ) grp";

                        //command.CommandText = " SELECT Count(*) AS Total_Rows From ( " +
                        //                                                        " SELECT Count(p.cn_number) AS tt, " +
                        //                                                            " CASE " +
                        //                                                            " WHEN prvCN is null THEN @curRank:=@curRank " +
                        //                                                            " WHEN p.status=@prevStatus and prvCN+1 = curCN THEN @curRank:=@curRank else @curRank:=@curRank + 1 " +
                        //                                                            " END AS rank, " +
                        //                                                            " @prevStatus := p.status " +
                        //                                                           " FROM (Select b.CN_NUMBER,b.book_type_code,b.cour_id,b.status,b.activity,@prevStatus := null, " +
                        //                                                        "  @prevCN as prvCN, " +
                        //                                                        "   @prevCN := substring(b.cn_number,3)-1 as curCN " +
                        //                                                        "   from  lcs.booking_info b " +
                        //                                                        "  INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id, " +
                        //                                                        "   (Select @curRank := 1) r " +
                        //                                                        "  WHERE c.user_id=" + userid + "  and c.role_id=" + roleid + "  and (" + filter + " = '" + filter_by + "')  and  (" + srch + " = '" + searchBy + "') " +
                        //                                                        "  ORDER  BY b.cn_number " +
                        //                                                        " ) p " +
                        //                                                  " group by status,cour_id, book_type_code, rank " +
                        //                                                  " order by p.cn_number) cnt ";


                        command.CommandText = "select count(*)  AS Total_Rows  From ( " +
                            " SELECT p.CN_NUMBER,p.book_type_code,p.book_date,p.express_id,p.express_name,p.status,p.activity, " +
                            " CASE " +
                                        " WHEN prvCN is null THEN @curRank:=@curRank " +
                                        " WHEN p.status=@prevStatus and prvCN+1 = curCN THEN @curRank:=@curRank else @curRank:=@curRank + 1" +
                            " END AS rank,  @prevStatus := p.status " +
                            " FROM (Select b.CN_NUMBER,b.book_type_code,b.book_date,b.express_id,b.express_name,b.status,b.activity, " +
                            "               @prevCN as prvCN, " +
                            "               @prevCN := substring(b.cn_number,3)-1 as curCN " +
                            "               From  lcs.booking_info b " +
                            "               INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id, " +
                            "               (Select @curRank := 1) r " +
                            "               WHERE  b.is_deleted = 0 and   c.user_id=" + userid + "  and c.role_id=" + roleid + "  and (" + filter + " = '" + filter_by + "')  and  (" + srch + " = '" + searchBy + "') " +
                            "               ORDER  BY b.cn_number) p " +
                            " group by status,express_id, book_type_code, rank " +
                            " order by p.cn_number " +
                            " )b_cnt";

                        command.ExecuteScalar();


                    }
                    else if (filter != "" && filter_by != "" && srch == "" && searchBy == "")
                    {
                        ////command.CommandText = " SELECT Count(*) AS Total_Rows " +
                        ////                                                    " From(  " +
                        ////                                                    "SELECT b.*, min(cn_number) as Start_CN, max(cn_number) as End_CN, Count(*) AS Count_CN, " +
                        ////                                                   " CASE " +
                        ////                                                   " WHEN status=@prevStatus THEN @curRank:=@curRank else @curRank:=@curRank + 1 " +
                        ////                                                    " END AS rank, " +
                        ////                                                    " @prevStatus := status " +
                        ////                                                    " FROM lcs.booking_info b " +
                        ////                                                   "  INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id, " +
                        ////                                                   " (Select @curRank := 1) r " +
                        ////                                                  " WHERE c.user_id=" + userid + " and c.role_id=" + roleid + "  and (" + filter + " = '" + filter_by + "')  " +
                        ////                                                  " group by status,cour_id, book_type_code, rank " +
                        ////                                                    " order by cn_number " +
                        ////                                                    " ) grp";
                        //command.CommandText = " SELECT Count(*) AS Total_Rows From ( " +
                        //                                " SELECT Count(p.cn_number) AS tt, " +
                        //                                    " CASE " +
                        //                                    " WHEN prvCN is null THEN @curRank:=@curRank " +
                        //                                    " WHEN p.status=@prevStatus and prvCN+1 = curCN THEN @curRank:=@curRank else @curRank:=@curRank + 1 " +
                        //                                    " END AS rank, " +
                        //                                    " @prevStatus := p.status " +
                        //                                   " FROM (Select b.CN_NUMBER,b.book_type_code,b.cour_id,b.status,b.activity,@prevStatus := null, " +
                        //                                "  @prevCN as prvCN, " +
                        //                                "   @prevCN := substring(b.cn_number,3)-1 as curCN " +
                        //                                "   from  lcs.booking_info b " +
                        //                                "  INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id, " +
                        //                                "   (Select @curRank := 1) r " +
                        //                                "  WHERE c.user_id=" + userid + "  and c.role_id=" + roleid + "  and (" + filter + " = '" + filter_by + "') " +
                        //                                "  ORDER  BY b.cn_number " +
                        //                                " ) p " +
                        //                          " group by status,cour_id, book_type_code, rank " +
                        //                          " order by p.cn_number) cnt ";


                        command.CommandText = "select count(*)  AS Total_Rows  From ( " +
                            " SELECT p.CN_NUMBER,p.book_type_code,p.book_date,p.express_id,p.express_name,p.status,p.activity, " +
                            " CASE " +
                                        " WHEN prvCN is null THEN @curRank:=@curRank " +
                                        " WHEN p.status=@prevStatus and prvCN+1 = curCN THEN @curRank:=@curRank else @curRank:=@curRank + 1" +
                            " END AS rank,  @prevStatus := p.status " +
                            " FROM (Select b.CN_NUMBER,b.book_type_code,b.book_date,b.express_id,b.express_name,b.status,b.activity, " +
                            "               @prevCN as prvCN, " +
                            "               @prevCN := substring(b.cn_number,3)-1 as curCN " +
                            "               From  lcs.booking_info b " +
                            "               INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id, " +
                            "               (Select @curRank := 1) r " +
                            "               WHERE b.is_deleted = 0 and   c.user_id=" + userid + "  and c.role_id=" + roleid + "  and (" + filter + " = '" + filter_by + "') " +
                            "               ORDER  BY b.cn_number) p " +
                            " group by status,express_id, book_type_code, rank " +
                            " order by p.cn_number " +
                            " )b_cnt";

                        command.ExecuteScalar();

                    }
                    else if (filter == "" && filter_by == "" && srch != "" && searchBy != "")
                    {
                        ////command.CommandText = " SELECT Count(*) AS Total_Rows " +
                        ////                                                    " From(  " +
                        ////                                                    "SELECT b.*, min(cn_number) as Start_CN, max(cn_number) as End_CN, Count(*) AS Count_CN, " +
                        ////                                                   " CASE " +
                        ////                                                   " WHEN status=@prevStatus THEN @curRank:=@curRank else @curRank:=@curRank + 1 " +
                        ////                                                    " END AS rank, " +
                        ////                                                    " @prevStatus := status " +
                        ////                                                    " FROM lcs.booking_info b " +
                        ////                                                   "  INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id, " +
                        ////                                                   " (Select @curRank := 1) r " +
                        ////                                                  " WHERE c.user_id=" + userid + " and c.role_id=" + roleid + "  and  (" + srch + " = '" + searchBy + "') " +
                        ////                                                  " group by status,cour_id, book_type_code, rank " +
                        ////                                                    " order by cn_number " +
                        ////                                                    " ) grp";
                        //command.CommandText = " SELECT Count(*) AS Total_Rows From ( " +
                        //                                " SELECT Count(p.cn_number) AS tt, " +
                        //                                    " CASE " +
                        //                                    " WHEN prvCN is null THEN @curRank:=@curRank " +
                        //                                    " WHEN p.status=@prevStatus and prvCN+1 = curCN THEN @curRank:=@curRank else @curRank:=@curRank + 1 " +
                        //                                    " END AS rank, " +
                        //                                    " @prevStatus := p.status " +
                        //                                   " FROM (Select b.CN_NUMBER,b.book_type_code,b.cour_id,b.status,b.activity,@prevStatus := null, " +
                        //                                "  @prevCN as prvCN, " +
                        //                                "   @prevCN := substring(b.cn_number,3)-1 as curCN " +
                        //                                "   from  lcs.booking_info b " +
                        //                                "  INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id, " +
                        //                                "   (Select @curRank := 1) r " +
                        //                                "  WHERE c.user_id=" + userid + "  and c.role_id=" + roleid + "  and  (" + srch + " = '" + searchBy + "') " +
                        //                                "  ORDER  BY b.cn_number " +
                        //                                " ) p " +
                        //                          " group by status,cour_id, book_type_code, rank " +
                        //                          " order by p.cn_number) cnt ";

                        command.CommandText = "select count(*)  AS Total_Rows  From ( " +
                            " SELECT p.CN_NUMBER,p.book_type_code,p.book_date,p.express_id,p.express_name,p.status,p.activity, " +
                            " CASE " +
                                        " WHEN prvCN is null THEN @curRank:=@curRank " +
                                        " WHEN p.status=@prevStatus and prvCN+1 = curCN THEN @curRank:=@curRank else @curRank:=@curRank + 1" +
                            " END AS rank,  @prevStatus := p.status " +
                            " FROM (Select b.CN_NUMBER,b.book_type_code,b.book_date,b.express_id,b.express_name,b.status,b.activity, " +
                            "               @prevCN as prvCN, " +
                            "               @prevCN := substring(b.cn_number,3)-1 as curCN " +
                            "               From  lcs.booking_info b " +
                            "               INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id, " +
                            "               (Select @curRank := 1) r " +
                            "               WHERE b.is_deleted = 0 and   c.user_id=" + userid + "  and c.role_id=" + roleid + "  and  (" + srch + " = '" + searchBy + "') " +
                            "               ORDER  BY b.cn_number) p " +
                            " group by status,express_id, book_type_code, rank " +
                            " order by p.cn_number " +
                            " )b_cnt";
                        command.ExecuteScalar();


                    }
                    else
                    {
                        ////command.CommandText = " SELECT Count(*) AS Total_Rows " +
                        ////                                                    " From(  " +
                        ////                                                    "SELECT b.*, min(cn_number) as Start_CN, max(cn_number) as End_CN, Count(*) AS Count_CN, " +
                        ////                                                   " CASE " +
                        ////                                                   " WHEN status=@prevStatus THEN @curRank:=@curRank else @curRank:=@curRank + 1 " +
                        ////                                                    " END AS rank, " +
                        ////                                                    " @prevStatus := status " +
                        ////                                                    " FROM lcs.booking_info b " +
                        ////                                                   "  INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id, " +
                        ////                                                   " (Select @curRank := 1) r " +
                        ////                                                  " WHERE c.user_id=" + userid + " and c.role_id=" + roleid + "  " +
                        ////                                                  " group by status,cour_id, book_type_code, rank " +
                        ////                                                    " order by cn_number " +
                        ////                                                    " ) grp";
                        //command.CommandText = " SELECT Count(*) AS Total_Rows From ( " +
                        //                                " SELECT Count(p.cn_number) AS tt, " +
                        //                                    " CASE " +
                        //                                    " WHEN prvCN is null THEN @curRank:=@curRank " +
                        //                                    " WHEN p.status=@prevStatus and prvCN+1 = curCN THEN @curRank:=@curRank else @curRank:=@curRank + 1 " +
                        //                                    " END AS rank, " +
                        //                                    " @prevStatus := p.status " +
                        //                                   " FROM (Select b.CN_NUMBER,b.book_type_code,b.cour_id,b.status,b.activity,@prevStatus := null, " +
                        //                                "  @prevCN as prvCN, " +
                        //                                "   @prevCN := substring(b.cn_number,3)-1 as curCN " +
                        //                                "   from  lcs.booking_info b " +
                        //                                "  INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id, " +
                        //                                "   (Select @curRank := 1) r " +
                        //                                "  WHERE c.user_id=" + userid + "  and c.role_id=" + roleid + "  " +
                        //                                "  ORDER  BY b.cn_number " +
                        //                                " ) p " +
                        //                          " group by status,cour_id, book_type_code, rank " +
                        //                          " order by p.cn_number) cnt ";

                        command.CommandText = "select count(*)  AS Total_Rows  From ( " +
                            " SELECT p.CN_NUMBER,p.book_type_code,p.book_date,p.express_id,p.express_name,p.status,p.activity, " +
                            " CASE " +
                                        " WHEN prvCN is null THEN @curRank:=@curRank " +
                                        " WHEN p.status=@prevStatus and prvCN+1 = curCN THEN @curRank:=@curRank else @curRank:=@curRank + 1" +
                            " END AS rank,  @prevStatus := p.status " +
                            " FROM (Select b.CN_NUMBER,b.book_type_code,b.book_date,b.express_id,b.express_name,b.status,b.activity, " +
                            "               @prevCN as prvCN, " +
                            "               @prevCN := substring(b.cn_number,3)-1 as curCN " +
                            "               From  lcs.booking_info b " +
                            "               INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id, " +
                            "               (Select @curRank := 1) r " +
                            "               WHERE b.is_deleted = 0 and   c.user_id=" + userid + "  and c.role_id=" + roleid + "  " +
                            "               ORDER  BY b.cn_number) p " +
                            " group by status,express_id, book_type_code, rank " +
                            " order by p.cn_number " +
                            " )b_cnt";

                        command.ExecuteScalar();

                    }
                }
                else if (type == "Cancel")
                {
                    if (filter != "" && filter_by != "" && srch != "" && searchBy != "")
                    {
                        //command.CommandText = "SELECT count(*) as Total_Rows lcs.booking_info where  (status = 'RC' and station_id = '" + cityid + "' ) and (" + filter + " = '" + filter_by + "') and (" + srch + " = '" + searchBy + "')   Order by CN_NUMBER ";
                        command.CommandText = "SELECT  count(*) as Total_Rows FROM lcs.booking_info b " +
                                                                            " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
                                                                            " where  c.user_id=?userid and c.role_id=?roleid and status = 'CL' and (" + filter + " = '" + filter_by + "') and  (" + srch + " = '" + searchBy + "') " +
                                                                            " ORDER  BY cn_number;";

                        command.Parameters.AddWithValue("?userid", userid);
                        command.Parameters.AddWithValue("?roleid", roleid);

                    }
                    else if (filter != "" && filter_by != "" && srch == "" && searchBy == "")
                    {
                        //command.CommandText = "SELECT count(*) as Total_Rows lcs.booking_info where  (status = 'RC' and station_id = '" + cityid + "' ) and (" + filter + " = '" + filter_by + "')  Order by CN_NUMBER ";

                        command.CommandText = "SELECT  count(*) as Total_Rows FROM lcs.booking_info b " +
                                                                            " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
                                                                            " where  c.user_id=?userid and c.role_id=?roleid and status = 'CL' and (" + filter + " = '" + filter_by + "') " +
                                                                            " ORDER  BY cn_number;";

                        command.Parameters.AddWithValue("?userid", userid);
                        command.Parameters.AddWithValue("?roleid", roleid);

                    }
                    else if (filter == "" && filter_by == "" && srch != "" && searchBy != "")
                    {
                        //command.CommandText = "SELECT count(*) as Total_Rows lcs.booking_info where  (status = 'RC' and station_id = '" + cityid + "' ) and (" + srch + " = '" + searchBy + "')  Order by CN_NUMBER ";
                        command.CommandText = "SELECT  count(*) as Total_Rows FROM lcs.booking_info b " +
                                                                            " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
                                                                            " where  c.user_id=?userid and c.role_id=?roleid and status = 'CL' and  (" + srch + " = '" + searchBy + "') " +
                                                                            " ORDER  BY cn_number;";

                        command.Parameters.AddWithValue("?userid", userid);
                        command.Parameters.AddWithValue("?roleid", roleid);

                    }
                    else
                    {
                        //command.CommandText = "SELECT count(*) as Total_Rows lcs.booking_info where  (status = 'RC' and station_id = '" + cityid + "' ) Order by CN_NUMBER";
                        command.CommandText = "SELECT  count(*) as Total_Rows FROM lcs.booking_info b " +
                                                                            " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
                                                                            " where c.user_id=?userid and c.role_id=?roleid and status = 'CL' " +
                                                                            " ORDER  BY cn_number;";

                        command.Parameters.AddWithValue("?userid", userid);
                        command.Parameters.AddWithValue("?roleid", roleid);
                    }
                }

                //MySqlDataReader dr = command.ExecuteReader();
                //int totalrwos = 0;
                ////List<ShipmentType> lstShipmentTypes = new List<ShipmentType>();
                //while (dr.Read())
                //{
                //    totalrwos = Convert.ToInt32(dr["Total_Rows"].ToString());

                //}

                var result =  command.ExecuteScalar();
                var totalrwos = Convert.ToInt32(result);
                conn.Close();

                return totalrwos;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        /****(BookingInfo)***/
        public List<Booking> filterSearch(string filter, string filter_by, string srch, string searchBy, string userid, string roleid, int page, string type)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();
            command.CommandTimeout = 0;

            try
            {
                var offset = (50 * page) - 50;
                var limt = offset + 50;
                var pageSize = 50;
                int totalRows = 0;
                conn.Open();

                if (type == "Booking")
                {
                    if (filter != "" && filter_by != "" && srch != "" && searchBy != "")
                    {
                        //command.CommandText = "SELECT * FROM lcs.booking_info where  (status = 'RC' and station_id = '" + cityid + "' ) and (" + filter + " = '" + filter_by + "') and (" + srch + " = '" + searchBy + "') Order by CN_NUMBER LIMIT 100 OFFSET " + offset + " ";
                        command.CommandText = "SELECT  b.*,ct.city_name as DestinationCity,u.user_name,u.user_employee_no FROM lcs.booking_info b " +
                                                                        " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
                                                                        " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                                                                         " INNER JOIN leopardsadmin.users u ON b.user_id = u.user_id " +
                                                                        " where   c.user_id=?userid and c.role_id=?roleid and status = 'RC'  and (b." + filter + " = '" + filter_by + "') and  (b." + srch + " = '" + searchBy + "') " +
                                                                        " ORDER  BY cn_number LIMIT " + pageSize + " OFFSET " + offset;
                        command.Parameters.AddWithValue("?userid", userid);
                        command.Parameters.AddWithValue("?roleid", roleid);

                    }
                    else if (filter != "" && filter_by != "" && srch == "" && searchBy == "")
                    {
                        //command.CommandText = "SELECT * FROM lcs.booking_info where  (status = 'RC' and station_id = '" + cityid + "' ) and (" + filter + " = '" + filter_by + "') Order by CN_NUMBER LIMIT 100 OFFSET " + offset + " ";
                        command.CommandText = "SELECT  b.*,ct.city_name as DestinationCity,u.user_name,u.user_employee_no FROM lcs.booking_info b " +
                                                                       " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
                                                                         " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                                                                          " INNER JOIN leopardsadmin.users u ON b.user_id = u.user_id " +
                                                                       " where  c.user_id=?userid and c.role_id=?roleid and status = 'RC' and (b." + filter + " = '" + filter_by + "') " +
                                                                       " ORDER  BY cn_number LIMIT " + pageSize + " OFFSET " + offset;
                        command.Parameters.AddWithValue("?userid", userid);
                        command.Parameters.AddWithValue("?roleid", roleid);

                    }
                    else if (filter == "" && filter_by == "" && srch != "" && searchBy != "")
                    {
                        // command.CommandText = "SELECT * FROM lcs.booking_info where  (status = 'RC' and station_id = '" + cityid + "' ) and (" + srch + " = '" + searchBy + "') Order by CN_NUMBER LIMIT 100 OFFSET " + offset + " ";
                        command.CommandText = "SELECT  b.*,ct.city_name as DestinationCity,u.user_name,u.user_employee_no FROM lcs.booking_info b " +
                                                                          " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
                                                                             " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                                                                              " INNER JOIN leopardsadmin.users u ON b.user_id = u.user_id " +
                                                                          " where  c.user_id=?userid and c.role_id=?roleid and status = 'RC' and  (b." + srch + " = '" + searchBy + "') " +
                                                                          " ORDER  BY cn_number LIMIT " + pageSize + " OFFSET " + offset;
                        command.Parameters.AddWithValue("?userid", userid);
                        command.Parameters.AddWithValue("?roleid", roleid);

                    }
                    else
                    {
                        //command.CommandText = "SELECT * FROM lcs.booking_info where  (status = 'RC' and station_id = '" + cityid + "' ) Order by CN_NUMBER LIMIT 100 OFFSET " + offset + " ";                       
                        command.CommandText = "SELECT  b.*,ct.city_name as DestinationCity,u.user_name,u.user_employee_no FROM lcs.booking_info b " +
                                                                           " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
                                                                            " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                                                                             " INNER JOIN leopardsadmin.users u ON b.user_id = u.user_id " +
                                                                           " where  c.user_id=?userid and c.role_id=?roleid and status = 'RC' " +
                                                                           " ORDER  BY cn_number LIMIT " + pageSize + " OFFSET " + offset;
                        command.Parameters.AddWithValue("?userid", userid);
                        command.Parameters.AddWithValue("?roleid", roleid);
                    }
                }
                else if (type == "Blank")
                {
                    if (filter != "" && filter_by != "" && srch != "" && searchBy != "")
                    {
                        //command.CommandText = "SELECT *,min(cn_number) as Start_CN, max(cn_number) as End_CN, Count(*) AS Count_CN, " +
                        //                                                    " CASE " +
                        //                                                                " WHEN p.status=@prevStatus and prvCN+1 = curCN THEN @curRank:=@curRank else @curRank:=@curRank + 1 " +
                        //                                                    " END AS rank, " +
                        //                                                    " @prevStatus := p.status " +
                        //                                                    " FROM (Select b.*,@prevStatus := null, " +
                        //                                                    "           @prevCN as prvCN, " +
                        //                                                    "           @prevCN := substring(b.cn_number,3)-1 as curCN " +
                        //                                                    "           From  lcs.booking_info b " +
                        //                                                    "           INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id, " +
                        //                                                    "           (Select @curRank := 1) r " +
                        //                                                    "           WHERE c.user_id=" + userid + " and c.role_id=" + roleid + "  and (" + filter + " = '" + filter_by + "') and  (" + srch + " = '" + searchBy + "') " +
                        //                                                    "           ORDER  BY b.cn_number " +
                        //                                                    "           ) p " +
                        //                                                    " group by status,cour_id, book_type_code, rank " +
                        //                                                    " order by p.cn_number LIMIT " + pageSize + " OFFSET " + offset;

                        command.CommandText = "SELECT p.CN_NUMBER,p.book_type_code,p.issue_date, p.book_date,p.book_time,p.express_id,p.express_name,p.status,p.activity,p.is_deleted,min(cn_number) as Start_CN, max(cn_number) as End_CN, Count(*) AS Count_CN, " +
                                                    " CASE " +
                                                    "       WHEN prvCN is null THEN @curRank:=@curRank " +
                                                    "       WHEN p.status=@prevStatus and prvCN+1 = curCN THEN @curRank:=@curRank else @curRank:=@curRank + 1 " +
                                                    " END AS rank, " +
                                                    " @prevStatus := p.status " +
                                                    " FROM (Select b.CN_NUMBER,b.book_type_code,b.book_date,b.book_time,b.express_id,b.express_name,b.status,b.activity, b.is_deleted,b.issue_date, " +
                                                    "      @prevCN as prvCN, " +
                                                    "      @prevCN := substring(b.cn_number,3)-1 as curCN " +
                                                    "      From  lcs.booking_info b " +
                                                    "      INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id, " +
                                                    "      (Select @curRank := 1) r " +
                                                    "      WHERE b.is_deleted = 0 and  c.user_id=" + userid + " and c.role_id=" + roleid + "  and (b." + filter + " = '" + filter_by + "') and  (" + srch + " = '" + searchBy + "') " +
                                                    "      ORDER  BY b.cn_number " +
                                                    "      ) p " +
                                                    " group by status,express_id, book_type_code, rank " +
                                                    " order by p.cn_number LIMIT " + pageSize + " OFFSET " + offset;
                        command.ExecuteScalar();
                    
                    }
                    else if (filter != "" && filter_by != "" && srch == "" && searchBy == "")
                    {
                        //command.CommandText = "SELECT *,min(cn_number) as Start_CN, max(cn_number) as End_CN, Count(*) AS Count_CN, " +
                        //                                                    " CASE " +
                        //                                                                " WHEN p.status=@prevStatus and prvCN+1 = curCN THEN @curRank:=@curRank else @curRank:=@curRank + 1 " +
                        //                                                    " END AS rank, " +
                        //                                                    " @prevStatus := p.status " +
                        //                                                    " FROM (Select b.*,@prevStatus := null, " +
                        //                                                    "           @prevCN as prvCN, " +
                        //                                                    "           @prevCN := substring(b.cn_number,3)-1 as curCN " +
                        //                                                    "           From  lcs.booking_info b " +
                        //                                                    "           INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id, " +
                        //                                                    "           (Select @curRank := 1) r " +
                        //                                                    "           WHERE c.user_id=" + userid + " and c.role_id=" + roleid + "  and (" + filter + " = '" + filter_by + "') " +
                        //                                                    "           ORDER  BY b.cn_number " +
                        //                                                    "           ) p " +
                        //                                                    " group by status,cour_id, book_type_code, rank " +
                        //                                                    " order by p.cn_number LIMIT " + pageSize + " OFFSET " + offset;

                        command.CommandText = "SELECT p.CN_NUMBER,p.book_type_code,p.issue_date, p.book_date,p.book_time,p.express_id,p.express_name,p.status,p.activity,p.is_deleted,min(cn_number) as Start_CN, max(cn_number) as End_CN, Count(*) AS Count_CN, " +
                                                                            " CASE " +
                                                                            "       WHEN prvCN is null THEN @curRank:=@curRank " +
                                                                            "       WHEN p.status=@prevStatus and prvCN+1 = curCN THEN @curRank:=@curRank else @curRank:=@curRank + 1 " +
                                                                            " END AS rank, " +
                                                                            " @prevStatus := p.status " +
                                                                            " FROM (Select b.CN_NUMBER,b.book_type_code,b.book_date,b.book_time,b.express_id,b.express_name,b.status,b.activity,b.is_deleted,b.issue_date,  " +
                                                                            "      @prevCN as prvCN, " +
                                                                            "      @prevCN := substring(b.cn_number,3)-1 as curCN " +
                                                                            "      From  lcs.booking_info b " +
                                                                            "      INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id, " +
                                                                            "      (Select @curRank := 1) r " +
                                                                            "      WHERE b.is_deleted = 0 and    c.user_id=" + userid + " and c.role_id=" + roleid + "  and (b." + filter + " = '" + filter_by + "') " +
                                                                            "      ORDER  BY b.cn_number " +
                                                                            "      ) p " +
                                                                            " group by status,express_id, book_type_code, rank " +
                                                                            " order by p.cn_number LIMIT " + pageSize + " OFFSET " + offset;
                        command.ExecuteScalar();
                     
                    }
                    else if (filter == "" && filter_by == "" && srch != "" && searchBy != "")
                    {
                        //command.CommandText = "SELECT *,min(cn_number) as Start_CN, max(cn_number) as End_CN, Count(*) AS Count_CN, " +
                        //                                                    " CASE " +
                        //                                                                " WHEN p.status=@prevStatus and prvCN+1 = curCN THEN @curRank:=@curRank else @curRank:=@curRank + 1 " +
                        //                                                    " END AS rank, " +
                        //                                                    " @prevStatus := p.status " +
                        //                                                    " FROM (Select b.*,@prevStatus := null, " +
                        //                                                    "           @prevCN as prvCN, " +
                        //                                                    "           @prevCN := substring(b.cn_number,3)-1 as curCN " +
                        //                                                    "           From  lcs.booking_info b " +
                        //                                                    "           INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id, " +
                        //                                                    "           (Select @curRank := 1) r " +
                        //                                                    "           WHERE c.user_id=" + userid + " and c.role_id=" + roleid + "  and (" + srch + " = '" + searchBy + "') " +
                        //                                                    "           ORDER  BY b.cn_number " +
                        //                                                    "           ) p " +
                        //                                                    " group by status,cour_id, book_type_code, rank " +
                        //                                                    " order by p.cn_number LIMIT " + pageSize + " OFFSET " + offset;

                        command.CommandText = "SELECT p.CN_NUMBER,p.book_type_code,p.issue_date, p.book_date,p.book_time,p.express_id,p.express_name,p.status,p.activity,p.is_deleted,min(cn_number) as Start_CN, max(cn_number) as End_CN, Count(*) AS Count_CN, " +
                                                                            " CASE " +
                                                                            "       WHEN prvCN is null THEN @curRank:=@curRank " +
                                                                            "       WHEN p.status=@prevStatus and prvCN+1 = curCN THEN @curRank:=@curRank else @curRank:=@curRank + 1 " +
                                                                            " END AS rank, " +
                                                                            " @prevStatus := p.status " +
                                                                            " FROM (Select b.CN_NUMBER,b.book_type_code,b.book_date,b.book_time,b.express_id,b.express_name,b.status,b.activity,b.is_deleted,b.issue_date,  " +
                                                                            "      @prevCN as prvCN, " +
                                                                            "      @prevCN := substring(b.cn_number,3)-1 as curCN " +
                                                                            "      From  lcs.booking_info b " +
                                                                            "      INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id, " +
                                                                            "      (Select @curRank := 1) r " +
                                                                            "      WHERE b.is_deleted = 0 and   c.user_id=" + userid + " and c.role_id=" + roleid + "  and (" + srch + " = '" + searchBy + "') " +
                                                                            "      ORDER  BY b.cn_number " +
                                                                            "      ) p " +
                                                                            " group by status,express_id, book_type_code, rank " +
                                                                            " order by p.cn_number LIMIT " + pageSize + " OFFSET " + offset;
                        command.ExecuteScalar();
                    
                    }
                    else
                    {
                        //command.CommandText = "SELECT *,min(cn_number) as Start_CN, max(cn_number) as End_CN, Count(*) AS Count_CN, " +
                        //                                                    " CASE " +
                        //                                                                " WHEN p.status=@prevStatus and prvCN+1 = curCN THEN @curRank:=@curRank else @curRank:=@curRank + 1 " +
                        //                                                    " END AS rank, " +
                        //                                                    " @prevStatus := p.status " +
                        //                                                    " FROM (Select b.*,@prevStatus := null, " +
                        //                                                    "           @prevCN as prvCN, " +
                        //                                                    "           @prevCN := substring(b.cn_number,3)-1 as curCN " +
                        //                                                    "           From  lcs.booking_info b " +
                        //                                                    "           INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id, " +
                        //                                                    "           (Select @curRank := 1) r " +
                        //                                                    "           WHERE c.user_id=" + userid + " and c.role_id=" + roleid + "  " +
                        //                                                    "           ORDER  BY b.cn_number " +
                        //                                                    "           ) p " +
                        //                                                    " group by status,cour_id, book_type_code, rank " +
                        //                                                    " order by p.cn_number LIMIT " + pageSize + " OFFSET " + offset;
                        command.CommandText = @"SELECT p.CN_NUMBER,p.book_type_code,p.issue_date, p.book_date,p.book_time,p.express_id,p.express_name,p.status,p.activity,p.is_deleted,min(cn_number) as Start_CN, max(cn_number) as End_CN, Count(*) AS Count_CN, 
                                                                            CASE 
                                                                            WHEN prvCN is null THEN @curRank:=@curRank 
                                                                          WHEN p.status=@prevStatus and prvCN+1 = curCN THEN @curRank:=@curRank else @curRank:=@curRank + 1 
                                                                       END AS rank, 
                                                                          @prevStatus := p.status 
                                                                        FROM (Select b.CN_NUMBER,b.book_type_code,b.book_date,b.book_time,b.express_id,b.express_name,b.status,b.activity, b.is_deleted, b.issue_date,
                                                                             @prevCN as prvCN, 
                                                                         @prevCN := substring(b.cn_number,3)-1 as curCN 
                                                                        From  lcs.booking_info b 
                                                                       INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id, 
                                                                         (Select @curRank := 1) r WHERE  b.is_deleted = 0 and   c.user_id=" + userid + " and c.role_id=" + roleid + " ORDER  BY b.cn_number ) p group by status,express_id, book_type_code, rank  order by p.cn_number LIMIT " + pageSize + " OFFSET " + offset;

                        command.ExecuteScalar();
                    }
                }
                else if (type == "Cancel")
                {
                    if (filter != "" && filter_by != "" && srch != "" && searchBy != "")
                    {
                        //command.CommandText = "SELECT * FROM lcs.booking_info where  (status = 'RC' and station_id = '" + cityid + "' ) and (" + filter + " = '" + filter_by + "') and (" + srch + " = '" + searchBy + "') Order by CN_NUMBER LIMIT 100 OFFSET " + offset + " ";
                        command.CommandText = "SELECT  b.*,ct.city_name as DestinationCity,u.user_name,u.user_employee_no FROM lcs.booking_info b " +
                                                                           " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
                                                                             " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                                                                              " INNER JOIN leopardsadmin.users u ON b.user_id = u.user_id " +
                                                                        " where c.user_id=?userid and c.role_id=?roleid and status = 'CL'  and (b." + filter + " = '" + filter_by + "') and  (" + srch + " = '" + searchBy + "') " +
                                                                        " ORDER  BY cn_number LIMIT " + pageSize + " OFFSET " + offset;
                        command.Parameters.AddWithValue("?userid", userid);
                        command.Parameters.AddWithValue("?roleid", roleid);

                    }
                    else if (filter != "" && filter_by != "" && srch == "" && searchBy == "")
                    {
                        //command.CommandText = "SELECT * FROM lcs.booking_info where  (status = 'RC' and station_id = '" + cityid + "' ) and (" + filter + " = '" + filter_by + "') Order by CN_NUMBER LIMIT 100 OFFSET " + offset + " ";
                        command.CommandText = "SELECT  b.*,ct.city_name as DestinationCity,u.user_name,u.user_employee_no FROM lcs.booking_info b " +
                                                                           " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
                                                                             " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                                                                              " INNER JOIN leopardsadmin.users u ON b.user_id = u.user_id " +
                                                                       " where c.user_id=?userid and c.role_id=?roleid and status = 'CL'  and (b." + filter + " = '" + filter_by + "') " +
                                                                       " ORDER  BY cn_number LIMIT " + pageSize + " OFFSET " + offset;
                        command.Parameters.AddWithValue("?userid", userid);
                        command.Parameters.AddWithValue("?roleid", roleid);

                    }
                    else if (filter == "" && filter_by == "" && srch != "" && searchBy != "")
                    {
                        // command.CommandText = "SELECT * FROM lcs.booking_info where  (status = 'RC' and station_id = '" + cityid + "' ) and (" + srch + " = '" + searchBy + "') Order by CN_NUMBER LIMIT 100 OFFSET " + offset + " ";
                        command.CommandText = "SELECT  b.*,ct.city_name as DestinationCity,u.user_name,u.user_employee_no FROM lcs.booking_info b " +
                                                                           " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
                                                                             " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                                                                              " INNER JOIN leopardsadmin.users u ON b.user_id = u.user_id " +
                                                                          " where c.user_id=?userid and c.role_id=?roleid and status = 'CL' and (b." + srch + " = '" + searchBy + "') " +
                                                                          " ORDER  BY cn_number LIMIT " + pageSize + " OFFSET " + offset;
                        command.Parameters.AddWithValue("?userid", userid);
                        command.Parameters.AddWithValue("?roleid", roleid);

                    }
                    else
                    {
                        //command.CommandText = "SELECT * FROM lcs.booking_info where  (status = 'RC' and station_id = '" + cityid + "' ) Order by CN_NUMBER LIMIT 100 OFFSET " + offset + " ";                       
                        command.CommandText = "SELECT  b.*,ct.city_name as DestinationCity,u.user_name,u.user_employee_no FROM lcs.booking_info b " +
                                                                           " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
                                                                             " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                                                                              " INNER JOIN leopardsadmin.users u ON b.user_id = u.user_id " +
                                                                           " where c.user_id=?userid and c.role_id=?roleid and status = 'CL' " +
                                                                           " ORDER  BY cn_number LIMIT " + pageSize + " OFFSET " + offset;
                        command.Parameters.AddWithValue("?userid", userid);
                        command.Parameters.AddWithValue("?roleid", roleid);
                    }

                }
 
                MySqlDataReader dr = command.ExecuteReader();
              
                var count = 1;
                int totalrwos = 0;

                List<Booking> lstBooking = new List<Booking>();
                while (dr.Read())
                {
                    Booking bk = new Booking();

                    if (type=="Blank")
                    {
                        bk.Ser = (count++).ToString();
                    }

                    //if (type == "Booking")
                    //{
                    //    bk.DestinationCity = dr["DestinationCity"].ToString();
                    //    bk.User_Name = dr["user_name"].ToString();
                    //    bk.User_Employee_No = dr["user_employee_no"].ToString();
                    //}
                    if (type == "Blank")
                    {
                        bk.Start_CN = dr["Start_CN"].ToString();
                        bk.End_CN = dr["End_CN"].ToString();
                        bk.Count_CN = dr["Count_CN"].ToString();
                    }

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
                       
                        //bk.Books_DateTime = dr.GetDateTime("activity"); // date                         
                        //bk.Book_Date = bk.Books_DateTime != null ? bk.Books_DateTime.Value.ToString("yyyy-MM-dd") : ""; //date only
                        //bk.Book_Time = bk.Books_DateTime != null ? bk.Books_DateTime.Value.ToString("hh:mm:ss") : ""; //Time only
                        if (!string.IsNullOrEmpty(dr["Issue_Date"].ToString()))
                        {
                            DateTime isue_dt = Convert.ToDateTime(dr["Issue_Date"].ToString());
                            bk.Book_Date = isue_dt.ToString("yyyy-MM-dd");
                        }
                        else
                        {
                            bk.Book_Date = "";
                        }
                    }

                    if (!string.IsNullOrEmpty(dr["Issue_Date"].ToString()))
                    {
                        DateTime isue_dt = Convert.ToDateTime(dr["Issue_Date"].ToString());
                        bk.Issue_Date = isue_dt.ToString("yyyy-MM-dd");
                    }
                    else
                    {
                        bk.Issue_Date = "";
                    }

                    bk.Cour_Id = dr["express_id"].ToString();
                    bk.Cour_Name = dr["express_Name"].ToString();                 //express_name
                    bk.Express_Name = dr["express_Name"].ToString();              //express_name
                    if (type != "Blank")
                    {
                        bk.DestinationCity = dr["DestinationCity"].ToString();
                        bk.User_Name = dr["user_name"].ToString();
                        bk.User_Employee_No = dr["cour_id"].ToString();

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
                        bk.Station_Id = dr["station_id"].ToString();
                        bk.expressId = dr["express_id"].ToString();
                        bk.User_Id = dr["User_Id"].ToString();
                        bk.Rate = dr["Rate"].ToString();
                        bk.Extras = dr["extras"].ToString();
                        bk.Amount = dr["amount"].ToString();
                        bk.Shipment_Type_Id = dr["shipment_type_id"].ToString();
                        bk.Area_Id = dr["area_id"].ToString();
                        bk.User_Employee_No = dr["cour_id"].ToString();
                    }
                    bk.Is_Deleted = Convert.ToBoolean(dr["is_deleted"].ToString());
                    bk.Status = dr["Status"].ToString();
                    bk.Activity = dr["Activity"].ToString();

                    if (bk.Is_Deleted == true)
                    {
                        bk.Status = "Deleted";
                    }
                    else if (bk.Is_Deleted == false && dr["status"].ToString() == "RC")
                    {
                        bk.Status = "Used";
                    }
                    else if (bk.Is_Deleted == false && dr["status"].ToString() == "CB")
                    {
                        bk.Status = "Pending";
                    }
                    else if (bk.Is_Deleted == false && dr["status"].ToString() == "CL")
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


        /****(BookingInfo)***/
        public List<Booking> SortFifteen(string filter, string filter_by, string srch, string searchBy, string sortby, string sortorder, string userid, string roleid, int page, string type, string sch)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();
            command.CommandTimeout = 0;

            try
            {
                var offset = (50 * page) - 50;
                var limt = offset + 50;
                var pageSize = 50;
                int totalRows = 0;
                conn.Open();

                if (type == "Booking" && sortby != "" && sortorder != "")
                {
                    if (filter != "" && filter_by != "" && srch != "" && searchBy != "")
                    {
                        command.CommandText = "SELECT  b.*,ct.city_name as DestinationCity,u.user_name,u.user_employee_no FROM  lcs.booking_info b " +
                                                                          " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
                                                                         " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                                                                         " INNER JOIN leopardsadmin.users u ON b.user_id = u.user_id " +
                                                                         " where  c.user_id=?userid and c.role_id=?roleid and status = 'RC'  and (b." + filter + " = '" + filter_by + "') and  (b." + srch + " = '" + searchBy + "') " +
                                                                         " and (name_to like '%" + sch + "%' or  name_from like '%" + sch + "%' or mobile_from like '%" + sch + "%' or mobile_to like '%" + sch + "%'  or ct.city_name like '%" + sch + "%')  " +
                                                                         " ORDER  BY " + sortby + "  " + sortorder + " LIMIT " + pageSize + " OFFSET " + offset;
                        command.Parameters.AddWithValue("?userid", userid);
                        command.Parameters.AddWithValue("?roleid", roleid);
                    }
                    else if (filter != "" && filter_by != "" && srch == "" && searchBy == "")
                    {
                        //command.CommandText = "SELECT * FROM lcs.booking_info where  (status = 'RC' and station_id = " + cityid + ") and (" + filter + " = '" + filter + "')  Order by  " + sortby + "  " + sortorder + " LIMIT 100 OFFSET " + offset + " ";
                        command.CommandText = "SELECT  b.*,ct.city_name as DestinationCity,u.user_name,u.user_employee_no FROM  lcs.booking_info b " +
                                                                             " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
                                                                              " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                                                                              " INNER JOIN leopardsadmin.users u ON b.user_id = u.user_id " +
                                                                             " where  c.user_id=?userid and c.role_id=?roleid and status = 'RC'  and (b." + filter + " = '" + filter_by + "') " +
                                                                         " and (name_to like '%" + sch + "%' or  name_from like '%" + sch + "%' or mobile_from like '%" + sch + "%' or mobile_to like '%" + sch + "%'  or ct.city_name like '%" + sch + "%')  " +
                                                                             " ORDER  BY " + sortby + "  " + sortorder + " LIMIT " + pageSize + " OFFSET " + offset;
                        command.Parameters.AddWithValue("?userid", userid);
                        command.Parameters.AddWithValue("?roleid", roleid);
                    }
                    else if (filter == "" && filter_by == "" && srch != "" && searchBy != "")
                    {
                        //command.CommandText = "SELECT * FROM lcs.booking_info where (status = 'RC'  and station_id = " + cityid + ") and (" + srch + " = '" + srchBy + "')  Order by  " + sortby + "  " + sortorder + " LIMIT 100 OFFSET " + offset + " ";
                        command.CommandText = "SELECT  b.*,ct.city_name as DestinationCity,u.user_name,u.user_employee_no FROM  lcs.booking_info b " +
                                                                             " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
                                                                              " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                                                                              " INNER JOIN leopardsadmin.users u ON b.user_id = u.user_id " +
                                                                             " where  c.user_id=?userid and c.role_id=?roleid and status = 'RC'  and (b." + srch + " = '" + searchBy + "') " +
                                                                         " and (name_to like '%" + sch + "%' or  name_from like '%" + sch + "%' or mobile_from like '%" + sch + "%' or mobile_to like '%" + sch + "%'  or ct.city_name like '%" + sch + "%')  " +
                                                                             " ORDER  BY " + sortby + "  " + sortorder + " LIMIT " + pageSize + " OFFSET " + offset;
                        command.Parameters.AddWithValue("?userid", userid);
                        command.Parameters.AddWithValue("?roleid", roleid);

                    }
                    else
                    {
                        //command.CommandText = "SELECT * FROM lcs.booking_info where  status = 'CL'  and station_id = " + cityid + "  Order by  " + sortby + "  " + sortorder + " LIMIT 100 OFFSET " + offset + " ";
                        command.CommandText = "SELECT  b.*,ct.city_name as DestinationCity,u.user_name,u.user_employee_no FROM  lcs.booking_info b " +
                                                                             " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
                                                                              " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                                                                              " INNER JOIN leopardsadmin.users u ON b.user_id = u.user_id " +
                                                                             " where  c.user_id=?userid and c.role_id=?roleid and status = 'RC'  " +
                                                                         " and (name_to like '%" + sch + "%' or  name_from like '%" + sch + "%' or mobile_from like '%" + sch + "%' or mobile_to like '%" + sch + "%'  or ct.city_name like '%" + sch + "%')  " +
                                                                             " ORDER  BY " + sortby + "  " + sortorder + " LIMIT " + pageSize + " OFFSET " + offset;
                        command.Parameters.AddWithValue("?userid", userid);
                        command.Parameters.AddWithValue("?roleid", roleid);

                    }
                }
                else if (type == "Blank" && sortby != "" && sortorder != "")
                {
                    if (filter != "" && filter_by != "" && srch != "" && searchBy != "")
                    {
                        //command.CommandText = "SELECT b.*, min(cn_number) as Start_CN, max(cn_number) as End_CN, Count(*) AS Count_CN, " +
                        //                                            " CASE " +
                        //                                            " WHEN status=@prevStatus THEN @curRank:=@curRank else @curRank:=@curRank + 1 " +
                        //                                             " END AS rank, " +
                        //                                             " @prevStatus := status " +
                        //                                             " FROM lcs.booking_info b " +
                        //                                            "  INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id, " +
                        //                                            " (Select @curRank := 1) r " +
                        //                                           " WHERE c.user_id=" + userid + " and c.role_id=" + roleid + "  and (" + filter + " = '" + filter_by + "') and  (" + srch + " = '" + searchBy + "') " +
                        //                                           " group by status,cour_id, book_type_code, rank " +
                        //                                           " ORDER  BY cn_number LIMIT " + pageSize + " OFFSET " + offset;

                        command.CommandText = "SELECT p.CN_NUMBER,p.book_type_code,p.book_date,p.book_time,p.express_id,p.express_name,p.status,p.activity,p.is_deleted,min(cn_number) as Start_CN, max(cn_number) as End_CN, Count(*) AS Count_CN, " +
                                                    " CASE " +
                                                    "       WHEN prvCN is null THEN @curRank:=@curRank " +
                                                    "       WHEN p.status=@prevStatus and prvCN+1 = curCN THEN @curRank:=@curRank else @curRank:=@curRank + 1 " +
                                                    " END AS rank, " +
                                                    " @prevStatus := p.status " +
                                                    " FROM (Select b.CN_NUMBER,b.book_type_code,b.book_date,b.book_time,b.express_id,b.express_name,b.status,b.activity,b.is_deleted, " +
                                                    "      @prevCN as prvCN, " +
                                                    "      @prevCN := substring(b.cn_number,3)-1 as curCN " +
                                                    "      From  lcs.booking_info b " +
                                                    "      INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id, " +
                                                    "      (Select @curRank := 1) r " +
                                                    "      WHERE c.user_id=" + userid + " and c.role_id=" + roleid + "  and (b." + filter + " = '" + filter_by + "') and  (" + srch + " = '" + searchBy + "') " +
                                                    "      ORDER  BY b.cn_number " +
                                                    "      ) p " +
                                                    " group by status,express_id, book_type_code, rank " +
                                                    " order by p." + sortby + "  " + sortorder + "  LIMIT " + pageSize + " OFFSET " + offset;

                        command.ExecuteNonQuery();

                    }
                    else if (filter != "" && filter_by != "" && srch == "" && searchBy == "")
                    {
                        //command.CommandText = "SELECT b.*, min(cn_number) as Start_CN, max(cn_number) as End_CN, Count(*) AS Count_CN, " +
                        //                                            " CASE " +
                        //                                            " WHEN status=@prevStatus THEN @curRank:=@curRank else @curRank:=@curRank + 1 " +
                        //                                             " END AS rank, " +
                        //                                             " @prevStatus := status " +
                        //                                             " FROM lcs.booking_info b " +
                        //                                            "  INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id, " +
                        //                                            " (Select @curRank := 1) r " +
                        //                                           " WHERE c.user_id=" + userid + " and c.role_id=" + roleid + "  and (" + filter + " = '" + filter_by + "') " +
                        //                                           " group by status,cour_id, book_type_code, rank " +
                        //                                           " ORDER  BY cn_number LIMIT " + pageSize + " OFFSET " + offset;

                        command.CommandText = "SELECT p.CN_NUMBER,p.book_type_code,p.book_date,p.book_time,p.express_id,p.express_name,p.status,p.activity,p.is_deleted,min(cn_number) as Start_CN, max(cn_number) as End_CN, Count(*) AS Count_CN, " +
                                                    " CASE " +
                                                    "       WHEN prvCN is null THEN @curRank:=@curRank " +
                                                    "       WHEN p.status=@prevStatus and prvCN+1 = curCN THEN @curRank:=@curRank else @curRank:=@curRank + 1 " +
                                                    " END AS rank, " +
                                                    " @prevStatus := p.status " +
                                                    " FROM (Select b.CN_NUMBER,b.book_type_code,b.book_date,b.book_time,b.express_id,b.express_name,b.status,b.activity,b.is_deleted, " +
                                                    "      @prevCN as prvCN, " +
                                                    "      @prevCN := substring(b.cn_number,3)-1 as curCN " +
                                                    "      From  lcs.booking_info b " +
                                                    "      INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id, " +
                                                    "      (Select @curRank := 1) r " +
                                                    "      WHERE c.user_id=" + userid + " and c.role_id=" + roleid + "  and (b." + filter + " = '" + filter_by + "') " +
                                                    "      ORDER  BY b.cn_number " +
                                                    "      ) p " +
                                                    " group by status,express_id, book_type_code, rank " +
                                                    " order by p." + sortby + "  " + sortorder + "  LIMIT " + pageSize + " OFFSET " + offset;

                        command.ExecuteNonQuery();

                    }
                    else if (filter == "" && filter_by == "" && srch != "" && searchBy != "")
                    {
                        //command.CommandText = "SELECT b.*, min(cn_number) as Start_CN, max(cn_number) as End_CN, Count(*) AS Count_CN, " +
                        //                                            " CASE " +
                        //                                            " WHEN status=@prevStatus THEN @curRank:=@curRank else @curRank:=@curRank + 1 " +
                        //                                             " END AS rank, " +
                        //                                             " @prevStatus := status " +
                        //                                             " FROM lcs.booking_info b " +
                        //                                            "  INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id, " +
                        //                                            " (Select @curRank := 1) r " +
                        //                                           " WHERE c.user_id=" + userid + " and c.role_id=" + roleid + "  and  (" + srch + " = '" + searchBy + "') " +
                        //                                           " group by status,cour_id, book_type_code, rank " +
                        //                                           " ORDER  BY cn_number LIMIT " + pageSize + " OFFSET " + offset;

                        command.CommandText = "SELECT p.CN_NUMBER,p.book_type_code,p.book_date,p.book_time,p.express_id,p.express_name,p.status,p.activity,p.is_deleted,min(cn_number) as Start_CN, max(cn_number) as End_CN, Count(*) AS Count_CN, " +
                                                                        " CASE " +
                                                                        "       WHEN prvCN is null THEN @curRank:=@curRank " +
                                                                        "       WHEN p.status=@prevStatus and prvCN+1 = curCN THEN @curRank:=@curRank else @curRank:=@curRank + 1 " +
                                                                        " END AS rank, " +
                                                                        " @prevStatus := p.status " +
                                                                        " FROM (Select b.CN_NUMBER,b.book_type_code,b.book_date,b.book_time,b.express_id,b.express_name,b.status,b.activity,b.is_deleted, " +
                                                                        "      @prevCN as prvCN, " +
                                                                        "      @prevCN := substring(b.cn_number,3)-1 as curCN " +
                                                                        "      From  lcs.booking_info b " +
                                                                        "      INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id, " +
                                                                        "      (Select @curRank := 1) r " +
                                                                        "      WHERE c.user_id=" + userid + " and c.role_id=" + roleid + "  and (b." + srch + " = '" + searchBy + "') " +
                                                                        "      ORDER  BY b.cn_number " +
                                                                        "      ) p " +
                                                                        " group by status,express_id, book_type_code, rank " +
                                                                        " order by p." + sortby + "  " + sortorder + "  LIMIT " + pageSize + " OFFSET " + offset;

                        command.ExecuteNonQuery();
                    }
                    else
                    {
                        //command.CommandText = "SELECT b.*, min(cn_number) as Start_CN, max(cn_number) as End_CN, Count(*) AS Count_CN, " +
                        //                                            " CASE " +
                        //                                            " WHEN status=@prevStatus THEN @curRank:=@curRank else @curRank:=@curRank + 1 " +
                        //                                             " END AS rank, " +
                        //                                             " @prevStatus := status " +
                        //                                             " FROM lcs.booking_info b " +
                        //                                            "  INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id, " +
                        //                                            " (Select @curRank := 1) r " +
                        //                                           " WHERE c.user_id=" + userid + " and c.role_id=" + roleid + "  " +
                        //                                           " group by status,cour_id, book_type_code, rank " +
                        //                                           " ORDER  BY cn_number LIMIT " + pageSize + " OFFSET " + offset;
                        command.CommandText = "SELECT p.CN_NUMBER,p.book_type_code,p.book_date,p.book_time,p.express_id,p.express_name,p.status,p.activity,p.is_deleted,min(cn_number) as Start_CN, max(cn_number) as End_CN, Count(*) AS Count_CN, " +
                                                                      " CASE " +
                                                                      "       WHEN prvCN is null THEN @curRank:=@curRank " +
                                                                      "       WHEN p.status=@prevStatus and prvCN+1 = curCN THEN @curRank:=@curRank else @curRank:=@curRank + 1 " +
                                                                      " END AS rank, " +
                                                                      " @prevStatus := p.status " +
                                                                      " FROM (Select b.CN_NUMBER,b.book_type_code,b.book_date,b.book_time,b.express_id,b.express_name,b.status,b.activity,b.is_deleted, " +
                                                                      "      @prevCN as prvCN, " +
                                                                      "      @prevCN := substring(b.cn_number,3)-1 as curCN " +
                                                                      "      From  lcs.booking_info b " +
                                                                      "      INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id, " +
                                                                      "      (Select @curRank := 1) r " +
                                                                      "      WHERE c.user_id=" + userid + " and c.role_id=" + roleid + " " +
                                                                      "      ORDER  BY b.cn_number " +
                                                                      "      ) p " +
                                                                      " group by status,express_id, book_type_code, rank " +
                                                                      " order by p." + sortby + "  " + sortorder + "  LIMIT " + pageSize + " OFFSET " + offset;
                        command.ExecuteNonQuery();
                    }
                }
                else if (type == "Cancel" && sortby != "" && sortorder != "")
                {
                    if (filter != "" && filter_by != "" && srch != "" && searchBy != "")
                    {
                        command.CommandText = "SELECT  b.* FROM lcs.booking_info b " +
                                                                         " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
                                                                         " where c.user_id=?userid and c.role_id=?roleid and status = 'CL'  and (b." + filter + " = '" + filter_by + "') and  (b." + srch + " = '" + searchBy + "') " +
                                                                         " ORDER  BY " + sortby + "  " + sortorder + " LIMIT " + pageSize + " OFFSET " + offset;
                        command.Parameters.AddWithValue("?userid", userid);
                        command.Parameters.AddWithValue("?roleid", roleid);
                    }
                    else if (filter != "" && filter_by != "" && srch == "" && searchBy == "")
                    {
                        //command.CommandText = "SELECT * FROM lcs.booking_info where  (status = 'RC' and station_id = " + cityid + ") and (" + filter + " = '" + filter + "')  Order by  " + sortby + "  " + sortorder + " LIMIT 100 OFFSET " + offset + " ";
                        command.CommandText = "SELECT  b.* FROM lcs.booking_info b " +
                                                                             " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
                                                                             " where c.user_id=?userid and c.role_id=?roleid and status = 'CL'  and (b." + filter + " = '" + filter_by + "') " +
                                                                             " ORDER  BY " + sortby + "  " + sortorder + " LIMIT " + pageSize + " OFFSET " + offset;
                        command.Parameters.AddWithValue("?userid", userid);
                        command.Parameters.AddWithValue("?roleid", roleid);
                    }
                    else if (filter == "" && filter_by == "" && srch != "" && searchBy != "")
                    {
                        //command.CommandText = "SELECT * FROM lcs.booking_info where (status = 'RC'  and station_id = " + cityid + ") and (" + srch + " = '" + srchBy + "')  Order by  " + sortby + "  " + sortorder + " LIMIT 100 OFFSET " + offset + " ";
                        command.CommandText = "SELECT  b.* FROM lcs.booking_info b " +
                                                                             " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
                                                                             " where c.user_id=?userid and c.role_id=?roleid and status = 'CL'  and (b." + srch + " = '" + searchBy + "') " +
                                                                             " ORDER  BY " + sortby + "  " + sortorder + " LIMIT " + pageSize + " OFFSET " + offset;
                        command.Parameters.AddWithValue("?userid", userid);
                        command.Parameters.AddWithValue("?roleid", roleid);
                    }
                    else
                    {
                        //command.CommandText = "SELECT * FROM lcs.booking_info where  status = 'CL'  and station_id = " + cityid + "  Order by  " + sortby + "  " + sortorder + " LIMIT 100 OFFSET " + offset + " ";
                        command.CommandText = "SELECT  b.* FROM lcs.booking_info b " +
                                                                             " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
                                                                             " where c.user_id=?userid and c.role_id=?roleid and status = 'CL'  " +
                                                                             " ORDER  BY " + sortby + "  " + sortorder + " LIMIT " + pageSize + " OFFSET " + offset;
                        command.Parameters.AddWithValue("?userid", userid);
                        command.Parameters.AddWithValue("?roleid", roleid);
                    }

                }
                MySqlDataReader dr = command.ExecuteReader();

                var count = 1;

                List<Booking> lstBooking = new List<Booking>();
                while (dr.Read())
                {
                    Booking bk = new Booking();

                    bk.Ser = (count++).ToString();

                    if (type == "Blank")
                    {
                        bk.Start_CN = dr["Start_CN"].ToString();
                        bk.End_CN = dr["End_CN"].ToString();
                        bk.Count_CN = dr["Count_CN"].ToString();
                    }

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
                        //bk.Books_DateTime = null;
                        //bk.Book_Time = dr["Book_Date"].ToString();
                        //bk.Book_Time = dr["Book_Time"].ToString();
                        bk.Books_DateTime = dr.GetDateTime("activity"); // date                         
                        bk.Book_Date = bk.Books_DateTime != null ? bk.Books_DateTime.Value.ToString("yyyy-MM-dd") : ""; //date only
                        bk.Book_Time = bk.Books_DateTime != null ? bk.Books_DateTime.Value.ToString("hh:mm:ss") : ""; //Time only
                    }
                    bk.Cour_Id = dr["express_id"].ToString();
                    bk.Cour_Name = dr["express_name"].ToString();                 //express_name
                    bk.Express_Name = dr["express_name"].ToString();              //express_name
                    if (type != "Blank")
                    {
                        bk.DestinationCity = dr["DestinationCity"].ToString();
                        bk.User_Name = dr["user_name"].ToString();
                        bk.User_Employee_No = dr["cour_id"].ToString();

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
                        bk.Station_Id = dr["station_id"].ToString();
                        bk.expressId = dr["express_id"].ToString();
                        bk.User_Id = dr["User_Id"].ToString();
                        bk.Rate = dr["Rate"].ToString();
                        bk.Extras = dr["extras"].ToString();
                        bk.Amount = dr["amount"].ToString();
                        bk.Shipment_Type_Id = dr["shipment_type_id"].ToString();
                        bk.Area_Id = dr["area_id"].ToString();                       
                    }
                    bk.Is_Deleted = Convert.ToBoolean(dr["is_deleted"].ToString());
                    bk.Status = dr["Status"].ToString();
                    bk.Activity = dr["Activity"].ToString();


                    if (bk.Is_Deleted == true)
                    {
                        bk.Status = "Deleted";
                    }
                    else if (bk.Is_Deleted == false && dr["status"].ToString() == "RC")
                    {
                        bk.Status = "Used";
                    }
                    else if (bk.Is_Deleted == false && dr["status"].ToString() == "CB")
                    {
                        bk.Status = "Pending";
                    }
                    else if (bk.Is_Deleted == false && dr["status"].ToString() == "CL")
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


        //public List<Booking> FilterFifteen(string filter, string filter_by, string userid, string roleid, int page, string type)
        //{
        //    MySqlConnection conn = new MySqlConnection(globalVariables.connString);
        //    MySqlCommand command = conn.CreateCommand();

        //    try
        //    {
        //        var offset = (100 * page) - 100;
        //        var limt = offset + 100;
        //        var pageSize = 100;
        //        int totalRows = 0;
        //        conn.Open();

        //        if (type == "Booking")
        //        {
        //                command.CommandText = "SELECT * FROM lcs.booking_info where  (status = 'RC' ) and (" + filter + " = '" + filter_by + "') Order by CN_NUMBER LIMIT 100 OFFSET " + offset + " ";                    
        //        }
        //        else if (type == "Blank")
        //        {
        //                command.CommandText = "select *, min(cn_number) as Start_CN, max(cn_number) as End_CN  from lcs.booking_info where (station_id = '" + cityid + "') and (" + filter + " = '" + filter_by + "') group by status,cour_id, book_type_code ORDER BY CN_NUMBER LIMIT 100 OFFSET " + offset;

        //        }
        //        else if (type == "Cancel")
        //        {

        //                command.CommandText = "SELECT * FROM lcs.booking_info where  (status = 'CL' and station_id = '" + cityid + "' ) and (" + filter + " = '" + filter_by + "') Order by CN_NUMBER LIMIT 100 OFFSET " + offset + " ";

        //        }

        //        MySqlDataReader dr = command.ExecuteReader();

        //        var count = 1;

        //        List<Booking> lstBooking = new List<Booking>();
        //        while (dr.Read())
        //        {
        //            Booking bk = new Booking();

        //            bk.Ser = (count++).ToString();

        //            if (type == "Blank")
        //            {
        //                bk.Start_CN = dr["Start_CN"].ToString();
        //                bk.End_CN = dr["End_CN"].ToString();
        //            }

        //            bk.CN_NUMBER = dr["CN_NUMBER"].ToString();
        //            bk.Book_Type_Code = dr["Book_Type_Code"].ToString();
        //            if (dr["Book_Date"].ToString() != "")
        //            {
        //                bk.Books_DateTime = dr.GetDateTime("Book_Date"); // date time
        //                bk.Book_Date = bk.Books_DateTime != null ? bk.Books_DateTime.Value.ToString("yyyy-MM-dd") : ""; //date only
        //                bk.Book_Time = bk.Books_DateTime != null ? bk.Books_DateTime.Value.ToString("hh:mm tt") : ""; //Time only
        //            }
        //            else
        //            {
        //                //bk.Books_DateTime = null;
        //                //bk.Book_Time = dr["Book_Date"].ToString();
        //                //bk.Book_Time = dr["Book_Time"].ToString();
        //                bk.Books_DateTime = dr.GetDateTime("activity"); // date                         
        //                bk.Book_Date = bk.Books_DateTime != null ? bk.Books_DateTime.Value.ToString("yyyy-MM-dd") : ""; //date only
        //                bk.Book_Time = bk.Books_DateTime != null ? bk.Books_DateTime.Value.ToString("hh:mm:ss") : ""; //Time only
        //            }
        //            bk.Cour_Id = dr["cour_id"].ToString();
        //            bk.Cour_Name = dr["Cour_Name"].ToString();                 //express_name
        //            bk.Express_Name = dr["Cour_Name"].ToString();              //express_name
        //            bk.Name_To = dr["name_to"].ToString();
        //            bk.Add_To = dr["add_To"].ToString();
        //            bk.Ph_To = dr["ph_To"].ToString();
        //            bk.Mobile_To = dr["mobile_To"].ToString();
        //            bk.Name_from = dr["name_from"].ToString();
        //            bk.Add_From = dr["add_From"].ToString();
        //            bk.Ph_From = dr["ph_From"].ToString();
        //            bk.Mobile_From = dr["mobile_From"].ToString();
        //            bk.Item = dr["Item"].ToString();
        //            bk.Dec_Value = Convert.ToDouble(dr["dec_value"].ToString());
        //            bk.Insurance_Value = Convert.ToDouble(dr["insurance_value"].ToString());
        //            bk.Hight = Convert.ToDouble(dr["Hight"].ToString());
        //            bk.Width = Convert.ToDouble(dr["width"].ToString());
        //            bk.Length = Convert.ToDouble(dr["length"].ToString());
        //            bk.Dim_Weight = Convert.ToDouble(dr["dim_Weight"].ToString());
        //            bk.Weight = Convert.ToDouble(dr["weight"].ToString());
        //            bk.Pcs = dr["pcs"].ToString();
        //            bk.Client_Id = dr["client_id"].ToString();
        //            bk.Dest_City_Id = dr["dest_city_id"].ToString();
        //            bk.Station_Id = dr["station_id"].ToString();
        //            bk.expressId = dr["cour_id"].ToString();
        //            bk.Status = dr["Status"].ToString();
        //            bk.Activity = dr["activity"].ToString();
        //            bk.User_Id = dr["User_Id"].ToString();
        //            bk.Rate = dr["Rate"].ToString();
        //            bk.Extras = dr["extras"].ToString();
        //            bk.Amount = dr["amount"].ToString();
        //            bk.Shipment_Type_Id = dr["shipment_type_id"].ToString();
        //            bk.Area_Id = dr["area_id"].ToString();
        //            bk.Activity = dr["Activity"].ToString();

        //            if (dr["status"].ToString() == "RC")
        //            {
        //                bk.Status = "Used";
        //            }
        //            else if (dr["status"].ToString() == "CB")
        //            {
        //                bk.Status = "Pending";
        //            }
        //            else if (dr["status"].ToString() == "CL")
        //            {
        //                bk.Status = "Used";
        //            }

        //            lstBooking.Add(bk);

        //            totalRows++;
        //        }


        //        conn.Close();

        //        return lstBooking;

        //    }
        //    catch (Exception ex)
        //    {

        //        throw ex;
        //    }

        //}

        //public int totalSearchRows(string srch, string searchBy, string userid, string roleid, string type)
        //{
        //    MySqlConnection conn = new MySqlConnection(globalVariables.connString);
        //    MySqlCommand command = conn.CreateCommand();

        //    try
        //    {
        //        conn.Open();

        //        if (type == "Booking")
        //        {
        //                command.CommandText = "SELECT count(*) as Total_Rows FROM lcs.booking_info where  (status = 'RC' and station_id = '" + cityid + "' ) and (" + srch + " = '" + searchBy + "') Order by CN_NUMBER";
        //        }
        //        else if (type == "Blank")
        //        {

        //                command.CommandText = "SELECT COUNT(*) as Total_Rows FROM (select * from lcs.booking_info  where (station_id = '" + cityid + "') and  (" + srch + " = '" + searchBy + "')  group by status,cour_id, book_type_code ORDER BY CN_NUMBER) sub ";
        //        }
        //        else if (type == "Cancel")
        //        {
        //                command.CommandText = "SELECT count(*) as Total_Rows FROM lcs.booking_info where  (status = 'CL' and station_id = '" + cityid + "' ) and (" + srch + " = '" + searchBy + "') Order by CN_NUMBER";
        //        }

        //        MySqlDataReader dr = command.ExecuteReader();
        //        int totalrwos = 0;
        //        //List<ShipmentType> lstShipmentTypes = new List<ShipmentType>();
        //        while (dr.Read())
        //        {
        //            totalrwos = Convert.ToInt32(dr["Total_Rows"].ToString());

        //        }

        //        conn.Close();

        //        return totalrwos;

        //    }
        //    catch (Exception ex)
        //    {

        //        throw ex;
        //    }

        //}


        /// <summary>
        /// for user type 2
        /// </summary>

        //public int totalExpressRows(string userid, string usertype, string expid, string roleid, string type)
        //{
        //    MySqlConnection conn = new MySqlConnection(globalVariables.connString);
        //    MySqlCommand command = conn.CreateCommand();

        //    try
        //    {
        //        conn.Open();

        //            if (type == "Booking")
        //            {
        //                command.CommandText = "SELECT count(*) as Total_Rows FROM lcs.booking_info where status = 'RC' and cour_id =" + expid + " ORDER  BY cn_number";
        //            }
        //            else if (type == "Blank")
        //            {
        //                command.CommandText = "SELECT COUNT(*) as Total_Rows FROM (select * from lcs.booking_info where cour_id = " + expid + " group by status,cour_id, book_type_code ORDER BY CN_NUMBER) sub";
        //            }
        //            else if (type == "Cancel")
        //            {
        //                command.CommandText = "SELECT count(*) as Total_Rows FROM lcs.booking_info where status = 'CL' and cour_id = " + expid + " ORDER  BY cn_number";
        //            }
        //        MySqlDataReader dr = command.ExecuteReader();
        //        int totalrwos = 0;
        //        //List<ShipmentType> lstShipmentTypes = new List<ShipmentType>();
        //        while (dr.Read())
        //        {
        //            totalrwos = Convert.ToInt32(dr["Total_Rows"].ToString());

        //        }

        //        conn.Close();

        //        return totalrwos;

        //    }
        //    catch (Exception ex)
        //    {

        //        throw ex;
        //    }

        //}

        //public List<Booking> getExpressFifteen(int page, string expid, string type)
        //{
        //    MySqlConnection conn = new MySqlConnection(globalVariables.connString);
        //    MySqlCommand command = conn.CreateCommand();

        //    try
        //    {
        //        var offset = (100 * page) - 100;
        //        var limt = offset + 100;
        //        var pageSize = 100;
        //        conn.Open();

        //            if (type == "Booked")
        //            {
        //                command.CommandText = "SELECT * FROM lcs.booking_info where status = 'RC' and cour_id = " + expid + " ORDER  BY cn_number LIMIT 100 OFFSET " + offset;
        //            }
        //            else if (type == "Blank")
        //            {
        //                command.CommandText = "select *, min(cn_number) as Start_CN, max(cn_number) as End_CN from lcs.booking_info where cour_id = " + expid + " group by status,cour_id, book_type_code ORDER BY CN_NUMBER LIMIT 100 OFFSET " + offset;
        //            }
        //            else if (type == "Cancel")
        //            {
        //                command.CommandText = "SELECT * FROM lcs.booking_info where status = 'CL' and cour_id = " + expid + " ORDER  BY cn_number LIMIT 100 OFFSET " + offset;
        //            }              

        //        MySqlDataReader dr = command.ExecuteReader();
        //        var count = 1;
        //        List<Booking> lstBooking = new List<Booking>();
        //        while (dr.Read())
        //        {
        //            Booking bk = new Booking();

        //            bk.Ser = (count++).ToString();

        //            if (type == "Blank")
        //            {
        //                bk.Start_CN = dr["Start_CN"].ToString();
        //                bk.End_CN = dr["End_CN"].ToString();
        //            }

        //            bk.CN_NUMBER = dr["CN_NUMBER"].ToString();
        //            bk.Book_Type_Code = dr["Book_Type_Code"].ToString();
        //            if (dr["Book_Date"].ToString() != "")
        //            {
        //                bk.Books_DateTime = dr.GetDateTime("Book_Date"); // date time
        //                bk.Book_Date = bk.Books_DateTime != null ? bk.Books_DateTime.Value.ToString("yyyy-MM-dd") : ""; //date only
        //                bk.Book_Time = bk.Books_DateTime != null ? bk.Books_DateTime.Value.ToString("hh:mm tt") : ""; //Time only
        //            }
        //            else
        //            {
        //                //bk.Books_DateTime = null;
        //                //bk.Book_Time = dr["Book_Date"].ToString();
        //                //bk.Book_Time = dr["Book_Time"].ToString();
        //                bk.Books_DateTime = dr.GetDateTime("activity"); // date                         
        //                bk.Book_Date = bk.Books_DateTime != null ? bk.Books_DateTime.Value.ToString("yyyy-MM-dd") : ""; //date only
        //                bk.Book_Time = bk.Books_DateTime != null ? bk.Books_DateTime.Value.ToString("hh:mm:ss") : ""; //Time only
        //            }
        //            bk.Cour_Id = dr["cour_id"].ToString();
        //            bk.Cour_Name = dr["Cour_Name"].ToString();                 //express_name
        //            bk.Express_Name = dr["Cour_Name"].ToString();              //express_name
        //            bk.Name_To = dr["name_to"].ToString();
        //            bk.Add_To = dr["add_To"].ToString();
        //            bk.Ph_To = dr["ph_To"].ToString();
        //            bk.Mobile_To = dr["mobile_To"].ToString();
        //            bk.Name_from = dr["name_from"].ToString();
        //            bk.Add_From = dr["add_From"].ToString();
        //            bk.Ph_From = dr["ph_From"].ToString();
        //            bk.Mobile_From = dr["mobile_From"].ToString();
        //            bk.Item = dr["Item"].ToString();
        //            bk.Dec_Value = Convert.ToDouble(dr["dec_value"].ToString());
        //            bk.Insurance_Value = Convert.ToDouble(dr["insurance_value"].ToString());
        //            bk.Hight = Convert.ToDouble(dr["Hight"].ToString());
        //            bk.Width = Convert.ToDouble(dr["width"].ToString());
        //            bk.Length = Convert.ToDouble(dr["length"].ToString());
        //            bk.Dim_Weight = Convert.ToDouble(dr["dim_Weight"].ToString());
        //            bk.Weight = Convert.ToDouble(dr["weight"].ToString());
        //            bk.Pcs = dr["pcs"].ToString();
        //            bk.Client_Id = dr["client_id"].ToString();
        //            bk.Dest_City_Id = dr["dest_city_id"].ToString();
        //            bk.Station_Id = dr["station_id"].ToString();
        //            bk.expressId = dr["cour_id"].ToString();
        //            bk.Status = dr["Status"].ToString();
        //            bk.Activity = dr["activity"].ToString();
        //            bk.User_Id = dr["User_Id"].ToString();
        //            bk.Rate = dr["Rate"].ToString();
        //            bk.Extras = dr["extras"].ToString();
        //            bk.Amount = dr["amount"].ToString();
        //            bk.Shipment_Type_Id = dr["shipment_type_id"].ToString();
        //            bk.Area_Id = dr["area_id"].ToString();
        //            bk.Activity = dr["Activity"].ToString();
        //            //  bk.Total_Rows = Convert.ToInt32(dr["Total_Rows"].ToString());


        //            if (dr["status"].ToString() == "RC")
        //            {
        //                bk.Status = "Used";
        //            }
        //            else if (dr["status"].ToString() == "CB")
        //            {
        //                bk.Status = "Pending";
        //            }
        //            else if (dr["status"].ToString() == "CL")
        //            {
        //                bk.Status = "Used";
        //            }

        //            lstBooking.Add(bk);

        //        }


        //        conn.Close();

        //        return lstBooking;

        //    }
        //    catch (Exception ex)
        //    {

        //        throw ex;
        //    }

        //}

        public int totalExpressSearchRows(string filter, string filter_by, string srch, string searchBy, string type)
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

                if (type == "Booking")
                {
                    if (srch != "" && searchBy != "")
                    {
                        command.CommandText = "SELECT count(*) as Total_Rows FROM lcs.booking_info where  (status = 'RC') and (" + filter + " = '" + filter_by + "') and (" + srch + " = '" + searchBy + "')   Order by CN_NUMBER ";
                    }
                    else
                    {
                        command.CommandText = "SELECT count(*) as Total_Rows FROM  lcs.booking_info where   (status = 'RC') and (" + filter + " = '" + filter_by + "') Order by CN_NUMBER";
                    }
                }
                else if (type == "Blank")
                {
                    if (srch != "" && searchBy != "")
                    {

                        command.CommandText = "select count(*)  AS Total_Rows  From ( " +
                     " SELECT p.CN_NUMBER,p.book_type_code,p.book_date,p.express_id,p.express_name,p.status,p.activity,p.is_deleted, " +
                     " CASE " +
                                 " WHEN prvCN is null THEN @curRank:=@curRank " +
                                 " WHEN p.status=@prevStatus and prvCN+1 = curCN THEN @curRank:=@curRank else @curRank:=@curRank + 1" +
                     " END AS rank,  @prevStatus := p.status " +
                     " FROM (Select b.CN_NUMBER,b.book_type_code,b.book_date,b.express_id,b.express_name,b.status,b.activity,b.is_deleted, " +
                     "               @prevCN as prvCN, " +
                     "               @prevCN := substring(b.cn_number,3)-1 as curCN " +
                     "               From  lcs.booking_info b, " +
                     "               (Select @curRank := 1) r " +
                     "               WHERE  b.is_deleted = 0 and    (" + filter + " = '" + filter_by + "')  and  (" + srch + " = '" + searchBy + "') " +
                     "               ORDER  BY b.cn_number) p " +
                     " group by status,express_id, book_type_code, rank " +
                     " order by p.cn_number " +
                     " )b_cnt";

                        command.ExecuteNonQuery();
                    }
                    else
                    {
                        command.CommandText = "select count(*)  AS Total_Rows  From ( " +
                       " SELECT p.CN_NUMBER,p.book_type_code,p.book_date,p.express_id,p.express_name,p.status,p.activity, p.is_deleted," +
                       " CASE " +
                                   " WHEN prvCN is null THEN @curRank:=@curRank " +
                                   " WHEN p.status=@prevStatus and prvCN+1 = curCN THEN @curRank:=@curRank else @curRank:=@curRank + 1" +
                       " END AS rank,  @prevStatus := p.status " +
                       " FROM (Select b.CN_NUMBER,b.book_type_code,b.book_date,b.express_id,b.express_name,b.status,b.activity, b.is_deleted," +
                       "               @prevCN as prvCN, " +
                       "               @prevCN := substring(b.cn_number,3)-1 as curCN " +
                       "               From  lcs.booking_info b, " +
                       "               (Select @curRank := 1) r " +
                       "               WHERE  b.is_deleted = 0 and   (" + filter + " = '" + filter_by + "') " +
                       "               ORDER  BY b.cn_number) p " +
                       " group by status,express_id, book_type_code, rank " +
                       " order by p.cn_number " +
                       " )b_cnt";

                        command.ExecuteNonQuery();
                    }
                }
                else if (type == "Cancel")
                {
                    if (srch != "" && searchBy != "")
                    {
                        command.CommandText = "SELECT count(*) as Total_Rows FROM lcs.booking_info where  (status = 'CL') and (" + filter + " = '" + filter_by + "') and (" + srch + " = '" + searchBy + "')   Order by CN_NUMBER ";
                    }
                    else
                    {
                        command.CommandText = "SELECT count(*) as Total_Rows  FROM lcs.booking_info where (status = 'CL') and (" + filter + " = '" + filter_by + "') Order by CN_NUMBER";
                    }
                }

                MySqlDataReader dr = command.ExecuteReader();
                int totalrwos = 0;
                //List<ShipmentType> lstShipmentTypes = new List<ShipmentType>();
                while (dr.Read())
                {
                    totalrwos = Convert.ToInt32(dr["Total_Rows"].ToString());

                }

                conn.Close();

                return totalrwos;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        public List<Booking> expressFilterSearch(string filter, string filter_by, string srch, string searchBy, int page, string type)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                var offset = (50 * page) - 50;
                var limt = offset + 50;
                var pageSize = 50;
                int totalRows = 0;
                conn.Open();

                if (type == "Booking")
                {
                    if (srch != "" && searchBy != "")
                    {
                        command.CommandText = " SELECT b.*,ct.city_name as DestinationCity,u.user_name,u.user_employee_no FROM lcs.booking_info b " +
                                                                           " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                                                                            " INNER JOIN leopardsadmin.users u ON b.user_id = u.user_id " +
                                                                           " where  (status = 'RC') and (b." + filter + " = '" + filter_by + "') and (" + srch + " = '" + searchBy + "') " +
                                                                            " Order by CN_NUMBER LIMIT " + pageSize + " OFFSET " + offset + " ";
                    }
                    else
                    {
                        command.CommandText = "SELECT b.*,ct.city_name as DestinationCity,u.user_name,u.user_employee_no FROM lcs.booking_info b " +
                                                                          " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                                                                           " INNER JOIN leopardsadmin.users u ON b.user_id = u.user_id " +
                                                                          " where  (status = 'RC') and (b." + filter + " = '" + filter_by + "') " +
                                                                          " Order by CN_NUMBER LIMIT " + pageSize + " OFFSET " + offset + " ";
                    }
                }
                else if (type == "Blank")
                {
                    if (srch != "" && searchBy != "")
                    {

                        command.CommandText = "SELECT p.CN_NUMBER,p.book_type_code,p.book_date,p.book_time,p.express_id,p.express_name,p.status,p.activity,p.is_deleted,min(cn_number) as Start_CN, max(cn_number) as End_CN, Count(*) AS Count_CN, " +
                            " CASE " +
                            "       WHEN prvCN is null THEN @curRank:=@curRank " +
                            "       WHEN p.status=@prevStatus and prvCN+1 = curCN THEN @curRank:=@curRank else @curRank:=@curRank + 1 " +
                            " END AS rank, " +
                            " @prevStatus := p.status " +
                            " FROM (Select b.CN_NUMBER,b.book_type_code,b.book_date,b.book_time,b.express_id,b.express_name,b.status,b.activity,b.is_deleted, " +
                            "      @prevCN as prvCN, " +
                            "      @prevCN := substring(b.cn_number,3)-1 as curCN " +
                            "      From  lcs.booking_info b, " +
                            "      (Select @curRank := 1) r " +
                            "      WHERE  b.is_deleted = 0 and   (b." + filter + " = '" + filter_by + "') and  (" + srch + " = '" + searchBy + "') " +
                            "      ORDER  BY b.cn_number " +
                            "      ) p " +
                            " group by status,express_id, book_type_code, rank " +
                            " order by p.cn_number LIMIT " + pageSize + " OFFSET " + offset;


                        command.ExecuteNonQuery();
                    }
                    else
                    {

                        command.CommandText = "SELECT p.CN_NUMBER,p.book_type_code,p.book_date,p.book_time,p.express_id,p.express_name,p.status,p.activity,p.is_deleted,min(cn_number) as Start_CN, max(cn_number) as End_CN, Count(*) AS Count_CN, " +
                        " CASE " +
                        "       WHEN prvCN is null THEN @curRank:=@curRank " +
                        "       WHEN p.status=@prevStatus and prvCN+1 = curCN THEN @curRank:=@curRank else @curRank:=@curRank + 1 " +
                        " END AS rank, " +
                        " @prevStatus := p.status " +
                        " FROM (Select b.CN_NUMBER,b.book_type_code,b.book_date,b.book_time,b.express_id,b.express_name,b.status,b.activity,b.is_deleted, " +
                        "      @prevCN as prvCN, " +
                        "      @prevCN := substring(b.cn_number,3)-1 as curCN " +
                        "      From  lcs.booking_info b, " +
                        "      (Select @curRank := 1) r " +
                        "      WHERE  b.is_deleted = 0 and   (b." + filter + " = '" + filter_by + "') " +
                        "      ORDER  BY b.cn_number " +
                        "      ) p " +
                        " group by status,express_id, book_type_code, rank " +
                        " order by p.cn_number LIMIT " + pageSize + " OFFSET " + offset;

                        command.ExecuteNonQuery();
                    }

                }
                else if (type == "Cancel")
                {
                    if (filter != "" && filter_by != "" && srch != "" && searchBy != "")
                    {
                        command.CommandText = "SELECT b.*,ct.city_name as DestinationCity,u.user_name,u.user_employee_no FROM lcs.booking_info b " +
                        " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                        " INNER JOIN leopardsadmin.users u ON b.user_id = u.user_id " +
                        " where (b.status = 'CL') and (b." + filter + " = '" + filter_by + "') and (" + srch + " = '" + searchBy + "') Order by b.CN_NUMBER LIMIT " + pageSize + " OFFSET " + offset + " ";
                    }
                    else
                    {
                        command.CommandText = "SELECT b.*,ct.city_name as DestinationCity,u.user_name,u.user_employee_no FROM lcs.booking_info b " +
                       " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                       " INNER JOIN leopardsadmin.users u ON b.user_id = u.user_id " +
                       " where (status = 'CL') and (b." + filter + " = '" + filter_by + "') Order by CN_NUMBER LIMIT " + pageSize + " OFFSET " + offset + " ";
                    }
                }

                MySqlDataReader dr = command.ExecuteReader();

                var count = 1;

                List<Booking> lstBooking = new List<Booking>();
                while (dr.Read())
                {
                    Booking bk = new Booking();

                    bk.Ser = (count++).ToString();

                    if (type == "Blank")
                    {
                        bk.Start_CN = dr["Start_CN"].ToString();
                        bk.End_CN = dr["End_CN"].ToString();
                        bk.Count_CN = dr["Count_CN"].ToString();
                    }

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
                        //bk.Books_DateTime = null;
                        //bk.Book_Time = dr["Book_Date"].ToString();
                        //bk.Book_Time = dr["Book_Time"].ToString();
                        bk.Books_DateTime = dr.GetDateTime("activity"); // date                         
                        bk.Book_Date = bk.Books_DateTime != null ? bk.Books_DateTime.Value.ToString("yyyy-MM-dd") : ""; //date only
                        bk.Book_Time = bk.Books_DateTime != null ? bk.Books_DateTime.Value.ToString("hh:mm:ss") : ""; //Time only
                    }
                    bk.Cour_Id = dr["express_id"].ToString();
                    bk.Cour_Name = dr["express_name"].ToString();                 //express_name
                    bk.Express_Name = dr["express_name"].ToString();              //express_name
                    if (type != "Blank")
                    {
                        bk.DestinationCity = dr["DestinationCity"].ToString();
                        bk.User_Name = dr["user_name"].ToString();
                        bk.User_Employee_No = dr["cour_id"].ToString();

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
                        bk.Station_Id = dr["station_id"].ToString();
                        bk.expressId = dr["express_id"].ToString();
                        bk.User_Id = dr["User_Id"].ToString();
                        bk.Rate = dr["Rate"].ToString();
                        bk.Extras = dr["extras"].ToString();
                        bk.Amount = dr["amount"].ToString();
                        bk.Shipment_Type_Id = dr["shipment_type_id"].ToString();
                        bk.Area_Id = dr["area_id"].ToString();                     
                    }

                    bk.Is_Deleted = Convert.ToBoolean(dr["is_deleted"].ToString());
                    bk.Status = dr["Status"].ToString();
                    bk.Activity = dr["Activity"].ToString();

                    if (bk.Is_Deleted == true)
                    {
                        bk.Status = "Deleted";
                    }
                    else if (bk.Is_Deleted == false && dr["status"].ToString() == "RC")
                    {
                        bk.Status = "Used";
                    }
                    else if (bk.Is_Deleted == false && dr["status"].ToString() == "CB")
                    {
                        bk.Status = "Pending";
                    }
                    else if (bk.Is_Deleted == false && dr["status"].ToString() == "CL")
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

        public List<Booking> expressSortFifteen(string filter, string filter_by, string srch, string searchBy, string sortby, string sortorder, int page, string type)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                var offset = (50 * page) - 50;
                var limt = offset + 50;
                var pageSize = 50;
                int totalRows = 0;
                conn.Open();

                if (type == "Booking" && sortby != "" && sortorder != "")
                {
                    if (srch != "" && searchBy != "")
                    {
                        command.CommandText = "SELECT b.*,ct.city_name as DestinationCity,u.user_name,u.user_employee_no  FROM lcs.booking_info b" +
                                                                            " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                                                                             " INNER JOIN leopardsadmin.users u ON b.user_id = u.user_id " +
                                                                            " where   (status = 'RC') and (b." + filter + " = '" + filter_by + "' and " + srch + " = '" + searchBy + "')  Order by  " + sortby + "  " + sortorder + " LIMIT " + pageSize + " OFFSET " + offset + " ";
                    }
                    else
                    {
                        command.CommandText = "SELECT b.*,ct.city_name as DestinationCity,u.user_name,u.user_employee_no  FROM lcs.booking_info b" +
                                                                            " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                                                                             " INNER JOIN leopardsadmin.users u ON b.user_id = u.user_id " +
                                                                            " where   (status = 'RC' ) and (b." + filter + " = '" + filter_by + "')  Order by  " + sortby + "  " + sortorder + " LIMIT " + pageSize + " OFFSET " + offset + " ";

                    }
                }
                else if (type == "Blank" && sortby != "" && sortorder != "")
                {
                    if (srch != "" && searchBy != "")
                    {
                        command.CommandText = "SELECT p.CN_NUMBER,p.book_type_code,p.book_date,p.book_time,p.express_id,p.express_name,p.status,p.activity,min(cn_number) as Start_CN, max(cn_number) as End_CN, Count(*) AS Count_CN, " +
                                                    " CASE " +
                                                    "       WHEN prvCN is null THEN @curRank:=@curRank " +
                                                    "       WHEN p.status=@prevStatus and prvCN+1 = curCN THEN @curRank:=@curRank else @curRank:=@curRank + 1 " +
                                                    " END AS rank, " +
                                                    " @prevStatus := p.status " +
                                                    " FROM (Select b.CN_NUMBER,b.book_type_code,b.book_date,b.book_time,b.express_id,b.express_name,b.status,b.activity, " +
                                                    "      @prevCN as prvCN, " +
                                                    "      @prevCN := substring(b.cn_number,3)-1 as curCN " +
                                                    "      From  lcs.booking_info b, " +
                                                    "      (Select @curRank := 1) r " +
                                                    "      WHERE  (b." + filter + " = '" + filter_by + "') and  (" + srch + " = '" + searchBy + "') " +
                                                    "      ORDER  BY b.cn_number " +
                                                    "      ) p " +
                                                    " group by status,express_id, book_type_code, rank " +
                                                    " order by p." + sortby + "  " + sortorder + "  LIMIT " + pageSize + " OFFSET " + offset;

                        command.ExecuteNonQuery();
                    }
                    else
                    {

                        command.CommandText = "SELECT p.CN_NUMBER,p.book_type_code,p.book_date,p.book_time,p.express_id,p.express_name,p.status,p.activity,p.is_deleted,min(cn_number) as Start_CN, max(cn_number) as End_CN, Count(*) AS Count_CN, " +
                                                    " CASE " +
                                                    "       WHEN prvCN is null THEN @curRank:=@curRank " +
                                                    "       WHEN p.status=@prevStatus and prvCN+1 = curCN THEN @curRank:=@curRank else @curRank:=@curRank + 1 " +
                                                    " END AS rank, " +
                                                    " @prevStatus := p.status " +
                                                    " FROM (Select b.CN_NUMBER,b.book_type_code,b.book_date,b.book_time,b.express_id,b.express_name,b.status,b.activity, b.is_deleted," +
                                                    "      @prevCN as prvCN, " +
                                                    "      @prevCN := substring(b.cn_number,3)-1 as curCN " +
                                                    "      From  lcs.booking_info b, " +
                                                    "      (Select @curRank := 1) r " +
                                                    "      WHERE  (b." + filter + " = '" + filter_by + "') " +
                                                    "      ORDER  BY b.cn_number " +
                                                    "      ) p " +
                                                    " group by status,express_id, book_type_code, rank " +
                                                    " order by p." + sortby + "  " + sortorder + "  LIMIT " + pageSize + " OFFSET " + offset;
                        command.ExecuteNonQuery();
                    }
                }
                else if (type == "Cancel" && sortby != "" && sortorder != "")
                {
                    if (srch != "" && searchBy != "")
                    {
                        command.CommandText = "SELECT b.*,ct.city_name as DestinationCity,u.user_name,u.user_employee_no FROM lcs.booking_info b " +
                        " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                        " INNER JOIN leopardsadmin.users u ON b.user_id = u.user_id " +
                        " where  (status = 'CL') and (b." + filter + " = '" + filter_by + "' and " + srch + " = '" + searchBy + "')  Order by  " + sortby + "  " + sortorder + " LIMIT " + pageSize + " OFFSET " + offset + " ";
                    }
                    else
                    {
                        command.CommandText = "SELECT b.*,ct.city_name as DestinationCity,u.user_name,u.user_employee_no FROM lcs.booking_info b " +
                        " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
                        " INNER JOIN leopardsadmin.users u ON b.user_id = u.user_id " +
                        " where  (status = 'CL') and (b." + filter + " = '" + filter_by + "')  Order by  " + sortby + "  " + sortorder + " LIMIT " + pageSize + " OFFSET " + offset + " ";
                    }

                }
                MySqlDataReader dr = command.ExecuteReader();

                var count = 1;

                List<Booking> lstBooking = new List<Booking>();
                while (dr.Read())
                {
                    Booking bk = new Booking();

                    bk.Ser = (count++).ToString();

                    if (type == "Blank")
                    {
                        bk.Start_CN = dr["Start_CN"].ToString();
                        bk.End_CN = dr["End_CN"].ToString();
                        bk.Count_CN = dr["Count_CN"].ToString();
                    }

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
                        //bk.Books_DateTime = null;
                        //bk.Book_Time = dr["Book_Date"].ToString();
                        //bk.Book_Time = dr["Book_Time"].ToString();
                        bk.Books_DateTime = dr.GetDateTime("activity"); // date                         
                        bk.Book_Date = bk.Books_DateTime != null ? bk.Books_DateTime.Value.ToString("yyyy-MM-dd") : ""; //date only
                        bk.Book_Time = bk.Books_DateTime != null ? bk.Books_DateTime.Value.ToString("hh:mm:ss") : ""; //Time only
                    }
                    bk.Cour_Id = dr["express_id"].ToString();
                    bk.Cour_Name = dr["express_name"].ToString();                 //express_name
                    bk.Express_Name = dr["express_name"].ToString();              //express_name
                    if (type != "Blank")
                    {
                        bk.DestinationCity = dr["DestinationCity"].ToString();
                        bk.User_Name = dr["user_name"].ToString();
                        bk.User_Employee_No = dr["cour_id"].ToString();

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
                        bk.Station_Id = dr["station_id"].ToString();
                        bk.expressId = dr["express_id"].ToString();
                        bk.User_Id = dr["User_Id"].ToString();
                        bk.Rate = dr["Rate"].ToString();
                        bk.Extras = dr["extras"].ToString();
                        bk.Amount = dr["amount"].ToString();
                        bk.Shipment_Type_Id = dr["shipment_type_id"].ToString();
                        bk.Area_Id = dr["area_id"].ToString();                      
                    }

                    bk.Is_Deleted = Convert.ToBoolean(dr["is_deleted"].ToString());
                    bk.Status = dr["Status"].ToString();
                    bk.Activity = dr["Activity"].ToString();

                    if (bk.Is_Deleted == true)
                    {
                        bk.Status = "Deleted";
                    }
                    else if (bk.Is_Deleted == false && dr["status"].ToString() == "RC")
                    {
                        bk.Status = "Used";
                    }
                    else if (bk.Is_Deleted == false && dr["status"].ToString() == "CB")
                    {
                        bk.Status = "Pending";
                    }
                    else if (bk.Is_Deleted == false && dr["status"].ToString() == "CL")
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
