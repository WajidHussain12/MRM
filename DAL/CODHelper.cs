using Dapper;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class CODHelper
    {
        public static string str = globalVariables.ConStrDotNet;

        //        public List<COD> getConcatStatusList()
        //        {

        //            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
        //            MySqlCommand command = conn.CreateCommand();  //new MySqlCommand("insertUser", con)

        //            try
        //            {
        //                conn.Open();
        //                command.CommandText = @"SELECT s.*,
        //                                                                        CONCAT(s.receiver_name, if (s.status <> 'pending', ' / ', ''), s.relation) AS receiver_relation,
        //                                                                        CONCAT(s.deliver_date, '  ', s.deliver_time) AS cod_deliver_datetime,
        //                                                                        CONCAT(s.cod_receive_date, '  ', s.cod_receive_time) AS cod_recv_datetime
        //                                                                        FROM   lcs_db.statuscod s
        //                                                                        order by s.status asc, s.cn_number asc, s.deliver_date desc;";

        //                MySqlDataReader dr = command.ExecuteReader();

        //                List<COD> lst = new List<COD>();

        //                while (dr.Read())
        //                {
        //                    COD s = new COD();
        //                    s.srno = dr["srno"].ToString();
        //                    s.CN_NUMBER = dr["CN_NUMBER"].ToString();
        //                    s.status = dr["status"].ToString();
        //                    s.cod_amount_recv = Convert.ToInt32(dr["cod_amount_recv"].ToString());
        //                    s.deposit_slip_no = dr["deposit_slip_no"].ToString();
        //                    s.user_id = dr["user_id"].ToString();
        //                    s.user = dr["user"].ToString();
        //                    s.user_city = dr["user_city"].ToString();
        //                    s.activity = Convert.ToDateTime(dr["activity"].ToString());
        //                    s.receiver_relation = dr["receiver_relation"].ToString();
        //                    s.cod_deliver_datetime = dr["cod_deliver_datetime"].ToString();
        //                    s.cod_recv_datetime = dr["cod_recv_datetime"].ToString();

        //                    //if (dr["deliver_date"].ToString() != "")
        //                    //{
        //                    //    s.dlvry_dateTime = dr.GetDateTime("deliver_date"); // date time
        //                    //    s.deliver_date = s.dlvry_dateTime.ToString("yyyy-MM-dd"); //date only
        //                    //}
        //                    //s.deliver_time = dr["deliver_time"].ToString();

        //                    //if (dr["cod_receive_date"].ToString() != "")
        //                    //{
        //                    //    //s.cod_receive_date = Convert.ToDateTime(dr["cod_receive_date"].ToString());
        //                    //    s.cod_dateTime = dr.GetDateTime("cod_receive_date"); // date time
        //                    //    s.cod_receive_date = s.cod_dateTime.Value.ToString("yyyy-MM-dd"); //date only
        //                    //}
        //                    //else
        //                    //{
        //                    //    s.cod_receive_date = null;
        //                    //}
        //                    //s.cod_receive_time = dr["cod_receive_time"].ToString();


        //                    lst.Add(s);
        //                }
        //                conn.Close();

        //                return lst;
        //            }
        //            catch (Exception ex)
        //            {

        //                throw ex;
        //            }

        //        }



        public COD getStatusById(int srno)
        {

            MySqlConnection conn = new MySqlConnection(globalVariables.ConStrDotNet);
            MySqlCommand command = conn.CreateCommand();  //new MySqlCommand("insertUser", con)
            try
            {
                conn.Open();
                command.CommandText = @"SELECT * FROM lcs_db.statuscod s where srno= " + srno + ";";

                MySqlDataReader dr = command.ExecuteReader();
                COD s = new COD();

                while (dr.Read())
                {
                    s.srno = dr["srno"].ToString();
                    if (dr["deliver_date"].ToString() != "")
                    {
                        s.dlvry_dateTime = dr.GetDateTime("deliver_date"); // date time
                        s.deliver_date = s.dlvry_dateTime.ToString("yyyy-MM-dd"); //date only
                    }
                    s.deliver_time = dr["deliver_time"].ToString();
                    s.CN_NUMBER = dr["CN_NUMBER"].ToString();
                    s.status = dr["status"].ToString();
                    s.cod_amount_recv = Convert.ToInt32(dr["cod_amount_recv"].ToString());
                    if (dr["cod_receive_date"].ToString() != "")
                    {
                        //s.cod_receive_date = Convert.ToDateTime(dr["cod_receive_date"].ToString());
                        s.cod_dateTime = dr.GetDateTime("cod_receive_date"); // date time
                        s.cod_receive_date = s.cod_dateTime.Value.ToString("yyyy-MM-dd"); //date only
                    }
                    else
                    {
                        s.cod_receive_date = null;
                    }
                    s.cod_receive_time = dr["cod_receive_time"].ToString();
                    s.relation = dr["relation"].ToString();
                    s.receiver_name = dr["receiver_name"].ToString(); //concat result
                    s.deposit_slip_no = dr["deposit_slip_no"].ToString();
                    s.user_id = dr["user_id"].ToString();
                    s.user = dr["user"].ToString();
                    s.user_city = dr["user_city"].ToString();
                    s.activity = dr["activity"].ToString();
                }
                conn.Close();

                return s;
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }



        public List<COD> getStatusList()
        {

            MySqlConnection conn = new MySqlConnection(globalVariables.ConStrDotNet);
            MySqlCommand command = conn.CreateCommand();  //new MySqlCommand("insertUser", con)
            try
            {
                conn.Open();
                command.CommandText = @"SELECT *, CONCAT(s.receiver_name, if (s.status <> 'pending', ' / ', ''), s.relation) AS receiver_relation
                                                                        FROM lcs_db.statuscod s order by status asc, cn_number asc, deliver_date desc;";

                MySqlDataReader dr = command.ExecuteReader();

                List<COD> lst = new List<COD>();

                while (dr.Read())
                {
                    COD s = new COD();
                    s.srno = dr["srno"].ToString();
                    if (dr["deliver_date"].ToString() != "")
                    {
                        s.dlvry_dateTime = dr.GetDateTime("deliver_date"); // date time
                        s.deliver_date = s.dlvry_dateTime.ToString("yyyy-MM-dd"); //date only
                    }
                    s.deliver_time = dr["deliver_time"].ToString();
                    s.CN_NUMBER = dr["CN_NUMBER"].ToString();
                    s.status = dr["status"].ToString();
                    s.cod_amount_recv = Convert.ToInt32(dr["cod_amount_recv"].ToString());
                    if (dr["cod_receive_date"].ToString() != "")
                    {
                        //s.cod_receive_date = Convert.ToDateTime(dr["cod_receive_date"].ToString());
                        s.cod_dateTime = dr.GetDateTime("cod_receive_date"); // date time
                        s.cod_receive_date = s.cod_dateTime.Value.ToString("yyyy-MM-dd"); //date only
                    }
                    else
                    {
                        s.cod_receive_date = null;
                    }

                    s.cod_receive_time = dr["cod_receive_time"].ToString();
                    s.relation = dr["relation"].ToString();
                    s.receiver_name = dr["receiver_name"].ToString();
                    s.receiver_relation = dr["receiver_relation"].ToString(); //concat result
                    s.deposit_slip_no = dr["deposit_slip_no"].ToString();
                    s.user_id = dr["user_id"].ToString();
                    s.user = dr["user"].ToString();
                    s.user_city = dr["user_city"].ToString();
                    s.activity = dr["activity"].ToString();

                    lst.Add(s);
                }
                conn.Close();

                return lst;
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }



        public bool AddStatus(CodStatus s)
        {
            int Result = 0;
            try
            {
                MySqlConnection conn = new MySqlConnection(globalVariables.ConStrDotNet);
                MySqlCommand command = conn.CreateCommand();  //new MySqlCommand("insertUser", con)
                try
                {
                    conn.Open();

                    //command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "insert into lcs_db.statuscod(CN_NUMBER, deliver_date ,deliver_time, status, receiver_name, relation, cod_amount_recv, deposit_slip_no,cod_receive_date,cod_receive_time,user,user_city,activity,user_id)" +
                                                                                                   "values(@cn_number,@deliver_date,@deliver_time, @status, @receiver_name, @relation, @cod_amount_recv, @deposit_slip_no,@cod_receive_date,@cod_receive_time,@user,@user_city,now(),@user_id)";


                    command.Parameters.AddWithValue("@cn_number", s.CN_NUMBER.ToUpper());
                    command.Parameters.AddWithValue("@deliver_date", string.Format("{0:yyyy-MM-dd}", s.deliver_date));
                    command.Parameters.AddWithValue("@deliver_time", string.Format("{0:HH:mm:ss}", s.deliver_time));
                    command.Parameters.AddWithValue("@status", s.status);
                    command.Parameters.AddWithValue("@receiver_name", s.receiver_name.ToUpper());
                    //command.Parameters.AddWithValue("@reason", s.reason);
                    command.Parameters.AddWithValue("@relation", s.receiver_relation);
                    command.Parameters.AddWithValue("@cod_amount_recv", s.cod_amount_recv);
                    command.Parameters.AddWithValue("@cod_receive_date", s.cod_receive_date);
                    command.Parameters.AddWithValue("@cod_receive_time", string.Format("{0:HH:mm:ss}", s.cod_receive_time));
                    command.Parameters.AddWithValue("@deposit_slip_no", s.deposit_slip_no);
                    command.Parameters.AddWithValue("@user", s.user);
                    command.Parameters.AddWithValue("@user_city", s.user_city);
                    command.Parameters.AddWithValue("@user_id", s.user_id);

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

            catch (Exception ex)
            {
                throw ex;
            }
        }



        public String InsertPendingCods(CodStatus s)
        {
            int Result = 0;
            var msg = "";
            bool isDelivered;
            try
            {
                MySqlConnection conn = new MySqlConnection(globalVariables.ConStrDotNet);
                MySqlCommand command = conn.CreateCommand();  //new MySqlCommand("insertUser", con)
                MySqlTransaction trn = null;

                try
                {
                    if (s.CNs.Count > 0)
                    {
                        conn.Open();
                        trn = conn.BeginTransaction();
                        for (int i = 0; i < s.CNs.Count; i++)
                        {
                            command.CommandText = "insert into lcs_db.statuscod(CN_NUMBER, deliver_date ,deliver_time, status, receiver_name, relation, cod_amount_recv, deposit_slip_no,cod_receive_date,cod_receive_time,user,user_city,activity,user_id)" +
                                                                                                     "values(@cn_number,@deliver_date,@deliver_time, @status, @receiver_name, @relation, @cod_amount_recv, @deposit_slip_no,@cod_receive_date,@cod_receive_time,@user,@user_city,now(),@user_id)";

                            command.Parameters.AddWithValue("@cn_number", s.CNs[i]);
                            command.Parameters.AddWithValue("@deliver_date", string.Format("{0:yyyy-MM-dd}", s.deliver_date));
                            command.Parameters.AddWithValue("@deliver_time", string.Format("{0:HH:mm:ss}", s.deliver_time));
                            command.Parameters.AddWithValue("@status", s.status);
                            command.Parameters.AddWithValue("@receiver_name", s.receiver_name);
                            //command.Parameters.AddWithValue("@reason", s.reason);
                            command.Parameters.AddWithValue("@relation", "");
                            command.Parameters.AddWithValue("@cod_amount_recv", s.cod_amount_recv);
                            command.Parameters.AddWithValue("@cod_receive_date", s.cod_receive_date);
                            command.Parameters.AddWithValue("@cod_receive_time", DBNull.Value);
                            command.Parameters.AddWithValue("@deposit_slip_no", s.deposit_slip_no);
                            command.Parameters.AddWithValue("@user", s.user);
                            command.Parameters.AddWithValue("@user_city", s.user_city);
                            command.Parameters.AddWithValue("@user_id", s.user_id);

                            Result = command.ExecuteNonQuery();

                            command.Parameters.Clear();
                        }
                        if (Result > 0)
                        {
                            trn.Commit();
                            conn.Close();
                            msg = "true";
                            return msg;
                        }
                        else
                        {
                            trn.Rollback();
                            conn.Close();
                            msg = "false";
                            return msg;
                        }                     
                    }
                    else
                    {
                        msg = "Enter CN numbers";
                    }
                    return msg;
                }
                catch (Exception ex)
                {
                    return ex.Message;
                }

            }

            catch (Exception ex)
            {
                return ex.Message;
            }
        }


        //public bool UpdateStatus(COD s)
        //{
        //    int Result = 0;
        //    try
        //    {
        //        MySqlConnection conn = new MySqlConnection(globalVariables.connString);
        //        MySqlCommand command = conn.CreateCommand();  //new MySqlCommand("insertUser", con)
        //        try
        //        {
        //            conn.Open();

        //            //command.CommandType = CommandType.StoredProcedure;
        //            command.CommandText = "Update lcs_db.statuscod set CN_NUMBER = '" + s.CN_NUMBER.ToUpper() + "', deliver_date = '" + s.deliver_date + "' ,deliver_time = '"+s.deliver_time+"', status = '"+s.status+"', receiver_name ='"+s.receiver_name+"' , relation = '"+s.relation+"', cod_amount_recv = "+s.cod_amount_recv+", deposit_slip_no = '"+s.deposit_slip_no+"',cod_receive_date = '"+s.cod_receive_date+"',cod_receive_time = '"+s.cod_receive_time+"',user='"+s.user+"',user_city='"+s.user_city+"',activity = now(),user_id = '"+s.user_id+"' " +
        //                                                                "Where srno = "+s.srno+"; ";
        //            //command.Parameters.AddWithValue("@srno", s.srno);
        //            //command.Parameters.AddWithValue("@cn_number", s.CN_NUMBER.ToUpper());
        //            //command.Parameters.AddWithValue("@deliver_date", string.Format("{0:yyyy-MM-dd}", s.deliver_date));
        //            //command.Parameters.AddWithValue("@deliver_time", string.Format("{0:HH:mm:ss}", s.deliver_time));
        //            //command.Parameters.AddWithValue("@status", s.status);
        //            //command.Parameters.AddWithValue("@receiver_name", s.receiver_name.ToUpper());
        //            ////command.Parameters.AddWithValue("@reason", s.reason);
        //            //command.Parameters.AddWithValue("@relation", s.receiver_relation);
        //            //command.Parameters.AddWithValue("@cod_amount_recv", s.cod_amount_recv);
        //            //command.Parameters.AddWithValue("@cod_receive_date", s.cod_receive_date);
        //            //command.Parameters.AddWithValue("@cod_receive_time", string.Format("{0:HH:mm:ss}", s.cod_receive_time));
        //            //command.Parameters.AddWithValue("@deposit_slip_no", s.deposit_slip_no);
        //            //command.Parameters.AddWithValue("@user", s.user);
        //            //command.Parameters.AddWithValue("@user_city", s.user_city);
        //            //command.Parameters.AddWithValue("@user_id", s.user_id);

        //            Result = command.ExecuteNonQuery();

        //            conn.Close();

        //            if (Result <= 0)
        //            {
        //                return false;
        //            }

        //            return true;
        //        }
        //        catch (Exception ex)
        //        {

        //            throw ex;
        //        }


        //    }

        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}


        public String UpdateStatus(COD s)
        {
            int Result = 0;
            bool isDelivered;
            try
            {
                MySqlConnection conn = new MySqlConnection(globalVariables.ConStrDotNet);
                MySqlCommand command = conn.CreateCommand();  //new MySqlCommand("insertUser", con)
                try
                {
                    conn.Open();
                    command.CommandText = "SELECT * FROM lcs_db.statuscod where cn_number = '" + s.CN_NUMBER + "' and status = 'Delivered' ";
                    MySqlDataReader dr = command.ExecuteReader();
                    //while (dr.Read())
                    //{
                    //    cn = Convert.ToInt32(dr[0]);
                    //}
                    if (dr.HasRows)
                    {
                        isDelivered = true;
                    }
                    else
                    {
                        isDelivered = false;
                    }
                    conn.Close();


                    conn.Open();
                    if (isDelivered == true && s.status == "Pending")
                    {
                        return "delivered";
                    }
                    else if (isDelivered == true && s.status == "Delivered")
                    {
                        command.CommandText = "UPDATE lcs_db.statuscod " +
                                                  " SET deliver_date=@deliver_date, deliver_time=@deliver_time,  status = @status,  receiver_name = @receiver_name,  relation = @relation,  cod_amount_recv = @cod_amount_recv,  deposit_slip_no =@deposit_slip_no, cod_receive_date = @cod_receive_date, cod_receive_time=@cod_receive_time, user_id=@user_id, user=@user, user_city = @user_city, activity = NOW() " +
                                                  " Where CN_NUMBER = @cn_number and status = 'Delivered'";

                        command.Parameters.AddWithValue("@cn_number", s.CN_NUMBER);
                        command.Parameters.AddWithValue("@deliver_date", string.Format("{0:yyyy-MM-dd}", s.deliver_date));
                        command.Parameters.AddWithValue("@deliver_time", string.Format("{0:HH:mm:ss}", s.deliver_time));
                        command.Parameters.AddWithValue("@status", s.status);
                        command.Parameters.AddWithValue("@receiver_name", s.receiver_name.ToUpper());
                        command.Parameters.AddWithValue("@relation", s.receiver_relation);
                        command.Parameters.AddWithValue("@cod_amount_recv", s.cod_amount_recv);
                        command.Parameters.AddWithValue("@cod_receive_date", s.cod_receive_date);
                        command.Parameters.AddWithValue("@cod_receive_time", string.Format("{0:HH:mm:ss}", s.cod_receive_time));
                        command.Parameters.AddWithValue("@deposit_slip_no", s.deposit_slip_no);
                        command.Parameters.AddWithValue("@user", s.user);
                        command.Parameters.AddWithValue("@user_city", s.user_city);
                        command.Parameters.AddWithValue("@user_id", s.user_id);
                        //command.Parameters.AddWithValue("@activity", s.activity);

                        Result = command.ExecuteNonQuery();
                    }
                    else
                    {
                        command.CommandText = "insert into lcs_db.statuscod(CN_NUMBER, deliver_date ,deliver_time, status, receiver_name, relation, cod_amount_recv, deposit_slip_no,cod_receive_date,cod_receive_time,user,user_city,activity,user_id)" +
                                                                                                  "values(@cn_number,@deliver_date,@deliver_time, @status, @receiver_name, @relation, @cod_amount_recv, @deposit_slip_no,@cod_receive_date,@cod_receive_time,@user,@user_city,now(),@user_id)";

                        command.Parameters.AddWithValue("@cn_number", s.CN_NUMBER);
                        command.Parameters.AddWithValue("@deliver_date", string.Format("{0:yyyy-MM-dd}", s.deliver_date));
                        command.Parameters.AddWithValue("@deliver_time", string.Format("{0:HH:mm:ss}", s.deliver_time));
                        command.Parameters.AddWithValue("@status", s.status);
                        command.Parameters.AddWithValue("@receiver_name", s.receiver_name.ToUpper());
                        //command.Parameters.AddWithValue("@reason", s.reason);
                        command.Parameters.AddWithValue("@relation", s.receiver_relation);
                        command.Parameters.AddWithValue("@cod_amount_recv", s.cod_amount_recv);
                        command.Parameters.AddWithValue("@cod_receive_date", s.cod_receive_date);
                        command.Parameters.AddWithValue("@cod_receive_time", string.Format("{0:HH:mm:ss}", s.cod_receive_time));
                        command.Parameters.AddWithValue("@deposit_slip_no", s.deposit_slip_no);
                        command.Parameters.AddWithValue("@user", s.user);
                        command.Parameters.AddWithValue("@user_city", s.user_city);
                        command.Parameters.AddWithValue("@user_id", s.user_id);

                        Result = command.ExecuteNonQuery();
                    }
                    conn.Close();

                    if (Result <= 0)
                    {
                        return "false";
                    }
                    else
                    {
                        return "true";
                    }

                }
                catch (Exception ex)
                {
                    return ex.Message;
                }

            }

            catch (Exception ex)
            {
                return ex.Message;
            }
        }


        public List<COD> searchStatusList(string search)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.ConStrDotNet);
            MySqlCommand command = conn.CreateCommand();  //new MySqlCommand("insertUser", con)

            try
            {
                conn.Open();
                command.CommandText = "SELECT s.*, CONCAT(s.receiver_name, if (s.status <> 'pending', ' / ', ''), s.relation) AS receiver_relation " +
                                                                    " FROM   lcs_db.statuscod s " +
                                                                    " WHERE CN_NUMBER like '%" + search + "%' or status like '%" + search + "%' or receiver_name like '%" + search + "%'  or relation like '%" + search + "%'  or cod_amount_recv like '%" + search + "%' or deposit_slip_no like '%" + search + "%' or user like '%" + search + "%' or user_city like '%" + search + "%' or cod_receive_date like '%" + search + "%' or deliver_date like '%" + search + "%'  " +
                                                                    " order by s.status asc, s.cn_number asc, s.deliver_date desc;";

                MySqlDataReader dr = command.ExecuteReader();

                List<COD> lst = new List<COD>();

                while (dr.Read())
                {
                    COD s = new COD();
                    //s.srno = dr["srno"].ToString();
                    //if (dr["deliver_date"].ToString() != "")
                    //{
                    //    s.dlvry_dateTime = dr.GetDateTime("deliver_date"); // date time
                    //    s.deliver_date = s.dlvry_dateTime.ToString("dd-MM-yyyy"); //date only
                    //}
                    //s.CN_NUMBER = dr["CN_NUMBER"].ToString();
                    //s.status = dr["status"].ToString();
                    //s.receiver_name = dr["receiver_name"].ToString();
                    //s.cod_amount_recv = Convert.ToInt32(dr["cod_amount_recv"].ToString());
                    //if (dr["cod_receive_date"].ToString() != "")
                    //{
                    //    //s.cod_receive_date = Convert.ToDateTime(dr["cod_receive_date"].ToString());
                    //    s.cod_dateTime = dr.GetDateTime("cod_receive_date"); // date time
                    //    s.cod_receive_date = s.cod_dateTime.Value.ToString("dd-MM-yyyy"); //date only
                    //}
                    //else
                    //{
                    //    s.cod_receive_date = null;
                    //}
                    ////s.cod_receive_date = dr["cod_receive_date"].ToString();
                    //s.relation = dr["relation"].ToString();
                    //s.deposit_slip_no = dr["deposit_slip_no"].ToString();
                    //s.user_id = dr["user_id"].ToString();
                    //s.user = dr["user"].ToString();
                    //s.user_city = dr["user_city"].ToString();
                    //s.activity = Convert.ToDateTime(dr["activity"].ToString());

                    s.srno = dr["srno"].ToString();
                    if (dr["deliver_date"].ToString() != "")
                    {
                        s.dlvry_dateTime = dr.GetDateTime("deliver_date"); // date time
                        s.deliver_date = s.dlvry_dateTime.ToString("yyyy-MM-dd"); //date only
                    }
                    s.deliver_time = dr["deliver_time"].ToString();
                    s.CN_NUMBER = dr["CN_NUMBER"].ToString();
                    s.status = dr["status"].ToString();
                    s.cod_amount_recv = Convert.ToInt32(dr["cod_amount_recv"].ToString());
                    if (dr["cod_receive_date"].ToString() != "")
                    {
                        //s.cod_receive_date = Convert.ToDateTime(dr["cod_receive_date"].ToString());
                        s.cod_dateTime = dr.GetDateTime("cod_receive_date"); // date time
                        s.cod_receive_date = s.cod_dateTime.Value.ToString("yyyy-MM-dd"); //date only
                    }
                    else
                    {
                        s.cod_receive_date = null;
                    }

                    s.cod_receive_time = dr["cod_receive_time"].ToString();
                    s.relation = dr["relation"].ToString();
                    s.receiver_relation = dr["receiver_relation"].ToString(); //concat result
                    s.deposit_slip_no = dr["deposit_slip_no"].ToString();
                    s.user_id = dr["user_id"].ToString();
                    s.user = dr["user"].ToString();
                    s.user_city = dr["user_city"].ToString();
                    s.activity = dr["activity"].ToString();

                    lst.Add(s);
                }
                conn.Close();

                return lst;
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }


        public List<COD> isCNAvailable(string cn)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.ConStrDotNet);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandText = "SELECT cn_number, status FROM lcs_db.statuscod where cn_number = '" + cn + "' ";

                MySqlDataReader dr = command.ExecuteReader();

                List<COD> lst = new List<COD>();

                while (dr.Read())
                {
                    COD tp = new COD();
                    tp.CN_NUMBER = dr["cn_number"].ToString();
                    tp.status = dr["status"].ToString();
                    lst.Add(tp);

                }

                conn.Close();
                return lst;
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }


        public List<COD> isCNDelivered(string cn)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.ConStrDotNet);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandText = "SELECT cn_number, status FROM lcs_db.statuscod where cn_number = '" + cn + "' and status = 'delivered' ";

                MySqlDataReader dr = command.ExecuteReader();

                List<COD> lst = new List<COD>();

                while (dr.Read())
                {
                    COD tp = new COD();
                    tp.CN_NUMBER = dr["cn_number"].ToString();
                    tp.status = dr["status"].ToString();
                    lst.Add(tp);

                }

                conn.Close();
                return lst;
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        public List<COD> getReasons()
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.ConStrDotNet);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandText = @"SELECT * FROM lcs_db.reasons ";

                MySqlDataReader dr = command.ExecuteReader();

                List<COD> lst = new List<COD>();
                while (dr.Read())
                {
                    COD r = new COD();
                    r.R_Code = dr["R_Code"].ToString();
                    r.reason = dr["Reason"].ToString();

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


        public List<COD> getRelations()
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.ConStrDotNet);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandText = @"SELECT * FROM lcs_db.relations ";

                MySqlDataReader dr = command.ExecuteReader();

                List<COD> lst = new List<COD>();
                while (dr.Read())
                {
                    COD r = new COD();
                    r.id = dr["id"].ToString();
                    r.rel = dr["rel"].ToString();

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




        /******* Total Rows (COD) ******/
        public int totalCodRows(string filter, string filter_by, string search)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.ConStrDotNet);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                //var offset = (15 * page) - 15;
                //var limt = offset + 15;
                //var pageSize = 15;
                int totalRows = 0;
                conn.Open();

                if (filter != "" && filter_by != "" && search != "")
                {
                    command.CommandText = "SELECT  count(srno) as Total_Rows FROM lcs_db.statuscod b " +
                                                                             " where  (" + filter + " = '" + filter_by + "') and  ( CN_NUMBER like '%" + search + "%' or status like '%" + search + "%' or receiver_name like '%" + search + "%'  or relation like '%" + search + "%'  or cod_amount_recv like '%" + search + "%' or deposit_slip_no like '%" + search + "%' or user like '%" + search + "%' or user_city like '%" + search + "%' or cod_receive_date like '%" + search + "%' or deliver_date like '%" + search + "%'  )  ";
                }
                else if (filter != "" && filter_by != "" && search == "")
                {
                    command.CommandText = "SELECT  count(srno) as Total_Rows FROM lcs_db.statuscod b " +
                                                                             " where  (" + filter + " = '" + filter_by + "')  ";
                }
                else if (filter == "" && filter_by == "" && search != "")
                {
                    command.CommandText = "SELECT  count(srno) as Total_Rows FROM lcs_db.statuscod b " +
                                                                              " where    ( CN_NUMBER like '%" + search + "%' or status like '%" + search + "%' or receiver_name like '%" + search + "%'  or relation like '%" + search + "%'  or cod_amount_recv like '%" + search + "%' or deposit_slip_no like '%" + search + "%' or user like '%" + search + "%' or user_city like '%" + search + "%' or cod_receive_date like '%" + search + "%' or deliver_date like '%" + search + "%'  ) ";
                }
                else
                {
                    command.CommandText = "SELECT  count(srno) as Total_Rows FROM lcs_db.statuscod b ";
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



        /****(COD)***/
        public List<COD> filterSearchCod(string filter, string filter_by, string search, int page)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.ConStrDotNet);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                var offset = (50 * page) - 50;
                var limt = offset + 50;
                var pageSize = 50;
                int totalRows = 0;
                conn.Open();

                if (filter != "" && filter_by != "" && search != "")
                {
                    command.CommandText = "SELECT s.*, CONCAT(s.receiver_name, if (s.status <> 'pending', ' / ', ''), s.relation) AS receiver_relation " +
                                                                    " FROM   lcs_db.statuscod s " +
                                                                    " WHERE  (" + filter + " = '" + filter_by + "') and   ( CN_NUMBER like '%" + search + "%' or status like '%" + search + "%' or receiver_name like '%" + search + "%'  or relation like '%" + search + "%'  or cod_amount_recv like '%" + search + "%' or deposit_slip_no like '%" + search + "%' or user like '%" + search + "%' or user_city like '%" + search + "%' or cod_receive_date like '%" + search + "%' or deliver_date like '%" + search + "%'  ) " +
                                                                    " order by s.status desc, s.cn_number asc, s.deliver_date desc LIMIT " + pageSize + " OFFSET " + offset;

                }
                else if (filter != "" && filter_by != "" && search == "")
                {
                    command.CommandText = "SELECT s.*, CONCAT(s.receiver_name, if (s.status <> 'pending', ' / ', ''), s.relation) AS receiver_relation " +
                                                                    " FROM   lcs_db.statuscod s " +
                                                                    " WHERE  (" + filter + " = '" + filter_by + "') " +
                                                                    " order by s.status desc, s.cn_number asc, s.deliver_date desc LIMIT " + pageSize + " OFFSET " + offset;

                }
                else if (filter == "" && filter_by == "" && search != "")
                {
                    command.CommandText = "SELECT s.*, CONCAT(s.receiver_name, if (s.status <> 'pending', ' / ', ''), s.relation) AS receiver_relation " +
                                                                    " FROM   lcs_db.statuscod s " +
                                                                    " WHERE   ( CN_NUMBER like '%" + search + "%' or status like '%" + search + "%' or receiver_name like '%" + search + "%'  or relation like '%" + search + "%'  or cod_amount_recv like '%" + search + "%' or deposit_slip_no like '%" + search + "%' or user like '%" + search + "%' or user_city like '%" + search + "%' or cod_receive_date like '%" + search + "%' or deliver_date like '%" + search + "%'  )  " +
                                                                    " order by s.status desc, s.cn_number asc, s.deliver_date desc LIMIT " + pageSize + " OFFSET " + offset;
                }
                else
                {
                    command.CommandText = "SELECT s.*, CONCAT(s.receiver_name, if (s.status <> 'pending', ' / ', ''), s.relation) AS receiver_relation " +
                                                                   " FROM   lcs_db.statuscod s order by s.status desc, s.cn_number asc, s.deliver_date desc LIMIT " + pageSize + " OFFSET " + offset;
                }

                MySqlDataReader dr = command.ExecuteReader();

                var count = 1;
                int totalrwos = 0;

                List<COD> lst = new List<COD>();
                while (dr.Read())
                {
                    COD s = new COD();

                    s.srno = dr["srno"].ToString();
                    if (dr["deliver_date"].ToString() != "")
                    {
                        s.dlvry_dateTime = dr.GetDateTime("deliver_date"); // date time
                        s.deliver_date = s.dlvry_dateTime.ToString("yyyy-MM-dd"); //date only
                    }
                    s.deliver_time = dr["deliver_time"].ToString();
                    s.CN_NUMBER = dr["CN_NUMBER"].ToString();
                    s.status = dr["status"].ToString();
                    s.cod_amount_recv = Convert.ToInt32(dr["cod_amount_recv"].ToString());
                    if (dr["cod_receive_date"].ToString() != "")
                    {
                        //s.cod_receive_date = Convert.ToDateTime(dr["cod_receive_date"].ToString());
                        s.cod_dateTime = dr.GetDateTime("cod_receive_date"); // date time
                        s.cod_receive_date = s.cod_dateTime.Value.ToString("yyyy-MM-dd"); //date only
                    }
                    else
                    {
                        s.cod_receive_date = null;
                    }

                    s.cod_receive_time = dr["cod_receive_time"].ToString();
                    s.relation = dr["relation"].ToString();
                    s.receiver_relation = dr["receiver_relation"].ToString(); //concat result
                    s.deposit_slip_no = dr["deposit_slip_no"].ToString();
                    s.user_id = dr["user_id"].ToString();
                    s.user = dr["user"].ToString();
                    s.user_city = dr["user_city"].ToString();
                    s.activity = dr["activity"].ToString();

                    lst.Add(s);


                }

                conn.Close();

                return lst;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }



        /***** Export to excel ******/
        public List<COD> exportCod(string filter, string filterby, string search, string date_from, string date_to)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.ConStrDotNet);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                if (date_from != "" && date_to != "")
                {
                    // with date filter
                    if (filter != "" && filterby != "" && search != "")
                    {
                        command.CommandText = "SELECT * FROM statuscod where (deliver_datee between '" + date_from + "' and '" + date_to + "') and (" + filter + " = '" + filterby + "') " +
                                                                           " and (deliver_date like '%" + search + "%' or CN_NUMBER like '%" + search + "%' or status like '%" + search + "%' or receiver_name like '%" + search + "%' or cod_receive_date like '%" + search + "%' or relation like '%" + search + "%' or deposit_slip_no like '%" + search + "%' or user like '%" + search + "%') " +
                                                                           " order by status asc, cn_number asc, deliver_date desc  limit 40000;";
                    }
                    else if (filter != "" && filterby != "" && search == "")
                    {
                        command.CommandText = "SELECT * FROM statuscod where (deliver_date between '" + date_from + "' and '" + date_to + "') and (" + filter + " = '" + filterby + "') " +
                                                                           " order by status asc, cn_number asc, deliver_date desc  limit 40000;";
                    }
                    else if (filter == "" && filterby == "" && search != "")
                    {
                        command.CommandText = "SELECT * FROM statuscod where (deliver_date between '" + date_from + "' and '" + date_to + "') " +
                                                                           " and (deliver_date like '%" + search + "%' or CN_NUMBER like '%" + search + "%' or status like '%" + search + "%' or receiver_name like '%" + search + "%' or cod_receive_date like '%" + search + "%' or relation like '%" + search + "%' or deposit_slip_no like '%" + search + "%' or user like '%" + search + "%') " +
                                                                           " order by status asc, cn_number asc, deliver_date desc  limit 40000;";
                    }
                    else
                    {
                        command.CommandText = "SELECT * FROM statuscod where (deliver_date between '" + date_from + "' and '" + date_to + "') " +
                                                                           " order by status asc, cn_number asc, deliver_date desc  limit 40000;";
                    }
                }
                else
                {
                    // without date 
                    if (filter != "" && filterby != "" && search != "")
                    {
                        command.CommandText = "SELECT * FROM statuscod where  (" + filter + " = '" + filterby + "') " +
                                                                           " and (deliver_date like '%" + search + "%' or CN_NUMBER like '%" + search + "%' or status like '%" + search + "%' or receiver_name like '%" + search + "%' or cod_receive_date like '%" + search + "%' or relation like '%" + search + "%' or deposit_slip_no like '%" + search + "%' or user like '%" + search + "%') " +
                                                                           " order by status asc, cn_number asc, deliver_date desc  limit 40000;";
                    }
                    else if (filter != "" && filterby != "" && search == "")
                    {
                        command.CommandText = "SELECT * FROM statuscod where  (" + filter + " = '" + filterby + "') " +
                                                                           " order by status asc, cn_number asc, deliver_date desc  limit 40000;";
                    }
                    else if (filter == "" && filterby == "" && search != "")
                    {
                        command.CommandText = "SELECT * FROM statuscod where  " +
                                                                           " (deliver_date like '%" + search + "%' or CN_NUMBER like '%" + search + "%' or status like '%" + search + "%' or receiver_name like '%" + search + "%' or cod_receive_date like '%" + search + "%' or relation like '%" + search + "%' or deposit_slip_no like '%" + search + "%' or user like '%" + search + "%') " +
                                                                           " order by status asc, cn_number asc, deliver_date desc  limit 40000;";
                    }
                    else
                    {
                        command.CommandText = "SELECT * FROM statuscod order by status asc, cn_number asc, deliver_date desc  limit 40000;";
                    }
                }

                MySqlDataReader dr = command.ExecuteReader();

                List<COD> lst = new List<COD>();

                while (dr.Read())
                {
                    COD cd = new COD();
                    cd.srno = dr["srno"].ToString();
                    if (dr["deliver_date"].ToString() != "")
                    {
                        cd.dlvry_dateTime = dr.GetDateTime("deliver_date"); // date time
                        cd.deliver_date = cd.dlvry_dateTime.ToString("yyyy-MM-dd"); //date only
                    }
                    cd.deliver_time = dr["deliver_time"].ToString();
                    cd.CN_NUMBER = dr["CN_NUMBER"].ToString();
                    cd.status = dr["status"].ToString();
                    cd.receiver_name = dr["receiver_name"].ToString();
                    cd.cod_amount_recv = Convert.ToInt32(dr["cod_amount_recv"].ToString());
                    if (dr["cod_receive_date"].ToString() != "")
                    {
                        //s.cod_receive_date = Convert.ToDateTime(dr["cod_receive_date"].ToString());
                        cd.cod_dateTime = dr.GetDateTime("cod_receive_date"); // date time
                        cd.cod_receive_date = cd.cod_dateTime.Value.ToString("yyyy-MM-dd"); //date only
                    }
                    else
                    {
                        cd.cod_receive_date = null;
                    }

                    cd.cod_receive_time = dr["cod_receive_time"].ToString();
                    cd.relation = dr["relation"].ToString();
                    cd.deposit_slip_no = dr["deposit_slip_no"].ToString();
                    cd.user_id = dr["user_id"].ToString();
                    cd.user = dr["user"].ToString();
                    cd.user_city = dr["user_city"].ToString();
                    cd.activity = dr["activity"].ToString();

                    lst.Add(cd);

                }

                conn.Close();
                return lst;
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }



