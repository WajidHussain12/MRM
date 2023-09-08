using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class TopayHelper
    {

        //public List<RegisterUser> getLeopardUsers(string filter, string filter_by, string search, string search_by)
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
        //            sql = " SELECT us.*, exp.express_Name AS express_name, c.City_name AS city_name " +
        //                             " FROM leopardsadmin.users us " +
        //                               "  LEFT JOIN leopards.expresscenter exp ON us.express_id = exp.expressCenter_id " +
        //                               "  LEFT JOIN lcs.city c ON us.city_id = c.City_id " +
        //                               "  Where (us.user_type = 3 and us.inactive != 1) and (us." + filter + " = " + filter_by + ") and (us." + search + " = '" + search_by + "') " +
        //                               "  order by us.user_id";
        //        }
        //        else if (filter != "" && filter_by != "" && search == "" && search_by == "")
        //        {
        //            sql = " SELECT us.*, exp.express_Name AS express_name, c.City_name AS city_name " +
        //                             " FROM leopardsadmin.users us " +
        //                               "  LEFT JOIN leopards.expresscenter exp ON us.express_id = exp.expressCenter_id " +
        //                               "  LEFT JOIN lcs.city c ON us.city_id = c.City_id " +
        //                               "  Where (us.user_type = 3 and us.inactive != 1) and (us." + filter + " = " + filter_by + ") " +
        //                               "  order by us.user_id";
        //        }
        //        else if (filter == "" && filter_by == "" && search != "" && search_by != "")
        //        {
        //            sql = " SELECT us.*, exp.express_Name AS express_name, c.City_name AS city_name " +
        //                             " FROM leopardsadmin.users us " +
        //                               "  LEFT JOIN leopards.expresscenter exp ON us.express_id = exp.expressCenter_id " +
        //                               "  LEFT JOIN lcs.city c ON us.city_id = c.City_id " +
        //                               "  Where (us.user_type = 3 and us.inactive != 1) and (us." + search + " = '" + search_by + "') " +
        //                               "  order by us.user_id";
        //        }
        //        else
        //        {
        //            sql = " SELECT us.*, exp.express_Name AS express_name, c.City_name AS city_name FROM leopardsadmin.users us " +
        //                               "  LEFT JOIN leopards.expresscenter exp ON us.express_id = exp.expressCenter_id " +
        //                               "  LEFT JOIN lcs.city c ON us.city_id = c.City_id " +
        //                                " INNER JOIN lcs_int.roles r on rc.role_id = r.role_id " +
        //                               "  Where (us.user_type = 3 and us.inactive != 1)  order by us.user_id";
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

        //            lstusers.Add(usr);

        //        }


        //        conn.Close(); MySqlConnection.ClearPool(conn);

        //        return lstusers;

        //    }
        //    catch (Exception ex)
        //    {

        //        throw ex;
        //    }

        //}


        public List<RegisterUser> getAllTopayUsers()
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            conn.Open();
            try
            {
                command.CommandText = @"select rc.user_id,rc.role_id,r.role_desc, u.user_type,u.user_name,u.user_email,u.user_employee_no,u.city_id as default_city_id, GROUP_CONCAT(city_name  SEPARATOR ', ') AS cities 
                                     from lcs.city c
                                     inner join lcs_int.role_cities rc on c.city_id=rc.city_id 
                                     inner join leopardsadmin.users u on u.user_id = rc.user_id 
                                     inner join lcs_int.roles r on rc.role_id = r.role_id 
                                     WHERE  c.city_id = zone_id and barcode<>'' and barcode<>'zz' and u.inactive != 1 and u.user_type not in (1,2,4,5,6)
                                    group by rc.user_id order by u.user_id,role_id desc,city_name ";


                MySqlDataReader dr = command.ExecuteReader();

                List<RegisterUser> lstusers = new List<RegisterUser>();
                while (dr.Read())
                {
                    RegisterUser usr = new RegisterUser();

                    usr.userid = Convert.ToInt32(dr["user_id"].ToString());
                    usr.Username = dr["user_name"].ToString();
                    //usr.Password = dr["user_password"].ToString();
                    usr.Email = dr["user_email"].ToString();
                    usr.User_Emp_num = (dr["user_employee_no"] == DBNull.Value) ? 0 : Convert.ToInt32(dr["user_employee_no"].ToString());
                    usr.User_type = (dr["user_type"] == DBNull.Value) ? 0 : Convert.ToInt32(dr["user_type"].ToString());
                    usr.role_id = (dr["role_id"] == DBNull.Value) ? "0" : dr["role_id"].ToString();
                    usr.role_desc = dr["role_desc"].ToString();
                    usr.CityName = dr["cities"].ToString();
                    usr.Cityid = (dr["default_city_id"] == DBNull.Value) ? "0" : dr["default_city_id"].ToString();

                    lstusers.Add(usr);

                }


                conn.Close();

                return lstusers;

            }
            catch (Exception ex)
            {
                conn.Close();
                throw ex;
            }

        }


        public List<RegisterUser> getLeopardUsers(string filter, string filter_by, string search)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            conn.Open();
            try
            {
                if (search != "")
                {
                    command.CommandText = "select rc.user_id,rc.role_id,r.role_desc, u.user_type,u.user_name,u.user_email,u.user_employee_no,u.city_id as default_city_id, GROUP_CONCAT(city_name  SEPARATOR ', ') AS cities " +
                                     " from lcs.city c " +
                                     " inner join lcs_int.role_cities rc on c.city_id=rc.city_id " +
                                     " inner join leopardsadmin.users u on u.user_id = rc.user_id " +
                                     " inner join lcs_int.roles r on rc.role_id = r.role_id " +
                                      " WHERE  c.city_id = zone_id and barcode<>'' and barcode<>'zz' and u.inactive != 1  and u.user_type = 3 and (user_name like '%" + search + "%' or user_email like '%" + search + "%' or user_employee_no like '%" + search + "%') " +
                                     " group by rc.user_id order by u.user_id,role_id desc,city_name ";
                }
                else
                {
                    command.CommandText = @"select rc.user_id,rc.role_id,r.role_desc, u.user_type,u.user_name,u.user_email,u.user_employee_no,u.city_id as default_city_id, GROUP_CONCAT(city_name  SEPARATOR ', ') AS cities 
                                     from lcs.city c
                                     inner join lcs_int.role_cities rc on c.city_id=rc.city_id 
                                     inner join leopardsadmin.users u on u.user_id = rc.user_id 
                                     inner join lcs_int.roles r on rc.role_id = r.role_id 
                                     WHERE  c.city_id = zone_id and barcode<>'' and barcode<>'zz' and u.inactive != 1  and u.user_type = 3
                                     group by rc.user_id order by u.user_id,role_id desc,city_name ";
                }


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
                conn.Dispose();
                MySqlConnection.ClearPool(conn);

                return lstusers;

            }
            catch (Exception ex)
            {
                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);
                throw ex;
            }

        }


        public List<City> getAllTopayCities(int id)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandText = "select c.city_id,city_name,role_id,zone_name from lcs.city c left join lcs_int.role_cities r on (cast(c.city_id as UNSIGNED)=r.city_id and r.role_id=@id) " +
                                                                   " WHERE c.city_id = c.zone_id  and barcode<>'zz' order by zone_name,role_id  desc,city_name ";

                command.Parameters.AddWithValue("@id", id);

                MySqlDataReader dr = command.ExecuteReader();

                List<City> lstBooking = new List<City>();
                while (dr.Read())
                {
                    City bk = new City();

                    bk.City_Id = Convert.ToInt32(dr["City_Id"].ToString());
                    bk.City_Name = dr["City_Name"].ToString();
                    bk.City_Short_Code = dr["role_id"].ToString();
                    bk.Leopards_Zone = dr["zone_name"].ToString();


                    lstBooking.Add(bk);

                }


                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);

                return lstBooking;

            }
            catch (Exception ex)
            {
                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);
                throw ex;
            }

        }



        public List<ToPay> getTempTopayPostings(string Req_Id)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandText = @"SELECT  b.total_consignments, b.cn_number, b.Billing_Type, b.no_of_pieces, b.weight, b.billing_date, b.billing_time, b.client_id, cln.clnt_name, b.shipment_type_id,s.shipment_type, 
                b.Station_id,fc.city_name AS station,b.dest_City_id,tc.city_name AS destination, b.activity_date, b.activity_time, b.remarks, b.req_id, b.pickup_city,pc.city_name AS pickup_city_name,
                b.extra_charges, b.User_id, b.lut
                FROM lcs_billing.temp_topaybilling b
                INNER JOIN lcs_billing.shipment_codes s ON b.shipment_type_id = s.shipment_code_id
                INNER JOIN lcs.city fc ON b.station_id = fc.city_id
                INNER JOIN lcs.city tc ON b.dest_city_id = tc.city_id
                INNER JOIN lcs.city pc ON b.pickup_city = pc.city_id
                INNER JOIN lcs_billing.client cln ON b.client_id = cln.clnt_id AND cln.city_id = b.station_id
                WHERE b.req_id = @reqid
                ORDER BY timestamp(b.activity_date, b.activity_time) DESC ";

                command.Parameters.AddWithValue("@reqid", Req_Id);

                MySqlDataReader dr = command.ExecuteReader();

                List<ToPay> lstTopay = new List<ToPay>();

                while (dr.Read())
                {
                    ToPay tp = new ToPay();

                    tp.No_of_Consgmnt = Convert.ToInt32(dr["total_consignments"].ToString());
                    tp.CN_Number = dr["cn_number"].ToString();
                    tp.Billing_Type = dr["Billing_Type"].ToString();
                    tp.No_Of_Pieces = dr["no_of_pieces"].ToString();
                    tp.Weight = Convert.ToInt32(dr["weight"].ToString());
                    DateTime bill_dt = Convert.ToDateTime(dr["billing_date"].ToString());
                    tp.Billing_Date = bill_dt.ToString("yyyy-MM-dd");
                    tp.Billing_Time = dr["billing_time"].ToString();
                    tp.Client_Id = dr["client_id"].ToString();
                    tp.Client_Name = dr["clnt_name"].ToString();
                    tp.Shipment_Type_Id = dr["shipment_type_id"].ToString();
                    tp.Shipment_Type = dr["shipment_type"].ToString();
                    tp.From_Cityid = dr["Station_id"].ToString();
                    tp.From_City = dr["station"].ToString();
                    tp.Dest_City_Id = dr["dest_City_id"].ToString();
                    tp.Destination = dr["destination"].ToString();
                    DateTime act_dt = Convert.ToDateTime(dr["activity_date"].ToString());
                    tp.Activity_Date = act_dt.ToString("yyyy-MM-dd");
                    tp.Activity_Time = dr["activity_time"].ToString();
                    tp.Remarks = dr["remarks"].ToString();
                    tp.Req_Id = dr["req_id"].ToString();
                    tp.Pickup_Cityid = dr["pickup_city"].ToString();
                    tp.Pickup_City = dr["pickup_city_name"].ToString();
                    tp.Extra_Charges = dr["extra_charges"].ToString();
                    tp.User_Id = dr["User_id"].ToString();
                    tp.Lut = dr["lut"].ToString();

                    lstTopay.Add(tp);

                }

                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);
                return lstTopay;

            }
            catch (Exception ex)
            {
                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);
                throw ex;
            }

        }




        //Add Tempory Topay Posting 
        public bool AddTempTopayPost(ToPay tp)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();
            int Result = 0;
            long lut = (long)(DateTime.Now - new DateTime(1970, 1, 1)).TotalMilliseconds;
            DateTime activity = DateTime.Now;

            try
            {
                conn.Open();
                command.CommandText = @"INSERT INTO lcs_billing.temp_topaybilling 
                (total_consignments,cn_number, Billing_Type, no_of_pieces, weight, billing_date, billing_time, client_id, shipment_type_id, Station_id, dest_City_id, activity_date, activity_time, remarks, req_id, pickup_city, extra_charges, User_id, lut) 
                VALUES 
                (@total_consig, @cn_number, @Billing_Type, @no_of_pieces, @weight,@billing_date,@billing_time,@client_id,@shipment_type_id,@Station_id,@dest_City_id,@activity_date,@activity_time,@remarks,@req_id,@pickup_city,@extra,@User_id,@lut) 
                ON DUPLICATE KEY UPDATE shipment_type_id = VALUES(shipment_type_id),total_consignments = VALUES(total_consignments),dest_City_id = VALUES(dest_City_id),remarks = VALUES(remarks), no_of_pieces = VALUES(no_of_pieces), weight = VALUES(weight), extra_charges =VALUES(extra_charges);";

                command.Parameters.AddWithValue("@total_consig", (!string.IsNullOrEmpty(tp.No_of_Consgmnt.ToString()) ? tp.No_of_Consgmnt : 0));
                command.Parameters.AddWithValue("@cn_number", (!string.IsNullOrEmpty(tp.CN_Number) ? tp.CN_Number.ToUpper() : ""));
                command.Parameters.AddWithValue("@Billing_Type", tp.Billing_Type);
                command.Parameters.AddWithValue("@no_of_pieces", (!string.IsNullOrEmpty(tp.No_Of_Pieces.ToString()) ? Convert.ToInt32(tp.No_Of_Pieces) : 0));
                command.Parameters.AddWithValue("@weight", (!string.IsNullOrEmpty(tp.Weight.ToString()) ? tp.Weight : 0));
                command.Parameters.AddWithValue("@billing_date", tp.Billing_Date);
                command.Parameters.AddWithValue("@billing_time", tp.Billing_Time);
                command.Parameters.AddWithValue("@client_id", tp.Client_Id);
                command.Parameters.AddWithValue("@shipment_type_id", tp.Shipment_Type_Id);
                command.Parameters.AddWithValue("@Station_id", tp.Station_Id.PadLeft(5, '0'));
                command.Parameters.AddWithValue("@dest_City_id", tp.Dest_City_Id.PadLeft(5, '0'));
                command.Parameters.AddWithValue("@activity_date", activity.ToString("yyyy-MM-dd"));
                command.Parameters.AddWithValue("@activity_time", activity.ToString("HH:mm:ss"));
                command.Parameters.AddWithValue("@remarks", (!string.IsNullOrEmpty(tp.Remarks) ? tp.Remarks.ToUpper() : ""));
                command.Parameters.AddWithValue("@req_id", tp.Req_Id);
                command.Parameters.AddWithValue("@pickup_city", tp.Pickup_Cityid.PadLeft(5, '0'));
                command.Parameters.AddWithValue("@extra", (!string.IsNullOrEmpty(tp.Extra_Charges) ? Convert.ToInt32(tp.Extra_Charges) : 0));
                command.Parameters.AddWithValue("@User_id", tp.User_Id);
                command.Parameters.AddWithValue("@lut", lut);

                Result = command.ExecuteNonQuery();

                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);

                if (Result <= 0)
                {
                    conn.Close();
                    conn.Dispose();
                    MySqlConnection.ClearPool(conn);
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);
                throw ex;
            }
        }





        //All - Delete Tempory Topay Posting 
        public bool DeleteAllTempPosting(ToPay tp)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();
            int Result = 0;
            long lut = (long)(DateTime.Now - new DateTime(1970, 1, 1)).TotalMilliseconds;
            DateTime activity = DateTime.Now;

            try
            {
                conn.Open();
                command.CommandText = @"DELETE FROM lcs_billing.temp_topaybilling 
               WHERE req_id = @req_id;";

                command.Parameters.AddWithValue("@req_id", tp.Req_Id);

                Result = command.ExecuteNonQuery();

                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);

                if (Result <= 0)
                {
                    conn.Close();
                    conn.Dispose();
                    MySqlConnection.ClearPool(conn);
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);
                throw ex;
            }
        }








        //Single - Delete Tempory Topay Posting 
        public bool DeleteTempPostingByCN(ToPay tp)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();
            int Result = 0;
            long lut = (long)(DateTime.Now - new DateTime(1970, 1, 1)).TotalMilliseconds;
            DateTime activity = DateTime.Now;

            try
            {
                conn.Open();
                command.CommandText = @"DELETE FROM lcs_billing.temp_topaybilling 
               WHERE cn_number = @cn_number and req_id = @req_id limit 1;";

                command.Parameters.AddWithValue("@cn_number", (!string.IsNullOrEmpty(tp.CN_Number) ? tp.CN_Number.ToUpper() : ""));
                command.Parameters.AddWithValue("@req_id", tp.Req_Id);

                Result = command.ExecuteNonQuery();

                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);

                if (Result <= 0)
                {
                    conn.Close();
                    conn.Dispose();
                    MySqlConnection.ClearPool(conn);
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);
                throw ex;
            }
        }








        public ToPay getTopayByRequestId(string req_id)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandText = @"SELECT b.req_id,b.req_fromcity, fc.city_name AS from_city,b.req_tocity, tc.city_name AS to_city, b.req_client,cln.clnt_name,b.pickup_address, b.delivery_address,b.shipment_type_id,s.shipment_type,b.req_status,ts.status,b.activity_date,b.activity_time,b.pickup_email, b.remarks, b.reason, b.user_id,b.lut
                                                                        FROM lcs_billing.topayrequest b
                                                                        INNER JOIN lcs_billing.shipment_codes s ON b.shipment_type_id = s.shipment_code_id
                                                                        INNER JOIN lcs.city fc ON b.req_fromcity = fc.city_id
                                                                        INNER JOIN lcs_billing.client cln ON b.req_client = cln.clnt_id AND cln.city_id = b.req_fromcity
                                                                        INNER JOIN lcs.city tc ON b.req_tocity = tc.city_id
                                                                        INNER JOIN lcs_billing.topay_status ts on b.req_status = ts.req_status
                                                                        WHERE b.req_id = " + req_id + "; ";

                MySqlDataReader dr = command.ExecuteReader();
                command.CommandTimeout = 0;

                //List<ToPay> lstTopay = new List<ToPay>();

                ToPay tp = new ToPay();

                while (dr.Read())
                {

                    tp.Req_Id = dr["req_id"].ToString();
                    tp.Req_FromCity = dr["req_fromcity"].ToString();
                    tp.From_City = dr["from_city"].ToString();
                    tp.Req_ToCity = dr["req_tocity"].ToString();
                    tp.Pickup_Cityid = dr["req_tocity"].ToString();
                    tp.To_City = dr["to_city"].ToString();
                    tp.Req_Client = dr["req_client"].ToString();
                    tp.Client_Name = dr["clnt_name"].ToString();
                    tp.PickUp_Address = dr["pickup_address"].ToString();
                    tp.Delivery_Address = dr["delivery_address"].ToString();
                    tp.Shipment_Type_Id = dr["shipment_type_id"].ToString();
                    tp.Shipment_Type = dr["shipment_type"].ToString();
                    DateTime req_dt = Convert.ToDateTime(dr["activity_date"].ToString());
                    tp.Activity_Date = req_dt.ToString("yyyy-MM-dd");
                    tp.Activity_Time = dr["activity_time"].ToString();
                    tp.Pickup_Email = dr["pickup_email"].ToString();
                    tp.Remarks = dr["remarks"].ToString();
                    tp.Reason = dr["reason"].ToString();
                    tp.Status = dr["status"].ToString();
                    tp.User_Id = dr["user_id"].ToString();
                    //tp.User_Name = dr["user_name"].ToString();
                    //tp.User_Email = dr["user_email"].ToString();

                    //lstTopay.Add(tp);

                }


                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);
                return tp;

            }
            catch (Exception ex)
            {
                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);
                throw ex;
            }

        }


        public List<ToPay> getAllTopayRequests(string filter, string filter_by, string search, string date_from, string date_to)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                if (!string.IsNullOrEmpty(filter) && !string.IsNullOrEmpty(filter_by) && !string.IsNullOrEmpty(search))
                {
                    conn.Open();
                    command.CommandText = @"SELECT b.req_id,b.req_fromcity, fc.city_name AS from_city,b.req_tocity, tc.city_name AS to_city, b.req_client,cln.clnt_name,b.pickup_address, b.delivery_address,b.shipment_type_id,s.shipment_type,b.req_status,ts.status,b.activity_date,b.activity_time,b.pickup_email, b.remarks, b.reason, b.user_id,b.lut
                                                                        FROM lcs_billing.topayrequest b
                                                                        INNER JOIN lcs_billing.shipment_codes s ON b.shipment_type_id = s.shipment_code_id
                                                                        INNER JOIN lcs.city fc ON b.req_fromcity = fc.city_id
                                                                        INNER JOIN lcs_billing.client cln ON b.req_client = cln.clnt_id AND cln.city_id = b.req_fromcity
                                                                        INNER JOIN lcs.city tc ON b.req_tocity = tc.city_id
                                                                        INNER JOIN lcs_billing.topay_status ts on b.req_status = ts.req_status
                                                                        WHERE b.req_status in (1,3) and (" + filter + " = '" + filter_by + "') and (activity_date between '" + date_from + "' and '" + date_to + "') and  (fc.city_name like '%" + search + "%' or tc.city_name  like '%" + search + "%' or cln.clnt_name  like '%" + search + "%' or b.pickup_address  like '%" + search + "%' or b.delivery_address  like '%" + search + "%' or s.shipment_type  like '%" + search + "%' or ts.status  like '%" + search + "%'  or b.activity_date  like '%" + search + "%'  or b.remarks  like '%" + search + "%'  or b.reason like '%" + search + "%'  or b.user_id  like '%" + search + "%') ORDER BY timestamp(b.activity_date, b.activity_time) DESC ";
                }
                else if (!string.IsNullOrEmpty(filter) && !string.IsNullOrEmpty(filter_by) && string.IsNullOrEmpty(search))
                {
                    conn.Open();
                    command.CommandText = @"SELECT b.req_id,b.req_fromcity, fc.city_name AS from_city,b.req_tocity, tc.city_name AS to_city, b.req_client,cln.clnt_name,b.pickup_address, b.delivery_address,b.shipment_type_id,s.shipment_type,b.req_status,ts.status,b.activity_date,b.activity_time,b.pickup_email, b.remarks, b.reason, b.user_id,b.lut
                                                                        FROM lcs_billing.topayrequest b
                                                                        INNER JOIN lcs_billing.shipment_codes s ON b.shipment_type_id = s.shipment_code_id
                                                                        INNER JOIN lcs.city fc ON b.req_fromcity = fc.city_id
                                                                        INNER JOIN lcs_billing.client cln ON b.req_client = cln.clnt_id AND cln.city_id = b.req_fromcity
                                                                        INNER JOIN lcs.city tc ON b.req_tocity = tc.city_id
                                                                        INNER JOIN lcs_billing.topay_status ts on b.req_status = ts.req_status
                                                                        WHERE b.req_status  in (1,3)  and (" + filter + " = '" + filter_by + "')  and (activity_date between '" + date_from + "' and '" + date_to + "')  ORDER BY timestamp(b.activity_date, b.activity_time) DESC ";

                }
                else if (string.IsNullOrEmpty(filter) && string.IsNullOrEmpty(filter_by) && !string.IsNullOrEmpty(search))
                {
                    conn.Open();
                    command.CommandText = @"SELECT b.req_id,b.req_fromcity, fc.city_name AS from_city,b.req_tocity, tc.city_name AS to_city, b.req_client,cln.clnt_name,b.pickup_address, b.delivery_address,b.shipment_type_id,s.shipment_type,b.req_status,ts.status,b.activity_date,b.activity_time,b.pickup_email, b.remarks, b.reason, b.user_id,b.lut
                                                                        FROM lcs_billing.topayrequest b
                                                                        INNER JOIN lcs_billing.shipment_codes s ON b.shipment_type_id = s.shipment_code_id
                                                                        INNER JOIN lcs.city fc ON b.req_fromcity = fc.city_id
                                                                        INNER JOIN lcs_billing.client cln ON b.req_client = cln.clnt_id AND cln.city_id = b.req_fromcity
                                                                        INNER JOIN lcs.city tc ON b.req_tocity = tc.city_id
                                                                        INNER JOIN lcs_billing.topay_status ts on b.req_status = ts.req_status
                                                                        WHERE b.req_status  in (1,3)  and (activity_date between '" + date_from + "' and '" + date_to + "')  and  (fc.city_name like '%" + search + "%' or tc.city_name  like '%" + search + "%' or cln.clnt_name  like '%" + search + "%' or b.pickup_address  like '%" + search + "%' or b.delivery_address  like '%" + search + "%' or s.shipment_type  like '%" + search + "%' or ts.status  like '%" + search + "%'  or b.activity_date  like '%" + search + "%'  or b.remarks  like '%" + search + "%'  or b.reason like '%" + search + "%'  or b.user_id  like '%" + search + "%') ORDER BY timestamp(b.activity_date, b.activity_time) DESC ";
                }
                else
                {
                    conn.Open();
                    command.CommandText = @"SELECT b.req_id,b.req_fromcity, fc.city_name AS from_city,b.req_tocity, tc.city_name AS to_city, b.req_client,cln.clnt_name,b.pickup_address, b.delivery_address,b.shipment_type_id,s.shipment_type,b.req_status,ts.status,b.activity_date,b.activity_time,b.pickup_email, b.remarks, b.reason, b.user_id,b.lut
                                                                        FROM lcs_billing.topayrequest b
                                                                        INNER JOIN lcs_billing.shipment_codes s ON b.shipment_type_id = s.shipment_code_id
                                                                        INNER JOIN lcs.city fc ON b.req_fromcity = fc.city_id
                                                                        INNER JOIN lcs_billing.client cln ON b.req_client = cln.clnt_id  AND cln.city_id = b.req_fromcity
                                                                        INNER JOIN lcs.city tc ON b.req_tocity = tc.city_id
                                                                        INNER JOIN lcs_billing.topay_status ts on b.req_status = ts.req_status
                                                                        WHERE b.req_status  in (1,3)  and (activity_date between '" + date_from + "' and '" + date_to + "')  ORDER BY timestamp(b.activity_date, b.activity_time) DESC ";
                }

                MySqlDataReader dr = command.ExecuteReader();
                command.CommandTimeout = 0;

                List<ToPay> lstTopay = new List<ToPay>();

                while (dr.Read())
                {
                    ToPay tp = new ToPay();

                    tp.Req_Id = dr["req_id"].ToString();
                    tp.Req_FromCity = dr["req_fromcity"].ToString();
                    tp.From_City = dr["from_city"].ToString();
                    tp.Req_ToCity = dr["req_tocity"].ToString();
                    tp.To_City = dr["to_city"].ToString();
                    tp.Req_Client = dr["req_client"].ToString();
                    tp.Client_Name = dr["clnt_name"].ToString();
                    tp.PickUp_Address = dr["pickup_address"].ToString();
                    tp.Delivery_Address = dr["delivery_address"].ToString();
                    tp.Shipment_Type = dr["shipment_type"].ToString();
                    DateTime req_dt = Convert.ToDateTime(dr["activity_date"].ToString());
                    tp.Activity_Date = req_dt.ToString("yyyy-MM-dd");
                    tp.Activity_Time = dr["activity_time"].ToString();
                    tp.Pickup_Email = dr["pickup_email"].ToString();
                    tp.Remarks = dr["remarks"].ToString();
                    tp.Reason = dr["reason"].ToString();
                    tp.Status = dr["status"].ToString();
                    tp.User_Id = dr["user_id"].ToString();
                    //tp.User_Name = dr["user_name"].ToString();
                    //tp.User_Email = dr["user_email"].ToString();

                    lstTopay.Add(tp);

                }


                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);
                return lstTopay;

            }
            catch (Exception ex)
            {
                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);
                throw ex;
            }

        }

        public List<ToPay> getPendingTopayList(string filter, string filter_by, string search)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                if (!string.IsNullOrEmpty(filter) && !string.IsNullOrEmpty(filter_by) && !string.IsNullOrEmpty(search))
                {
                    conn.Open();
                    //                    command.CommandText = @"SELECT b.req_id,b.req_fromcity, fc.city_name AS from_city,b.req_tocity, tc.city_name AS to_city, b.req_client,cln.clnt_name,b.pickup_address, b.delivery_address,b.shipment_type_id,s.shipment_type,b.req_status,ts.status,b.activity_date,b.activity_time,b.pickup_email, b.remarks, b.reason, b.user_id,b.lut
                    //                                                                        FROM lcs_billing.topayrequest b
                    //                                                                        INNER JOIN lcs_billing.shipment_codes s ON b.shipment_type_id = s.shipment_code_id
                    //                                                                        INNER JOIN lcs.city fc ON b.req_fromcity = fc.city_id
                    //                                                                        INNER JOIN lcs_billing.client cln ON b.req_client = cln.clnt_id AND cln.city_id = b.req_fromcity
                    //                                                                        INNER JOIN lcs.city tc ON b.req_tocity = tc.city_id
                    //                                                                        INNER JOIN lcs_billing.topay_status ts on b.req_status = ts.req_status
                    //                                                                        WHERE b.req_status = 3 and (" + filter + " = '" + filter_by + "') and  (fc.city_name like '%" + search + "%' or tc.city_name  like '%" + search + "%' or cln.clnt_name  like '%" + search + "%' or b.pickup_address  like '%" + search + "%' or b.delivery_address  like '%" + search + "%' or s.shipment_type  like '%" + search + "%' or ts.status  like '%" + search + "%'  or b.activity_date  like '%" + search + "%'  or b.remarks  like '%" + search + "%'  or b.reason like '%" + search + "%'  or b.user_id  like '%" + search + "%') ORDER BY b.activity_date DESC ";



                    command.CommandText = @"SELECT tp.srno,
                    tp.req_id,
                    tr.req_status,
                    tp.reason,
                    tp.activity AS modify_date,
                    tp.user_id AS modify_by,
                    tr.req_fromcity,
                    fc.city_name AS from_city,
                    tr.req_tocity,
                    tc.city_name AS to_city,
                    tr.pickup_email,
                    tr.req_client,
                    cln.clnt_name,
                    tr.pickup_address,
                    tr.delivery_address,
                    tr.remarks,
                    tr.shipment_type_id,
                    s.shipment_type,
                    tr.activity_date AS create_date,
                    tr.activity_time AS create_time,
                    tr.user_id AS created_by
                    FROM lcs_billing.topay_pending tp
                    INNER JOIN lcs_billing.topayrequest tr ON tr.req_id = tp.req_id
                    INNER JOIN lcs.city fc ON tr.req_fromcity = fc.city_id
                    INNER JOIN lcs.city tc ON tr.req_tocity = tc.city_id
                    INNER JOIN lcs_billing.client cln ON tr.req_client = cln.clnt_id AND cln.city_id = tr.req_fromcity
                    INNER JOIN lcs_billing.shipment_codes s ON tr.shipment_type_id = s.shipment_code_id 
                    WHERE  (" + filter + " = '" + filter_by + "') and  (fc.city_name like '%" + search + "%' or tc.city_name  like '%" + search + "%'   or tp.activity  like '%" + search + "%' or tr.activity_date  like '%" + search + "%') ORDER BY tp.activity DESC ";

                }
                else if (!string.IsNullOrEmpty(filter) && !string.IsNullOrEmpty(filter_by) && string.IsNullOrEmpty(search))
                {
                    conn.Open();
                    //                    command.CommandText = @"SELECT b.req_id,b.req_fromcity, fc.city_name AS from_city,b.req_tocity, tc.city_name AS to_city, b.req_client,cln.clnt_name,b.pickup_address, b.delivery_address,b.shipment_type_id,s.shipment_type,b.req_status,ts.status,b.activity_date,b.activity_time,b.pickup_email, b.remarks, b.reason, b.user_id,b.lut
                    //                                                                        FROM lcs_billing.topayrequest b
                    //                                                                        INNER JOIN lcs_billing.shipment_codes s ON b.shipment_type_id = s.shipment_code_id
                    //                                                                        INNER JOIN lcs.city fc ON b.req_fromcity = fc.city_id
                    //                                                                        INNER JOIN lcs_billing.client cln ON b.req_client = cln.clnt_id AND cln.city_id = b.req_fromcity
                    //                                                                        INNER JOIN lcs.city tc ON b.req_tocity = tc.city_id
                    //                                                                        INNER JOIN lcs_billing.topay_status ts on b.req_status = ts.req_status
                    //                                                                        WHERE b.req_status = 3 and (" + filter + " = '" + filter_by + "') ORDER BY b.activity_date DESC ";
                    command.CommandText = @"SELECT tp.srno,
                    tp.req_id,
                    tr.req_status,
                    tp.reason,
                    tp.activity AS modify_date,
                    tp.user_id AS modify_by,
                    tr.req_fromcity,
                    fc.city_name AS from_city,
                    tr.req_tocity,
                    tc.city_name AS to_city,
                    tr.pickup_email,
                    tr.req_client,
                    cln.clnt_name,
                    tr.pickup_address,
                    tr.delivery_address,
                    tr.remarks,
                    tr.shipment_type_id,
                    s.shipment_type,
                    tr.activity_date AS create_date,
                    tr.activity_time AS create_time,
                    tr.user_id AS created_by
                    FROM lcs_billing.topay_pending tp
                    INNER JOIN lcs_billing.topayrequest tr ON tr.req_id = tp.req_id
                    INNER JOIN lcs.city fc ON tr.req_fromcity = fc.city_id
                    INNER JOIN lcs.city tc ON tr.req_tocity = tc.city_id
                    INNER JOIN lcs_billing.client cln ON tr.req_client = cln.clnt_id AND cln.city_id = tr.req_fromcity
                    INNER JOIN lcs_billing.shipment_codes s ON tr.shipment_type_id = s.shipment_code_id 
                    WHERE  (" + filter + " = '" + filter_by + "') ORDER BY  tp.activity  DESC ";

                }
                else if (string.IsNullOrEmpty(filter) && string.IsNullOrEmpty(filter_by) && !string.IsNullOrEmpty(search))
                {
                    conn.Open();
                    //                    command.CommandText = @"SELECT b.req_id,b.req_fromcity, fc.city_name AS from_city,b.req_tocity, tc.city_name AS to_city, b.req_client,cln.clnt_name,b.pickup_address, b.delivery_address,b.shipment_type_id,s.shipment_type,b.req_status,ts.status,b.activity_date,b.activity_time,b.pickup_email, b.remarks, b.reason, b.user_id,b.lut
                    //                                                                        FROM lcs_billing.topayrequest b
                    //                                                                        INNER JOIN lcs_billing.shipment_codes s ON b.shipment_type_id = s.shipment_code_id
                    //                                                                        INNER JOIN lcs.city fc ON b.req_fromcity = fc.city_id
                    //                                                                        INNER JOIN lcs_billing.client cln ON b.req_client = cln.clnt_id  AND cln.city_id = b.req_fromcity
                    //                                                                        INNER JOIN lcs.city tc ON b.req_tocity = tc.city_id
                    //                                                                        INNER JOIN lcs_billing.topay_status ts on b.req_status = ts.req_status
                    //                                                                        WHERE b.req_status = 3 and  (fc.city_name like '%" + search + "%' or tc.city_name  like '%" + search + "%' or cln.clnt_name  like '%" + search + "%' or b.pickup_address  like '%" + search + "%' or b.delivery_address  like '%" + search + "%' or s.shipment_type  like '%" + search + "%' or ts.status  like '%" + search + "%'  or b.activity_date  like '%" + search + "%'  or b.remarks  like '%" + search + "%'  or b.reason like '%" + search + "%'  or b.user_id  like '%" + search + "%') ORDER BY b.activity_date DESC ";

                    command.CommandText = @"SELECT tp.srno,
                    tp.req_id,
                    tr.req_status,
                    tp.reason,
                    tp.activity AS modify_date,
                    tp.user_id AS modify_by,
                    tr.req_fromcity,
                    fc.city_name AS from_city,
                    tr.req_tocity,
                    tc.city_name AS to_city,
                    tr.pickup_email,
                    tr.req_client,
                    cln.clnt_name,
                    tr.pickup_address,
                    tr.delivery_address,
                    tr.remarks,
                    tr.shipment_type_id,
                    s.shipment_type,
                    tr.activity_date AS create_date,
                    tr.activity_time AS create_time,
                    tr.user_id AS created_by
                    FROM lcs_billing.topay_pending tp
                    INNER JOIN lcs_billing.topayrequest tr ON tr.req_id = tp.req_id
                    INNER JOIN lcs.city fc ON tr.req_fromcity = fc.city_id
                    INNER JOIN lcs.city tc ON tr.req_tocity = tc.city_id
                    INNER JOIN lcs_billing.client cln ON tr.req_client = cln.clnt_id AND cln.city_id = tr.req_fromcity
                    INNER JOIN lcs_billing.shipment_codes s ON tr.shipment_type_id = s.shipment_code_id 
                    WHERE (fc.city_name like '%" + search + "%' or tc.city_name  like '%" + search + "%'   or tp.activity  like '%" + search + "%' or tr.activity_date  like '%" + search + "%') ORDER BY tp.activity DESC ";
                }
                else
                {
                    conn.Open();
                    //                    command.CommandText = @"SELECT b.req_id,b.req_fromcity, fc.city_name AS from_city,b.req_tocity, tc.city_name AS to_city, b.req_client,cln.clnt_name,b.pickup_address, b.delivery_address,b.shipment_type_id,s.shipment_type,b.req_status,ts.status,b.activity_date,b.activity_time,b.pickup_email, b.remarks, b.reason, b.user_id,b.lut
                    //                                                                        FROM lcs_billing.topayrequest b
                    //                                                                        INNER JOIN lcs_billing.shipment_codes s ON b.shipment_type_id = s.shipment_code_id
                    //                                                                        INNER JOIN lcs.city fc ON b.req_fromcity = fc.city_id
                    //                                                                        INNER JOIN lcs_billing.client cln ON b.req_client = cln.clnt_id  AND cln.city_id = b.req_fromcity
                    //                                                                        INNER JOIN lcs.city tc ON b.req_tocity = tc.city_id
                    //                                                                        INNER JOIN lcs_billing.topay_status ts on b.req_status = ts.req_status
                    //                                                                        WHERE b.req_status = 3  ORDER BY b.activity_date DESC ";
                    command.CommandText = @"SELECT tp.srno,
                    tp.req_id,
                    tr.req_status,
                    tp.reason,
                    tp.activity AS modify_date,
                    tp.user_id AS modify_by,
                    tr.req_fromcity,
                    fc.city_name AS from_city,
                    tr.req_tocity,
                    tc.city_name AS to_city,
                    tr.pickup_email,
                    tr.req_client,
                    cln.clnt_name,
                    tr.pickup_address,
                    tr.delivery_address,
                    tr.remarks,
                    tr.shipment_type_id,
                    s.shipment_type,
                    tr.activity_date AS create_date,
                    tr.activity_time AS create_time,
                    tr.user_id AS created_by
                    FROM lcs_billing.topay_pending tp
                    INNER JOIN lcs_billing.topayrequest tr ON tr.req_id = tp.req_id
                    INNER JOIN lcs.city fc ON tr.req_fromcity = fc.city_id
                    INNER JOIN lcs.city tc ON tr.req_tocity = tc.city_id
                    INNER JOIN lcs_billing.client cln ON tr.req_client = cln.clnt_id AND cln.city_id = tr.req_fromcity
                    INNER JOIN lcs_billing.shipment_codes s ON tr.shipment_type_id = s.shipment_code_id ";
                }


                MySqlDataReader dr = command.ExecuteReader();

                List<ToPay> lstTopay = new List<ToPay>();

                while (dr.Read())
                {
                    ToPay tp = new ToPay();

                    tp.Srno = dr["srno"].ToString();
                    tp.Req_Id = dr["req_id"].ToString();
                    tp.Reason = dr["reason"].ToString();
                    DateTime mdf_dt = Convert.ToDateTime(dr["modify_date"].ToString());
                    tp.Modify_Date = mdf_dt.ToString("yyyy-MM-dd HH:mm:ss");
                    tp.Modify_By = dr["modify_by"].ToString();
                    tp.Req_FromCity = dr["req_fromcity"].ToString();
                    tp.From_City = dr["from_city"].ToString();
                    tp.Req_ToCity = dr["req_tocity"].ToString();
                    tp.To_City = dr["to_city"].ToString();
                    tp.Pickup_Email = dr["pickup_email"].ToString();
                    tp.Req_Client = dr["req_client"].ToString();
                    tp.Client_Name = dr["clnt_name"].ToString();
                    tp.PickUp_Address = dr["pickup_address"].ToString();
                    tp.Delivery_Address = dr["delivery_address"].ToString();
                    tp.Remarks = dr["remarks"].ToString();
                    tp.Shipment_Type = dr["shipment_type"].ToString();
                    DateTime req_dt = Convert.ToDateTime(dr["create_date"].ToString());
                    tp.Create_Date = req_dt.ToString("yyyy-MM-dd");
                    tp.Create_Time = dr["create_time"].ToString();
                    tp.Create_By = dr["created_by"].ToString();
                    //tp.User_Name = dr["user_name"].ToString();
                    //tp.User_Email = dr["user_email"].ToString();

                    lstTopay.Add(tp);

                }


                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);

                return lstTopay;

            }
            catch (Exception ex)
            {
                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);
                throw ex;
            }

        }

        public List<ToPay> getDeletedTopayList(string filter, string filter_by, string search)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                //    command.CommandText = "select * from leopards.city WHERE city_id = parent_id and city_short_code<>'' and city_short_code<>'zz' order by City_Name";
                //command.CommandText = "select c.city_id,city_name,role_id from leopards.city c left join lcs_int.role_cities r on (c.city_id=r.city_id and r.role_id=@id) " +
                //"WHERE c.city_id = parent_id and city_short_code<>'' and city_short_code<>'zz' " +
                //"order by role_id desc,city_name ;";

                command.CommandText = @"SELECT b.req_id,b.req_fromcity, fc.city_name AS from_city,b.req_tocity, tc.city_name AS to_city, b.req_client,cln.clnt_name,b.pickup_address, b.delivery_address,b.shipment_type_id,s.shipment_type,b.req_status,ts.status,b.activity_date,b.activity_time,b.pickup_email, b.remarks, b.reason, b.user_id,b.lut
                                                                        FROM lcs_billing.topayrequest b
                                                                        INNER JOIN lcs_billing.shipment_codes s ON b.shipment_type_id = s.shipment_code_id
                                                                        INNER JOIN lcs.city fc ON b.req_fromcity = fc.city_id
                                                                        INNER JOIN lcs_billing.client cln ON b.req_client = cln.clnt_id
                                                                        AND cln.city_id = b.req_fromcity
                                                                        INNER JOIN lcs.city tc ON b.req_tocity = tc.city_id
                                                                        WHERE b.req_status = 0
                                                                        ORDER BY b.activity_date DESC ";


                MySqlDataReader dr = command.ExecuteReader();

                List<ToPay> lstTopay = new List<ToPay>();

                while (dr.Read())
                {
                    ToPay tp = new ToPay();

                    tp.Req_Id = dr["req_id"].ToString();
                    tp.Req_FromCity = dr["req_fromcity"].ToString();
                    tp.From_City = dr["from_city"].ToString();
                    tp.Req_ToCity = dr["req_tocity"].ToString();
                    tp.To_City = dr["to_city"].ToString();
                    tp.Req_Client = dr["req_client"].ToString();
                    tp.Client_Name = dr["clnt_name"].ToString();
                    tp.PickUp_Address = dr["pickup_address"].ToString();
                    tp.Delivery_Address = dr["delivery_address"].ToString();
                    tp.Shipment_Type = dr["shipment_type"].ToString();
                    DateTime req_dt = Convert.ToDateTime(dr["activity_date"].ToString());
                    tp.Activity_Date = req_dt.ToString("yyyy-MM-dd");
                    tp.Activity_Time = dr["activity_time"].ToString();
                    tp.Pickup_Email = dr["pickup_email"].ToString();
                    tp.Remarks = dr["remarks"].ToString();
                    tp.Reason = dr["reason"].ToString();
                    tp.Status = dr["status"].ToString();
                    tp.User_Id = dr["user_id"].ToString();
                    //tp.User_Name = dr["user_name"].ToString();
                    //tp.User_Email = dr["user_email"].ToString();

                    lstTopay.Add(tp);

                }


                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);

                return lstTopay;

            }
            catch (Exception ex)
            {
                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);
                throw ex;
            }

        }



        public List<ToPay> getTopayBillingList(string filter, string filter_by, string search, string date_from, string date_to)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            //var offset = (pageSize * pageNo) - pageSize;
            ////var limt = offset + visible;
            ////var pageSize = visible;
            //int totalRows = 0;

            try
            {
                //if (!string.IsNullOrEmpty(date_from) && !string.IsNullOrEmpty(date_from)) //with date parameteres
                //{
                conn.Open();

                if (!string.IsNullOrEmpty(filter) && !string.IsNullOrEmpty(filter_by) && !string.IsNullOrEmpty(search))
                {
                    //                        command.CommandText = @"SELECT  Station_id as req_fromcity, st.city_name as from_city, pickup_city as pickup_cityid,pup.city_name as pickup_city, dest_City_id, dest.city_name as destination,
                    //                        cn_number, Billing_Type, no_of_pieces, weight, billing_date, billing_time, client_id,cln.clnt_name, shipment_type_id,s.shipment_type, activity_date, activity_time, remarks, req_id,
                    //                        extra_charges, tb.User_id, tb.lut
                    //                        FROM lcs_billing.topaybilling tb
                    //                        INNER JOIN lcs_billing.shipment_codes s ON tb.shipment_type_id = s.shipment_code_id
                    //                        INNER JOIN lcs.city st ON tb.station_id = st.city_id
                    //                        INNER JOIN lcs.city dest ON tb.dest_city_id = dest.city_id
                    //                        INNER JOIN lcs.city pup ON tb.pickup_city = pup.city_id
                    //                        INNER JOIN lcs_billing.client cln ON tb.client_id = cln.clnt_id  AND cln.city_id = tb.station_id 
                    //                        WHERE  (" + filter + " = '" + filter_by + "') and (billing_date between '" + date_from + "' and '" + date_to + "') and  (cn_number '%" + search + "%' or st.city_name like '%" + search + "%' or pup.city_name  like '%" + search + "%'  or dest.city_name  like '%" + search + "%'  or cln.clnt_name like '%" + search + "%'  or  billing_date  like '%" + search + "%') ORDER BY billing_date desc, activity_date desc LIMIT " + pageSize + " OFFSET " + offset;

                    command.CommandText = @"SELECT  Station_id as req_fromcity, st.city_name as from_city, pickup_city as pickup_cityid,pup.city_name as pickup_city, dest_City_id, dest.city_name as destination,
                        cn_number, Billing_Type, no_of_pieces, weight, billing_date, billing_time, client_id,cln.clnt_name, tb.shipment_type_id,s.shipment_type, tb.activity_date, tb.activity_time, tb.remarks, tb.req_id,
                        extra_charges, tb.User_id, tb.lut,tr.pickup_address,tr.delivery_address
                        FROM lcs_billing.topaybilling tb
                        INNER JOIN lcs_billing.shipment_codes s ON tb.shipment_type_id = s.shipment_code_id
                        INNER JOIN lcs.city st ON tb.station_id = st.city_id
                        INNER JOIN lcs.city dest ON tb.dest_city_id = dest.city_id
                        INNER JOIN lcs.city pup ON tb.pickup_city = pup.city_id
                        INNER JOIN lcs_billing.topayrequest tr ON tb.req_id = tr.req_id
                        LEFT JOIN lcs_billing.client cln ON tb.client_id = cln.clnt_id  AND cln.city_id = tb.station_id 
                        WHERE  (tb." + filter + " = '" + filter_by + "') and (tb.billing_date between '" + date_from + "' and '" + date_to + "') and  (cn_number '%" + search + "%' or st.city_name like '%" + search + "%' or pup.city_name  like '%" + search + "%'  or dest.city_name  like '%" + search + "%'  or cln.clnt_name like '%" + search + "%'  or  billing_date  like '%" + search + "%') GROUP BY tb.cn_number ORDER BY timestamp(tb.activity_date, tb.activity_time) desc,  tb.req_id";

                }
                else if (!string.IsNullOrEmpty(filter) && !string.IsNullOrEmpty(filter_by) && !string.IsNullOrEmpty(search))
                {
                    //                        command.CommandText = @"SELECT  Station_id as req_fromcity, st.city_name as from_city, pickup_city as pickup_cityid,pup.city_name as pickup_city, dest_City_id, dest.city_name as destination,
                    //                        cn_number, Billing_Type, no_of_pieces, weight, billing_date, billing_time, client_id,cln.clnt_name, shipment_type_id,s.shipment_type, activity_date, activity_time, remarks, req_id,
                    //                        extra_charges, tb.User_id, tb.lut
                    //                        FROM lcs_billing.topaybilling tb
                    //                        INNER JOIN lcs_billing.shipment_codes s ON tb.shipment_type_id = s.shipment_code_id
                    //                        INNER JOIN lcs.city st ON tb.station_id = st.city_id
                    //                        INNER JOIN lcs.city dest ON tb.dest_city_id = dest.city_id
                    //                        INNER JOIN lcs.city pup ON tb.pickup_city = pup.city_id
                    //                        INNER JOIN lcs_billing.client cln ON tb.client_id = cln.clnt_id  AND cln.city_id = tb.station_id 
                    //                        WHERE  (" + filter + " = '" + filter_by + "')  and (billing_date between '" + date_from + "' and '" + date_to + "')  and  (cn_number '%" + search + "%' or st.city_name like '%" + search + "%' or pup.city_name  like '%" + search + "%'  or dest.city_name  like '%" + search + "%'  or cln.clnt_name like '%" + search + "%'  or  billing_date  like '%" + search + "%') ORDER BY billing_date desc, activity_date desc LIMIT " + pageSize + " OFFSET " + offset;

                    command.CommandText = @"SELECT  Station_id as req_fromcity, st.city_name as from_city, pickup_city as pickup_cityid,pup.city_name as pickup_city, dest_City_id, dest.city_name as destination,
                        cn_number, Billing_Type, no_of_pieces, weight, billing_date, billing_time, client_id,cln.clnt_name, tb.shipment_type_id,s.shipment_type, tb.activity_date, tb.activity_time, tb.remarks, tb.req_id,
                        extra_charges, tb.User_id, tb.lut,tr.pickup_address,tr.delivery_address
                        FROM lcs_billing.topaybilling tb
                        INNER JOIN lcs_billing.shipment_codes s ON tb.shipment_type_id = s.shipment_code_id
                        INNER JOIN lcs.city st ON tb.station_id = st.city_id
                        INNER JOIN lcs.city dest ON tb.dest_city_id = dest.city_id
                        INNER JOIN lcs.city pup ON tb.pickup_city = pup.city_id
                        INNER JOIN lcs_billing.topayrequest tr ON tb.req_id = tr.req_id
                        LEFT JOIN lcs_billing.client cln ON tb.client_id = cln.clnt_id  AND cln.city_id = tb.station_id 
                        WHERE  (tb." + filter + " = '" + filter_by + "')  and (tb.billing_date between '" + date_from + "' and '" + date_to + "')  and  (cn_number '%" + search + "%' or st.city_name like '%" + search + "%' or pup.city_name  like '%" + search + "%'  or dest.city_name  like '%" + search + "%'  or cln.clnt_name like '%" + search + "%'  or  billing_date  like '%" + search + "%') GROUP BY tb.cn_number ORDER BY timestamp(tb.activity_date, tb.activity_time) desc,  tb.req_id";


                }
                else if (!string.IsNullOrEmpty(filter) && !string.IsNullOrEmpty(filter_by) && string.IsNullOrEmpty(search))
                {
                    //                        command.CommandText = @"SELECT  Station_id as req_fromcity, st.city_name as from_city, pickup_city as pickup_cityid,pup.city_name as pickup_city, dest_City_id, dest.city_name as destination,
                    //                        cn_number, Billing_Type, no_of_pieces, weight, billing_date, billing_time, client_id,cln.clnt_name, shipment_type_id,s.shipment_type, activity_date, activity_time, remarks, req_id,
                    //                        extra_charges, tb.User_id, tb.lut
                    //                        FROM lcs_billing.topaybilling tb
                    //                        INNER JOIN lcs_billing.shipment_codes s ON tb.shipment_type_id = s.shipment_code_id
                    //                        INNER JOIN lcs.city st ON tb.station_id = st.city_id
                    //                        INNER JOIN lcs.city dest ON tb.dest_city_id = dest.city_id
                    //                        INNER JOIN lcs.city pup ON tb.pickup_city = pup.city_id
                    //                        INNER JOIN lcs_billing.client cln ON tb.client_id = cln.clnt_id  AND cln.city_id = tb.station_id 
                    //                        WHERE  (" + filter + " = '" + filter_by + "')  and (billing_date between '" + date_from + "' and '" + date_to + "')  ORDER BY  billing_date desc,  activity_date desc LIMIT " + pageSize + " OFFSET " + offset;

                    command.CommandText = @"SELECT  Station_id as req_fromcity, st.city_name as from_city, pickup_city as pickup_cityid,pup.city_name as pickup_city, dest_City_id, dest.city_name as destination,
                        cn_number, Billing_Type, no_of_pieces, weight, billing_date, billing_time, client_id,cln.clnt_name, tb.shipment_type_id,s.shipment_type, tb.activity_date, tb.activity_time, tb.remarks, tb.req_id,
                        extra_charges, tb.User_id, tb.lut,tr.pickup_address,tr.delivery_address
                        FROM lcs_billing.topaybilling tb
                        INNER JOIN lcs_billing.shipment_codes s ON tb.shipment_type_id = s.shipment_code_id
                        INNER JOIN lcs.city st ON tb.station_id = st.city_id
                        INNER JOIN lcs.city dest ON tb.dest_city_id = dest.city_id
                        INNER JOIN lcs.city pup ON tb.pickup_city = pup.city_id
                        INNER JOIN lcs_billing.topayrequest tr ON tb.req_id = tr.req_id
                        LEFT JOIN lcs_billing.client cln ON tb.client_id = cln.clnt_id  AND cln.city_id = tb.station_id 
                        WHERE  (tb." + filter + " = '" + filter_by + "')  and (tb.billing_date between '" + date_from + "' and '" + date_to + "')  GROUP BY tb.cn_number ORDER BY timestamp(tb.activity_date, tb.activity_time) desc,  tb.req_id";

                }
                else if (string.IsNullOrEmpty(filter) && string.IsNullOrEmpty(filter_by) && !string.IsNullOrEmpty(search))
                {
                    //                        command.CommandText = @"SELECT  Station_id as req_fromcity, st.city_name as from_city, pickup_city as pickup_cityid,pup.city_name as pickup_city, dest_City_id, dest.city_name as destination,
                    //                        cn_number, Billing_Type, no_of_pieces, weight, billing_date, billing_time, client_id,cln.clnt_name, shipment_type_id,s.shipment_type, activity_date, activity_time, remarks, req_id,
                    //                        extra_charges, tb.User_id, tb.lut
                    //                        FROM lcs_billing.topaybilling tb
                    //                        INNER JOIN lcs_billing.shipment_codes s ON tb.shipment_type_id = s.shipment_code_id
                    //                        INNER JOIN lcs.city st ON tb.station_id = st.city_id
                    //                        INNER JOIN lcs.city dest ON tb.dest_city_id = dest.city_id
                    //                        INNER JOIN lcs.city pup ON tb.pickup_city = pup.city_id
                    //                        INNER JOIN lcs_billing.client cln ON tb.client_id = cln.clnt_id  AND cln.city_id = tb.station_id 
                    //                        WHERE  (billing_date between '" + date_from + "' and '" + date_to + "') and (cn_number '%" + search + "%' or st.city_name like '%" + search + "%' or pup.city_name  like '%" + search + "%'  or dest.city_name  like '%" + search + "%'  or  cln.clnt_name like '%" + search + "%'  or  billing_date  like '%" + search + "%') ORDER BY  billing_date desc,  activity_date desc LIMIT " + pageSize + " OFFSET " + offset;

                    command.CommandText = @"SELECT  Station_id as req_fromcity, st.city_name as from_city, pickup_city as pickup_cityid,pup.city_name as pickup_city, dest_City_id, dest.city_name as destination,
                        cn_number, Billing_Type, no_of_pieces, weight, billing_date, billing_time, client_id,cln.clnt_name, tb.shipment_type_id,s.shipment_type, tb.activity_date, tb.activity_time, tb.remarks, tb.req_id,
                        extra_charges, tb.User_id, tb.lut,tr.pickup_address,tr.delivery_address
                        FROM lcs_billing.topaybilling tb
                        INNER JOIN lcs_billing.shipment_codes s ON tb.shipment_type_id = s.shipment_code_id
                        INNER JOIN lcs.city st ON tb.station_id = st.city_id
                        INNER JOIN lcs.city dest ON tb.dest_city_id = dest.city_id
                        INNER JOIN lcs.city pup ON tb.pickup_city = pup.city_id
                        INNER JOIN lcs_billing.topayrequest tr ON tb.req_id = tr.req_id
                        LEFT JOIN lcs_billing.client cln ON tb.client_id = cln.clnt_id  AND cln.city_id = tb.station_id 
                        WHERE  (tb.billing_date between '" + date_from + "' and '" + date_to + "') and (cn_number '%" + search + "%' or st.city_name like '%" + search + "%' or pup.city_name  like '%" + search + "%'  or dest.city_name  like '%" + search + "%'  or  cln.clnt_name like '%" + search + "%'  or  billing_date  like '%" + search + "%') GROUP BY tb.cn_number ORDER BY timestamp(tb.activity_date, tb.activity_time) desc,  tb.req_id";

                }
                else
                {
                    //                        command.CommandText = @"SELECT (SELECT count(distinct req_id) FROM lcs_billing.topaybilling)as totalrows,req_id,cn_number, Station_id as req_fromcity, st.city_name as from_city, pickup_city as pickup_cityid,pup.city_name as pickup_city, dest_City_id, dest.city_name as destination,
                    //                        count(cn_number) as consignments, sum(no_of_pieces) as no_of_pieces, sum(weight) as weight, sum(extra_charges) as extra_charges,Billing_Type, billing_date, billing_time, client_id,cln.clnt_name, shipment_type_id,
                    //                        s.shipment_type, activity_date, activity_time, remarks, tb.User_id, tb.lut
                    //                        FROM lcs_billing.topaybilling tb
                    //                        INNER JOIN lcs_billing.shipment_codes s ON tb.shipment_type_id = s.shipment_code_id
                    //                        INNER JOIN lcs.city st ON tb.station_id = st.city_id
                    //                        INNER JOIN lcs.city dest ON tb.dest_city_id = dest.city_id
                    //                        INNER JOIN lcs.city pup ON tb.pickup_city = pup.city_id
                    //                        LEFT JOIN lcs_billing.client cln ON tb.client_id = cln.clnt_id  AND cln.city_id = tb.station_id                
                    //                        WHERE (billing_date between '" + date_from + "' and '" + date_to + "')  GROUP BY tb.req_id ORDER BY  billing_date desc,  activity_date desc  LIMIT " + pageSize + " OFFSET " + offset;

                    command.CommandText = @"SELECT (SELECT count(distinct req_id) FROM lcs_billing.topaybilling)as totalrows,tb.req_id,cn_number, Station_id as req_fromcity, st.city_name as from_city, pickup_city as pickup_cityid,pup.city_name as pickup_city, dest_City_id, dest.city_name as destination,
                        count(cn_number) as consignments, sum(no_of_pieces) as no_of_pieces, sum(weight) as weight, sum(extra_charges) as extra_charges,Billing_Type, billing_date, billing_time, client_id,cln.clnt_name, tb.shipment_type_id,
                        s.shipment_type, tb.activity_date, tb.activity_time, tb.remarks, tb.User_id, tb.lut,tr.pickup_address,tr.delivery_address
                        FROM lcs_billing.topaybilling tb
                        INNER JOIN lcs_billing.shipment_codes s ON tb.shipment_type_id = s.shipment_code_id
                        INNER JOIN lcs.city st ON tb.station_id = st.city_id
                        INNER JOIN lcs.city dest ON tb.dest_city_id = dest.city_id
                        INNER JOIN lcs.city pup ON tb.pickup_city = pup.city_id
                        INNER JOIN lcs_billing.topayrequest tr ON tb.req_id = tr.req_id
                        LEFT JOIN lcs_billing.client cln ON tb.client_id = cln.clnt_id  AND cln.city_id = tb.station_id                
                        WHERE (tb.billing_date between '" + date_from + "' and '" + date_to + "')  GROUP BY tb.cn_number ORDER BY timestamp(tb.activity_date, tb.activity_time) desc, tb.req_id";

                }


                MySqlDataReader dr = command.ExecuteReader();
                command.CommandTimeout = 0;

                List<ToPay> lstTopay = new List<ToPay>();

                while (dr.Read())
                {
                    ToPay tp = new ToPay();

                    //req_fromcity, from_city, login_cityid, login_city, dest_City_id, destination, cn_number, Billing_Type, no_of_pieces, weight, billing_date, billing_time,
                    //client_id, clnt_name, shipment_type_id, shipment_type, activity_date, activity_time, remarks, req_id, extra_charges, User_id, lut

                    //tp.Srno = dr["srno"].ToString();
                    tp.Req_Id = dr["req_id"].ToString();
                    tp.CN_Number = dr["cn_number"].ToString();
                    tp.Billing_Type = dr["Billing_Type"].ToString();
                    tp.No_Of_Pieces = dr["no_of_pieces"].ToString();
                    tp.Weight = Convert.ToInt32(dr["weight"].ToString());
                    DateTime billing_dt = Convert.ToDateTime(dr["billing_date"].ToString());
                    tp.Billing_Date = billing_dt.ToString("yyyy-MM-dd");
                    tp.Billing_Time = dr["billing_time"].ToString();
                    tp.Client_Id = dr["client_id"].ToString();
                    tp.Client_Name = dr["clnt_name"].ToString();
                    tp.Shipment_Type_Id = dr["shipment_type_id"].ToString();
                    tp.Shipment_Type = dr["shipment_type"].ToString();
                    tp.Req_FromCity = dr["req_fromcity"].ToString();
                    tp.From_City = dr["from_city"].ToString();
                    tp.Pickup_Cityid = dr["pickup_cityid"].ToString();
                    tp.Station_Id = dr["pickup_cityid"].ToString();
                    tp.Station = dr["pickup_city"].ToString();
                    tp.Dest_City_Id = dr["dest_city_id"].ToString();
                    tp.Destination = dr["destination"].ToString();
                    tp.Remarks = dr["remarks"].ToString();
                    tp.Extra_Charges = dr["extra_charges"].ToString();
                    tp.User_Id = dr["User_id"].ToString();
                    DateTime actv_dt = Convert.ToDateTime(dr["activity_date"].ToString());
                    tp.Activity_Date = actv_dt.ToString("yyyy-MM-dd");
                    tp.Activity_Time = dr["activity_time"].ToString();
                    ////tp.User_Name = dr["user_name"].ToString();
                    ////tp.User_Email = dr["user_email"].ToString();
                    tp.PickUp_Address = dr["pickup_address"].ToString();
                    tp.Delivery_Address = dr["delivery_address"].ToString();

                    lstTopay.Add(tp);

                }


                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);

                return lstTopay;

            }
            catch (Exception ex)
            {
                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);
                throw ex;
            }

        }





        public ToPay getByCNNumber(string cn)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {

                conn.Open();


                command.CommandText = @"SELECT  tr.req_id,tb.cn_number, fr.city_name as From_City, pc.city_name as Pickup_City, er.city_email as from_email, tr.req_client,c.clnt_name,sr.shipment_type as request_shipment,pickup_address,delivery_address,tr.remarks as pickup_remarks,ur.user_name as Request_User,tr.activity_date as Request_Date, tr.activity_time as Request_Time,
dc.city_name as Destination,  ep.city_email as to_email, sp.shipment_type as post_shipment,tb.Billing_Type, tb.no_of_pieces,tb.weight,tb.extra_charges,tb.remarks as post_remarks, tb.activity_date as Post_Date, tb.activity_time as Post_Time,  up.user_name as Post_username
FROM lcs_billing.topaybilling tb
LEFT JOIN lcs_billing.topayrequest tr on tb.req_id = tr.req_id
LEFT JOIN lcs.city fr on fr.city_id = tb.station_id
LEFT JOIN lcs.city pc on pc.city_id = tb.pickup_city
LEFT JOIN lcs.city dc on dc.city_id = tb.dest_city_id
LEFT JOIN lcs_billing.`client` c on (c.clnt_id = tr.req_client and c.city_id = tr.req_fromcity and c.clnt_status_code = 'ACTIVE')
LEFT JOIN lcs_billing.shipment_codes sr on sr.shipment_code_id = tr.shipment_type_id
LEFT JOIN lcs_billing.shipment_codes sp on sp.shipment_code_id = tb.shipment_type_id
LEFT JOIN leopardsadmin.users ur on ur.user_id = tr.User_id
LEFT JOIN leopardsadmin.users up on up.user_id = tb.User_id
LEFT JOIN lcs.city_email er on er.city_id = tb.station_id
LEFT JOIN lcs.city_email ep on ep.city_id = tb.pickup_city
where tb.cn_number = '" + cn + "';";

                MySqlDataReader dr = command.ExecuteReader();
                command.CommandTimeout = 0;

                List<ToPay> lstTopay = new List<ToPay>();

                ToPay tp = new ToPay();

                while (dr.Read())
                {
                    //, , Post_user
                    tp.Req_Id = dr["req_id"].ToString();
                    tp.CN_Number = dr["cn_number"].ToString();
                    tp.From_City = dr["from_city"].ToString();
                    tp.Pickup_City = dr["pickup_city"].ToString();
                    tp.From_Email = dr["From_Email"].ToString();
                    tp.Client_Id = dr["req_client"].ToString();
                    tp.Client_Name = dr["clnt_name"].ToString();
                    tp.Request_Shipment = dr["request_shipment"].ToString();
                    tp.PickUp_Address = dr["pickup_address"].ToString();
                    tp.Delivery_Address = dr["delivery_address"].ToString();
                    tp.Request_Remarks = dr["pickup_remarks"].ToString();
                    tp.Request_Username = dr["Request_User"].ToString();
                    tp.Request_Date = dr["Request_Date"].ToString();
                    tp.Request_Time = dr["Request_Time"].ToString();

                    tp.Destination = dr["destination"].ToString();
                    tp.To_Email = dr["To_Email"].ToString();
                    tp.Post_Shipment = dr["post_shipment"].ToString();
                    tp.Billing_Type = dr["Billing_Type"].ToString();
                    tp.No_Of_Pieces = dr["no_of_pieces"].ToString();
                    tp.Weight = Convert.ToInt32(dr["weight"].ToString());
                    tp.Extra_Charges = dr["extra_charges"].ToString();
                    tp.Post_Username = dr["Post_username"].ToString();
                    tp.Post_Date = dr["Post_Date"].ToString();
                    tp.Post_Time = dr["Post_Time"].ToString();
                    //tp.Srno = dr["srno"].ToString();                                                        

                    lstTopay.Add(tp);

                }


                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);

                return tp;

            }
            catch (Exception ex)
            {
                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);
                throw ex;
            }

        }




        public List<City> getCitiesByUserRole(int userid, int roleid)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();


            try
            {
                conn.Open();

                command.CommandText = "select c.city_id,city_name,r.role_id,r.user_id,zone_name from lcs.city c  left join lcs_int.role_cities r on (cast(c.city_id as UNSIGNED)=r.city_id and r.role_id=@roleid and r.user_id=@userid) " +
                                                                    " WHERE c.city_id = c.zone_id and barcode<>'' and barcode<>'zz' order by zone_name,role_id  desc,city_name";

                command.Parameters.AddWithValue("@userid", userid);
                command.Parameters.AddWithValue("@roleid", roleid);

                MySqlDataReader dr = command.ExecuteReader();

                List<City> lstBooking = new List<City>();
                while (dr.Read())
                {
                    City bk = new City();

                    bk.City_Id = Convert.ToInt32(dr["City_Id"].ToString());
                    bk.City_Name = dr["City_Name"].ToString();
                    bk.City_Short_Code = dr["role_id"].ToString();
                    bk.Leopards_Zone = dr["zone_name"].ToString();


                    lstBooking.Add(bk);

                }


                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);

                return lstBooking;

            }
            catch (Exception ex)
            {
                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);
                throw ex;
            }

        }


        public List<City> getCityEmail(string cityid)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandText = "SELECT e.*,c.city_name FROM lcs.city_email e " +
                                                                   " inner join lcs.city c on e.city_id = c.city_id where e.city_id = " + cityid;

                MySqlDataReader dr = command.ExecuteReader();

                List<City> lstCityEmail = new List<City>();
                while (dr.Read())
                {
                    City bk = new City();

                    bk.CityId = dr["City_Id"].ToString();
                    bk.City_Email = dr["city_email"].ToString();
                    bk.City_Name = dr["city_name"].ToString();

                    lstCityEmail.Add(bk);

                }

                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);

                return lstCityEmail;

            }
            catch (Exception ex)
            {
                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);
                throw ex;
            }

        }


        public List<City> getToPayCities()
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                //skipping 2nd muzaffarbad city (via gujranwala)
                command.CommandText = "SELECT city_id, city_name,zone_name FROM lcs.city  where province!='I' and city_id != '01699' and city_status is not null order by city_name";

                MySqlDataReader dr = command.ExecuteReader();

                List<City> lstCities = new List<City>();
                while (dr.Read())
                {
                    City bk = new City();

                    bk.CityId = dr["City_Id"].ToString();
                    bk.City_Name = dr["City_Name"].ToString();
                    bk.Leopards_Zone = dr["Zone_Name"].ToString();


                    lstCities.Add(bk);

                }


                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);

                return lstCities;

            }
            catch (Exception ex)
            {
                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);
                throw ex;
            }

        }

        public List<Client> getToPayClients(string cityid)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandText = "SELECT clnt_id,concat(clnt_name,'  ',clnt_id) as clnt_name, city_id FROM lcs_billing.client where city_id = '" + cityid + "' and clnt_status_code = 'Active' order by clnt_name ";
                // command.Parameters.AddWithValue("@city_id", cityid);

                MySqlDataReader dr = command.ExecuteReader();

                List<Client> lstClients = new List<Client>();
                while (dr.Read())
                {
                    Client bk = new Client();

                    bk.Clnt_Id = dr["Clnt_Id"].ToString();
                    bk.Clnt_Name = dr["Clnt_Name"].ToString();
                    if (dr["City_Id"].ToString() != "")
                    {
                        bk.City_Id = Convert.ToInt32(dr["City_Id"].ToString());
                    }
                    bk.CityId = dr["City_Id"].ToString();

                    lstClients.Add(bk);

                }


                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);

                return lstClients;

            }
            catch (Exception ex)
            {
                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);
                throw ex;
            }

        }

        public List<City> getToPayResponseCities()
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                //skipping 2nd muzaffarbad city (via gujranwala)
                command.CommandText = @"select * from lcs.city where city_id not like '04%' and city_id  not in  ('00000','99999') and city_name not REGEXP '[A-Za-z].*[0-9]|[0-9].*[A-Za-z]' and city_name not like '%zone' 
                and city_status is not null order by city_name;";

                MySqlDataReader dr = command.ExecuteReader();

                List<City> lstCities = new List<City>();
                while (dr.Read())
                {
                    City bk = new City();

                    bk.CityId = dr["City_Id"].ToString();
                    bk.City_Name = dr["City_Name"].ToString();
                    bk.Leopards_Zone = dr["Zone_Name"].ToString();


                    lstCities.Add(bk);

                }


                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);

                return lstCities;

            }
            catch (Exception ex)
            {
                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);
                throw ex;
            }

        }

        public List<ShipmentType> getAllShipmentsTypes()
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandText = "SELECT * FROM lcs_billing.shipment_codes";

                MySqlDataReader dr = command.ExecuteReader();

                List<ShipmentType> lstShipmentTypes = new List<ShipmentType>();
                while (dr.Read())
                {
                    ShipmentType bk = new ShipmentType();

                    bk.shipment_code_id = Convert.ToInt32(dr["shipment_code_id"].ToString());
                    bk.shipment_type = dr["shipment_type"].ToString();
                    bk.code = dr["code"].ToString();
                    bk.geo_area_type = dr["geo_area_type"].ToString();
                    bk.units = dr["units"].ToString();
                    bk.additional_kg_box = Convert.ToBoolean(dr["additional_kg_box"].ToString());
                    bk.local_rates_apply = Convert.ToBoolean(dr["local_rates_apply"].ToString());
                    bk.rate_calculation = dr["rate_calculation"].ToString();
                    bk.min_kg = Convert.ToBoolean(dr["min_kg"].ToString());


                    lstShipmentTypes.Add(bk);

                }

                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);

                return lstShipmentTypes;

            }
            catch (Exception ex)
            {
                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);
                throw ex;
            }

        }

        public List<ToPay> getBarcode()
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandText = "SELECT city_id,city_name,barcode FROM lcs.city where barcode != '' order by city_id ";

                MySqlDataReader dr = command.ExecuteReader();

                List<ToPay> lst = new List<ToPay>();

                while (dr.Read())
                {
                    ToPay tp = new ToPay();
                    tp.City_Id = dr["city_id"].ToString();
                    tp.City_Name = dr["city_name"].ToString();
                    tp.Barcode = dr["barcode"].ToString();

                    lst.Add(tp);
                }

                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);
                return lst;
            }
            catch (Exception ex)
            {
                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);
                throw ex;
            }

        }

        public List<ToPay> isCNAvailable(string cn)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandText = "SELECT cn_number FROM lcs_billing.temp_topaybilling where cn_number = '" + cn + "' ";

                MySqlDataReader dr = command.ExecuteReader();

                List<ToPay> lst = new List<ToPay>();

                while (dr.Read())
                {
                    ToPay tp = new ToPay();
                    tp.CN_Number = dr["cn_number"].ToString();
                    lst.Add(tp);

                }

                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);
                return lst;
            }
            catch (Exception ex)
            {
                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);
                throw ex;
            }

        }


        //public ToPay getTopayBilling(string cn)
        //{
        //    MySqlConnection conn = new MySqlConnection(globalVariables.connString);
        //    MySqlCommand command = conn.CreateCommand();

        //    try
        //    {
        //        conn.Open();
        //        command.CommandText = "SELECT * FROM lcs_billing.topaybilling where cn_number = '" + cn + "' ";



        //        MySqlDataReader dr = command.ExecuteReader();

        //        ToPay tp = new ToPay();

        //        while (dr.Read())
        //        {
        //            tp.CN_Number = dr["cn_number"].ToString();
        //            tp.Billing_Type = dr["Billing_Type"].ToString();
        //            tp.Pieces = Convert.ToInt32(dr["no_of_pieces"].ToString());
        //            tp.Weight = Convert.ToInt32(dr["weight"].ToString());
        //            if (dr["billing_date"].ToString() != null)
        //            {
        //                DateTime billdate = Convert.ToDateTime(dr["billing_date"].ToString());
        //                tp.Billing_Date = billdate.Date.ToString("yyyy-MM-dd");
        //            }
        //            tp.Billing_Time = dr["weight"].ToString();
        //            tp.Client_Id = dr["client_id"].ToString();
        //            tp.Shipment_Type_Id = dr["shipment_type_id"].ToString();
        //            tp.From_City = dr["Station_id"].ToString();
        //            tp.To_City = dr["dest_City_id"].ToString();
        //            if (dr["activity_date"].ToString() != null)
        //            {
        //                DateTime activity = Convert.ToDateTime(dr["activity_date"].ToString());
        //                tp.Activity_Date = activity.Date.ToString("yyyy-MM-dd");
        //            }
        //            tp.Activity_Time = dr["activity_time"].ToString();
        //            tp.Remarks = dr["remarks"].ToString();
        //            tp.Req_Id = dr["req_id"].ToString();
        //            tp.Pickup_City = dr["pickupcity"].ToString();
        //            tp.User_Id = dr["User_id"].ToString();
        //            tp.Lut = dr["lut"].ToString();


        //        }


        //        conn.Close(); MySqlConnection.ClearPool(conn);

        //        return tp;

        //    }
        //    catch (Exception ex)
        //    {

        //        throw ex;
        //    }

        //}



        public bool deleteTopayRequest(int reqid, string userid)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            int result = 0;
            long lut = (long)(DateTime.Now - new DateTime(1970, 1, 1)).TotalMilliseconds;

            try
            {
                conn.Open();
                command.CommandText = "Update lcs_billing.topayrequest set req_status = 0, user_id= " + userid + ", lut = " + lut + " where req_id = " + reqid;

                result = command.ExecuteNonQuery();
                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);

                if (result <= 0)
                {
                    return false;
                }

                return true;

            }
            catch (Exception ex)
            {
                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);
                throw ex;
            }

        }


        public List<ToPay> getTopayReasons()
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandText = "SELECT reason_id,reason FROM lcs_billing.topayreason t ";

                MySqlDataReader dr = command.ExecuteReader();

                List<ToPay> lst = new List<ToPay>();

                while (dr.Read())
                {
                    ToPay tp = new ToPay();
                    tp.Reason_id = dr["reason_id"].ToString();
                    tp.Reason = dr["reason"].ToString();
                    lst.Add(tp);

                }

                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);
                return lst;
            }
            catch (Exception ex)
            {
                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);
                throw ex;
            }

        }


        //Add Pending Topay requests
        public bool insertPendingRequest(ToPay tp)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();
            int Result = 0;
            long lut = (long)(DateTime.Now - new DateTime(1970, 1, 1)).TotalMilliseconds;
            try
            {
                conn.Open();
                command.CommandText = "INSERT INTO lcs_billing.topay_pending (req_id, req_status, reason, user_id, lut) VALUES ( '" + tp.Req_Id + "',  '" + tp.Req_Status + "',  '" + tp.Reason.ToUpper() + "', '" + tp.User_Id + "',  '" + lut + "') ";

                Result = command.ExecuteNonQuery();

                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);

                if (Result <= 0)
                {
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);
                throw ex;
            }
        }




        //Add Topay Reason
        public bool addNewReason(string reason)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();
            int Result = 0;
            try
            {
                conn.Open();
                command.CommandText = "INSERT INTO lcs_billing.topayreason (reason) VALUES ( '" + reason.ToUpper() + "') ";

                Result = command.ExecuteNonQuery();

                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);

                if (Result <= 0)
                {
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);
                throw ex;
            }
        }

        //Update Topay Reason
        public bool updateReason(string rid, string reason)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();
            int Result = 0;
            try
            {
                conn.Open();
                command.CommandText = "Update lcs_billing.topayreason set reason = '" + reason.ToUpper() + "' where reason_id = '" + rid + "' ";

                Result = command.ExecuteNonQuery();

                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);

                if (Result <= 0)
                {
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);
                throw ex;
            }
        }

        public List<ToPay> exportTopayRequest(string filter, string filterby, string search, string date_from, string date_to)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();


            try
            {
                conn.Open();
                if (date_from != "" && date_to != "")
                {
                    // with date filter
                    if (filter != "" && filterby != "" && search != "")
                    {
                        command.CommandText = "SELECT b.*,s.shipment_type,fc.city_name as from_city, tc.city_name as to_city, cln.clnt_name " +
                                                                " FROM lcs_billing.topayrequest b " +
                                                                " left join lcs_billing.shipment_codes s on b.shipment_type_id = s.shipment_code_id " +
                                                                " left join lcs.city fc on b.req_fromcity = fc.city_id " +
                                                                " left join lcs_billing.client cln on b.req_client = cln.clnt_id and cln.city_id = b.req_fromcity " +
                                                                " left join lcs.city tc on b.req_tocity = tc.city_id " +
                                                                " where  b.req_status = 1  and (b.activity_date between '" + date_from + "' and '" + date_to + "') and (" + filter + " = '" + filterby + "') and (cln.clnt_name like '%" + search + "%' or fc.city_name like '%" + search + "%' or tc.city_name like '%" + search + "%')  order by b.activity_date desc limit 40000";
                    }
                    else if (filter != "" && filterby != "" && search == "")
                    {
                        command.CommandText = "SELECT b.*,s.shipment_type,fc.city_name as from_city, tc.city_name as to_city, cln.clnt_name " +
                                                                " FROM lcs_billing.topayrequest b " +
                                                                " left join lcs_billing.shipment_codes s on b.shipment_type_id = s.shipment_code_id " +
                                                                " left join lcs.city fc on b.req_fromcity = fc.city_id " +
                                                                " left join lcs_billing.client cln on b.req_client = cln.clnt_id and cln.city_id = b.req_fromcity " +
                                                                " left join lcs.city tc on b.req_tocity = tc.city_id " +
                                                                " where  b.req_status = 1  and (b.activity_date between '" + date_from + "' and '" + date_to + "') and (" + filter + " = '" + filterby + "') order by b.activity_date desc  limit 40000";
                    }
                    else if (filter == "" && filterby == "" && search != "")
                    {
                        command.CommandText = "SELECT b.*,s.shipment_type,fc.city_name as from_city, tc.city_name as to_city, cln.clnt_name " +
                                                                " FROM lcs_billing.topayrequest b " +
                                                                " left join lcs_billing.shipment_codes s on b.shipment_type_id = s.shipment_code_id " +
                                                                " left join lcs.city fc on b.req_fromcity = fc.city_id " +
                                                                " left join lcs_billing.client cln on b.req_client = cln.clnt_id and cln.city_id = b.req_fromcity " +
                                                                " left join lcs.city tc on b.req_tocity = tc.city_id " +
                                                                " where  b.req_status = 1  and (b.activity_date between '" + date_from + "' and '" + date_to + "') and (cln.clnt_name like '%" + search + "%' or fc.city_name like '%" + search + "%' or tc.city_name like '%" + search + "%')  order by b.activity_date desc  limit 40000";
                    }
                    else
                    {
                        command.CommandText = "SELECT b.*,s.shipment_type,fc.city_name as from_city, tc.city_name as to_city, cln.clnt_name " +
                                                                " FROM lcs_billing.topayrequest b " +
                                                                " left join lcs_billing.shipment_codes s on b.shipment_type_id = s.shipment_code_id " +
                                                                " left join lcs.city fc on b.req_fromcity = fc.city_id " +
                                                                " left join lcs_billing.client cln on b.req_client = cln.clnt_id and cln.city_id = b.req_fromcity " +
                                                                " left join lcs.city tc on b.req_tocity = tc.city_id " +
                                                                " where  b.req_status = 1  and (b.activity_date between '" + date_from + "' and '" + date_to + "') order by b.activity_date desc  limit 40000";
                    }
                }
                else
                {
                    // without date 
                    if (filter != "" && filterby != "" && search != "")
                    {
                        command.CommandText = "SELECT b.*,s.shipment_type,fc.city_name as from_city, tc.city_name as to_city, cln.clnt_name " +
                                                                " FROM lcs_billing.topayrequest b " +
                                                                " left join lcs_billing.shipment_codes s on b.shipment_type_id = s.shipment_code_id " +
                                                                " left join lcs.city fc on b.req_fromcity = fc.city_id " +
                                                                " left join lcs_billing.client cln on b.req_client = cln.clnt_id and cln.city_id = b.req_fromcity " +
                                                                " left join lcs.city tc on b.req_tocity = tc.city_id " +
                                                                " where  b.req_status = 1  and (" + filter + " = '" + filterby + "') and (cln.clnt_name like '%" + search + "%' or fc.city_name like '%" + search + "%' or tc.city_name like '%" + search + "%')  order by b.activity_date desc  limit 40000";
                    }
                    else if (filter != "" && filterby != "" && search == "")
                    {
                        command.CommandText = "SELECT b.*,s.shipment_type,fc.city_name as from_city, tc.city_name as to_city, cln.clnt_name " +
                                                                " FROM lcs_billing.topayrequest b " +
                                                                " left join lcs_billing.shipment_codes s on b.shipment_type_id = s.shipment_code_id " +
                                                                " left join lcs.city fc on b.req_fromcity = fc.city_id " +
                                                                " left join lcs_billing.client cln on b.req_client = cln.clnt_id and cln.city_id = b.req_fromcity " +
                                                                " left join lcs.city tc on b.req_tocity = tc.city_id " +
                                                                " where  b.req_status = 1  and (" + filter + " = '" + filterby + "') order by b.activity_date desc  limit 40000";
                    }
                    else if (filter == "" && filterby == "" && search != "")
                    {
                        command.CommandText = "SELECT b.*,s.shipment_type,fc.city_name as from_city, tc.city_name as to_city, cln.clnt_name " +
                                                                " FROM lcs_billing.topayrequest b " +
                                                                " left join lcs_billing.shipment_codes s on b.shipment_type_id = s.shipment_code_id " +
                                                                " left join lcs.city fc on b.req_fromcity = fc.city_id " +
                                                                " left join lcs_billing.client cln on b.req_client = cln.clnt_id and cln.city_id = b.req_fromcity " +
                                                                " left join lcs.city tc on b.req_tocity = tc.city_id " +
                                                                " where  b.req_status = 1  and (cln.clnt_name like '%" + search + "%' or fc.city_name like '%" + search + "%' or tc.city_name like '%" + search + "%')  order by b.activity_date desc  limit 40000";
                    }
                    else
                    {
                        command.CommandText = "SELECT b.*,s.shipment_type,fc.city_name as from_city, tc.city_name as to_city, cln.clnt_name " +
                                                                " FROM lcs_billing.topayrequest b " +
                                                                " left join lcs_billing.shipment_codes s on b.shipment_type_id = s.shipment_code_id " +
                                                                " left join lcs.city fc on b.req_fromcity = fc.city_id " +
                                                                " left join lcs_billing.client cln on b.req_client = cln.clnt_id and cln.city_id = b.req_fromcity " +
                                                                " left join lcs.city tc on b.req_tocity = tc.city_id " +
                                                                " where  b.req_status = 1 order by b.activity_date desc  limit 40000";
                    }
                }

                MySqlDataReader dr = command.ExecuteReader();

                List<ToPay> lst = new List<ToPay>();

                while (dr.Read())
                {
                    ToPay tp = new ToPay();
                    tp.Req_Id = dr["req_id"].ToString();
                    tp.From_Cityid = dr["req_fromcity"].ToString();
                    tp.To_Cityid = dr["req_tocity"].ToString();
                    tp.Req_FromCity = dr["from_city"].ToString();
                    tp.Req_Client = dr["clnt_name"].ToString();
                    tp.Req_ToCity = dr["to_city"].ToString();
                    tp.PickUp_Address = dr["pickup_address"].ToString();
                    tp.Delivery_Address = dr["delivery_address"].ToString();
                    tp.Shipment_Type = dr["shipment_type"].ToString();
                    tp.Activity_Date = dr["activity_date"].ToString();
                    tp.Activity_Time = dr["activity_time"].ToString();
                    tp.Remarks = dr["remarks"].ToString();
                    tp.User_Id = dr["user_id"].ToString();
                    lst.Add(tp);

                }

                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);
                return lst;
            }
            catch (Exception ex)
            {
                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);
                throw ex;
            }

        }


        public bool SendMail(string mFrom, List<string> mTo, string mSubject, string mMsg)
        {
            //MailMessage meg = new MailMessage(mFrom, mTo, mSubject, mMsg);
            //SmtpClient mySmtpClient = new SmtpClient("smtp.leopardscourier.com", 587);

            MailMessage meg = new MailMessage();

            foreach (var item in mTo)
            {
                meg.To.Add(item.ToString());
            }

            //meg.CC.Add();
            meg.From = new MailAddress(mFrom);
            meg.Subject = mSubject;
            meg.Body = mMsg;

            SmtpClient mySmtpClient = new SmtpClient("mail.leopardscourier.com", 587);

            try
            {
                mySmtpClient.UseDefaultCredentials = false;
                mySmtpClient.Credentials = new NetworkCredential("update@leopardscourier.com", "NdGV-y2r26E");

                mySmtpClient.Send(meg);

                return (true);

            }
            catch (Exception ex)
            {
                var err = ex.Message;
                return false;
            }
        }



        //Add Topay Email Error log
        public bool addTopayEmailErrorLog(EmailLog em)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();
            int Result = 0;
            try
            {
                conn.Open();
                command.CommandText = @"INSERT INTO lcs_billing.topayemail_log (from_city, to_city, client, email_msg, error_msg, created_by) 
                                                                    VALUES ( ?from_city, ?to_city, ?client, ?msg, ?error,?user)";
                // VALUES ( '" + em.from_city.ToUpper() + "', '" + em.to_city.ToUpper() + "', '" + em.client.ToUpper() + "', '" + em.email_msg.ToUpper() + "', '" + em.error_msg + "', '" + em.created_by + "') ";

                command.Parameters.AddWithValue("?from_city", !string.IsNullOrEmpty(em.from_city) ? em.from_city.ToUpper() : "");
                command.Parameters.AddWithValue("?to_city", !string.IsNullOrEmpty(em.to_city) ? em.to_city.ToUpper() : "");
                command.Parameters.AddWithValue("?client", !string.IsNullOrEmpty(em.client) ? em.client.ToUpper() : "");
                command.Parameters.AddWithValue("?msg", !string.IsNullOrEmpty(em.email_msg) ? em.email_msg : "");
                command.Parameters.AddWithValue("?error", !string.IsNullOrEmpty(em.error_msg) ? em.error_msg : "");
                command.Parameters.AddWithValue("?user", !string.IsNullOrEmpty(em.created_by.ToString()) ? em.from_city.ToString().ToUpper() : "");

                Result = command.ExecuteNonQuery();

                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);

                if (Result <= 0)
                {
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);
                throw ex;
            }
        }



        ///****(Topay request)***/
        //public List<ToPay> getTopayById(int reqid)
        //{
        //    MySqlConnection conn = new MySqlConnection(globalVariables.connString);
        //    MySqlCommand command = conn.CreateCommand();

        //    conn.Open();
        //    try
        //    {
        //        command.CommandText = "SELECT t.* FROM lcs_billing.topayrequest t where t.req_id="+reqid+" ORDER  BY t.req_id ";

        //        MySqlDataReader dr = command.ExecuteReader();

        //        List<ToPay> lstTopay = new List<ToPay>();
        //        while (dr.Read())
        //        {
        //            ToPay bk = new ToPay();

        //            bk.Req_Id = dr["req_id"].ToString();
        //            bk.Req_FromCity = dr["req_fromcity"].ToString();
        //            bk.Req_Client = dr["req_client"].ToString();
        //            bk.Req_ToCity = dr["req_tocity"].ToString();
        //            bk.pickup_address = dr["pickup_address"].ToString();
        //            bk.delivery_address = dr["delivery_address"].ToString();
        //            bk.shipment_type_id = dr["shipment_type_id"].ToString();
        //            bk.req_status = dr["req_status"].ToString();
        //            //bk.activity_date = dr["activity_date"].ToString();
        //            if (dr["activity_date"].ToString() != null)
        //            {
        //                DateTime activity = Convert.ToDateTime(dr["activity_date"].ToString());
        //                bk.activity_date = activity.Date.ToString("yyyy-MM-dd");
        //            }
        //            bk.activity_time = dr["activity_time"].ToString();
        //            bk.pickup_email = dr["pickup_email"].ToString();
        //            bk.remarks = dr["remarks"].ToString();
        //            bk.user_id = dr["user_id"].ToString();
        //            bk.lut = dr["lut"].ToString();               

        //            lstTopay.Add(bk);

        //        }


        //        conn.Close(); MySqlConnection.ClearPool(conn);

        //        return lstTopay;

        //    }
        //    catch (Exception ex)
        //    {

        //        throw ex;
        //    }

        //}


        ///****(Topay request)***/
        //public int totalSearchRows(string filter, string filter_by, string srch, string searchBy, string userid, string roleid, string type)
        //{
        //    MySqlConnection conn = new MySqlConnection(globalVariables.connString);
        //    MySqlCommand command = conn.CreateCommand();

        //    try
        //    {
        //        //var offset = (15 * page) - 15;
        //        //var limt = offset + 15;
        //        //var pageSize = 15;
        //        int totalRows = 0;
        //        conn.Open();

        //        if (type == "request")
        //        {
        //            if (filter != "" && filter_by != "" && srch != "" && searchBy != "")
        //            {
        //                //command.CommandText = "SELECT count(*) as Total_Rows lcs.booking_info where  (status = 'RC' and station_id = '" + cityid + "' ) and (" + filter + " = '" + filter_by + "') and (" + srch + " = '" + searchBy + "')   Order by CN_NUMBER ";
        //                command.CommandText = "SELECT  count(*) as Total_Rows FROM lcs.booking_info b " +
        //                                                                    " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
        //                                                                    " where c.user_id=?userid and c.role_id=?roleid and status = 'RC' and (" + filter + " = '" + filter_by + "') and  (" + srch + " = '" + searchBy + "') " +
        //                                                                    " ORDER  BY cn_number;";

        //                command.Parameters.AddWithValue("?userid", userid);
        //                command.Parameters.AddWithValue("?roleid", roleid);

        //            }
        //            else if (filter != "" && filter_by != "" && srch == "" && searchBy == "")
        //            {
        //                //command.CommandText = "SELECT count(*) as Total_Rows lcs.booking_info where  (status = 'RC' and station_id = '" + cityid + "' ) and (" + filter + " = '" + filter_by + "')  Order by CN_NUMBER ";

        //                command.CommandText = "SELECT  count(*) as Total_Rows FROM lcs.booking_info b " +
        //                                                                    " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
        //                                                                    " where c.user_id=?userid and c.role_id=?roleid and status = 'RC' and (" + filter + " = '" + filter_by + "') " +
        //                                                                    " ORDER  BY cn_number;";

        //                command.Parameters.AddWithValue("?userid", userid);
        //                command.Parameters.AddWithValue("?roleid", roleid);
        //            }
        //            else if (filter == "" && filter_by == "" && srch != "" && searchBy != "")
        //            {
        //                //command.CommandText = "SELECT count(*) as Total_Rows lcs.booking_info where  (status = 'RC' and station_id = '" + cityid + "' ) and (" + srch + " = '" + searchBy + "')  Order by CN_NUMBER ";

        //                command.CommandText = "SELECT  count(*) as Total_Rows FROM lcs.booking_info b " +
        //                                                                    " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
        //                                                                    " where c.user_id=?userid and c.role_id=?roleid and status = 'RC' and (" + srch + " = '" + searchBy + "') " +
        //                                                                    " ORDER  BY cn_number;";

        //                command.Parameters.AddWithValue("?userid", userid);
        //                command.Parameters.AddWithValue("?roleid", roleid);

        //            }
        //            else
        //            {

        //                command.CommandText = "SELECT count(t.req_id) as Total_Rows  FROM lcs_billing.topayrequest t " +
        //                                                                   " INNER JOIN lcs_int.role_cities c ON cast(t.req_fromcity as UNSIGNED) = c.city_id " +
        //                                                                   " INNER JOIN lcs.city fct ON cast(t.req_fromcity  as UNSIGNED) = fct.city_id " +
        //                                                                   " INNER JOIN lcs.city tct ON cast(t.req_tocity  as UNSIGNED) = tct.city_id " +
        //                                                                    " INNER JOIN lcs_billing.client clnt ON t.req_client = clnt.clnt_id " +
        //                                                                   " INNER JOIN leopardsadmin.users u ON t.user_id = u.user_id " +
        //                                                                  " where c.user_id=?userid " +
        //                                                                  " ORDER  BY t.req_id ";
        //                command.Parameters.AddWithValue("?userid", userid);
        //                command.Parameters.AddWithValue("?roleid", roleid);
        //            }
        //        }



        //        MySqlDataReader dr = command.ExecuteReader();
        //        int totalrwos = 0;
        //        //List<ShipmentType> lstShipmentTypes = new List<ShipmentType>();
        //        while (dr.Read())
        //        {
        //            totalrwos = Convert.ToInt32(dr["Total_Rows"].ToString());

        //        }

        //        conn.Close(); MySqlConnection.ClearPool(conn);

        //        return totalrwos;

        //    }
        //    catch (Exception ex)
        //    {

        //        throw ex;
        //    }

        //}


        ///****(Topay request)***/
        //public List<ToPay> filterSearch(string filter, string filter_by, string srch, string searchBy, string userid, string roleid, int page, string type)
        //{
        //    MySqlConnection conn = new MySqlConnection(globalVariables.connString);
        //    MySqlCommand command = conn.CreateCommand();

        //    try
        //    {
        //        var offset = (50 * page) - 50;
        //        var limt = offset + 50;
        //        var pageSize = 50;
        //        int totalRows = 0;
        //        conn.Open();

        //        if (type == "request")
        //        {
        //            if (filter != "" && filter_by != "" && srch != "" && searchBy != "")
        //            {
        //                command.CommandText = "SELECT  b.*,ct.city_name as DestinationCity,u.user_name,u.user_employee_no FROM lcs.booking_info b " +
        //                                                                " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
        //                                                                " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
        //                                                                 " INNER JOIN leopardsadmin.users u ON b.user_id = u.user_id " +
        //                                                                " where c.user_id=?userid and c.role_id=?roleid and status = 'RC'  and (" + filter + " = '" + filter_by + "') and  (" + srch + " = '" + searchBy + "') " +
        //                                                                " ORDER  BY cn_number LIMIT " + pageSize + " OFFSET " + offset;
        //                command.Parameters.AddWithValue("?userid", userid);
        //                command.Parameters.AddWithValue("?roleid", roleid);

        //            }
        //            else if (filter != "" && filter_by != "" && srch == "" && searchBy == "")
        //            {
        //                command.CommandText = "SELECT  b.*,ct.city_name as DestinationCity,u.user_name,u.user_employee_no FROM lcs.booking_info b " +
        //                                                               " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
        //                                                                 " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
        //                                                                  " INNER JOIN leopardsadmin.users u ON b.user_id = u.user_id " +
        //                                                               " where c.user_id=?userid and c.role_id=?roleid and status = 'RC' and (" + filter + " = '" + filter_by + "') " +
        //                                                               " ORDER  BY cn_number LIMIT " + pageSize + " OFFSET " + offset;
        //                command.Parameters.AddWithValue("?userid", userid);
        //                command.Parameters.AddWithValue("?roleid", roleid);

        //            }
        //            else if (filter == "" && filter_by == "" && srch != "" && searchBy != "")
        //            {
        //                command.CommandText = "SELECT  b.*,ct.city_name as DestinationCity,u.user_name,u.user_employee_no FROM lcs.booking_info b " +
        //                                                                  " INNER JOIN lcs_int.role_cities c ON b.station_id = c.city_id " +
        //                                                                     " INNER JOIN leopards.city ct ON b.dest_city_id = ct.city_id " +
        //                                                                      " INNER JOIN leopardsadmin.users u ON b.user_id = u.user_id " +
        //                                                                  " where c.user_id=?userid and c.role_id=?roleid and status = 'RC' and  (" + srch + " = '" + searchBy + "') " +
        //                                                                  " ORDER  BY cn_number LIMIT " + pageSize + " OFFSET " + offset;
        //                command.Parameters.AddWithValue("?userid", userid);
        //                command.Parameters.AddWithValue("?roleid", roleid);

        //            }
        //            else
        //            {
        //                command.CommandText = "SELECT t.*,fct.city_id  as from_cityid,fct.city_name as from_city,tct.city_name as to_city,s.shipment_type,clnt.clnt_id,clnt.clnt_name,u.user_type,u.user_name FROM lcs_billing.topayrequest t " +
        //                                                                    " INNER JOIN lcs_int.role_cities c ON cast(t.req_fromcity as UNSIGNED) = c.city_id " +
        //                                                                    " INNER JOIN lcs.city fct ON cast(t.req_fromcity  as UNSIGNED) = fct.city_id " +
        //                                                                    " INNER JOIN lcs.city tct ON cast(t.req_tocity  as UNSIGNED) = tct.city_id " +
        //                                                                    " INNER JOIN lcs_billing.client clnt ON t.req_client = clnt.clnt_id  and t.req_tocity = cast(clnt.city_id  as UNSIGNED)" +
        //                                                                    " INNER JOIN lcs_billing.shipment_codes s ON t.shipment_type_id = s.shipment_code_id " +
        //                                                                    " INNER JOIN leopardsadmin.users u ON t.user_id = u.user_id " +
        //                                                                   " where c.user_id=?userid " +
        //                                                                   " ORDER  BY t.req_id LIMIT " + pageSize + " OFFSET " + offset;
        //                command.Parameters.AddWithValue("?userid", userid);
        //                command.Parameters.AddWithValue("?roleid", roleid);
        //            }
        //        }


        //        MySqlDataReader dr = command.ExecuteReader();

        //        var count = 1;
        //        int totalrwos = 0;

        //        List<ToPay> lstTopay = new List<ToPay>();
        //        while (dr.Read())
        //        {
        //            ToPay bk = new ToPay();

        //            bk.req_id = dr["req_id"].ToString();
        //            bk.req_fromcity = dr["req_fromcity"].ToString();
        //            bk.req_client = dr["req_client"].ToString();
        //            bk.req_tocity = dr["req_tocity"].ToString();
        //            bk.pickup_address = dr["pickup_address"].ToString();
        //            bk.delivery_address = dr["delivery_address"].ToString();
        //            bk.shipment_type_id = dr["shipment_type_id"].ToString();
        //            bk.shipment_type = dr["shipment_type"].ToString();
        //            bk.req_status = dr["req_status"].ToString();
        //            //bk.activity_date = dr["activity_date"].ToString();
        //            if (dr["activity_date"].ToString() != null)
        //            {
        //                DateTime activity = Convert.ToDateTime(dr["activity_date"].ToString());
        //                bk.activity_date = activity.Date.ToString("yyyy-MM-dd");
        //            }
        //            bk.activity_time = dr["activity_time"].ToString();
        //            bk.pickup_email = dr["pickup_email"].ToString();
        //            bk.remarks = dr["remarks"].ToString();
        //            bk.user_id = dr["user_id"].ToString();
        //            bk.lut = dr["lut"].ToString();
        //            bk.from_cityid = dr["from_cityid"].ToString();
        //            bk.from_city = dr["from_city"].ToString();
        //            bk.to_city = dr["to_city"].ToString();
        //            bk.client_id = dr["clnt_id"].ToString();
        //            bk.client_name = dr["clnt_name"].ToString();
        //            bk.user_type = dr["user_type"].ToString();
        //            bk.user_name = dr["user_name"].ToString();

        //            lstTopay.Add(bk);

        //            totalRows++;
        //        }


        //        conn.Close(); MySqlConnection.ClearPool(conn);

        //        return lstTopay;

        //    }
        //    catch (Exception ex)
        //    {

        //        throw ex;
        //    }

        //}




        public List<ToPay> getTopayBillingRetport(string date_from, string date_to)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandText = @"SELECT a.cn_number,d.zone_name as Requested_Zone,d.city_name as Requested_City,e.city_name as Pickup_City,f.city_name as Destination_City,
                    a.client_id as Posted_Client_id,g.clnt_name as Posted_ClientName,a.no_of_pieces posted_pieces,a.weight posted_weight,a.billing_date pickup_date,
                    h.shipment_type,pickup_address,delivery_address,
                    i.city_name as Billed_city,b.client_id,j.clnt_name,b.no_of_peices as Billed_Pcs,b.weight as billed_weight,k.shipment_type as billed_shipment,amount as billed_amount
                    FROM lcs_billing.TOPAYBILLING A
                    left join lcs_billing.billing_details b on (a.cn_number=b.cn_number and a.station_id=b.station_id and b.is_deleted=0 and amount>1)
                    left join lcs.city i on (b.station_id=i.city_id)
                    left join lcs_billing.client j on (b.client_id=j.clnt_id and b.station_id=j.city_id)
                    left join lcs_billing.shipment_codes k on (b.shipment_type_id=k.shipment_code_id),
                    lcs_billing.topayrequest c,lcs.city d,lcs.city e,lcs.city f,lcs_billing.client g,lcs_billing.shipment_codes h
                    
                    where a.req_id=c.req_id and a.billing_date between '" + date_from + "' and '" + date_to + "' and c.req_fromcity=d.city_id and a.pickup_city=e.city_id and a.dest_city_id=f.city_id " +
                " and a.client_id=g.clnt_id and a.station_id=g.city_id and a.shipment_type_id=h.shipment_code_id ";

                MySqlDataReader dr = command.ExecuteReader();
                command.CommandTimeout = 0;

                List<ToPay> lstTopay = new List<ToPay>();

                while (dr.Read())
                {
                    ToPay tp = new ToPay();
                    tp.CN_Number = dr["CN_Number"].ToString();
                    tp.Zone = dr["Requested_Zone"].ToString();
                    //tp.Req_Id = dr["req_id"].ToString();
                    tp.From_City = dr["Requested_City"].ToString();
                    tp.Pickup_City = dr["Pickup_City"].ToString();
                    tp.Destination = dr["Destination_City"].ToString();
                    tp.Req_Client_Id = dr["Posted_Client_id"].ToString();
                    tp.Req_Client = dr["Posted_ClientName"].ToString();
                    tp.PickUp_Address = dr["pickup_address"].ToString();
                    tp.Delivery_Address = dr["delivery_address"].ToString();
                    tp.Shipment_Type = dr["shipment_type"].ToString();
                    tp.Pieces = Convert.ToInt32(dr["posted_pieces"].ToString());
                    tp.Weight = Convert.ToInt32(dr["posted_weight"].ToString());
                    DateTime pickup_date = Convert.ToDateTime(dr["pickup_date"].ToString());
                    tp.Post_Date = pickup_date.ToString("yyyy-MM-dd");
                    tp.Billing_City = dr["Billed_city"].ToString();
                    tp.Client_Id = dr["client_id"].ToString();
                    tp.Client_Name = dr["clnt_name"].ToString();
                    tp.Billing_Pcs = dr["Billed_Pcs"].ToString();
                    tp.Billing_Wgt = dr["billed_weight"].ToString();
                    tp.Billed_Shipment_Type = dr["billed_shipment"].ToString();
                    tp.Billed_Amount = dr["billed_amount"].ToString();
                    //DateTime req_dt = Convert.ToDateTime(dr["activity_date"].ToString());
                    //tp.Activity_Date = req_dt.ToString("yyyy-MM-dd");
                    //tp.Activity_Time = dr["activity_time"].ToString();
                    //tp.Pickup_Email = dr["pickup_email"].ToString();
                    //tp.Remarks = dr["remarks"].ToString();
                    //tp.Reason = dr["reason"].ToString();
                    //tp.Status = dr["status"].ToString();
                    //tp.User_Id = dr["user_id"].ToString();
                    ////tp.User_Name = dr["user_name"].ToString();
                    ////tp.User_Email = dr["user_email"].ToString();

                    lstTopay.Add(tp);

                }


                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);
                return lstTopay;

            }
            catch (Exception ex)
            {
                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);
                throw ex;
            }

        }





    }
}
