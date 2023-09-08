using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class SummaryHelper
    {

        public List<Summary> filterSearch(string filter, string filter_by, string srch, string search_by)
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

                if (filter != "" && filter_by != "" && srch != "" && search_by != "")
                {

                    command.CommandText = " SELECT * FROM " +
                    " (SELECT sub.book_date,sub.total_weight,sub.total_amount,sub.total_pieces,sub.express_id, sub.express_name, sub.station_id,sub.Station, location_code " +
                    "  FROM " +
                    "     (SELECT b.book_date,Sum(b.weight) AS total_weight,Sum(b.amount) AS total_amount,Sum(b.pcs) AS total_pieces,b.station_id,c.city_name AS Station,b.express_id,b.express_name, ec.location_code " +
                    "    FROM lcs.booking_info b " +
                    "    INNER JOIN leopards.city c ON b.station_id = c.city_id " +
                    "    INNER JOIN leopards.expresscenter ec ON b.express_id = ec.expresscenter_id " +
                    "    WHERE is_deleted =0 and b.express_id != 41 and status = 'RC' AND (b." + filter + " = '" + filter_by + "') and (b." + srch + " = '" + search_by + "')  " +
                    "    GROUP BY b.express_id, b.book_date " +
                    "    ORDER BY b.book_date DESC,b.express_id ASC, b.station_id ASC) sub " +
                    "  ORDER BY sub.station_id ASC,sub.express_id ASC,sub.book_date DESC) AS sumry";

                }
                else if (filter != "" && filter_by != "" && srch == "" && search_by == "")
                {

                    int days = 100;
                    if (filter.ToLower() == "station_id")
                    {
                        days = 31;
                    }

                    command.CommandText = " SELECT * FROM " +
                    " (SELECT sub.book_date,sub.total_weight,sub.total_amount,sub.total_pieces,sub.express_id, sub.express_name,sub.station_id,sub.Station, location_code " +
                    "  FROM " +
                    "     (SELECT b.book_date,Sum(b.weight) AS total_weight,Sum(b.amount) AS total_amount,Sum(b.pcs) AS total_pieces,b.station_id,c.city_name AS Station,b.express_id,b.express_name, ec.location_code " +
                    "    FROM lcs.booking_info b " +
                    "    INNER JOIN leopards.city c ON b.station_id = c.city_id " +
                    "    INNER JOIN leopards.expresscenter ec ON b.express_id = ec.expresscenter_id " +
                    "    WHERE  is_deleted =0 and b.express_id != 41 and  status = 'RC' AND (b." + filter + " = '" + filter_by + "') AND b.book_date >= (CURDATE() - INTERVAL " + days + " DAY) " +
                    "    GROUP BY b.express_id, b.book_date " +
                    "    ORDER BY b.book_date DESC,b.express_id ASC, b.station_id ASC) sub " +
                    "  ORDER BY sub.station_id ASC,sub.express_id ASC,sub.book_date DESC) AS city_id";

                }
                else if (filter == "" && filter_by == "" && srch != "" && search_by != "")
                {
                    command.CommandText = " SELECT * FROM " +
                    " (SELECT sub.book_date,sub.total_weight,sub.total_amount,sub.total_pieces,sub.express_id, sub.express_name,sub.station_id,sub.Station, location_code " +
                    "  FROM " +
                    "     (SELECT b.book_date,Sum(b.weight) AS total_weight,Sum(b.amount) AS total_amount,Sum(b.pcs) AS total_pieces,b.station_id,c.city_name AS Station,b.express_id,b.express_name, ec.location_code " +
                    "    FROM lcs.booking_info b " +
                    "    INNER JOIN leopards.city c ON b.station_id = c.city_id " +
                    "    INNER JOIN leopards.expresscenter ec ON b.express_id = ec.expresscenter_id " +
                    "    WHERE  is_deleted =0 and b.express_id != 41 and  status = 'RC' AND (b." + srch + " = '" + search_by + "') " +
                    "    GROUP BY b.express_id, b.book_date " +
                    "    ORDER BY b.book_date DESC,b.express_id ASC, b.station_id ASC) sub " +
                    "  ORDER BY sub.station_id ASC,sub.express_id ASC,sub.book_date DESC) AS sumry";
                }
                else
                {

                    command.CommandText = @"SELECT *
FROM
  (SELECT sub.book_date,
          sub.total_weight,
          sub.total_amount,
          sub.total_pieces,
          sub.express_id,
          sub.express_name,
          sub.station_id,
          sub.Station,
          location_code 
   FROM
     (SELECT b.book_date,
             Sum(b.weight) AS total_weight,
             Sum(b.amount) AS total_amount,
             Sum(b.pcs) AS total_pieces,
             b.station_id,
             c.city_name AS Station,
             b.express_id,
             b.express_name,
             ec.location_code
      FROM lcs.booking_info b
      INNER JOIN leopards.city c ON b.station_id = c.city_id
      INNER JOIN leopards.expresscenter ec ON b.express_id = ec.expresscenter_id
      WHERE  is_deleted =0 and b.express_id != 41 and  status = 'RC'
        AND b.book_date >= (CURDATE() - INTERVAL 16 DAY)
      GROUP BY b.station_id,
               b.book_date
      ORDER BY b.book_date DESC, b.station_id ASC) sub
   ORDER BY sub.station_id ASC,sub.book_date DESC) AS sumry";
                }

                MySqlDataReader dr = command.ExecuteReader();

                var count = 1;

                List<Summary> lstBooking = new List<Summary>();
                while (dr.Read())
                {
                    Summary bk = new Summary();

                    //bk.Ser = (count++).ToString();

                    bk.Bk_Date = DateTime.Parse((dr["Book_date"].ToString())).ToString("yyyy-MM-dd");
                    bk.ExpressId = dr["express_id"].ToString();
                    bk.ExpressName = dr["express_name"].ToString();              //express_name                                                                               
                    bk.Station_Id = dr["station_id"].ToString();
                    bk.Station = dr["Station"].ToString();
                    bk.Weight = dr["total_weight"].ToString();
                    bk.Pieces = dr["total_pieces"].ToString();
                    bk.Amount = dr["total_amount"].ToString();
                    bk.Location_Code = dr["Location_Code"].ToString();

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


        public List<Summary> lastUpdateRecords(string search, string sortBy, string ord)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();
            conn.Open();
            try
            {
                //                command.CommandText = @"select cc.city_id,cc.city_name,cc.expressCenter_id,cc.express_name,cc.status, cc.last_activity 
                //                from (
                //                           SELECT c.city_id, c.city_name,e.expressCenter_id,e.express_name,b.status, max(b.activity) as last_activity FROM lcs.booking_info b
                //                           left join leopards.expresscenter e on b.cour_id = e.expressCenter_id
                //                           left join leopards.city c on b.station_id = c.city_id
                //                           where status = 'RC' and (c.city_name like '%" + search+"%' or e.express_name like '%"+search+"%') "+
                //                        " group by e.express_name "+
                //                        " order by c.city_name "+
                //                        " )cc "+
                //                      " where cc.last_activity <= (NOW() - INTERVAL 6 hour) "+
                //                      " order by cc.city_name ";

                //                command.CommandText = @"SELECT 
                //                c.city_id, 
                //                c.city_name, 
                //                cour_id, 
                //                cour_name,
                //                min(b.book_date) as start_booking_date,
                //                max(b.book_date) as last_booking_date, 
                //                max(b.activity) as last_modify_date
                //                FROM lcs.booking_info b
                //                inner join leopards.city c on b.station_id = c.city_id
                //                group by  b.cour_id order by c.city_name, min(b.book_date)";

                if (!string.IsNullOrEmpty(search) && !string.IsNullOrEmpty(sortBy) && !string.IsNullOrEmpty(ord))
                {
//                    command.CommandText = @"select * from (
//                                                                            SELECT c.city_id, c.city_name, cour_id, cour_name,min(b.book_date) as start_booking_date,max(b.book_date) as last_booking_date, max(b.activity) as last_modify_date,
//                                                                            CASE
//                                                                                    WHEN min(b.book_date) is null THEN @Remarks := 'No Online Booking'
//                                                                                    WHEN max(b.activity) <= (NOW() - INTERVAL 6 hour) THEN @Remarks :='Pending' else @Remarks :='Updated'
//                                                                            END AS remarks                                                                            
//                                                                            FROM lcs.booking_info b
//                                                                            inner join leopards.city c on b.station_id = c.city_id
//                                                                            group by  b.cour_id
//                                                                            order by " + sortBy + " " + ord + ")cc " +
//                                                                   "  where  (cc.city_name like '%" + search + "%' or cc.cour_name like '%" + search + "%' or last_modify_date like '%" + search + "%'  or cc.remarks like '%" + search + "%')";

                    command.CommandText = @"select * from (
                    SELECT e.city_id,c.city_name, e.expresscenter_id as express_id, e.express_name, cc.start_booking_date,cc.last_booking_date, cc.last_modify_date,cc.status,
                    CASE
                            WHEN start_booking_date is null or start_booking_date = '' THEN @Remarks := 'No Online Booking'
                            WHEN last_modify_date <= (NOW() - INTERVAL 6 hour) THEN @Remarks :='Pending' else @Remarks :='Updated'
                    END AS remarks
                    FROM (
                                SELECT b.station_id, b.express_id, b.express_name, min(b.book_date) as start_booking_date,max(b.book_date) as last_booking_date, max(b.activity) as last_modify_date, b.status
                                FROM (Select @Remarks := '') r ,lcs.booking_info b
                                WHERE status = 'RC'                                
                                group by b.express_id
                                )cc
                    RIGHT JOIN leopards.expresscenter e on cc.express_id = e.expresscenter_id
                    LEFT JOIN leopards.city c on e.city_id = c.city_id
                    )r
                    WHERE r.city_name like '%" + search + "%' or r.express_name like '%" + search + "%' or r.last_modify_date like '%" + search + "%'  or r.remarks like '%" + search + "%' " +
                  " order by r." + sortBy + " " + ord + "";
                
                }
                else if (string.IsNullOrEmpty(search) && !string.IsNullOrEmpty(sortBy) && !string.IsNullOrEmpty(ord))
                {

//                        command.CommandText = @"select * from (
//                                                                            SELECT c.city_id, c.city_name, cour_id, cour_name,min(b.book_date) as start_booking_date,max(b.book_date) as last_booking_date, max(b.activity) as last_modify_date,
//                                                                            CASE
//                                                                                    WHEN min(b.book_date) is null THEN @Remarks := 'No Online Booking'
//                                                                                    WHEN max(b.activity) <= (NOW() - INTERVAL 6 hour) THEN @Remarks :='Pending' else @Remarks :='Updated'
//                                                                            END AS remarks                                                                            
//                                                                            FROM lcs.booking_info b
//                                                                            inner join leopards.city c on b.station_id = c.city_id
//                                                                            group by  b.cour_id
//                                                                            order by " + sortBy + " " + ord + ")cc ";

                    command.CommandText = @"select * from (
                    SELECT e.city_id,c.city_name, e.expresscenter_id as express_id, e.express_name, cc.start_booking_date,cc.last_booking_date, cc.last_modify_date,cc.status,
                    CASE
                            WHEN start_booking_date is null or start_booking_date = '' THEN @Remarks := 'No Online Booking'
                            WHEN last_modify_date <= (NOW() - INTERVAL 6 hour) THEN @Remarks :='Pending' else @Remarks :='Updated'
                    END AS remarks
                    FROM (
                                SELECT b.station_id, b.express_id, b.express_name, min(b.book_date) as start_booking_date,max(b.book_date) as last_booking_date, max(b.activity) as last_modify_date, b.status
                                FROM (Select @Remarks := '') r ,lcs.booking_info b
                                WHERE status = 'RC'
                                group by b.express_id
                                )cc
                    RIGHT JOIN leopards.expresscenter e on cc.express_id = e.expresscenter_id
                    LEFT JOIN leopards.city c on e.city_id = c.city_id
                    )r 
                    ORDER BY r." + sortBy + " " + ord + "";
                }
                else if (!string.IsNullOrEmpty(search) && string.IsNullOrEmpty(sortBy) && string.IsNullOrEmpty(ord))
                {
//                        command.CommandText = @"select * from (
//                                                                            SELECT c.city_id, c.city_name, cour_id, cour_name,min(b.book_date) as start_booking_date,max(b.book_date) as last_booking_date, max(b.activity) as last_modify_date,
//                                                                            CASE
//                                                                                    WHEN min(b.book_date) is null THEN @Remarks := 'No Online Booking'
//                                                                                    WHEN max(b.activity) <= (NOW() - INTERVAL 6 hour) THEN @Remarks :='Pending' else @Remarks :='Updated'
//                                                                            END AS remarks                                                                            
//                                                                            FROM lcs.booking_info b
//                                                                            inner join leopards.city c on b.station_id = c.city_id
//                                                                            group by  b.cour_id
//                                                                            order by c.city_name, b.cour_name)cc " +
//                                                                       "  where (cc.city_name like '%" + search + "%' or cc.cour_name like '%" + search + "%' or last_modify_date like '%" + search + "%'  or cc.remarks like '%" + search + "%')";

                    command.CommandText = @"select * from (
                    SELECT e.city_id,c.city_name, e.expresscenter_id as express_id, e.express_name, cc.start_booking_date,cc.last_booking_date, cc.last_modify_date,cc.status,
                    CASE
                            WHEN start_booking_date is null or start_booking_date = '' THEN @Remarks := 'No Online Booking'
                            WHEN last_modify_date <= (NOW() - INTERVAL 6 hour) THEN @Remarks :='Pending' else @Remarks :='Updated'
                    END AS remarks
                    FROM (
                                SELECT b.station_id, b.express_id, b.express_name, min(b.book_date) as start_booking_date,max(b.book_date) as last_booking_date, max(b.activity) as last_modify_date, b.status
                                FROM (Select @Remarks := '') r ,lcs.booking_info b
                                WHERE status = 'RC'
                                group by b.express_id
                                )cc
                    RIGHT JOIN leopards.expresscenter e on cc.express_id = e.expresscenter_id
                    LEFT JOIN leopards.city c on e.city_id = c.city_id
                    )r
                    WHERE r.city_name like '%" + search + "%' or r.express_name like '%" + search + "%' or r.last_modify_date like '%" + search + "%'  or r.remarks like '%" + search + "%' " +
                 " order by r.city_name, r.express_name";
                
                }
                else
                {
//                    command.CommandText = @"select * from (
//                                                                            SELECT c.city_id, c.city_name, cour_id, cour_name,min(b.book_date) as start_booking_date,max(b.book_date) as last_booking_date, max(b.activity) as last_modify_date,
//                                                                            CASE
//                                                                                    WHEN min(b.book_date) is null THEN @Remarks := 'No Online Booking'
//                                                                                    WHEN max(b.activity) <= (NOW() - INTERVAL 6 hour) THEN @Remarks :='Pending' else @Remarks :='Updated'
//                                                                            END AS remarks
//                                                                            FROM   (Select @Remarks := '') r ,lcs.booking_info b
//                                                                            inner join leopards.city c on b.station_id = c.city_id
//                                                                            group by  b.cour_id
//                                                                            order by c.city_name, b.cour_name)cc ";

                    command.CommandText = @"select * from (
                    SELECT e.city_id,c.city_name, e.expresscenter_id as express_id, e.express_name, cc.start_booking_date,cc.last_booking_date, cc.last_modify_date,cc.status,
                    CASE
                            WHEN start_booking_date is null or start_booking_date = '' THEN @Remarks := 'No Online Booking'
                            WHEN last_modify_date <= (NOW() - INTERVAL 6 hour) THEN @Remarks :='Pending' else @Remarks :='Updated'
                    END AS remarks
                    FROM (
                                SELECT b.station_id, b.express_id, b.express_name, min(b.book_date) as start_booking_date,max(b.book_date) as last_booking_date, max(b.activity) as last_modify_date, b.status
                                FROM (Select @Remarks := '') r ,lcs.booking_info b
                                WHERE status = 'RC'
                                group by b.express_id
                                )cc
                    RIGHT JOIN leopards.expresscenter e on cc.express_id = e.expresscenter_id
                    LEFT JOIN leopards.city c on e.city_id = c.city_id
                    )r
                    WHERE r.city_name like '%" + search + "%' or r.express_name like '%" + search + "%' or r.last_modify_date like '%" + search + "%'  or r.remarks like '%" + search + "%' " +
                 " order by r.city_name, r.express_name";
                }

                MySqlDataReader dr = command.ExecuteReader();
                var count = 1;
                List<Summary> lstBooking = new List<Summary>();
                while (dr.Read())
                {
                    Summary bk = new Summary();
                    //bk.Ser = (count++).ToString();
                    bk.Station_Id = dr["city_id"].ToString();
                    bk.Station = dr["city_name"].ToString();
                    bk.ExpressId = dr["express_id"].ToString();
                    bk.ExpressName = dr["express_name"].ToString();              //express_name  
                    bk.Remarks = dr["remarks"].ToString(); 
                    if (!string.IsNullOrEmpty(dr["start_booking_date"].ToString()))
                    {
                        DateTime start_bk = Convert.ToDateTime(dr["start_booking_date"].ToString());
                        bk.Start_Booking_Date = start_bk.ToString("yyyy-MM-dd HH:mm:ss");
                    }
                    else
                    {
                        bk.Start_Booking_Date = "";
                    }
                    if (!string.IsNullOrEmpty(dr["last_booking_date"].ToString()))
                    {
                        DateTime last_bk = Convert.ToDateTime(dr["last_booking_date"].ToString());
                        bk.Last_Booking_Date = last_bk.ToString("yyyy-MM-dd");
                    }
                    else
                    {
                        bk.Last_Booking_Date = "";
                    }
                    if (!string.IsNullOrEmpty(dr["last_modify_date"].ToString()))
                    {
                        DateTime last_upd = Convert.ToDateTime(dr["last_modify_date"].ToString());
                    bk.Last_Modify_Date = last_upd.ToString("yyyy-MM-dd HH:mm:ss");
                    }
                    else
                    {
                        bk.Last_Modify_Date = "";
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



        //new summarys
        //        public List<Summary> filterSearch(string filter, string filter_by, string date_from, string date_to)
        //        {
        //            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
        //            MySqlCommand command = conn.CreateCommand();

        //            try
        //            {
        //                //var offset = (15 * page) - 15;
        //                //var limt = offset + 15;
        //                //var pageSize = 15;
        //                int totalRows = 0;
        //                conn.Open();

        //                if (!string.IsNullOrEmpty(date_from) && !string.IsNullOrEmpty(date_to))
        //                {
        //                    if (filter != "" && filter_by != "")
        //                    {
        //                        command.CommandText = " SELECT * FROM " +
        //                         " (SELECT sub.book_date,sub.total_weight,sub.total_amount,sub.total_pieces,sub.cour_id, sub.cour_name,sub.station_id,sub.Station " +
        //                         "  FROM " +
        //                         "     (SELECT b.book_date,Sum(b.weight) AS total_weight,Sum(b.amount) AS total_amount,Sum(b.pcs) AS total_pieces,b.station_id,c.city_name AS Station,b.cour_id,b.cour_name " +
        //                         "    FROM lcs.booking_info b " +
        //                         "    INNER JOIN leopards.city c ON b.station_id = c.city_id " +
        //                         "    WHERE status = 'RC' AND (" + filter + " = '" + filter_by + "') and ( book_date between '" + date_from + "' and '" + date_to + "')  " +
        //                         "    GROUP BY b.cour_id, b.book_date " +
        //                         "    ORDER BY b.book_date DESC,b.cour_id ASC, b.station_id ASC) sub " +
        //                         "  ORDER BY sub.station_id ASC,sub.cour_id ASC,sub.book_date DESC) AS city_id";
        //                    }
        //                    else
        //                    {
        //                        command.CommandText = @"SELECT *
        //                        FROM
        //                        (SELECT sub.book_date,
        //                                sub.total_weight,
        //                                sub.total_amount,
        //                                sub.total_pieces,
        //                                sub.cour_id,
        //                                sub.cour_name,
        //                                sub.station_id,
        //                                sub.Station
        //                        FROM
        //                            (SELECT b.book_date,
        //                                    Sum(b.weight) AS total_weight,
        //                                    Sum(b.amount) AS total_amount,
        //                                    Sum(b.pcs) AS total_pieces,
        //                                    b.station_id,
        //                                    c.city_name AS Station,
        //                                    b.cour_id,
        //                                    b.cour_name
        //                            FROM lcs.booking_info b
        //                            INNER JOIN leopards.city c ON b.station_id = c.city_id
        //                            WHERE status = 'RC' AND  ( book_date between '" + date_from + "' and '" + date_to + "') GROUP BY b.station_id,b.cour_id,b.book_date ORDER BY b.book_date DESC, b.station_id ASC) sub " +
        //                      "  ORDER BY sub.station_id,sub.cour_id,sub.book_date DESC) AS city_id ";
        //                    }
        //                }
        //                else
        //                {
        //                    if (filter != "" && filter_by != "")
        //                    {
        //                        command.CommandText = " SELECT * FROM " +
        //                         " (SELECT sub.book_date,sub.total_weight,sub.total_amount,sub.total_pieces,sub.cour_id, sub.cour_name,sub.station_id,sub.Station " +
        //                         "  FROM " +
        //                         "     (SELECT b.book_date,Sum(b.weight) AS total_weight,Sum(b.amount) AS total_amount,Sum(b.pcs) AS total_pieces,b.station_id,c.city_name AS Station,b.cour_id,b.cour_name " +
        //                         "    FROM lcs.booking_info b " +
        //                         "    INNER JOIN leopards.city c ON b.station_id = c.city_id " +
        //                         "    WHERE status = 'RC' AND (" + filter + " = '" + filter_by + "') " +
        //                         "    GROUP BY b.cour_id, b.book_date " +
        //                         "    ORDER BY b.book_date DESC,b.cour_id ASC, b.station_id ASC) sub " +
        //                         "  ORDER BY sub.station_id ASC,sub.cour_id ASC,sub.book_date DESC) AS city_id";
        //                    }
        //                    else
        //                    {
        //                        command.CommandText = @"SELECT *
        //                        FROM
        //                        (SELECT sub.book_date,
        //                                sub.total_weight,
        //                                sub.total_amount,
        //                                sub.total_pieces,
        //                                sub.cour_id,
        //                                sub.cour_name,
        //                                sub.station_id,
        //                                sub.Station
        //                        FROM
        //                            (SELECT b.book_date,
        //                                    Sum(b.weight) AS total_weight,
        //                                    Sum(b.amount) AS total_amount,
        //                                    Sum(b.pcs) AS total_pieces,
        //                                    b.station_id,
        //                                    c.city_name AS Station,
        //                                    b.cour_id,
        //                                    b.cour_name
        //                            FROM lcs.booking_info b
        //                            INNER JOIN leopards.city c ON b.station_id = c.city_id
        //                            WHERE status = 'RC' AND b.book_date >= (CURDATE() - INTERVAL 16 DAY)
        //                        GROUP BY b.station_id,b.cour_id,b.book_date
        //                        ORDER BY b.book_date DESC, b.station_id ASC) sub
        //                        ORDER BY sub.station_id,sub.cour_id,sub.book_date DESC) AS city_id";
        //                    }
        //                }

        //                MySqlDataReader dr = command.ExecuteReader();

        //                var count = 1;

        //                List<Summary> lstBooking = new List<Summary>();
        //                while (dr.Read())
        //                {
        //                    Summary bk = new Summary();

        //                    //bk.Ser = (count++).ToString();

        //                    bk.Bk_Date = DateTime.Parse((dr["Book_date"].ToString())).ToString("yyyy-MM-dd");
        //                    bk.ExpressId = dr["cour_id"].ToString();
        //                    bk.ExpressName = dr["cour_name"].ToString();              //express_name                                                                               
        //                    bk.Station_Id = dr["station_id"].ToString();
        //                    bk.Station = dr["Station"].ToString();
        //                    bk.Weight = dr["total_weight"].ToString();
        //                    bk.Pieces = dr["total_pieces"].ToString();
        //                    bk.Amount = dr["total_amount"].ToString();

        //                    lstBooking.Add(bk);

        //                    totalRows++;
        //                }


        //                conn.Close();

        //                return lstBooking;

        //            }
        //            catch (Exception ex)
        //            {

        //                throw ex;
        //            }

        //        }


        //public List<Summary> getCitySumary(string filter, string filter_by, string srch, string search_by)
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

        //        if (filter != "" && filter_by != "" && srch != "" && search_by != "")
        //        {
        //            command.CommandText = "SELECT Book_date, total_weight, total_amount, total_pieces,Station_Id, c.city_name AS Station "+
        //                                                                   " FROM ( SELECT *,Sum(weight) AS total_weight,Sum(amount) AS total_amount,Sum(pcs) AS total_pieces "+
        //                                                                         " FROM lcs.booking_info "+
        //                                                                         " WHERE status = 'RC' and (" + filter + " = '" + filter_by + "') and (" + srch + " = '" + search_by + "')  group by book_date,Station_Id ORDER BY Book_date desc) sub " +
        //                                                                    " INNER JOIN leopards.city c ON sub.station_id = c.city_id order by station_id asc, Book_date desc";
        //        }
        //        else if (filter != "" && filter_by != "" && srch == "" && search_by == "")
        //        {
        //            command.CommandText = "SELECT Book_date, total_weight, total_amount, total_pieces,Station_Id, c.city_name AS Station " +
        //                                                                   " FROM ( SELECT *,Sum(weight) AS total_weight,Sum(amount) AS total_amount,Sum(pcs) AS total_pieces " +
        //                                                                         " FROM lcs.booking_info " +
        //                                                                         " WHERE status = 'RC' and (" + filter + " = '" + filter_by + "')  group by book_date,Station_Id ORDER BY Book_date desc) sub " +
        //                                                                    " INNER JOIN leopards.city c ON sub.station_id = c.city_id order by station_id asc, Book_date desc";
        //        }
        //        else if (filter == "" && filter_by == "" && srch != "" && search_by != "")
        //        {
        //            command.CommandText = "SELECT Book_date, total_weight, total_amount, total_pieces,Station_Id, c.city_name AS Station "+
        //                                                                   " FROM ( SELECT *,Sum(weight) AS total_weight,Sum(amount) AS total_amount,Sum(pcs) AS total_pieces "+
        //                                                                         " FROM lcs.booking_info "+
        //                                                                         " WHERE status = 'RC' and (" + srch + " = '" + search_by + "')  group by book_date,Station_Id ORDER BY Book_date desc) sub " +
        //                                                                    " INNER JOIN leopards.city c ON sub.station_id = c.city_id order by station_id asc, Book_date desc";
        //        }
        //        else
        //        {
        //            //command.CommandText = "SELECT Book_date, total_weight, total_amount, total_pieces,Station_Id, c.city_name AS Station " +
        //            //                                                       " FROM ( SELECT *,Sum(weight) AS total_weight,Sum(amount) AS total_amount,Sum(pcs) AS total_pieces " +
        //            //                                                             " FROM lcs.booking_info " +
        //            //                                                             " WHERE status = 'RC'  group by book_date,Station_Id ORDER BY Book_date desc) sub " +
        //            //                                                        " INNER JOIN leopards.city c ON sub.station_id = c.city_id order by station_id asc, Book_date desc";

        //            command.CommandText = "SET @currcount = NULL, @currvalue = NULL; " +
        //                                                              " Select * " +
        //                                                              " from (SELECT Book_date, total_weight, total_amount, total_pieces,Station_Id, c.city_name AS Station,  " +
        //                                                              "      @currcount := IF(@currvalue = Station_Id, @currcount + 1, 1) AS rank, " +
        //                                                              "     @currvalue := Station_Id AS city_id " +
        //                                                              "    FROM ( SELECT *,Sum(weight) AS total_weight,Sum(amount) AS total_amount,Sum(pcs) AS total_pieces FROM lcs.booking_info " +
        //                                                              "          WHERE status = 'RC'  group by book_date,Station_Id ORDER BY Book_date desc " +
        //                                                              "       ) sub " +
        //                                                              "  INNER JOIN leopards.city c ON sub.station_id = c.city_id order by station_id asc, Book_date desc " +
        //                                                              " ) AS city_id WHERE rank <= 30 ";                
        //        }



        //        MySqlDataReader dr = command.ExecuteReader();

        //        var count = 1;

        //        List<Summary> lstBooking = new List<Summary>();
        //        while (dr.Read())
        //        {
        //            Summary bk = new Summary();

        //            //bk.Ser = (count++).ToString();
        //            if (dr["Book_Date"].ToString() != "")
        //            {
        //                bk.Bk_Date = DateTime.Parse((dr["Book_date"].ToString())).ToString("yyyy-MM-dd");
        //            }
        //            else
        //            {
        //                bk.Bk_Date = null;
        //            }
        //            //bk.Bk_Date = DateTime.Parse((dr["Book_date"].ToString())).ToString("yyyy-MM-dd");
        //            bk.Station_Id = dr["Station_Id"].ToString();
        //            bk.Station = dr["Station"].ToString();
        //            bk.Weight = dr["total_weight"].ToString();
        //            bk.Pieces = dr["total_pieces"].ToString();
        //            bk.Amount = dr["total_amount"].ToString();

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
    }
}