//        public async Task<int> CreateNewTicket(ComplaintModels model)
//        {
//            MySqlConnection _con = new MySqlConnection(globalVariables.CentralOperation);
//            await _con.OpenAsync();
//            // int rowsAffected = 0;
//            var trans = _con.BeginTransaction();
//            try
//            {

//                if (!string.IsNullOrEmpty(model.CN))
//                {
//                    var cn = model.CN.Length > 9 ? model.CN.Substring(2) : model.CN;
//                    var rs = await _con.QueryFirstAsync<int>("SELECT COUNT(*) AS `Count` FROM `lcs_cms`.`cms_ticket` WHERE `CN` LIKE CONCAT('%',@CN) ;", new { @CN = cn }, transaction: trans);
//                    if (rs > 0)
//                    {
//                        trans.Commit();
//                        await _con.CloseAsync();
//                        return 0;
//                    }
//                }

//                var backOffId = await _con.QueryFirstAsync<int>(@"SELECT t.`BackoffId`
//FROM `lcs_cms`.`cms_viaticket` t
//WHERE t.`Id` = @via;", new { @via = model.Via }, transaction: trans);


//                string query = @"INSERT INTO `lcs_cms`.`CMS_Ticket` (
//                                `CN`, `Shipper`,  `ShipperContact`,  `ShipperAddress`,  `Consignee`,  `ConsigneeContact`,  `ConsigneeAddress`,  `ComplaintName`,  `ComplaintContact`,  `Origin`,
//                                `Destination`,  `BookingDate`,  `Weight`,  `Pieces`,  `Content`,  `PriorityType`,  `RequestType`, `cityid` ,`ServiceType`, 
//                                `IsSendSMS`, `LastStatus`,  `LastUpdatedOn`,  `LastUpdatedBy`,  `CreatedOn`, `LastOpenDate`, `CreatedBy`,  `UserId`,  `LastRemarks`,  `IssueType`,  `IsActive`,  `IsClosed`,`BackOffBy`,`IsApi`, OriginId, DestinationId)
//                                VALUES  (@Cn_Number,@Shipper,@ShipperContact,@ShipperAddress,@Consignee,@ConsigneeContact,@ConsigneeAddress,
//                                @ComplaintName,@ComplaintContact,@Origin,@Destination,@BookingDate,@Weight,@Pieces,@Content,@PriorityType,@RequestType,@cityid,@ServiceType,@IsSendSMS,@LastStatus,@LastUpdatedOn,
//                                @LastUpdatedBy,@CreatedOn,@LastOpenDate,@CreatedBy,@UserId,@LastRemarks,@IssueType,@IsActive,@IsClosed, @BackOffBy, @IsApi, @OriginId, @DestinationId);
//                                SELECT LAST_INSERT_ID() as 'ticketid';";

//                var ticketid = await _con.QueryFirstOrDefaultAsync<int>(query,
//                new
//                {
//                    @Cn_Number = model.CN,
//                    @Shipper = model.Shipper,
//                    @ShipperContact = model.ShipperContact,
//                    @ShipperAddress = model.ShipperAddress,
//                    @Consignee = model.Consignee,
//                    @ConsigneeContact = model.ConsigneeContact,
//                    @ConsigneeAddress = model.ConsigneeAddress,
//                    @ComplaintName = model.ComplaintName,
//                    @ComplaintContact = model.ComplaintContact,
//                    @Origin = model.Origin,
//                    @Destination = model.Destination,
//                    @BookingDate = model.BookingDate,
//                    @Weight = model.Weight,
//                    @Pieces = model.Pieces,
//                    @Content = model.Content,
//                    @PriorityType = model.Priority,
//                    @RequestType = model.RequestType,
//                    @cityid = model.cityid,
//                    @ServiceType = model.Service,
//                    @IsSendSMS = model.IsSendSMS,
//                    @LastStatus = 1,
//                    @LastUpdatedOn = DateTime.Now,
//                    @LastUpdatedBy = 130,
//                    @CreatedOn = DateTime.Now,
//                    @LastOpenDate = DateTime.Now,
//                    @CreatedBy = 130,
//                    @UserId = 0,
//                    @LastRemarks = model.Comments,
//                    @IssueType = model.IssueType,
//                    @IsActive = true,
//                    @IsClosed = false,
//                    @BackOffBy = backOffId,
//                    @IsApi = model.IsApi,
//                    @OriginId = model.OriginId,
//                    @DestinationId = model.DestinationId
//                }, trans);


//                query = @"UPDATE lcs_cms.`cms_ticketdetail` SET `isLastUpdate` = 0 WHERE `TicketId` = @TicketId;
//                        INSERT INTO `lcs_cms`.`CMS_TicketDetail` (`TicketId`,`CurrentStatus`,`CurrentRemarks`,`UpdatedDate`,`UserId`,`DocPath`,`IsActive`,CreatedBy,`isLastUpdate`)
//                        VALUES(@TicketId,@CurrentStatus,@CurrentRemarks,@UpdatedDate,@UserId,@DocPath,@IsActive,@CreatedBy,1);";

//                int rows = await _con.ExecuteAsync(query,
//                    new
//                    {
//                        @TicketId = ticketid,
//                        @CurrentStatus = 1,
//                        @CurrentRemarks = model.Comments,
//                        @UpdatedDate = DateTime.Now,
//                        @UserId = 0,
//                        @CreatedBy = 130,
//                        @DocPath = model.DocPath,
//                        @IsActive = true
//                    }, trans);


//                if (model.BackOffBy > 0)
//                {
//                    rows = await _con.ExecuteAsync(query,
//                    new
//                    {
//                        @TicketId = ticketid,
//                        @CurrentStatus = 1,
//                        @CurrentRemarks = "Auto Assign to BO By System",
//                        @UpdatedDate = DateTime.Now.AddSeconds(1),
//                        @UserId = 0,
//                        @CreatedBy = 130,
//                        @DocPath = model.DocPath,
//                        @IsActive = true
//                    }, trans);
//                }

//                if (model.UserId > 0)
//                {
//                    rows = await _con.ExecuteAsync(query,
//                    new
//                    {
//                        @TicketId = ticketid,
//                        @CurrentStatus = 1,
//                        @CurrentRemarks = "Auto Assign to OPS By System",
//                        @UpdatedDate = DateTime.Now.AddSeconds(1),
//                        @UserId = 0,
//                        @CreatedBy = 130,
//                        @DocPath = model.DocPath,
//                        @IsActive = true
//                    }, trans);
//                }

//                trans.Commit();
//                await _con.CloseAsync();
//                return ticketid;
//            }
//            catch (MySqlException ex)
//            {
//                trans.Rollback();
//                _con.Close();
//                throw ex;
//            }
//            catch (Exception ex)
//            {
//                trans.Rollback();
//                _con.Close();
//                throw ex;
//            }
//        }


//        public async Task<int> CreateComplainTicket(ComplaintModels ticket)
//        {
//            MySqlConnection _con = new MySqlConnection(globalVariables.CentralOperation);
//            await _con.OpenAsync();
//            var trans = _con.BeginTransaction();
//            int ticketID;
//            try
//            {
//                var ticketquery = @"SELECT MAX(`Id`) AS TicketId FROM `lcs_cms`.`cms_ticket`";
//                ticketID = await _con.ExecuteScalarAsync<int>(ticketquery);
//                var query = "";
//                int rows;
//                if (ticket.RequestType == 3)
//                {
//                    query = @"INSERT INTO `lcs_cms`.`cms_viaapiticket`
//                        (`TicketId`,`UserId`,`Username`,`Via`,`AccountCity`,`AccountCityId`,`AccountCode`,`AccountName`)
//                        VALUES (@TicketId,@UserId,@Username,@Via,@AccountCity,@AccountCityId,@AccountCode,@AccountName);";
//                    rows = await _con.QueryFirstOrDefaultAsync<int>(query,
//                    new
//                    {
//                        @TicketId = ticketID,
//                        @UserId = ticket.CreatedBy,
//                        @Username = ticket.Username,
//                        @Via = ticket.Via,
//                        @AccountCity = ticket.AccountCity,
//                        @AccountCityId = ticket.AccountCityId,
//                        @AccountCode = ticket.AccountId,
//                        @AccountName = ticket.AccountName
//                    }, trans);
//                    trans.Commit();
//                }
//                else
//                {
//                    query = @"INSERT INTO `lcs_cms`.`cms_viaapiticket`
//                        (`TicketId`,`UserId`,`Username`,`Via`,`AccountCity`,`AccountCityId`,`AccountCode`,`AccountName`)
//                        VALUES (@TicketId,@UserId,@Username,@Via,@AccountCity,@AccountCityId,@AccountCode,@AccountName);";
//                    rows = await _con.QueryFirstOrDefaultAsync<int>(query,
//                    new
//                    {
//                        @TicketId = ticketID,
//                        @UserId = ticket.CreatedBy,
//                        @Username = ticket.Username,
//                        @Via = ticket.Via,
//                        @AccountCity = "",
//                        @AccountCityId = 0,
//                        @AccountCode = 0,
//                        @AccountName = ""
//                    }, trans);
//                    trans.Commit();
//                }




//                await _con.CloseAsync();


//                return ticketID;
//            }
//            catch (MySqlException ex)
//            {
//                trans.Rollback();
//                _con.Close();
//                throw ex;
//            }
//            catch (Exception ex)
//            {
//                trans.Rollback();
//                _con.Close();
//                throw ex;
//            }
//        }
        //        public async Task<List<dynamic>> GetTicketsByAPI(int UserID, int TicketId, string from, string to, int TicketStatus)
        //        {
        //            MySqlConnection _con = new MySqlConnection(globalVariables.CentralOperation);
        //            await _con.OpenAsync();

        //            try
        //            {
        //                var query = @"SELECT DISTINCT(t.`Id`) AS TicketId,ts.`CurrentRemarks` AS LastRemarks,t.`CN`,t.`BookingDate`,t.`BackOffBy`,t.`CityId`,t.`ComplaintContact`,t.`ComplaintName`,
        //t.`Consignee`,t.`ConsigneeAddress`,t.`ConsigneeContact`,t.`Content`,t.`CreatedBy`,t.`CreatedOn`,t.`Destination`,t.`DestinationId`,
        //t.`IsActive`,t.`IsApi`,t.`IsClosed`,t.`IsSendSMS`,i.`Name` AS IssueType,t.`IsValid`,t.`LastOpenDate`,t.`LastStatus`,
        //t.`LastUpdatedBy`,t.`LastOpenDate`,t.`LastStatus`,t.`LastUpdatedOn`,t.`Origin`,t.`OriginId`,t.`PickupReasonId`,t.`Pieces`,
        //t.`PriorityType`  AS Priority,t.`RequestType`,t.`ServiceType`,t.`Shipper`,t.`ShipperAddress`,t.`ShipperContact`,t.`Weight`,tv.`UserId`,tv.`Username`,
        //tv.`AccountCityId`,tv.`AccountCity`,tv.`AccountCode` AS AccountId,tv.`AccountName`  FROM `lcs_cms`.`cms_ticket` t
        //                INNER JOIN `lcs_cms`.`CMS_TicketDetail` ts
        //                ON t.`Id` = ts.`TicketId` AND ts.`isLastUpdate` = 1
        //                INNER JOIN `lcs_cms`.`cms_viaapiticket` tv
        //                ON t.`Id` = tv.`TicketId`
        //                INNER JOIN lcs_cms.`cms_issuetypes` i
        //                ON t.`IssueType` = i.`Id`
        //                WHERE tv.`UserId` = @userId";

        //                if (TicketId != 0 || TicketId.ToString() != "0")
        //                {
        //                    query += @" AND t.`Id` = @tid";
        //                }
        //                if (from != "null" && to != "null")
        //                {
        //                    query += @" AND DATE(t.`CreatedOn`) BETWEEN @fromDate AND @toDate";
        //                }
        //                if (TicketStatus != 0 || TicketStatus.ToString() != "0")
        //                {
        //                    query += @" AND t.`LastStatus` = @ticketStatus ;";
        //                }

        //                query += @";";

        //                var rows = await _con.QueryAsync<dynamic>(query, new { @userId = UserID, @tid = TicketId, @fromDate = from, @toDate = to, @ticketStatus = TicketStatus }, commandTimeout: int.MaxValue);

        //                await _con.CloseAsync();


        //                return rows.ToList();
        //            }
        //            catch (Exception ex)
        //            {
        //                _con.Close();
        //                throw ex;
        //            }
        //        }

    }

}
